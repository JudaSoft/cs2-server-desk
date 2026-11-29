using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Cs2Admin
{
    internal static class App
    {
        [STAThread]
        public static int Main(string[] args)
        {
            if (args.Length == 2 && args[0] == "--worker") return ServerWorker.Run(args[1]);
#if DESK_DIAGNOSTICS
            if (args.Length >= 2 && args[0] == "--test-server") return SmokeServer(args[1], null, args.Skip(2).ToArray());
            if (args.Length == 3 && args[0] == "--test-addon") return SmokeServer(args[1], args[2], new string[0]);
            if (args.Length == 2 && args[0] == "--test-radmin") return SmokeRadmin(args[1]);
            if (args.Length == 3 && args[0] == "--test-bots") return SmokeBots(args[1], args[2]);
            if (args.Length == 2 && args[0] == "--web-probe") return BrowserDesk.Run(Settings.Load(), false, args[1]);
#endif
#if DESK_DIAGNOSTICS
            if (args.Length == 4 && args[0] == "--preview")
            {
                new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
                var view = new Desk(new Settings { Language = args[1] });
                view.SelectPage(int.Parse(args[2]));
                var content = (FrameworkElement)view.Content;
                content.Measure(new Size(1280, 865));
                content.Arrange(new Rect(0, 0, 1280, 865));
                content.UpdateLayout();
                var bitmap = new RenderTargetBitmap(1280, 865, 96, 96, PixelFormats.Pbgra32);
                bitmap.Render(content);
                var image = new PngBitmapEncoder();
                image.Frames.Add(BitmapFrame.Create(bitmap));
                using (var stream = File.Create(args[3])) image.Save(stream);
                return 0;
            }
#endif
            Settings settings;
            string error = null;
            try { settings = Settings.Load(); }
            catch (Exception ex) { settings = Settings.CreateDefault(); error = ex.Message; }
            if (args.Contains("--desktop"))
                return new Application { ShutdownMode = ShutdownMode.OnMainWindowClose }.Run(new Desk(settings, error));
            settings.SelectLocalWebInstall();
            try { return BrowserDesk.Run(settings, true); }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.GetBaseException().Message, "CS2 Server Desk Web");
                return 1;
            }
        }

#if DESK_DIAGNOSTICS
        private static int SmokeBots(string path, string install)
        {
            var session = new ServerSession();
            try
            {
                var config = new Settings { Install = install, Port = 27145, Slots = 64, BotsT = 60, BotsCt = 0,
                    DifficultyT = 3, MixBotDifficulty = true, PurchasedGrenades = true, FreezeTime = 0 };
                session.Start(config);
                session.Initialize().GetAwaiter().GetResult();
                session.Command(new[] { "mp_warmup_end" }).GetAwaiter().GetResult();
                System.Threading.Thread.Sleep(2000);
                session.Refresh().GetAwaiter().GetResult();
                var live = session.Live;
                File.WriteAllText(path, "Bots=" + live.Bots + " T=" + live.Players.Count(p => p.Bot && p.Team == "T") +
                    " alive=" + live.Players.Count(p => p.Bot && p.Health > 0) + " slots=" + live.Slots +
                    " grenades=" + live.Grenades + " botMessage=" + session.BotMessage + "\n" + live.Raw + "\n" + session.Log);
                return live.Bots == 60 && live.Slots == 64 && live.Grenades == true &&
                    live.Players.Count(p => p.Bot && p.Team == "T") == 60 ? 0 : 2;
            }
            catch (Exception ex) { File.WriteAllText(path, ex + "\n" + session.Log); return 1; }
            finally { session.Stop().GetAwaiter().GetResult(); }
        }
        private static int SmokeRadmin(string path)
        {
            var session = new ServerSession();
            try
            {
                string address = Settings.RadminAddresses().First();
                var config = new Settings { Install = SteamPaths.FindGameInstallation(), Port = 27147, Slots = 64, Network = "radmin", VpnAddress = address,
                    Password = Guid.NewGuid().ToString("N"), BotsT = 1, BotsCt = 1 };
                session.Start(config);
                session.Initialize().GetAwaiter().GetResult();
                var live = session.Live;
                string bind = live.Endpoint == config.GameEndpoint ? "Radmin" : "unexpected";
                string lan = live.Variables["sv_lan"];
                bool password = (session.Command(new[] { "sv_password" }).GetAwaiter().GetResult()).Contains(config.Password);
                File.WriteAllText(path, "Bind=" + bind + " slots=" + live.Slots + " sv_lan=" + lan + " password verified=" + password);
                return bind == "Radmin" && live.Slots == 64 && lan == "false" && password ? 0 : 2;
            }
            catch (Exception ex)
            {
                File.WriteAllText(path, ex.GetType().Name + ": " + ex.Message);
                return 1;
            }
            finally { session.Stop().GetAwaiter().GetResult(); }
        }

        private static int SmokeServer(string path, string dedicatedInstall, string[] diagnostics)
        {
            var session = new ServerSession();
            try
            {
                var config = new Settings { Install = dedicatedInstall ?? SteamPaths.FindGameInstallation(),
                    Port = 27145, Slots = 60, BotsT = 2, BotsCt = 1, Ammo = 1,
                    Name = "CS2 Desk Test", FreezeTime = 4 };
                if (dedicatedInstall != null)
                {
                    config.TeamT = 2;
                    config.TeamCt = 1;
                }
                session.Start(config);
                session.Initialize().GetAwaiter().GetResult();
                var live = session.Live;
                string report = live.Raw + "\r\nParsed map=" + live.Map + " slots=" + live.Slots + " bots=" + live.Bots +
                    " rows=" + live.Players.Count + " vars=" + live.Variables.Count;
                if (diagnostics.Length > 0)
                    report += "\r\n\r\n" + session.Command(diagnostics).GetAwaiter().GetResult();
                if (dedicatedInstall != null)
                {
                    if (!live.Addon) throw new InvalidOperationException("Add-on not detected. " + live.Raw);
                    var bot = live.Players.FirstOrDefault(p => p.Health.GetValueOrDefault() > 0);
                    if (bot == null)
                    {
                        session.Command(new[] { "mp_warmup_end" }).GetAwaiter().GetResult();
                        System.Threading.Thread.Sleep(1200);
                        session.Refresh().GetAwaiter().GetResult();
                        bot = session.Live.Players.First(p => p.Health.GetValueOrDefault() > 0);
                    }
                    string result = session.Command(new[] { "css_desk_hp " + bot.SelectionKey + " 1000" }).GetAwaiter().GetResult();
                    session.Refresh().GetAwaiter().GetResult();
                    var updated = session.Live.Players.First(p => p.SelectionKey == bot.SelectionKey);
                    report += "\r\n\r\nHP result=" + result.Trim() + " actual=" + updated.Health + "\r\n";
                    if (!result.Contains("CS2DESK_HP OK") || updated.Health != 1000) throw new InvalidOperationException(report + session.Live.Raw);
                    if (session.Live.TeamT != 2 || session.Live.TeamCt != 1) throw new InvalidOperationException("Team caps were not read back.");
                    session.Command(new[] { "mp_freezetime 0", "mp_warmup_end", "css_desk_outline 1" }).GetAwaiter().GetResult();
                    for (int i = 0; i < 10; i++)
                    {
                        System.Threading.Thread.Sleep(700);
                        session.Refresh().GetAwaiter().GetResult();
                        if (session.Live.OutlineCount.GetValueOrDefault() > 0) break;
                    }
                    report += "Outline active=" + session.Live.Outlines + " entities=" + session.Live.OutlineCount + "\r\n";
                    if (session.Live.Outlines != true || session.Live.OutlineCount.GetValueOrDefault() == 0)
                        throw new InvalidOperationException(report + session.Live.Raw);
                    session.Command(new[] { "css_desk_outline 0" }).GetAwaiter().GetResult();
                    session.Refresh().GetAwaiter().GetResult();
                    if (session.Live.Outlines != false || session.Live.OutlineCount != 0) throw new InvalidOperationException("Outline cleanup was not confirmed.");
                }
                var next = config.Copy();
                next.Map = "de_mirage";
                next.Mode = 1;
                session.ChangeMap(next).GetAwaiter().GetResult();
                report += "\r\n\r\nChanged map=" + session.Live.Map + " mode=" + session.Live.Variables["game_mode"] + "\r\n" + session.Live.Raw;
                File.WriteAllText(path, report + "\r\n\r\n" + session.Log);
                return live.Map == config.Map && live.Slots == config.Slots && live.Bots == 3 && live.Players.Count == 3 &&
                    live.Variables.ContainsKey("sv_infinite_ammo") && live.Variables["sv_infinite_ammo"] == "1" &&
                    session.Live.Map == next.Map && session.Live.Variables["game_mode"] == "1" ? 0 : 2;
            }
            catch (Exception ex)
            {
                File.WriteAllText(path, ex + "\r\n\r\n" + session.Log);
                return 1;
            }
            finally { session.Stop().GetAwaiter().GetResult(); }
        }
#endif
    }
}
