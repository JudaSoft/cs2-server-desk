using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using WinForms = System.Windows.Forms;

namespace Cs2Admin
{
    internal sealed partial class Desk : Window
    {
        private static readonly Brush BackgroundInk = Paint("#0C1013");
        private static readonly Brush Surface = Paint("#141A1E");
        private static readonly Brush Field = Paint("#101518");
        private static readonly Brush Outline = Paint("#2B353B");
        private static readonly Brush White = Paint("#F0F3F4");
        private static readonly Brush Muted = Paint("#A2AEB5");
        private static readonly Brush Orange = Paint("#FF9B59");
        private static readonly Brush Green = Paint("#74D8A3");
        private static readonly Brush Red = Paint("#FF8E83");
        private static readonly FontFamily Mono = new FontFamily("Consolas");
        private readonly ServerSession server = new ServerSession();
        private readonly Settings settings;
        private readonly DispatcherTimer timer;
        private Grid root, pageArea;
        private ScrollViewer pageScroll;
        private TextBlock status, footer;
        private Button start, stop;
        private int page;
        private bool busy, closing, refreshInProgress;
        private bool hadServer;
        private bool HasLive { get { return server.Running && server.Live != null && !string.IsNullOrEmpty(server.Live.Map); } }
        private string message;
        private bool messageError;
        private string selectedPlayer;
        private string hp = "500";
        private Action captureForm;

        internal Desk(Settings settings, string profileError = null)
        {
            this.settings = settings;
            Title = "CS2 Server Desk";
            Width = 1280;
            Height = 900;
            MinWidth = 940;
            MinHeight = 650;
            Background = BackgroundInk;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FontFamily = new FontFamily("Segoe UI");
            FontSize = 14;
            UseLayoutRounding = true;
            TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
            if (profileError != null)
                SetMessage(T("Profile could not be loaded. ", "טעינת הפרופיל נכשלה. ") + profileError, true);
            Build();
            timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(4) };
            timer.Tick += async (s, e) => await RefreshTick();
            Loaded += (s, e) => timer.Start();
            Closing += async (s, e) => {
                if (closing || !server.Running) return;
                e.Cancel = true;
                if (busy) { SetMessage(T("Wait for the server operation to finish.", "יש להמתין לסיום פעולת השרת."), false); return; }
                if (MessageBox.Show(T("Stop the private server and close?", "לעצור את השרת הפרטי ולסגור את הכלי?"),
                    Title, MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
                await Do(async () => await server.Stop(), null);
                if (!server.Running) { closing = true; Close(); }
            };
        }

        private bool Hebrew { get { return settings.Language == "he"; } }
        private string T(string english, string hebrew) { return Hebrew ? hebrew : english; }
        private static Brush Paint(string hex) { var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex); brush.Freeze(); return brush; }
        private static Thickness Pad(double value) { return new Thickness(value); }

        private void Build()
        {
            root = new Grid { Background = BackgroundInk, FlowDirection = Hebrew ? FlowDirection.RightToLeft : FlowDirection.LeftToRight };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition());
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Content = root;

            var header = new Grid { Margin = new Thickness(32, 20, 32, 18) };
            header.ColumnDefinitions.Add(new ColumnDefinition());
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var brand = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            var mark = new Border { Background = Orange, CornerRadius = new CornerRadius(9), Width = 43, Height = 43,
                Child = Text("CS", 17, BackgroundInk, true, true) };
            ((TextBlock)mark.Child).HorizontalAlignment = HorizontalAlignment.Center;
            ((TextBlock)mark.Child).VerticalAlignment = VerticalAlignment.Center;
            brand.Children.Add(mark);
            var names = new StackPanel { Margin = new Thickness(12, 0, 12, 0) };
            names.Children.Add(Text("CS2 SERVER DESK", 19, White, true, true));
            names.Children.Add(Text(T("Private server control", "ניהול שרת פרטי"), 12, Muted));
            brand.Children.Add(names);
            header.Children.Add(brand);

            var controls = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            status = Text("", 13, Muted, true);
            controls.Children.Add(new Border { Background = Surface, BorderBrush = Outline, BorderThickness = Pad(1),
                CornerRadius = new CornerRadius(6), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 0, 8, 0), Child = status });
            start = Button(T("▶  Start server", "הפעלת שרת"), async () => await StartServer(), "accent");
            stop = Button(T("Stop", "עצירה"), async () => await Do(async () => await server.Stop(), T("Server stopped.", "השרת נעצר.")));
            controls.Children.Add(start);
            controls.Children.Add(stop);
            controls.Children.Add(Button(T("עברית", "English"), () => {
                Capture();
                settings.Language = Hebrew ? "en" : "he";
                SelectedLanguage();
                return Done();
            }));
            Place(header, controls, 0, 1);
            Place(root, header, 0, 0);

            var nav = new StackPanel { Margin = new Thickness(32, 0, 32, 0), Orientation = Orientation.Horizontal };
            string[] labels = { T("Session", "סשן נוכחי"), T("Server setup", "הגדרות שרת"), T("Players", "שחקנים"), T("Server log", "יומן שרת") };
            for (int i = 0; i < labels.Length; i++)
            {
                int index = i;
                nav.Children.Add(Button(labels[i], () => { SelectPage(index); return Done(); }, page == i ? "tab-on" : "tab"));
            }
            Place(root, new Border { BorderBrush = Outline, BorderThickness = new Thickness(0, 1, 0, 1), Child = nav }, 1, 0);

            pageScroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
            pageScroll.Resources.Add(typeof(System.Windows.Controls.Primitives.ScrollBar), DarkScrollBar());
            pageArea = new Grid { Margin = new Thickness(32, 22, 32, 26) };
            pageScroll.Content = pageArea;
            Place(root, pageScroll, 2, 0);
            footer = Text("", 13, Muted);
            footer.Margin = new Thickness(32, 11, 32, 11);
            Place(root, new Border { Background = Surface, BorderBrush = Outline, BorderThickness = new Thickness(0, 1, 0, 0), Child = footer }, 3, 0);
            RenderPage();
            UpdateChrome();
        }

        private void SelectedLanguage()
        {
            SaveProfile(false);
            Build();
        }

        internal void SelectPage(int index)
        {
            Capture();
            page = index;
            Build();
        }

        private void RenderPage()
        {
            pageArea.Children.Clear();
            captureForm = null;
            if (page == 0) pageArea.Children.Add(Overview());
            else if (page == 1) pageArea.Children.Add(Setup());
            else if (page == 2) pageArea.Children.Add(Players());
            else pageArea.Children.Add(LogPage());
        }

        private void UpdateChrome()
        {
            if (status == null) return;
            status.Text = busy ? T("●  Working", "●  בפעולה") :
                HasLive ? T("●  Online", "●  פעיל") :
                server.Running ? T("●  Starting", "●  עולה") : T("●  Offline", "●  כבוי");
            status.Foreground = HasLive ? Green : server.Running || busy ? Orange : Muted;
            start.IsEnabled = !busy && !server.Running;
            stop.IsEnabled = !busy && server.Running;
            footer.Text = message ?? (server.LastRefresh.HasValue && HasLive
                ? T("Last verified at ", "עדכון אחרון בשעה ") + server.LastRefresh.Value.ToString("HH:mm:ss")
                : T("Choose a map and start your private server.", "בחר מפה והפעל את השרת הפרטי שלך."));
            footer.Foreground = messageError ? Red : Muted;
        }

        private void SetMessage(string value, bool error)
        {
            message = value;
            messageError = error;
            UpdateChrome();
        }

        private void Capture() { if (captureForm != null) captureForm(); }
        private static Task Done() { return Task.FromResult(0); }

        private async Task RefreshTick()
        {
            if (busy || refreshInProgress) return;
            if (!server.Running)
            {
                if (hadServer)
                {
                    Capture();
                    RenderPage();
                    SetMessage(T("Server stopped. See the server log for details.", "השרת נעצר. פרטים ביומן השרת."), true);
                    hadServer = false;
                }
                UpdateChrome();
                return;
            }
            refreshInProgress = true;
            try
            {
                await server.Refresh();
                if (page == 0 || (page == 2 && !pageArea.IsKeyboardFocusWithin)) RenderPage();
                UpdateChrome();
            }
            catch (Exception ex) { SetMessage(ex.GetBaseException().Message, true); }
            finally { refreshInProgress = false; }
        }

        private async Task Do(Func<Task> work, string success)
        {
            if (busy) return;
            busy = true;
            UpdateChrome();
            try
            {
                await work();
                SetMessage(success, false);
            }
            catch (Exception ex)
            {
                SetMessage(ex.GetBaseException().Message, true);
            }
            finally
            {
                busy = false;
                if (page != 1 || !server.Running)
                {
                    Capture();
                    RenderPage();
                }
                hadServer = server.Running;
                UpdateChrome();
            }
        }

        private async Task StartServer()
        {
            Capture();
            if (!Validate()) { if (page != 1) SelectPage(1); return; }
            await Do(async () => {
                SaveProfile(false);
                server.Start(settings);
                Exception launchError = null;
                try { await server.Initialize(); }
                catch (Exception ex) { launchError = ex; }
                if (launchError != null)
                {
                    await server.Stop();
                    System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(launchError).Throw();
                }
                if (page == 1) SelectPage(0);
            }, T("Private server is running.", "השרת הפרטי פעיל."));
        }

        private bool Validate()
        {
            string error = null;
            try { if (!File.Exists(Settings.Executable(settings.Install))) error = T("Choose the CS2 installation folder containing game\\bin\\win64\\cs2.exe.", "בחר תיקיית התקנה שמכילה game\\bin\\win64\\cs2.exe."); }
            catch (ArgumentException) { error = T("The installation path is invalid.", "נתיב ההתקנה אינו תקין."); }
            if (error == null)
            {
                if (!Settings.MapPattern.IsMatch(settings.Map)) error = T("Enter a map name such as de_dust2.", "הזן שם מפה כמו de_dust2.");
                else if (settings.Port < 1024 || settings.Port > 65535) error = T("Enter a port from 1024 to 65535.", "הזן פורט בין 1024 ל־65535.");
                else if (settings.Slots < 2 || settings.Slots > 64) error = T("Player slots must be between 2 and 64.", "מספר המקומות חייב להיות בין 2 ל־64.");
                else if (settings.BotsT < 0 || settings.BotsCt < 0 || settings.BotsT + (long)settings.BotsCt > settings.Slots)
                    error = T("Bot counts must fit within the requested slots.", "מספר הבוטים צריך להיכנס במספר המקומות שביקשת.");
                else if (settings.TeamT < 0 || settings.TeamCt < 0 || settings.TeamT > settings.Slots || settings.TeamCt > settings.Slots ||
                    (settings.TeamT > 0 && settings.BotsT > settings.TeamT) || (settings.TeamCt > 0 && settings.BotsCt > settings.TeamCt))
                    error = T("Team caps must fit the slots and bot counts. Use 0 for game default.", "מגבלות הקבוצה צריכות להתאים למקומות ולבוטים. 0 משאיר את ברירת המחדל.");
                else if (settings.TeamDifference < 0 || settings.TeamDifference > 30 || settings.StartMoney < 0 || settings.StartMoney > 60000 ||
                    settings.FreezeTime < 0 || settings.FreezeTime > 60 || settings.RoundTime < 1 || settings.RoundTime > 60)
                    error = T("Check team difference, money and round timing limits.", "בדוק את הפרש הקבוצות, הכסף וזמני הסיבוב.");
                else if (!Settings.PasswordPattern.IsMatch(settings.Password))
                    error = T("Use up to 48 English letters, digits or _ @ . ! + -. Start with a character other than + or -.",
                        "לסיסמה אפשר להשתמש בעד 48 אותיות באנגלית, ספרות או הסימנים _ @ . ! + -. יש להתחיל בתו שאינו + או -.");
                else if (settings.Network == "radmin" && (!Settings.ValidVpn(settings.VpnAddress) || settings.Password.Length < 6))
                    error = T("Radmin requires your 26.x.x.x address and a join password of 6 or more characters.", "ל־Radmin דרושים כתובת 26.x.x.x של המארח וסיסמת הצטרפות של 6 תווים לפחות.");
                else if (settings.Network == "radmin" && !Settings.TokenPattern.IsMatch(settings.SteamToken))
                    error = T("A Steam server token must contain 32 hexadecimal characters.", "טוקן שרת של Steam חייב להכיל 32 תווים הקסדצימליים.");
            }
            if (error != null) SetMessage(error, true);
            return error == null;
        }

        private void SaveProfile(bool explicitSave)
        {
            try
            {
                Settings.Save(settings);
                if (explicitSave) SetMessage(T("Profile saved on this PC.", "הפרופיל נשמר במחשב."), false);
            }
            catch (Exception ex) { SetMessage(T("Profile could not be saved. ", "שמירת הפרופיל נכשלה. ") + ex.Message, true); }
        }

        private static TextBlock Text(string value, double size, Brush color, bool bold = false, bool mono = false)
        {
            var text = new TextBlock { Text = value, Foreground = color, FontSize = size, TextWrapping = TextWrapping.Wrap };
            if (bold) text.FontWeight = FontWeights.SemiBold;
            if (mono) { text.FontFamily = Mono; text.FlowDirection = FlowDirection.LeftToRight; }
            return text;
        }

        private Button Button(string label, Func<Task> action, string style = "normal")
        {
            bool accent = style == "accent";
            bool tab = style.StartsWith("tab", StringComparison.Ordinal);
            bool current = style == "tab-on";
            var btn = new Button {
                Content = label, Foreground = accent ? BackgroundInk : current ? Orange : White,
                Background = accent ? Orange : current ? Paint("#25211E") : tab ? Brushes.Transparent : Surface,
                BorderThickness = tab ? new Thickness(0, 0, 0, current ? 2 : 0) : Pad(1),
                BorderBrush = accent || current ? Orange : Outline,
                FontSize = 13, FontWeight = FontWeights.SemiBold, Padding = new Thickness(13, 8, 13, 8),
                Margin = tab ? new Thickness(0, 0, 6, 0) : new Thickness(0, 0, 7, 0)
            };
            var b = new FrameworkElementFactory(typeof(Border));
            b.SetValue(Border.CornerRadiusProperty, new CornerRadius(tab ? 0 : 6));
            b.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
            b.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
            b.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
            b.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
            var c = new FrameworkElementFactory(typeof(ContentPresenter));
            c.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            c.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            c.SetValue(ContentPresenter.RecognizesAccessKeyProperty, false);
            b.AppendChild(c);
            var template = new ControlTemplate(typeof(Button)) { VisualTree = b };
            var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            hover.Setters.Add(new Setter(Control.BackgroundProperty, accent ? Paint("#FFB786") : Paint("#28343A")));
            template.Triggers.Add(hover);
            var disabled = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
            disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.38));
            template.Triggers.Add(disabled);
            btn.Template = template;
            btn.Click += async (s, e) => await action();
            return btn;
        }

        private static Border Card(UIElement content, double padding = 18)
        {
            return new Border { Background = Surface, BorderBrush = Outline, BorderThickness = Pad(1),
                CornerRadius = new CornerRadius(10), Padding = Pad(padding), Child = content, Margin = new Thickness(0, 0, 0, 13) };
        }

        private static void Place(Grid grid, UIElement item, int row, int col)
        {
            Grid.SetRow(item, row); Grid.SetColumn(item, col); grid.Children.Add(item);
        }

        private static void Gap(Panel panel, double amount = 10) { panel.Children.Add(new Border { Height = amount }); }
        private static void Line(Panel panel) { panel.Children.Add(new Border { Height = 1, Background = Outline, Margin = new Thickness(0, 7, 0, 7) }); }

        private Grid TwoColumns(UIElement first, UIElement second, double sideWidth = 327)
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(15) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(sideWidth) });
            Place(grid, first, 0, 0); Place(grid, second, 0, 2);
            return grid;
        }

        private void Heading(Panel panel, string title, string detail = null)
        {
            panel.Children.Add(Text(title, 29, White, true));
            if (!string.IsNullOrWhiteSpace(detail))
            {
                var sub = Text(detail, 14, Muted);
                sub.Margin = new Thickness(0, 3, 0, 0);
                panel.Children.Add(sub);
            }
            Gap(panel, 17);
        }

        private void Pair(Panel panel, string key, string value, Brush color = null, bool mono = false)
        {
            var grid = new Grid { Margin = new Thickness(0, 5, 0, 5) };
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto, MaxWidth = 500 });
            Place(grid, Text(key, 13, Muted), 0, 0);
            var text = Text(value, 13, color ?? White, true, mono);
            text.Margin = new Thickness(9, 0, 0, 0);
            Place(grid, text, 0, 1);
            panel.Children.Add(grid);
        }

        private void ClipboardCopy(string value)
        {
            try { Clipboard.SetText(value); SetMessage(T("Copied to clipboard.", "הועתק ללוח."), false); }
            catch (Exception ex) { SetMessage(ex.Message, true); }
        }
    }
}

