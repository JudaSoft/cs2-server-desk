using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Forms = System.Windows.Forms;

namespace Cs2Admin
{
    internal sealed class BrowserDesk : IDisposable
    {
        private readonly HttpListener listener;
        private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
        private readonly ServerSession session = new ServerSession();
        private readonly string key = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
        private Settings profile;
        private readonly string origin;
        private readonly bool saveProfile;

        internal string LaunchUrl { get { return origin + "/#" + key; } }

        internal BrowserDesk(Settings profile, bool saveProfile)
        {
            this.profile = profile;
            this.saveProfile = saveProfile;
            for (int port = 8765; port < 8775; port++)
            {
                string address = "http://127.0.0.1:" + port;
                var candidate = new HttpListener();
                candidate.Prefixes.Add(address + "/");
                try
                {
                    candidate.Start();
                    listener = candidate;
                    origin = address;
                    break;
                }
                catch (HttpListenerException)
                {
                    candidate.Close();
                    if (port == 8774) throw;
                }
            }
            Task.Run((Func<Task>)Serve);
        }

        internal static int Run(Settings profile, bool browse, string probe = null)
        {
            Forms.Application.EnableVisualStyles();
            using (var desk = new BrowserDesk(profile, probe == null))
            using (var menu = new Forms.ContextMenuStrip())
            using (var tray = new Forms.NotifyIcon { Icon = SystemIcons.Application, Text = "CS2 Server Desk Web 1.3.0", Visible = true })
            {
                var app = new Forms.ApplicationContext();
                Action open = () => {
                    try { Process.Start(new ProcessStartInfo(desk.LaunchUrl) { UseShellExecute = true }); }
                    catch (Exception ex) { Forms.MessageBox.Show(ex.Message, tray.Text); }
                };
                tray.ContextMenuStrip = menu;
                menu.Items.Add("Open / פתיחה", null, (s, e) => open());
                menu.Items.Add("Exit / יציאה", null, async (s, e) => {
                    if (desk.session.Running && Forms.MessageBox.Show("Stop the game server and exit? / לעצור את השרת ולצאת?",
                        tray.Text, Forms.MessageBoxButtons.YesNo) != Forms.DialogResult.Yes) return;
                    await desk.gate.WaitAsync();
                    try { await desk.session.Stop(); }
                    finally { desk.gate.Release(); app.ExitThread(); }
                });
                tray.DoubleClick += (s, e) => open();
                if (probe != null) File.WriteAllText(probe, desk.LaunchUrl);
                if (browse) open();
                Forms.Application.Run(app);
            }
            return 0;
        }

        private async Task Serve()
        {
            while (listener.IsListening)
            {
                HttpListenerContext ctx;
                try { ctx = await listener.GetContextAsync(); }
                catch (HttpListenerException) { return; }
                catch (ObjectDisposedException) { return; }
                Queue(ctx);
            }
        }

        private void Queue(HttpListenerContext ctx) { Task.Run(() => Handle(ctx)); }

        private async Task Handle(HttpListenerContext ctx)
        {
            try
            {
                var request = ctx.Request;
                ctx.Response.Headers["Content-Security-Policy"] = "default-src 'self'; object-src 'none'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'";
                ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
                ctx.Response.Headers["Referrer-Policy"] = "no-referrer";
                ctx.Response.Headers["Cache-Control"] = "no-store";
                if (request.RemoteEndPoint == null || !IPAddress.IsLoopback(request.RemoteEndPoint.Address) ||
                    request.UserHostName != new Uri(origin).Authority) { ctx.Response.StatusCode = 400; return; }
                string path = request.Url.AbsolutePath;
                if (request.HttpMethod == "GET")
                {
                    if (path == "/" || path == "/style.css" || path == "/desk.js")
                    {
                        string file = path == "/" ? "index.html" : path.Substring(1);
                        string mime = path == "/" ? "text/html" : path == "/style.css" ? "text/css" : "text/javascript";
                        using (var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("web." + file))
                        {
                            ctx.Response.ContentType = mime + "; charset=utf-8";
                            ctx.Response.ContentLength64 = resource.Length;
                            await resource.CopyToAsync(ctx.Response.OutputStream);
                        }
                        return;
                    }
                }
                if (!path.StartsWith("/api/", StringComparison.Ordinal)) { ctx.Response.StatusCode = 404; return; }
                if (request.Headers["X-Desk-Key"] != key) { ctx.Response.StatusCode = 403; return; }
                if (request.HttpMethod == "POST" && (request.Headers["Origin"] != origin ||
                    request.ContentType == null || request.ContentType.Split(';')[0] != "application/json"))
                { ctx.Response.StatusCode = 403; return; }
                if ((request.HttpMethod != "GET" && request.HttpMethod != "POST") ||
                    (request.HttpMethod == "GET" && path != "/api/state" && path != "/api/log"))
                { ctx.Response.StatusCode = 405; return; }
                var json = new JavaScriptSerializer { MaxJsonLength = 250000, RecursionLimit = 20 };
                Dictionary<string, object> data = null;
                if (request.HttpMethod == "POST")
                {
                    if (request.ContentLength64 < 0 || request.ContentLength64 > 16000) { ctx.Response.StatusCode = 413; return; }
                    using (var body = new StreamReader(request.InputStream, Encoding.UTF8))
                        data = json.Deserialize<Dictionary<string, object>>(await body.ReadToEndAsync());
                }
                await gate.WaitAsync();
                try
                {
                    object result = await Dispatch(path, data, json);
                    Write(ctx, json.Serialize(result));
                }
                finally { gate.Release(); }
            }
            catch (Exception ex)
            {
                try
                {
                    ctx.Response.StatusCode = 400;
                    Write(ctx, new JavaScriptSerializer().Serialize(new { error = ex.GetBaseException().Message }));
                }
                catch (Exception writeError)
                {
                    if (!(writeError is IOException || writeError is HttpListenerException || writeError is ObjectDisposedException)) throw;
                }
            }
            finally { ctx.Response.Close(); }
        }

        private async Task<object> Dispatch(string path, Dictionary<string, object> data, JavaScriptSerializer json)
        {
            switch (path)
            {
                case "/api/log":
                    return new { log = session.Log };
                case "/api/maps":
                    return new { maps = Settings.FindMaps(GetString(data, "Install") ?? profile.Install) };
                case "/api/detect":
                    return new { address = Settings.RadminAddresses().FirstOrDefault() };
                case "/api/state":
                    if (session.Running && (!session.LastRefresh.HasValue ||
                        (DateTime.Now - session.LastRefresh.Value).TotalMilliseconds >= 2200))
                        await session.Refresh();
                    return State();
                case "/api/stop":
                    await session.Stop();
                    return State();
                case "/api/start":
                case "/api/save":
                case "/api/rules":
                case "/api/map":
                case "/api/reconfigure":
                    await Configure(path, json.ConvertToType<Settings>(data));
                    return State();
                case "/api/hp":
                    RequireServer();
                    string player = GetString(data, "player");
                    int hp;
                    if (player == null || !Regex.IsMatch(player, @"\A[a-f0-9]{32}\z") || !int.TryParse(GetString(data, "hp"), out hp) || hp < 1 || hp > 1000)
                        throw new InvalidOperationException("Select a living player and enter 1–1000 HP.");
                    await Confirm("css_desk_hp " + player + " " + hp, "CS2DESK_HP OK");
                    return State();
                case "/api/xray":
                    RequireServer();
                    await Confirm("css_desk_outline " + (GetString(data, "on") == "1" ? "1" : "0"), "CS2DESK_OUTLINE OK");
                    return State();
                case "/api/warmup":
                case "/api/restart":
                    RequireServer();
                    await session.Command(new[] { path == "/api/warmup" ? "mp_warmup_end" : "mp_restartgame 1" });
                    return State();
                default:
                    throw new InvalidOperationException("Unknown action.");
            }
        }

        private async Task Configure(string path, Settings desired)
        {
            desired.Normalize();
            var active = session.Running ? session.Applied : null;
            if (active != null && desired.SameNetwork(active))
            {
                if (string.IsNullOrEmpty(desired.Password)) desired.Password = active.Password;
                if (string.IsNullOrEmpty(desired.SteamToken)) desired.SteamToken = active.SteamToken;
            }
            desired.Validate(path != "/api/save");
            if (path == "/api/start")
                await session.StartAndInitialize(desired);
            else if (path != "/api/save")
            {
                RequireServer();
                bool restartNeeded = desired.NeedsServerRestart(active);
                if (restartNeeded)
                {
                    if (path != "/api/reconfigure")
                        throw new InvalidOperationException(Localized(desired,
                            "Use “Restart server and apply”. The running server uses its current startup settings.",
                            "לחץ על „הפעלה מחדש והחלת הגדרות”. ההגדרות החדשות ייכנסו לתוקף אחרי ההפעלה מחדש."));
                    await RestartWithSettings(active, desired);
                }
                else
                {
                    int? activeSlots = session.Live == null ? null : session.Live.Slots;
                    if (activeSlots.HasValue && desired.TotalBots >= activeSlots.Value)
                        throw new InvalidOperationException(Localized(desired,
                            "CS2 reports " + activeSlots + " active slots. Allow at least " + (desired.TotalBots + 1) + " slots for the bots and your player.",
                            "CS2 מדווח על " + activeSlots + " מקומות בשרת הפעיל. לבוטים ולשחקן אחד נדרשים לפחות " + (desired.TotalBots + 1) + " מקומות."));
                    if (path == "/api/rules")
                    {
                        var rules = desired.Copy();
                        rules.Map = active.Map;
                        rules.Mode = active.Mode;
                        await session.ApplyRules(rules, true);
                    }
                    else await session.ChangeMap(desired);
                }
            }
            profile = desired;
            if (saveProfile) Settings.Save(desired);
        }

        private async Task RestartWithSettings(Settings active, Settings desired)
        {
            if (desired.Port != active.Port) ServerSession.CheckGamePort(desired);
            await session.Stop();
            Exception failure;
            try
            {
                await session.StartAndInitialize(desired);
                return;
            }
            catch (Exception ex) { failure = ex; }

            // Restore an available server if the new launch fails after stopping it.
            Exception restoreFailure = null;
            try { await session.StartAndInitialize(active); }
            catch (Exception ex) { restoreFailure = ex; }
            string description = restoreFailure == null
                ? Localized(desired, "The server is back on its previous settings. The new launch failed: ",
                    "השרת חזר להגדרות הקודמות. ההפעלה עם ההגדרות החדשות נכשלה: ")
                : Localized(desired, "The new launch and restoration both failed. ", "ההפעלה החדשה והשחזור נכשלו. ");
            throw new InvalidOperationException(description + failure.GetBaseException().Message +
                (restoreFailure == null ? "" : " / " + restoreFailure.GetBaseException().Message));
        }

        private static string Localized(Settings settings, string english, string hebrew)
        {
            return settings.Language == "he" ? hebrew : english;
        }

        private void RequireServer()
        {
            if (!session.Running) throw new InvalidOperationException("Start the private server first.");
        }

        private async Task Confirm(string command, string expected)
        {
            if (!(await session.Command(new[] { command })).Contains(expected))
                throw new InvalidOperationException("The server could not apply that change. Check the selected player and the server add-on.");
            await session.Refresh();
        }

        private object State()
        {
            var live = session.Running ? session.Live : null;
            var clean = profile.Copy();
            clean.Password = "";
            clean.SteamToken = "";
            var applied = session.Running ? session.Applied.Copy() : null;
            string connect = applied == null ? clean.Connect : applied.Connect;
            string invite = applied == null ? connect : applied.ConnectWithPassword;
            if (applied != null) { applied.Password = ""; applied.SteamToken = ""; }
            return new {
                profile = clean,
                applied = applied,
                maps = Settings.FindMaps(clean.Install),
                running = session.Running,
                connect = connect,
                invite = invite,
                updated = session.LastRefresh.HasValue ? session.LastRefresh.Value.ToString("HH:mm:ss") : null,
                live = live == null ? null : new {
                    map = live.Map, humans = live.Humans, bots = live.Bots, slots = live.Slots, addon = live.Addon,
                    variables = live.Variables, players = live.Players, outlines = live.Outlines,
                    grenades = live.Grenades, teamT = live.TeamT, teamCt = live.TeamCt,
                    botMessage = session.BotMessage, botWeapons = Settings.ReadBotWeaponMode(live.Variables)
                }
            };
        }

        private static string GetString(Dictionary<string, object> data, string name)
        {
            object value;
            return data != null && data.TryGetValue(name, out value) ? Convert.ToString(value) : null;
        }

        private static void Write(HttpListenerContext ctx, string json)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            ctx.Response.ContentType = "application/json; charset=utf-8";
            ctx.Response.ContentLength64 = bytes.Length;
            ctx.Response.OutputStream.Write(bytes, 0, bytes.Length);
        }

        public void Dispose() { listener.Close(); }
    }
}
