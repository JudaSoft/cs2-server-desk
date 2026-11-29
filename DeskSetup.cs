using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;

namespace Cs2Admin
{
    internal sealed partial class Desk
    {
        private UIElement Setup()
        {
            var panel = new StackPanel();
            Heading(panel, T("Server setup", "הגדרות שרת"), T("Configure the next session or apply match rules to the running server.",
                "הכן את הסשן הבא או החל את חוקי המשחק על השרת הפעיל."));
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            var primary = new StackPanel();
            var secondary = new StackPanel();
            Place(grid, primary, 0, 0);
            Place(grid, secondary, 0, 2);

            var match = Section(T("Match and installation", "משחק והתקנה"));
            var install = Input(settings.Install, true);
            Action renderMaps = null;
            var installRow = new DockPanel { LastChildFill = true };
            var browse = Button(T("Browse…", "בחירת תיקייה…"), () => {
                using (var dialog = new System.Windows.Forms.FolderBrowserDialog { SelectedPath = Directory.Exists(install.Text) ? install.Text : "",
                    Description = T("Select the Counter-Strike 2 installation folder.", "בחר את תיקיית ההתקנה של Counter-Strike 2.") })
                {
                    if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        install.Text = dialog.SelectedPath;
                        if (renderMaps != null) renderMaps();
                    }
                }
                return Done();
            });
            DockPanel.SetDock(browse, Dock.Right);
            installRow.Children.Add(browse);
            installRow.Children.Add(install);
            LabelField(match, T("CS2 installation folder", "תיקיית התקנת CS2"), installRow);

            var name = Input(settings.Name);
            name.MaxLength = 44;
            LabelField(match, T("Server name", "שם השרת"), name);
            var map = Input(settings.Map, true);
            map.MaxLength = 100;
            var maps = Choice(new string[0], -1);
            renderMaps = () => {
                maps.ItemsSource = Settings.FindMaps(install.Text).ToArray();
                maps.SelectedIndex = -1;
            };
            renderMaps();
            maps.SelectionChanged += (s, e) => { if (maps.SelectedItem is string) map.Text = (string)maps.SelectedItem; };
            maps.DropDownOpened += (s, e) => renderMaps();
            var mapRow = new Grid();
            mapRow.ColumnDefinitions.Add(new ColumnDefinition());
            mapRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(9) });
            mapRow.ColumnDefinitions.Add(new ColumnDefinition());
            Place(mapRow, map, 0, 0);
            Place(mapRow, maps, 0, 2);
            LabelField(match, T("Map name  /  Installed maps", "שם המפה  /  מפות מותקנות"), mapRow);
            var mode = Choice(Enumerable.Range(0, Settings.ModeNames.Length).Select(ModeLabel).ToArray(), settings.Mode);
            var slots = Input(settings.Slots.ToString(), true);
            LabelPair(match, T("Game mode", "מצב משחק"), mode, T("Slots  ·  2–64", "מקומות  ·  2–64"), slots);
            primary.Children.Add(Card(match));

            var network = Section(T("Connection", "חיבור"));
            var networkMode = Choice(new[] { T("This PC only", "המחשב הזה בלבד"), "Radmin VPN" }, settings.Network == "radmin" ? 1 : 0);
            var port = Input(settings.Port.ToString(), true);
            LabelPair(network, T("Network", "רשת"), networkMode, T("UDP game port", "פורט משחק UDP"), port);
            var vpn = Input(settings.VpnAddress, true);
            var detect = Button(T("Detect", "זיהוי"), () => {
                try
                {
                    string address = Settings.RadminAddresses().FirstOrDefault();
                    if (address == null) SetMessage(T("No active 26.x.x.x Radmin address was found.", "לא נמצאה כתובת Radmin פעילה מסוג 26.x.x.x."), true);
                    else
                    {
                        vpn.Text = address;
                        SetMessage(T("Radmin address detected.", "כתובת Radmin זוהתה."), false);
                    }
                }
                catch (Exception ex) { SetMessage(ex.Message, true); }
                return Done();
            });
            var addressRow = new DockPanel { LastChildFill = true };
            DockPanel.SetDock(detect, Dock.Right);
            addressRow.Children.Add(detect);
            addressRow.Children.Add(vpn);
            LabelField(network, T("Host Radmin IPv4 address", "כתובת IPv4 של המארח ב־Radmin"), addressRow);
            var password = PasswordInput(settings.Password, 48);
            var steamToken = PasswordInput(settings.SteamToken, 32);
            LabelPair(network, T("Join password", "סיסמת הצטרפות"), password, T("Steam game server token", "טוקן לשרת Steam"), steamToken);
            Gap(network, 5);
            network.Children.Add(Text(T("Radmin uses a join password. A Steam token can prevent anonymous servers from rejecting VPN clients.",
                "חיבור Radmin משתמש בסיסמת הצטרפות. טוקן Steam יכול למנוע משרת אנונימי לדחות משתתפים מה־VPN."), 12, Muted));
            Action networkFields = () => {
                bool active = networkMode.SelectedIndex == 1;
                vpn.IsEnabled = active;
                detect.IsEnabled = active;
                steamToken.IsEnabled = active;
            };
            networkMode.SelectionChanged += (s, e) => networkFields();
            networkFields();
            primary.Children.Add(Card(network));

            var teams = Section(T("Teams and bots", "קבוצות ובוטים"));
            var botsT = Input(settings.BotsT.ToString(), true);
            var botsCt = Input(settings.BotsCt.ToString(), true);
            LabelPair(teams, T("T bots", "בוטים ב־T"), botsT, T("CT bots", "בוטים ב־CT"), botsCt);
            string[] levels = Enumerable.Range(0, 4).Select(DifficultyLabel).ToArray();
            var diffT = Choice(levels, settings.DifficultyT);
            var diffCt = Choice(levels, settings.DifficultyCt);
            LabelPair(teams, T("T difficulty", "רמת קושי ב־T"), diffT, T("CT difficulty", "רמת קושי ב־CT"), diffCt);
            var capT = Input(settings.TeamT.ToString(), true);
            var capCt = Input(settings.TeamCt.ToString(), true);
            LabelPair(teams, T("T team cap", "מקסימום ב־T"), capT, T("CT team cap", "מקסימום ב־CT"), capCt);
            teams.Children.Add(Text(T("Team caps require the add-on. A cap of 0 uses game rules.", "מגבלות הקבוצות דורשות את התוסף. 0 משאיר את חוקי המשחק."), 12, Muted));
            var difference = Input(settings.TeamDifference.ToString(), true);
            var balance = Toggle(T("Automatic balance", "איזון אוטומטי"), settings.AutoBalance);
            LabelField(teams, T("Allowed team size difference  ·  0 = unlimited", "הפרש מותר בין קבוצות  ·  0 = ללא הגבלה"), difference);
            teams.Children.Add(balance);
            secondary.Children.Add(Card(teams));

            var rules = Section(T("Match rules", "חוקי משחק"));
            var ammo = Choice(Enumerable.Range(0, 3).Select(AmmoLabel).ToArray(), settings.Ammo);
            var money = Input(settings.StartMoney.ToString(), true);
            var freeze = Input(settings.FreezeTime.ToString(), true);
            var round = Input(settings.RoundTime.ToString(), true);
            LabelPair(rules, T("Ammunition", "תחמושת"), ammo, T("Starting money", "כסף התחלתי"), money);
            LabelPair(rules, T("Round minutes", "דקות לסיבוב"), round, T("Freeze seconds", "שניות הקפאה"), freeze);
            var friendly = Toggle(T("Friendly fire", "אש ידידותית"), settings.FriendlyFire);
            var spectator = Toggle(T("Spectators can view both teams", "פתיחת צפייה בשתי הקבוצות"), settings.OpenSpectating);
            var cheats = Toggle(T("Allow built-in practice commands", "אפשר פקודות אימון מובנות"), settings.Cheats);
            rules.Children.Add(friendly);
            rules.Children.Add(spectator);
            rules.Children.Add(cheats);
            rules.Children.Add(Text(T("No-reload mode enables practice commands for the private session.", "מצב ללא טעינה מפעיל פקודות אימון בסשן הפרטי."), 12, Muted));
            secondary.Children.Add(Card(rules));
            captureForm = () => {
                settings.Install = install.Text.Trim();
                settings.Name = name.Text.Trim().Replace("\"", "").Replace(";", "").Replace("\r", "").Replace("\n", "").Replace("\\", "");
                if (string.IsNullOrWhiteSpace(settings.Name)) settings.Name = "CS2 Private Match";
                settings.Map = map.Text.Trim();
                settings.Mode = Math.Max(0, mode.SelectedIndex);
                settings.Slots = Numeric(slots);
                settings.Network = networkMode.SelectedIndex == 1 ? "radmin" : "local";
                settings.Port = Numeric(port);
                settings.VpnAddress = vpn.Text.Trim();
                settings.Password = password.Password;
                settings.SteamToken = steamToken.Password;
                settings.BotsT = Numeric(botsT);
                settings.BotsCt = Numeric(botsCt);
                settings.DifficultyT = Math.Max(0, diffT.SelectedIndex);
                settings.DifficultyCt = Math.Max(0, diffCt.SelectedIndex);
                settings.TeamT = Numeric(capT);
                settings.TeamCt = Numeric(capCt);
                settings.TeamDifference = Numeric(difference);
                settings.AutoBalance = balance.IsChecked == true;
                settings.Ammo = Math.Max(0, ammo.SelectedIndex);
                settings.StartMoney = Numeric(money);
                settings.FreezeTime = Numeric(freeze);
                settings.RoundTime = Numeric(round);
                settings.FriendlyFire = friendly.IsChecked == true;
                settings.OpenSpectating = spectator.IsChecked == true;
                settings.Cheats = cheats.IsChecked == true;
            };

            var actions = new WrapPanel();
            actions.Children.Add(Button(T("Save profile", "שמירת פרופיל"), () => {
                Capture();
                if (Validate()) SaveProfile(true);
                return Done();
            }));
            var live = Button(T("Apply rules and bots", "החלת חוקים ובוטים"), async () => await ApplyRules(false));
            var mapChange = Button(T("Apply map and mode", "החלת מפה ומצב משחק"), async () => await ApplyRules(true), "accent");
            live.IsEnabled = HasLive;
            mapChange.IsEnabled = HasLive;
            actions.Children.Add(live);
            actions.Children.Add(mapChange);
            panel.Children.Add(actions);
            Gap(panel, 11);
            if (HasLive)
            {
                Gap(panel, 7);
                panel.Children.Add(Text(T("Installation, network, port and slots take effect after a server restart.",
                    "התקנה, רשת, פורט ומספר מקומות נכנסים לתוקף לאחר הפעלה מחדש של השרת."), 12, Muted));
                Gap(panel, 12);
            }
            panel.Children.Add(grid);
            return panel;
        }

        private async System.Threading.Tasks.Task ApplyRules(bool changeMap)
        {
            Capture();
            if (!Validate() || !HasLive) return;
            var now = server.Applied;
            var desired = settings.Copy();
            desired.Install = now.Install;
            desired.Port = now.Port;
            desired.Network = now.Network;
            desired.VpnAddress = now.VpnAddress;
            desired.SteamToken = now.SteamToken;
            desired.Slots = now.Slots;
            if (desired.Network == "radmin" && desired.Password.Length < 6)
            { SetMessage(T("The running VPN match requires a join password.", "המשחק הפעיל דרך VPN דורש סיסמת הצטרפות."), true); return; }
            if (desired.BotsT + desired.BotsCt > desired.Slots)
            { SetMessage(T("These bots exceed the slots in the active session.", "כמות הבוטים חורגת ממספר המקומות בשרת הפעיל."), true); return; }
            if (!changeMap)
            {
                desired.Map = now.Map;
                desired.Mode = now.Mode;
            }
            await Do(async () => {
                if (changeMap)
                    await server.ChangeMap(desired);
                else
                    await server.ApplyRules(desired, true);
                if ((desired.TeamT > 0 || desired.TeamCt > 0) && !server.Live.Addon)
                    throw new InvalidOperationException(T("Rules applied. The team caps require the add-on.", "החוקים הוחלו. מגבלות הקבוצה דורשות את התוסף."));
            }, T("Server settings applied.", "הגדרות השרת הוחלו."));
        }

        private StackPanel Section(string title)
        {
            var section = new StackPanel();
            section.Children.Add(Text(title, 18, White, true));
            Gap(section, 8);
            return section;
        }

        private static void LabelField(Panel parent, string label, UIElement control)
        {
            var title = Text(label, 12, Muted, true);
            title.Margin = new Thickness(0, 5, 0, 4);
            parent.Children.Add(title);
            parent.Children.Add(control);
            Gap(parent, 7);
        }

        private static void LabelPair(Panel parent, string first, FrameworkElement a, string second, FrameworkElement b)
        {
            var fields = new Grid();
            fields.ColumnDefinitions.Add(new ColumnDefinition());
            fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            fields.ColumnDefinitions.Add(new ColumnDefinition());
            var left = new StackPanel();
            var right = new StackPanel();
            LabelField(left, first, a);
            LabelField(right, second, b);
            Place(fields, left, 0, 0);
            Place(fields, right, 0, 2);
            parent.Children.Add(fields);
        }

        private static int Numeric(TextBox input)
        {
            int value;
            return int.TryParse(input.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) ? value : -1;
        }

        private TextBox Input(string text, bool mono = false)
        {
            var input = new TextBox { Text = text, Background = Field, Foreground = White, BorderBrush = Outline, BorderThickness = Pad(1),
                FontSize = 13, Padding = new Thickness(8, 6, 8, 6), MinHeight = 31, CaretBrush = Orange, SelectionBrush = Paint("#8C593C") };
            if (mono) { input.FontFamily = Mono; input.FlowDirection = FlowDirection.LeftToRight; }
            return input;
        }

        private static PasswordBox PasswordInput(string value, int limit)
        {
            return new PasswordBox { Password = value, MaxLength = limit, Background = Field, Foreground = White, BorderBrush = Outline,
                BorderThickness = Pad(1), FontSize = 13, Padding = new Thickness(8, 6, 8, 6), MinHeight = 31, CaretBrush = Orange,
                FlowDirection = FlowDirection.LeftToRight };
        }

        private static CheckBox Toggle(string label, bool value)
        {
            var check = new CheckBox { Content = label, IsChecked = value, Foreground = White, Margin = new Thickness(0, 5, 0, 5),
                VerticalContentAlignment = VerticalAlignment.Center };
            const string template = @"<ControlTemplate xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation""
 xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"" TargetType=""CheckBox"">
 <StackPanel Orientation=""Horizontal"" Background=""Transparent"">
  <Border x:Name=""Square"" Background=""#101518"" BorderBrush=""#607079"" BorderThickness=""1"" CornerRadius=""3"" Width=""16"" Height=""16"" VerticalAlignment=""Center"">
   <Path x:Name=""Tick"" Visibility=""Collapsed"" Data=""M 0 3 L 3 6 L 8 0"" Stroke=""#101518"" StrokeThickness=""1.5"" HorizontalAlignment=""Center"" VerticalAlignment=""Center""/>
  </Border>
  <ContentPresenter Margin=""7,0,0,0"" VerticalAlignment=""Center""/>
 </StackPanel>
 <ControlTemplate.Triggers>
  <Trigger Property=""IsChecked"" Value=""True""><Setter TargetName=""Square"" Property=""Background"" Value=""#FF9B59""/><Setter TargetName=""Tick"" Property=""Visibility"" Value=""Visible""/></Trigger>
 </ControlTemplate.Triggers>
</ControlTemplate>";
            check.Template = (ControlTemplate)XamlReader.Parse(template);
            return check;
        }

        private static Style DarkScrollBar()
        {
            const string xaml = @"<Style xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation""
 xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"" TargetType=""ScrollBar"">
 <Setter Property=""Width"" Value=""10""/>
 <Setter Property=""Template""><Setter.Value>
  <ControlTemplate TargetType=""ScrollBar"">
   <Border Background=""#101518"" Padding=""2,0"">
    <Track x:Name=""PART_Track"" IsDirectionReversed=""True"">
     <Track.DecreaseRepeatButton><RepeatButton Command=""ScrollBar.PageUpCommand"" Opacity=""0"" Focusable=""False""/></Track.DecreaseRepeatButton>
     <Track.IncreaseRepeatButton><RepeatButton Command=""ScrollBar.PageDownCommand"" Opacity=""0"" Focusable=""False""/></Track.IncreaseRepeatButton>
     <Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType=""Thumb""><Border Background=""#526068"" CornerRadius=""3""/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
    </Track>
   </Border>
  </ControlTemplate>
 </Setter.Value></Setter>
</Style>";
            return (Style)XamlReader.Parse(xaml);
        }

        private static ComboBox Choice(string[] items, int selected)
        {
            var combo = new ComboBox { ItemsSource = items, SelectedIndex = selected, Foreground = White, Background = Field, BorderBrush = Outline,
                BorderThickness = Pad(1), Padding = new Thickness(8, 4, 8, 4), FontSize = 13, MinHeight = 31, MaxDropDownHeight = 280 };
            combo.Resources[SystemColors.WindowBrushKey] = Field;
            combo.Resources[SystemColors.WindowTextBrushKey] = White;
            combo.Resources[SystemColors.HighlightBrushKey] = Paint("#784A2F");
            combo.Resources[SystemColors.HighlightTextBrushKey] = White;
            const string xaml = @"<ControlTemplate xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation""
 xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"" TargetType=""ComboBox"">
  <Grid>
    <ToggleButton IsChecked=""{Binding IsDropDownOpen, RelativeSource={RelativeSource TemplatedParent}, Mode=TwoWay}""
      Focusable=""False"" ClickMode=""Press"" Background=""{TemplateBinding Background}"" BorderBrush=""{TemplateBinding BorderBrush}"">
      <ToggleButton.Template>
        <ControlTemplate TargetType=""ToggleButton"">
          <Border Background=""{TemplateBinding Background}"" BorderBrush=""{TemplateBinding BorderBrush}"" BorderThickness=""1"" CornerRadius=""4"">
            <Path Data=""M 0 0 L 4 4 L 8 0"" Stroke=""#A2AEB5"" StrokeThickness=""1.4"" HorizontalAlignment=""Right"" VerticalAlignment=""Center"" Margin=""0,0,10,0""/>
          </Border>
        </ControlTemplate>
      </ToggleButton.Template>
    </ToggleButton>
    <ContentPresenter IsHitTestVisible=""False"" Content=""{TemplateBinding SelectionBoxItem}"" Margin=""9,0,25,0"" VerticalAlignment=""Center""/>
    <Popup x:Name=""PART_Popup"" Placement=""Bottom"" IsOpen=""{TemplateBinding IsDropDownOpen}"" AllowsTransparency=""True"" Focusable=""False"">
      <Border Background=""#141A1E"" BorderBrush=""#2B353B"" BorderThickness=""1"" MinWidth=""{TemplateBinding ActualWidth}""
        MaxHeight=""{TemplateBinding MaxDropDownHeight}"">
        <ScrollViewer CanContentScroll=""True""><ItemsPresenter KeyboardNavigation.DirectionalNavigation=""Contained""/></ScrollViewer>
      </Border>
    </Popup>
  </Grid>
</ControlTemplate>";
            combo.Template = (ControlTemplate)XamlReader.Parse(xaml);
            var style = new Style(typeof(ComboBoxItem));
            style.Setters.Add(new Setter(Control.ForegroundProperty, White));
            style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(8, 5, 8, 5)));
            combo.ItemContainerStyle = style;
            return combo;
        }
    }
}

