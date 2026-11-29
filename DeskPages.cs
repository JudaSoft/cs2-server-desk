using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Cs2Admin
{
    internal sealed partial class Desk
    {
        private UIElement Overview()
        {
            var main = new StackPanel();
            var side = new StackPanel();
            Heading(main, T("Current session", "הסשן הנוכחי"),
                T("Review your match and the settings reported by CS2.", "פרטי המשחק וההגדרות שדווחו על ידי CS2."));
            Snapshot live = HasLive ? server.Live : null;
            Settings shown = HasLive ? server.Applied : settings;

            var hero = new Grid { Height = 158, ClipToBounds = true };
            hero.Background = new LinearGradientBrush(Color.FromRgb(50, 38, 31), Color.FromRgb(19, 25, 29), 0);
            var artwork = new MapArtwork { Width = 390, HorizontalAlignment = HorizontalAlignment.Right, Opacity = 0.9 };
            hero.Children.Add(artwork);
            var map = new StackPanel { Margin = new Thickness(22, 17, 18, 14), VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Left };
            map.Children.Add(Text(live == null ? T("NEXT MATCH", "המשחק הבא") : T("ACTIVE MAP", "מפה פעילה"), 12, Orange, true));
            Gap(map, 5);
            map.Children.Add(Text(live == null ? shown.Map : live.Map, 35, White, true, true));
            Gap(map, 4);
            map.Children.Add(Text(ModeLabel(LiveMode(live) ?? shown.Mode) + "  /  " + shown.Name, 13, Muted));
            hero.Children.Add(map);
            main.Children.Add(Card(hero, 0));

            var metrics = new Grid();
            string[] captions = { T("Player slots", "מקומות לשחקנים"), T("Human players", "שחקנים אנושיים"),
                T("Active bots", "בוטים פעילים"), T("Time online", "משך הסשן") };
            string[] values = { live == null ? shown.Slots.ToString() : Val(live.Slots), live == null ? "—" : Val(live.Humans),
                live == null ? "—" : Val(live.Bots), live == null ? "—" : (DateTime.UtcNow - server.Started).ToString(@"hh\:mm\:ss") };
            for (int i = 0; i < captions.Length; i++)
            {
                metrics.ColumnDefinitions.Add(new ColumnDefinition());
                var item = new StackPanel();
                item.Children.Add(Text(captions[i], 12, Muted));
                Gap(item, 3);
                item.Children.Add(Text(values[i], 24, i == 0 ? Orange : White, true, true));
                var tile = Card(item, 13);
                if (i < captions.Length - 1) tile.Margin = new Thickness(0, 0, 10, 13);
                Place(metrics, tile, 0, i);
            }
            main.Children.Add(metrics);

            var rules = new StackPanel();
            rules.Children.Add(Text(T("Match rules", "חוקי המשחק"), 18, White, true));
            var note = Text(live == null ? T("Saved values will be applied at startup.", "הערכים יחולו עם הפעלת השרת.") :
                T("Values shown here are read from the running server.", "הערכים כאן נקראים מהשרת הפעיל."), 12, Muted);
            note.Margin = new Thickness(0, 4, 0, 2);
            rules.Children.Add(note);
            Line(rules);
            Pair(rules, T("Ammunition", "תחמושת"), Rule(live, "sv_infinite_ammo", shown.Ammo, AmmoLabel), Orange);
            Pair(rules, T("Friendly fire", "אש ידידותית"), Rule(live, "mp_friendlyfire", shown.FriendlyFire ? 1 : 0, OnOffLabel));
            Pair(rules, T("Auto balance", "איזון אוטומטי"), Rule(live, "mp_autoteambalance", shown.AutoBalance ? 1 : 0, OnOffLabel));
            Pair(rules, T("Team size difference", "הפרש גודל קבוצות"), Rule(live, "mp_limitteams", shown.TeamDifference, n => n == 0 ? T("Unlimited", "ללא הגבלה") : n.ToString()));
            Pair(rules, T("Round time", "משך סיבוב"), Rule(live, RoundVariable(live == null ? shown.Map : live.Map), shown.RoundTime, n => n + T(" min", " דקות")));
            Pair(rules, T("Practice commands", "פקודות אימון"), Rule(live, "sv_cheats", shown.Cheats || shown.Ammo != 0 ? 1 : 0, OnOffLabel));
            if (live != null)
            {
                Pair(rules, T("Last verified", "נבדק לאחרונה"), server.LastRefresh.Value.ToString("HH:mm:ss"), mono: true);
                var actions = new WrapPanel { Margin = new Thickness(0, 9, 0, 0) };
                actions.Children.Add(Button(T("End warmup", "סיום חימום"), async () =>
                    await Do(async () => { await server.Command(new[] { "mp_warmup_end" }); }, T("Warmup ended.", "החימום הסתיים."))));
                actions.Children.Add(Button(T("Restart match", "התחלת משחק מחדש"), async () =>
                    await Do(async () => { await server.Command(new[] { "mp_restartgame 1" }); }, T("Match restart requested.", "נשלחה פקודה להתחלת המשחק מחדש."))));
                rules.Children.Add(actions);
            }
            main.Children.Add(Card(rules));

            side.Children.Add(Connection(shown, live != null));
            var bots = new StackPanel();
            bots.Children.Add(Text(T("Teams and bots", "קבוצות ובוטים"), 18, White, true));
            Gap(bots, 5);
            Pair(bots, T("Requested T bots", "בוטים מבוקשים ב־T"), shown.BotsT + " / " + DifficultyLabel(shown.DifficultyT));
            Pair(bots, T("Requested CT bots", "בוטים מבוקשים ב־CT"), shown.BotsCt + " / " + DifficultyLabel(shown.DifficultyCt));
            if (live != null && live.Addon)
            {
                Pair(bots, T("T on server", "משתתפים ב־T"), live.Players.Count(p => p.Team == "T").ToString());
                Pair(bots, T("CT on server", "משתתפים ב־CT"), live.Players.Count(p => p.Team == "CT").ToString());
                Pair(bots, T("Team caps  ·  T / CT", "מגבלות קבוצות  ·  T / CT"),
                    CapLabel(live.TeamT) + " / " + CapLabel(live.TeamCt));
            }
            else if (live != null && (shown.TeamT > 0 || shown.TeamCt > 0))
            {
                bots.Children.Add(Text(T("Team caps require the Server Desk add-on.", "מגבלות הקבוצות דורשות את תוסף Server Desk."), 12, Orange));
            }
            if (live != null && (live.Slots != shown.Slots || live.Bots != shown.BotsT + shown.BotsCt))
            {
                Gap(bots, 6);
                bots.Children.Add(Text(T("CS2 applied a different count. The map, game mode or team rules can limit available places.",
                    "CS2 החיל מספר שונה. המפה, מצב המשחק או חוקי הקבוצות יכולים להגביל את מספר המקומות בפועל."), 12, Orange));
            }
            side.Children.Add(Card(bots));
            side.Children.Add(Practice(shown));
            return TwoColumns(main, side);
        }

        private Border Connection(Settings shown, bool running)
        {
            var body = new StackPanel();
            body.Children.Add(Text(T("Quick connect", "חיבור מהיר"), 18, White, true));
            Gap(body, 6);
            body.Children.Add(Text(running
                ? T("Paste into the CS2 developer console.", "הדבק בקונסולת המפתחים של CS2.")
                : T("Use this command after the server is online.", "השתמש בפקודה אחרי שהשרת עולה."), 12, Muted));
            Gap(body, 11);
            bool valid = shown.Network != "radmin" || Settings.ValidVpn(shown.VpnAddress);
            body.Children.Add(new Border { Background = Field, BorderBrush = Outline, BorderThickness = Pad(1), CornerRadius = new CornerRadius(5),
                Padding = Pad(9), Child = Text(valid ? shown.Connect : "connect 26.x.x.x:" + shown.Port, 13, Green, true, true) });
            Gap(body, 9);
            var button = Button(string.IsNullOrEmpty(shown.Password) ? T("Copy command", "העתקת פקודה") : T("Copy with password", "העתקה עם סיסמה"),
                () => { ClipboardCopy(shown.ConnectWithPassword); return Done(); });
            button.HorizontalAlignment = HorizontalAlignment.Left;
            button.IsEnabled = valid;
            body.Children.Add(button);
            Gap(body, 6);
            body.Children.Add(Text(shown.Network == "radmin" ?
                T("Share with friends in the same Radmin VPN network.", "שלח לחברים שמחוברים לאותה רשת Radmin VPN.") :
                T("Local to this PC", "מקומי במחשב הזה"), 12, Muted));
            if (running && shown.Network == "radmin" && string.IsNullOrEmpty(shown.SteamToken))
            {
                Gap(body, 6);
                body.Children.Add(Text(T("Steam may restrict this anonymous session to LAN clients. Add a server token if friends are blocked.",
                    "Steam עשוי להגביל סשן אנונימי לחיבורי LAN. אם חברים נחסמים, הוסף טוקן שרת."), 12, Orange));
            }
            return Card(body);
        }

        private Border Practice(Settings shown)
        {
            var body = new StackPanel();
            body.Children.Add(Text(T("X-ray and practice", "רנטגן ואימון"), 18, White, true));
            Gap(body, 5);
            body.Children.Add(Text(shown.OpenSpectating
                ? T("Join as a spectator and enable the built-in outlines to follow players and bots through walls.",
                    "עבור למצב צופה והפעל קווי מתאר כדי לעקוב אחרי שחקנים ובוטים דרך קירות.")
                : T("Open both teams to spectators in Server setup to follow the full match.",
                    "כדי לצפות בכל המשחק, פתח צפייה בשתי הקבוצות בהגדרות השרת."), 12, Muted));
            Gap(body, 8);
            var button = Button(T("Copy X-ray command", "העתקת פקודת רנטגן"), () => { ClipboardCopy("spec_show_xray 1"); return Done(); });
            button.HorizontalAlignment = HorizontalAlignment.Left;
            body.Children.Add(button);
            var live = HasLive ? server.Live : null;
            if (live != null && live.Outlines.HasValue)
            {
                Line(body);
                bool enabled = live.Outlines == true;
                body.Children.Add(Text(T("Training outlines appear to everyone in this private match.",
                    "קווי המתאר באימון מוצגים לכל המשתתפים בסשן הפרטי."), 12, Muted));
                Pair(body, T("Training outlines", "קווי מתאר באימון"), OnOffLabel(enabled ? 1 : 0), enabled ? Orange : White);
                var toggle = Button(enabled ? T("Turn training X-ray off", "כיבוי רנטגן באימון") : T("Turn training X-ray on", "הפעלת רנטגן באימון"),
                    async () => await Do(async () => {
                        string reply = await server.Command(new[] { "css_desk_outline " + Settings.Bit(!enabled) });
                        if (!reply.Contains("CS2DESK_OUTLINE OK")) throw new InvalidOperationException(T("The server did not confirm the change.", "השרת לא אישר את השינוי."));
                        await server.Refresh();
                    }, null));
                toggle.HorizontalAlignment = HorizontalAlignment.Left;
                body.Children.Add(toggle);
            }
            return Card(body);
        }

        private UIElement Players()
        {
            var main = new StackPanel();
            var side = new StackPanel();
            Heading(main, T("Players", "שחקנים"), T("Inspect who is connected to your private match.", "צפה במשתתפים שמחוברים למשחק הפרטי שלך."));
            var roster = new StackPanel();
            roster.Children.Add(Text(T("Connected players", "משתתפים מחוברים"), 18, White, true));
            Line(roster);
            Snapshot live = HasLive ? server.Live : null;
            if (live == null || live.Players.Count == 0)
                roster.Children.Add(Text(live == null ? T("Start the server to see the roster.", "הפעל את השרת כדי להציג משתתפים.") :
                    T("No player rows were reported.", "השרת לא דיווח על משתתפים."), 14, Muted));
            else
            {
                var list = new ListBox { Background = Field, Foreground = White, BorderBrush = Outline, MaxHeight = 415,
                    HorizontalContentAlignment = HorizontalAlignment.Stretch };
                foreach (Player player in live.Players)
                {
                    var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(8, 5, 8, 5) };
                    var name = Text(player.Name, 14, White, true);
                    name.MinWidth = 190;
                    row.Children.Add(name);
                    row.Children.Add(Text((player.Bot ? T("Bot", "בוט") : T("Player", "שחקן")) +
                        "  ·  " + (player.Team ?? ("#" + player.Id)) +
                        (player.Health.HasValue ? "  ·  " + player.Health + " HP" : ""), 13, Muted));
                    string key = player.SelectionKey ?? player.Id.ToString();
                    var item = new ListBoxItem { Content = row, Tag = key };
                    list.Items.Add(item);
                    if (key == selectedPlayer) list.SelectedItem = item;
                }
                list.SelectionChanged += (s, e) => {
                    var item = list.SelectedItem as ListBoxItem;
                    selectedPlayer = item == null ? null : (string)item.Tag;
                };
                roster.Children.Add(list);
                Gap(roster, 7);
                var actions = new WrapPanel();
                actions.Children.Add(Button(T("Refresh players", "רענון רשימה"), async () => await Do(async () => await server.Refresh(), null)));
                roster.Children.Add(actions);
            }
            main.Children.Add(Card(roster));

            var health = new StackPanel();
            health.Children.Add(Text(T("Set player health", "שינוי חיים לשחקן"), 18, White, true));
            Gap(health, 6);
            bool available = live != null && live.Addon;
            health.Children.Add(Text(available ? T("Select a living player or bot. Enter a value from 1 to 1000 HP.",
                "בחר שחקן חי או בוט והזן ערך בין 1 ל־1000 HP.") : T("This control requires the Server Desk add-on on a separate server installation. See the project guide.",
                "הפעולה דורשת את תוסף Server Desk בהתקנת שרת נפרדת. פרטי ההתקנה במדריך הפרויקט."), 12, Muted));
            Gap(health, 10);
            var hpInput = Input(hp, true);
            hpInput.TextChanged += (s, e) => hp = hpInput.Text;
            hpInput.IsEnabled = available;
            health.Children.Add(hpInput);
            Gap(health, 8);
            var set = Button(T("Apply HP", "החלת HP"), async () => {
                int value;
                if (string.IsNullOrEmpty(selectedPlayer) || !int.TryParse(hp, out value) || value < 1 || value > 1000)
                { SetMessage(T("Select a living player and enter 1–1000 HP.", "בחר שחקן חי והזן 1–1000 HP."), true); return; }
                await Do(async () => {
                    if (!System.Text.RegularExpressions.Regex.IsMatch(selectedPlayer, "^[a-f0-9]{32}$"))
                        throw new InvalidOperationException(T("Refresh and select a player again.", "רענן ובחר מחדש את השחקן."));
                    var response = await server.Command(new[] { "css_desk_hp " + selectedPlayer + " " + value });
                    if (!response.Contains("CS2DESK_HP OK")) throw new InvalidOperationException(T("The selected player is unavailable or dead.", "השחקן שנבחר אינו זמין או שאינו חי."));
                    await server.Refresh();
                }, T("Player health updated.", "החיים של השחקן עודכנו."));
            }, "accent");
            set.IsEnabled = available;
            health.Children.Add(set);
            side.Children.Add(Card(health));
            side.Children.Add(Practice(HasLive ? server.Applied : settings));
            return TwoColumns(main, side);
        }

        private UIElement LogPage()
        {
            var body = new StackPanel();
            Heading(body, T("Server log", "יומן שרת"), T("Review startup, map loading, and server messages.", "בדוק את ההפעלה, טעינת המפה והודעות השרת."));
            string log = server.Log;
            var buttons = new WrapPanel();
            buttons.Children.Add(Button(T("Refresh log", "רענון יומן"), () => { RenderPage(); return Done(); }));
            var copy = Button(T("Copy log", "העתקת יומן"), () => { ClipboardCopy(server.Log); return Done(); });
            copy.IsEnabled = log.Length > 0;
            buttons.Children.Add(copy);
            body.Children.Add(buttons);
            Gap(body, 12);
            var box = Input(log.Length == 0 ? T("Start the server to collect output.", "הפעל את השרת כדי לאסוף פלט.") : log, log.Length > 0);
            box.IsReadOnly = true;
            box.Height = 480;
            box.TextWrapping = TextWrapping.NoWrap;
            box.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            box.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
            box.Loaded += (s, e) => box.ScrollToEnd();
            body.Children.Add(box);
            return body;
        }

        private string ModeLabel(int value)
        {
            string[] names = { "קז'ואל", "תחרותי", "דת'מאץ'", "ווינגמן", "מרוץ חימוש", "מותאם אישית" };
            return value >= 0 && value < names.Length ? T(Settings.ModeNames[value], names[value]) : T("Unknown", "לא ידוע");
        }

        private string AmmoLabel(int value)
        {
            if (value == 1) return T("No reload", "ללא טעינה");
            if (value == 2) return T("Infinite reserve", "מלאי אינסופי");
            return T("Standard", "רגילה");
        }

        private string DifficultyLabel(int value)
        {
            string[] names = { T("Easy", "קל"), T("Normal", "רגיל"), T("Hard", "קשה"), T("Expert", "מומחה") };
            return value >= 0 && value < names.Length ? names[value] : "—";
        }

        private string OnOffLabel(int value) { return value != 0 ? T("On", "פעיל") : T("Off", "כבוי"); }
        private string CapLabel(int? value) { return value == 0 ? T("Game rules", "חוקי משחק") : Val(value); }
        private static string Val(int? value) { return value.HasValue ? value.Value.ToString() : "—"; }
        private static string RoundVariable(string map)
        {
            if (map != null && map.StartsWith("de_", StringComparison.Ordinal)) return "mp_roundtime_defuse";
            if (map != null && map.StartsWith("cs_", StringComparison.Ordinal)) return "mp_roundtime_hostage";
            return "mp_roundtime";
        }

        private static int? Number(Snapshot live, string key)
        {
            string raw;
            double value;
            if (live == null || !live.Variables.TryGetValue(key, out raw)) return null;
            if (raw == "true") return 1;
            if (raw == "false") return 0;
            return double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out value) ? (int)value : (int?)null;
        }

        private static int? LiveMode(Snapshot live)
        {
            int? type = Number(live, "game_type"), mode = Number(live, "game_mode");
            for (int i = 0; i < Settings.GameModes.Length; i++)
                if (type == Settings.GameTypes[i] && mode == Settings.GameModes[i]) return i;
            return null;
        }

        private string Rule(Snapshot live, string key, int configured, Func<int, string> label)
        {
            int? actual = Number(live, key);
            return live == null ? label(configured) : actual.HasValue ? label(actual.Value) : T("Unverified", "טרם אומת");
        }
    }

    internal sealed class MapArtwork : FrameworkElement
    {
        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);
            var grid = new Pen(new SolidColorBrush(Color.FromArgb(32, 227, 157, 110)), 1);
            var line = new Pen(new SolidColorBrush(Color.FromArgb(102, 234, 153, 101)), 1.3);
            var route = new Pen(new SolidColorBrush(Color.FromArgb(140, 239, 149, 96)), 1.6) { DashStyle = DashStyles.Dash };
            for (int x = 0; x < 390; x += 19) dc.DrawLine(grid, new Point(x, 0), new Point(x, 158));
            for (int y = 3; y < 158; y += 19) dc.DrawLine(grid, new Point(0, y), new Point(390, y));
            dc.DrawGeometry(null, line, Geometry.Parse("M 108,134 L 108,101 143,101 143,74 174,74 174,26 216,26 216,47 268,47 268,13 340,13 340,67 368,67 368,115 330,115 330,142 277,142 277,126 228,126 228,104 194,104 194,134 Z"));
            dc.DrawGeometry(null, line, Geometry.Parse("M 175,73 L 217,73 217,46 M 228,104 L 228,87 253,87 253,64 294,64 294,111 330,111 M 269,46 L 323,46 323,68 342,68 M 194,105 L 166,105 166,124"));
            dc.DrawGeometry(null, route, Geometry.Parse("M 131,118 L 183,118 183,89 239,89 239,55 300,55 300,31 326,31 M 239,89 L 273,89 273,110 311,110 311,131"));
            var dot = new SolidColorBrush(Color.FromArgb(205, 255, 167, 115));
            foreach (var point in new[] { new Point(131, 118), new Point(239, 89), new Point(326, 31), new Point(311, 131) })
                dc.DrawEllipse(dot, null, point, 3, 3);
        }
    }
}

