using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace Cs2Admin
{
    internal static class ServerWorker
    {
        public static int Run(string executable)
        {
            var encoding = new UTF8Encoding(false);
            using (var input = new StreamReader(Console.OpenStandardInput(), encoding))
            using (var output = new StreamWriter(Console.OpenStandardOutput(), encoding) { AutoFlush = true })
            {
                var outputLock = new object();
                Action<string> write = line => {
                    if (string.IsNullOrEmpty(line) || line.Contains("CTextConsoleWin::GetLine: !GetNumberOfConsoleInputEvents")) return;
                    lock (outputLock) { try { output.WriteLine(line); } catch (IOException) { } }
                };
                Process game = null;
                try
                {
                    string arguments = input.ReadLine();
                    if (string.IsNullOrEmpty(arguments)) return 1;
                    var info = new ProcessStartInfo(executable, arguments) {
                        UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true,
                        CreateNoWindow = true, WorkingDirectory = Path.GetDirectoryName(executable),
                        StandardOutputEncoding = encoding, StandardErrorEncoding = encoding
                    };
                    SteamPaths.Configure(info);
                    game = new Process { StartInfo = info, EnableRaisingEvents = true };
                    game.OutputDataReceived += (s, e) => write(e.Data);
                    game.ErrorDataReceived += (s, e) => write(e.Data);
                    game.Exited += (s, e) => {
                        game.WaitForExit();
                        write("[server-exit] " + game.ExitCode);
                        Environment.Exit(game.ExitCode);
                    };
                    game.Start();
                    game.BeginOutputReadLine();
                    game.BeginErrorReadLine();
                    // The pipe closes automatically if the desktop application exits unexpectedly.
                    input.ReadLine();
                    if (!game.HasExited) game.Kill();
                    game.WaitForExit();
                    return 0;
                }
                catch (Exception ex)
                {
                    write("[worker-error] " + ex.Message);
                    if (game != null)
                    {
                        try { if (!game.HasExited) game.Kill(); } catch (InvalidOperationException) { }
                    }
                    return 1;
                }
            }
        }
    }

    internal static class SteamPaths
    {
        internal const string GameFolder = "Counter-Strike Global Offensive";

        private static IEnumerable<string> Installations()
        {
            yield return Environment.GetEnvironmentVariable("SteamPath");
            yield return RegistryPath(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath");
            yield return RegistryPath(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath");
            yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam");
        }

        internal static string FindGameInstallation()
        {
            foreach (string steam in Installations())
            {
                if (string.IsNullOrWhiteSpace(steam)) continue;
                foreach (string library in Libraries(steam))
                {
                    string game = Path.Combine(library, @"steamapps\common", GameFolder);
                    if (File.Exists(Settings.Executable(game))) return game;
                }
            }
            return "";
        }

        private static IEnumerable<string> Libraries(string steam)
        {
            yield return steam;
            string index;
            try { index = File.ReadAllText(Path.Combine(steam, @"steamapps\libraryfolders.vdf")); }
            catch (IOException) { yield break; }
            catch (UnauthorizedAccessException) { yield break; }
            foreach (Match entry in Regex.Matches(index, @"(?m)^\s*""path""\s*""([^""\r\n]+)"""))
                yield return entry.Groups[1].Value.Replace(@"\\", @"\");
        }

        public static void Configure(ProcessStartInfo info)
        {
            foreach (string path in Installations())
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(Path.Combine(path, "steamclient64.dll"))) continue;
                info.EnvironmentVariables["PATH"] = path + ";" + info.EnvironmentVariables["PATH"];
                info.EnvironmentVariables["SteamPath"] = path;
                break;
            }
        }

        private static string RegistryPath(string key, string name)
        {
            try { return Microsoft.Win32.Registry.GetValue(key, name, null) as string; }
            catch (System.Security.SecurityException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
        }
    }

    internal sealed class Rcon : IDisposable
    {
        private readonly TcpClient socket;
        private readonly NetworkStream stream;
        private readonly BinaryReader reader;
        private readonly BinaryWriter writer;
        private int sequence;

        internal Rcon(string address, int port, string password)
        {
            socket = new TcpClient(AddressFamily.InterNetwork) { NoDelay = true, ReceiveTimeout = 2300, SendTimeout = 2300 };
            try
            {
                if (!socket.ConnectAsync(IPAddress.Parse(address), port).Wait(1700))
                    throw new IOException("Connection to the local server console timed out.");
                stream = socket.GetStream();
                reader = new BinaryReader(stream, Encoding.UTF8, true);
                writer = new BinaryWriter(stream, Encoding.UTF8, true);
                int id = Send(3, password);
                while (true)
                {
                    Packet reply = Read();
                    if (reply.Type != 2) continue;
                    if (reply.Id != id) throw new IOException("The server rejected the generated console password.");
                    break;
                }
            }
            catch
            {
                socket.Dispose();
                throw;
            }
        }

        internal string Execute(string command)
        {
            Send(2, command);
            string marker = "CS2DESK_" + Guid.NewGuid().ToString("N");
            int last = Send(2, "echo " + marker);
            var text = new StringBuilder();
            for (int i = 0; i < 256; i++)
            {
                Packet reply = Read();
                if (reply.Id == last && reply.Body.Trim() == marker) return text.ToString();
                text.Append(reply.Body);
            }
            throw new IOException("The local console response exceeded its limit.");
        }

        internal void Quit() { Send(2, "quit"); }
        internal void LoadMap(string command) { Send(2, command); }

        private int Send(int type, string body)
        {
            int id = ++sequence;
            byte[] data = Encoding.UTF8.GetBytes(body);
            if (data.Length > 1000) throw new ArgumentException("The console command is too long.");
            writer.Write(data.Length + 10);
            writer.Write(id);
            writer.Write(type);
            writer.Write(data);
            writer.Write((short)0);
            writer.Flush();
            return id;
        }

        private Packet Read()
        {
            int length = reader.ReadInt32();
            if (length < 10 || length > 65536) throw new IOException("Invalid console packet.");
            int id = reader.ReadInt32();
            int type = reader.ReadInt32();
            var bytes = reader.ReadBytes(length - 8);
            if (bytes.Length != length - 8) throw new EndOfStreamException();
            return new Packet { Id = id, Type = type, Body = Encoding.UTF8.GetString(bytes, 0, bytes.Length - 2) };
        }

        private struct Packet { internal int Id, Type; internal string Body; }

        public void Dispose()
        {
            writer.Dispose();
            reader.Dispose();
            stream.Dispose();
            socket.Dispose();
        }
    }
}

