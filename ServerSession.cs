using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Cs2Admin
{
    internal sealed class Player
    {
        public int Id;
        public string Name, State, Team, SelectionKey;
        public bool Bot;
        public int? Health;
    }

    internal sealed class Snapshot
    {
        internal string Map, Endpoint, Spawn, Raw;
        internal int? Humans, Bots, Slots, TeamT, TeamCt, OutlineCount;
        internal bool? Outlines, Grenades;
        internal bool Addon;
        internal readonly List<Player> Players = new List<Player>();
        internal readonly Dictionary<string, string> Variables = new Dictionary<string, string>();

        internal static Snapshot Parse(string raw)
        {
            var result = new Snapshot { Raw = raw };
            foreach (string input in raw.Split('\n'))
            {
                string line = input.Trim();
                Match m = Regex.Match(line, @"^players\s*:\s*(\d+)\s+humans?,\s*(\d+)\s+bots?\s*\((\d+)\s+max\)", RegexOptions.IgnoreCase);
                if (m.Success)
                {
                    result.Humans = int.Parse(m.Groups[1].Value);
                    result.Bots = int.Parse(m.Groups[2].Value);
                    result.Slots = int.Parse(m.Groups[3].Value);
                    continue;
                }
                m = Regex.Match(line, @"^(?:map\s*:\s*|loaded spawngroup\(\s*1\)\s*:\s*SV:\s*\[1:\s*)(?<value>(?:workshop/\d+/)?[a-zA-Z0-9_-]+)", RegexOptions.IgnoreCase);
                if (m.Success) { result.Map = m.Groups["value"].Value; continue; }
                m = Regex.Match(line, @"^udp/ip\s*:\s*(\S+)", RegexOptions.IgnoreCase);
                if (m.Success) { result.Endpoint = m.Groups[1].Value; continue; }
                m = Regex.Match(line, @"^spawn\s*:\s*(\d+)", RegexOptions.IgnoreCase);
                if (m.Success) { result.Spawn = m.Groups[1].Value; continue; }
                m = Regex.Match(line, @"^(?<name>[a-z_][a-z_0-9]+)\s*=\s*(?<value>.*)$");
                if (m.Success) { result.Variables[m.Groups["name"].Value] = m.Groups["value"].Value.Trim().Trim('"'); continue; }
                if (line == "CS2DESK_ADDON 1") { result.Addon = true; continue; }
                m = Regex.Match(line, @"^CS2DESK_GRENADES ([01])$");
                if (m.Success) { result.Grenades = m.Groups[1].Value == "1"; continue; }
                m = Regex.Match(line, @"^CS2DESK_CAPS (\d+) (\d+)$");
                if (m.Success)
                {
                    result.TeamT = int.Parse(m.Groups[1].Value);
                    result.TeamCt = int.Parse(m.Groups[2].Value);
                    continue;
                }
                m = Regex.Match(line, @"^CS2DESK_OUTLINE ([01]) (\d+)$");
                if (m.Success)
                {
                    result.Outlines = m.Groups[1].Value == "1";
                    result.OutlineCount = int.Parse(m.Groups[2].Value);
                    continue;
                }
                m = Regex.Match(line, @"^CS2DESK_PLAYER (\d+) ([a-f0-9]{32}) (T|CT|SPEC|NONE) (\d+) ([01]) ([A-Za-z0-9+/=]+)$");
                if (m.Success)
                {
                    try
                    {
                        result.Players.Add(new Player {
                            Id = int.Parse(m.Groups[1].Value), SelectionKey = m.Groups[2].Value, Team = m.Groups[3].Value,
                            Health = int.Parse(m.Groups[4].Value), Bot = m.Groups[5].Value == "1",
                            State = "active", Name = Encoding.UTF8.GetString(Convert.FromBase64String(m.Groups[6].Value))
                        });
                    }
                    catch (FormatException) { }
                    continue;
                }
                m = Regex.Match(line, @"^#?\s*(?<id>\d+)\s+(?:(?<bot>BOT)|(?<time>\d+:\d+(?::\d+)?|\d+))\s+\d+\s+\d+\s+(?<state>\S+)\s+\d+\s+.*?['""](?<name>.*)['""]\s*$", RegexOptions.IgnoreCase);
                if (m.Success)
                    result.Players.Add(new Player {
                        Id = int.Parse(m.Groups["id"].Value), Name = m.Groups["name"].Value,
                        Bot = m.Groups["bot"].Success, State = m.Groups["state"].Value
                    });
            }
            if (result.Addon) result.Players.RemoveAll(p => p.SelectionKey == null);
            return result;
        }
    }

    internal sealed class ServerSession
    {
        private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
        private readonly object outputLock = new object();
        private readonly ConcurrentQueue<string> log = new ConcurrentQueue<string>();
        private readonly HashSet<string> secrets = new HashSet<string>();
        private Process process;
        private string terminalError;
        private int? engineSlots;
        private string consolePassword;
        private bool hasAddon;
        private string mapSpawns, mapSolidity, spawnDefaultsId;

        internal Settings Applied { get; private set; }
        internal Snapshot Live { get; private set; }
        internal DateTime Started { get; private set; }
        internal DateTime? LastRefresh { get; private set; }
        internal bool Running { get { return process != null && !process.HasExited; } }
        internal string Log { get { return string.Join(Environment.NewLine, log.ToArray()); } }
        internal string BotMessage { get; private set; }

        internal static void CheckGamePort(Settings settings)
        {
            if (System.Net.NetworkInformation.IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(
                endpoint => endpoint.Port == settings.Port))
                throw new InvalidOperationException(settings.Language == "he" ?
                    "פורט המשחק כבר בשימוש. עצור את השרת הקיים או בחר פורט אחר בהגדרות." :
                    "The game port is in use. Stop the existing server or choose another port in Server setup.");
        }

        internal void Start(Settings settings)
        {
            if (Running) throw new InvalidOperationException("A server is already running.");
            CheckGamePort(settings);
            string executable = Path.GetFullPath(Settings.Executable(settings.Install));
            if (!File.Exists(executable)) throw new FileNotFoundException("cs2.exe", executable);
            BundledAddon.UpdateBeforeStart(settings, executable);
            if (process != null) { process.Dispose(); process = null; }
            string discarded;
            while (log.TryDequeue(out discarded)) { }
            lock (outputLock)
            {
                secrets.Clear();
                RememberSecrets(settings);
                consolePassword = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
                secrets.Add(consolePassword);
                terminalError = null;
                engineSlots = null;
            }
            Live = null;
            BotMessage = null;
            spawnDefaultsId = null;
            hasAddon = Settings.HasAddon(settings.Install);
            Applied = settings.Copy();
            LastRefresh = null;
            Started = DateTime.UtcNow;
            var info = new ProcessStartInfo(Assembly.GetExecutingAssembly().Location, "--worker \"" + executable + "\"") {
                RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false,
                StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8, CreateNoWindow = true
            };
            var worker = new Process { StartInfo = info, EnableRaisingEvents = true };
            worker.OutputDataReceived += (s, e) => OnOutput(worker, e.Data);
            worker.ErrorDataReceived += (s, e) => OnOutput(worker, e.Data);
            worker.Start();
            process = worker;
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            process.StandardInput.AutoFlush = true;
            process.StandardInput.WriteLine(settings.Arguments(consolePassword));
        }

        internal async Task Initialize()
        {
            var until = DateTime.UtcNow.AddSeconds(40);
            do
            {
                if (!Running) throw new InvalidOperationException(Failure());
                try
                {
                    await Refresh();
                    if (Ready()) break;
                }
                catch (Exception ex) { if (!TransportError(ex)) throw; }
                await Task.Delay(700);
            } while (DateTime.UtcNow < until);
            if (!Ready())
                throw new InvalidOperationException(Failure());
            await ApplyRules(Applied, true);
        }

        internal async Task StartAndInitialize(Settings settings)
        {
            if (Running) throw new InvalidOperationException("A server is already running.");
            Exception error;
            try
            {
                Start(settings);
                await Initialize();
                return;
            }
            catch (Exception ex) { error = ex; }
            if (Running) await Stop();
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw();
        }

        internal async Task ApplyRules(Settings desired, bool resetBots)
        {
            var next = desired.Copy();
            lock (outputLock) RememberSecrets(next);
            var commands = next.RuleCommands().ToList();
            bool newMap = Live != null && spawnDefaultsId != Live.Spawn;
            if (newMap)
            {
                spawnDefaultsId = Live.Spawn;
                Live.Variables.TryGetValue("sv_allow_approximate_spawns", out mapSpawns);
                Live.Variables.TryGetValue("mp_solid_teammates", out mapSolidity);
            }
            if (next.LargeTeams)
            {
                commands.Add("sv_allow_approximate_spawns 1");
                commands.Add("mp_solid_teammates 0");
            }
            else if (!newMap && Applied.LargeTeams)
            {
                if (mapSpawns == "true" || mapSpawns == "false") commands.Add("sv_allow_approximate_spawns " + (mapSpawns == "true" ? "1" : "0"));
                if (mapSolidity == "0" || mapSolidity == "1" || mapSolidity == "2") commands.Add("mp_solid_teammates " + mapSolidity);
            }
            await Command(commands);
            if (Live != null && Live.Addon)
            {
                string ack = await Command(new[] { "css_desk_caps " + next.TeamT + " " + next.TeamCt });
                if (!ack.Contains("CS2DESK_CAPS OK")) throw new IOException("The server add-on did not confirm team caps.");
            }
            if ((Live != null && Live.Grenades.HasValue) || next.PurchasedGrenades)
            {
                var reply = await Command(new[] { "css_desk_grenades " + Settings.Bit(next.PurchasedGrenades) });
                if (!reply.Contains("CS2DESK_GRENADES OK"))
                    throw new InvalidOperationException("Purchased grenade refills require the updated Server Desk add-on.");
            }
            if (resetBots) await ApplyBots(next);
            Applied = next;
            await Refresh();
        }

        internal async Task ChangeMap(Settings desired)
        {
            var old = Live;
            if (old != null && old.Map == desired.Map && Applied.Mode == desired.Mode)
            {
                await ApplyRules(desired, true);
                return;
            }
            await Command(new[] { "game_type " + Settings.GameTypes[desired.Mode], "game_mode " + Settings.GameModes[desired.Mode] });
            await Task.Run(() => {
                using (var rcon = OpenConsole()) rcon.LoadMap("changelevel " + desired.Map);
            });
            var until = DateTime.UtcNow.AddSeconds(25);
            do
            {
                await Task.Delay(850);
                if (!Running) throw new IOException(Failure());
                try
                {
                    await Refresh();
                    if (Live != null && Live.Map == desired.Map && Live.Spawn != null && (old == null || Live.Spawn != old.Spawn))
                    {
                        spawnDefaultsId = null;
                        await ApplyRules(desired, true);
                        return;
                    }
                }
                catch (Exception ex) { if (!TransportError(ex)) throw; }
            } while (DateTime.UtcNow < until);
            throw new TimeoutException("The game did not confirm the requested map. Review the server log.");
        }

        internal async Task Refresh()
        {
            var commands = new List<string> {
                "status", "game_type", "game_mode", "sv_infinite_ammo", "sv_cheats", "sv_lan",
                "bot_quota", "bot_difficulty", "mp_friendlyfire", "mp_autoteambalance", "mp_limitteams",
                "mp_forcecamera", "mp_startmoney", "mp_freezetime", "mp_roundtime", "mp_roundtime_defuse", "mp_roundtime_hostage",
                "sv_allow_approximate_spawns", "mp_solid_teammates"
            };
            commands.AddRange(Settings.BotWeaponVariables);
            if (hasAddon || Live == null || Live.Addon) commands.Add("css_desk_players");
            Snapshot snapshot = Snapshot.Parse(await Command(commands));
            lock (outputLock)
                if (engineSlots.HasValue) snapshot.Slots = engineSlots;
            Live = snapshot;
            LastRefresh = DateTime.Now;
        }

        private async Task ApplyBots(Settings settings)
        {
            await Command(settings.PrepareBots());
            var requested = new[] { settings.BotsT, settings.BotsCt };
            var difficulty = new[] { settings.DifficultyT, settings.DifficultyCt };
            var added = new int[2];
            var sides = new[] { "t", "ct" };
            bool mixed = false, profiles = false, full = false;
            for (int pass = 0; pass < (settings.MixBotDifficulty ? 4 : 1); pass++)
            {
                for (int side = 0; side < sides.Length; side++)
                {
                    int needed = requested[side] - added[side];
                    if (needed <= 0) continue;
                    int preferred = difficulty[side];
                    int level = Enumerable.Range(0, 4).OrderBy(n => Math.Abs(n - preferred)).ElementAt(pass);
                    await Command(new[] { "bot_join_team " + sides[side] });
                    while (needed > 0)
                    {
                        int attempt = Math.Min(needed, 12);
                        string reply = await Command(Enumerable.Repeat("bot_add_" + sides[side] + " " + Settings.BotDifficulty[level], attempt));
                        int joined = Regex.Matches(reply, @"ClientPutInServer create new player controller").Count;
                        joined = Math.Min(joined, attempt);
                        added[side] += joined;
                        if (pass > 0 && joined > 0) mixed = true;
                        profiles |= reply.IndexOf("profiles at this difficulty", StringComparison.OrdinalIgnoreCase) >= 0;
                        full |= reply.IndexOf("Team is full", StringComparison.OrdinalIgnoreCase) >= 0;
                        if (joined < attempt) break;
                        needed -= joined;
                    }
                }
            }
            await Command(new[] { "bot_join_team any", "bot_quota " + added.Sum() });
            BotMessage = added.Sum() < requested.Sum() ? (full ? "capacity" : profiles ? "profiles" : "limited") : mixed ? "mixed" : null;
        }

        internal async Task<string> Command(IEnumerable<string> commands)
        {
            await gate.WaitAsync();
            try
            {
                if (!Running) throw new InvalidOperationException(Failure());
                return await Task.Run(() => {
                    using (var rcon = OpenConsole())
                    {
                        var reply = new StringBuilder();
                        var batch = new StringBuilder();
                        foreach (string command in commands)
                        {
                            if (batch.Length + command.Length > 800)
                            {
                                reply.AppendLine(rcon.Execute(batch.ToString()));
                                batch.Clear();
                            }
                            if (batch.Length > 0) batch.Append("; ");
                            batch.Append(command);
                        }
                        if (batch.Length > 0) reply.AppendLine(rcon.Execute(batch.ToString()));
                        return reply.ToString();
                    }
                });
            }
            finally
            {
                gate.Release();
            }
        }

        internal async Task Stop()
        {
            var active = process;
            if (active == null || active.HasExited) return;
            await Task.Run(() => {
                try { using (var rcon = OpenConsole()) rcon.Quit(); }
                catch (Exception ex) { if (!TransportError(ex)) throw; }
                active.WaitForExit(2000);
            });
            if (active.HasExited) return;
            try { active.StandardInput.Close(); } catch (IOException) { }
            if (!await Task.Run(() => active.WaitForExit(4500)))
            {
                active.Kill();
                if (!await Task.Run(() => active.WaitForExit(1500)))
                    throw new TimeoutException("The server process did not stop.");
            }
        }

        private Rcon OpenConsole()
        {
            Settings settings = Applied;
            return new Rcon(settings.Network == "radmin" ? settings.VpnAddress : "127.0.0.1", settings.Port, consolePassword);
        }

        private bool Ready()
        {
            return Live != null && Live.Slots.GetValueOrDefault() > 0 && !string.IsNullOrEmpty(Live.Map) && Live.Endpoint == Applied.GameEndpoint;
        }

        private void RememberSecrets(Settings settings)
        {
            if (!string.IsNullOrEmpty(settings.Password)) secrets.Add(settings.Password);
            if (!string.IsNullOrEmpty(settings.SteamToken)) secrets.Add(settings.SteamToken);
        }

        private void OnOutput(Process worker, string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return;
            string line = input.Trim();
            lock (outputLock)
            {
                if (!ReferenceEquals(process, worker)) return;
                if (line.StartsWith("CS2DESK_", StringComparison.Ordinal)) return;
                Match slots = Regex.Match(line, @"^SV:\s+(\d+) player server started");
                if (slots.Success) engineSlots = int.Parse(slots.Groups[1].Value);
                if (line.StartsWith("FATAL ERROR", StringComparison.OrdinalIgnoreCase) ||
                    line.StartsWith("[worker-error]", StringComparison.Ordinal) ||
                    line.IndexOf("failed to bind", StringComparison.OrdinalIgnoreCase) >= 0)
                    terminalError = input;
                foreach (string secret in secrets)
                    if (input.IndexOf("password", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        input.IndexOf("steamaccount", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        input.Contains(" -dedicated "))
                        input = input.Replace(secret, "<hidden>");
                log.Enqueue(input);
                string discarded;
                while (log.Count > 650 && log.TryDequeue(out discarded)) { }
            }
        }

        private string Failure()
        {
            lock (outputLock)
                return terminalError ?? "The server console did not reply. Check the server log.";
        }

        private static bool TransportError(Exception ex)
        {
            return ex is TimeoutException || ex is IOException || ex is AggregateException || ex is System.Net.Sockets.SocketException;
        }
    }
}
