using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace Cs2Admin
{
    public sealed class Settings
    {
        public string Install = "";
        public string Language = "he";
        public string Name = "CS2 Private Match";
        public string Map = "de_dust2";
        public int Mode = 0;
        public int Port = 27015;
        public int Slots = 20;
        public string Network = "local";
        public string VpnAddress = "";
        [XmlIgnore] public string Password = "";
        [XmlIgnore] public string SteamToken = "";
        public int BotsT = 4, BotsCt = 4, DifficultyT = 1, DifficultyCt = 1;
        public int BotWeapons = 0;
        public int TeamT = 0, TeamCt = 0, TeamDifference = 0;
        public bool AutoBalance = false, FriendlyFire = false, OpenSpectating = true, Cheats = false;
        public bool PurchasedGrenades = false, MixBotDifficulty = true;
        public int Ammo = 0, StartMoney = 800, FreezeTime = 5, RoundTime = 2;

        internal static readonly string[] ModeNames = { "Casual", "Competitive", "Deathmatch", "Wingman", "Arms Race", "Custom" };
        internal static readonly int[] GameTypes = { 0, 0, 1, 0, 1, 3 };
        internal static readonly int[] GameModes = { 0, 1, 2, 2, 0, 0 };
        internal static readonly string[] BotDifficulty = { "easy", "normal", "hard", "expert" };
        private static readonly string[] BotWeaponCommands = { "bot_all_weapons", "bot_knives_only", "bot_pistols_only" };
        internal static readonly string[] BotWeaponVariables = {
            "bot_allow_pistols", "bot_allow_grenades", "bot_allow_machine_guns", "bot_allow_rifles",
            "bot_allow_shotguns", "bot_allow_snipers", "bot_allow_sub_machine_guns"
        };
        internal static readonly Regex MapPattern = new Regex(@"^(?:workshop/[0-9]+/)?[a-zA-Z0-9_][a-zA-Z0-9_-]{0,79}$");
        internal static readonly Regex PasswordPattern = new Regex(@"^(?:[a-zA-Z0-9_@.!][a-zA-Z0-9_@.!+-]{0,47})?$");
        internal static readonly Regex TokenPattern = new Regex(@"^(?:[a-fA-F0-9]{32})?$");

        internal Settings Copy() { return (Settings)MemberwiseClone(); }
        internal static string Executable(string root) { return Path.Combine(root, @"game\bin\win64\cs2.exe"); }
        internal static bool HasAddon(string root)
        {
            return File.Exists(AddonFile(root));
        }
        internal static string AddonFile(string root)
        {
            return Path.Combine(root, @"game\csgo\addons\counterstrikesharp\plugins\ServerDesk\ServerDesk.dll");
        }
        internal void Normalize()
        {
            Install = (Install ?? "").Trim();
            Map = (Map ?? "").Trim();
            Name = Regex.Replace((Name ?? "").Trim(), "[\\x00-\\x1f\";\\\\]", "");
            if (string.IsNullOrWhiteSpace(Name)) Name = "CS2 Private Match";
            if (Name.Length > 44) Name = Name.Substring(0, 44);
            VpnAddress = (VpnAddress ?? "").Trim();
            Password = Password ?? "";
            SteamToken = SteamToken ?? "";
            Language = Language == "en" ? "en" : "he";
        }

        internal bool LargeTeams { get { return Math.Max(BotsT, BotsCt) > 16; } }
        internal long TotalBots { get { return (long)BotsT + BotsCt; } }

        internal bool SameNetwork(Settings other)
        {
            return Network == other.Network && (Network != "radmin" || VpnAddress == other.VpnAddress);
        }

        internal bool NeedsServerRestart(Settings active)
        {
            return Slots != active.Slots || Port != active.Port || !SameNetwork(active) ||
                !string.Equals(Path.GetFullPath(Install).TrimEnd('\\', '/'), Path.GetFullPath(active.Install).TrimEnd('\\', '/'),
                    StringComparison.OrdinalIgnoreCase) || (Network == "radmin" && SteamToken != active.SteamToken);
        }

        internal void Validate(bool requireConnection = true)
        {
            Func<string,string,string> t = (en,he) => Language == "he" ? he : en;
            string error = null;
            if (!Directory.Exists(Install) || !File.Exists(Executable(Install)))
                error = t("Choose the CS2 installation folder.", "בחר תיקייה שמכילה את התקנת CS2.");
            else if (!MapPattern.IsMatch(Map) || Mode < 0 || Mode >= GameModes.Length || Port < 1024 || Port > 65535)
                error = t("Check the map, mode and game port.", "בדוק את המפה, מצב המשחק והפורט.");
            else if (Slots < 2 || Slots > 64)
                error = t("Choose between 2 and 64 player slots.", "בחר בין 2 ל־64 מקומות בשרת.");
            else if (BotsT < 0 || BotsCt < 0)
                error = t("Enter a nonnegative bot count for each team.", "הזן מספר בוטים של 0 ומעלה לכל קבוצה.");
            else if (TotalBots >= Slots)
                error = t(TotalBots + " bots require at least " + (TotalBots + 1) + " slots, including one for you.",
                    TotalBots + " בוטים דורשים לפחות " + (TotalBots + 1) + " מקומות, כולל מקום אחד עבורך.");
            else if (BotWeapons < 0 || BotWeapons >= BotWeaponCommands.Length)
                error = t("Choose a valid bot weapon setting.", "בחר הגדרת נשק תקינה לבוטים.");
            else if (DifficultyT < 0 || DifficultyT > 3 || DifficultyCt < 0 || DifficultyCt > 3 ||
                TeamT < 0 || TeamCt < 0 || TeamT > Slots || TeamCt > Slots ||
                (TeamT > 0 && BotsT > TeamT) || (TeamCt > 0 && BotsCt > TeamCt))
                error = t("Check bot difficulty and team limits.", "בדוק את רמות הקושי ואת מגבלות הקבוצות.");
            else if (TeamDifference < 0 || TeamDifference > 30 || Ammo < 0 || Ammo > 2 ||
                StartMoney < 0 || StartMoney > 60000 || FreezeTime < 0 || FreezeTime > 60 || RoundTime < 1 || RoundTime > 60)
                error = t("Check ammo, balance, money and round timing.", "בדוק את הגדרות התחמושת, האיזון, הכסף וזמני הסיבוב.");
            else if (!PasswordPattern.IsMatch(Password))
                error = t("Use English letters, digits or _ @ . ! + - for the join password. Start with a character other than + or -.",
                    "לסיסמה אפשר להשתמש באותיות באנגלית, ספרות או הסימנים _ @ . ! + -. יש להתחיל בתו שאינו + או -.");
            else if (Network != "local" && Network != "radmin")
                error = t("Choose a network option.", "בחר סוג חיבור.");
            else if (Network == "radmin" && requireConnection && (!ValidVpn(VpnAddress) || Password.Length < 6 || !TokenPattern.IsMatch(SteamToken)))
                error = t("Radmin requires a 26.x.x.x address and a password of at least six characters. A Steam token, if used, has 32 hex characters.",
                    "ל־Radmin דרושים כתובת 26.x.x.x וסיסמה של 6 תווים לפחות. טוקן Steam, אם מזינים, כולל 32 תווים הקסדצימליים.");
            if (error != null) throw new InvalidOperationException(error);
        }
        internal string GameEndpoint { get { return (Network == "radmin" ? VpnAddress : "127.0.0.1") + ":" + Port; } }
        internal string Connect { get { return "connect " + GameEndpoint; } }
        internal string ConnectWithPassword { get { return string.IsNullOrEmpty(Password) ? Connect : "password " + Password + "; " + Connect; } }

        internal static IEnumerable<string> FindMaps(string root)
        {
            try
            {
                string folder = Path.Combine(root, @"game\csgo\maps");
                return Directory.GetFiles(folder, "*.vpk").Select(Path.GetFileNameWithoutExtension)
                    .Where(name => Regex.IsMatch(name, @"^(?:de|cs|ar)_[a-zA-Z0-9_-]+$") && !name.EndsWith("_vanity", StringComparison.OrdinalIgnoreCase))
                    .Distinct().OrderBy(name => name).ToArray();
            }
            catch (Exception ex)
            {
                if (!(ex is IOException || ex is ArgumentException || ex is UnauthorizedAccessException || ex is NotSupportedException)) throw;
                return new[] { "de_dust2", "de_mirage", "de_inferno", "de_nuke", "cs_office" };
            }
        }

        internal static IEnumerable<string> RadminAddresses()
        {
            return NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up &&
                    (n.Name.IndexOf("Radmin", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     n.Description.IndexOf("Radmin", StringComparison.OrdinalIgnoreCase) >= 0))
                .SelectMany(n => n.GetIPProperties().UnicastAddresses)
                .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork && a.Address.GetAddressBytes()[0] == 26)
                .Select(a => a.Address.ToString()).Distinct().ToArray();
        }

        internal static bool ValidVpn(string value)
        {
            IPAddress ip;
            return IPAddress.TryParse(value, out ip) && ip.AddressFamily == AddressFamily.InterNetwork &&
                ip.GetAddressBytes()[0] == 26 && ip.ToString() == value;
        }

        internal string Arguments(string consolePassword)
        {
            string bind = Network == "radmin" ? VpnAddress : "127.0.0.1";
            var args = new List<string> {
                "-dedicated", "-console", "-insecure", "-usercon", "-ip", bind, "+ip", bind, "-port", Port.ToString(CultureInfo.InvariantCulture),
                "-maxplayers", Slots.ToString(CultureInfo.InvariantCulture), "-maxplayers_override", Slots.ToString(CultureInfo.InvariantCulture),
                "+sv_lan", Network == "radmin" ? "0" : "1", "+sv_hibernate_when_empty", "0",
                "+rcon_password", consolePassword, "+rcon_connected_clients_allow", "0",
                "+game_type", GameTypes[Mode].ToString(), "+game_mode", GameModes[Mode].ToString()
            };
            // Set the join password before the map can accept a connection.
            if (!string.IsNullOrEmpty(Password)) { args.Add("+sv_password"); args.Add(Password); }
            if (Network == "radmin" && !string.IsNullOrEmpty(SteamToken))
            {
                args.Add("+sv_setsteamaccount"); args.Add(SteamToken);
            }
            args.Add("+map"); args.Add(Map);
            return string.Join(" ", args);
        }

        internal IEnumerable<string> RuleCommands()
        {
            // Enable cheat-only settings before applying them. Switch cheats back off once applied.
            yield return "sv_cheats 1";
            yield return "hostname \"" + Name + "\"";
            yield return "sv_password \"" + Password + "\"";
            yield return "sv_lan " + (Network == "radmin" ? "0" : "1");
            yield return "sv_hibernate_when_empty 0";
            yield return "mp_autoteambalance " + Bit(AutoBalance);
            yield return "mp_limitteams " + TeamDifference;
            yield return "mp_friendlyfire " + Bit(FriendlyFire);
            yield return "mp_forcecamera " + Bit(!OpenSpectating);
            yield return "mp_allowspectators 1";
            yield return "sv_infinite_ammo " + Ammo;
            yield return "mp_startmoney " + StartMoney;
            yield return "mp_freezetime " + FreezeTime;
            yield return "mp_roundtime " + RoundTime;
            yield return "mp_roundtime_defuse " + RoundTime;
            yield return "mp_roundtime_hostage " + RoundTime;
            yield return BotWeaponCommands[BotWeapons];
            yield return "bot_allow_grenades " + Bit(BotWeapons == 0);
            if (!Cheats && Ammo == 0) yield return "sv_cheats 0";
        }

        internal static int? ReadBotWeaponMode(Dictionary<string, string> variables)
        {
            var enabled = new List<string>();
            foreach (string key in BotWeaponVariables)
            {
                string value;
                if (!variables.TryGetValue(key, out value)) return null;
                if (value == "1" || value == "true") enabled.Add(key);
                else if (value != "0" && value != "false") return null;
            }
            if (enabled.Count == BotWeaponVariables.Length) return 0;
            if (enabled.Count == 0) return 1;
            if (enabled.Count == 1 && enabled[0] == "bot_allow_pistols") return 2;
            return null;
        }

        internal IEnumerable<string> PrepareBots()
        {
            yield return "bot_quota_mode normal";
            yield return "bot_quota 0";
            yield return "bot_kick";
            yield return "bot_join_after_player 0";
            yield return "sv_auto_adjust_bot_difficulty 0";
            yield return "bot_difficulty " + DifficultyT;
        }

        internal static string Bit(bool value) { return value ? "1" : "0"; }

        internal static string ProfilePath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CS2 Server Desk", "profile.xml"); }
        }

        internal static Settings Load()
        {
            if (File.Exists(ProfilePath))
            {
                using (var stream = File.OpenRead(ProfilePath))
                    return (Settings)new XmlSerializer(typeof(Settings)).Deserialize(stream);
            }
            return CreateDefault();
        }

        internal static Settings CreateDefault()
        {
            var defaults = new Settings { Install = SteamPaths.FindGameInstallation() };
            if (defaults.Install.Length != 0)
                defaults.SelectSiblingInstall("CS2 Server Desk Dedicated", SteamPaths.GameFolder);
            return defaults;
        }

        internal void SelectLocalWebInstall()
        {
            SelectSiblingInstall("CS2 Server Desk Web Dedicated", SteamPaths.GameFolder, "CS2 Server Desk Dedicated");
        }

        private void SelectSiblingInstall(string folder, params string[] sourceFolders)
        {
            if (string.IsNullOrWhiteSpace(Install)) return;
            string root = Install.Trim().TrimEnd('\\', '/');
            string source = Path.GetFileName(root);
            if (!sourceFolders.Contains(source, StringComparer.OrdinalIgnoreCase)) return;
            string parent = Path.GetDirectoryName(root);
            if (string.IsNullOrEmpty(parent)) return;
            string candidate = Path.Combine(parent, folder);
            if (File.Exists(Executable(candidate)) && HasAddon(candidate))
                Install = candidate;
        }

        internal static void Save(Settings settings)
        {
            string path = ProfilePath;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var stream = File.Create(temp)) new XmlSerializer(typeof(Settings)).Serialize(stream, settings);
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
    }
}
