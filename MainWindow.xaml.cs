using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using WF = System.Windows.Forms;

namespace PadStudio
{
    public partial class MainWindow : Window
    {
        public static readonly string[][] Presets = {
            new[]{"pr_selall","Ctrl+A"}, new[]{"pr_copy","Ctrl+C"}, new[]{"pr_cut","Ctrl+X"}, new[]{"pr_paste","Ctrl+V"}, new[]{"pr_allcopy","Ctrl+A; wait 80; Ctrl+C"}, new[]{"pr_clip","Win+V"},
            new[]{"pr_undo","Ctrl+Z"}, new[]{"pr_redo","Ctrl+Y"}, new[]{"pr_save","Ctrl+S"}, new[]{"pr_find","Ctrl+F"}, new[]{"pr_alttab","Alt+Tab"}, new[]{"pr_close","Alt+F4"}, new[]{"pr_newtab","Ctrl+T"}, new[]{"pr_closetab","Ctrl+W"} };
        public static readonly string[] Types = { "none", "keys", "fkey", "text", "open", "media", "appvol", "mouse", "system", "led" };
        public static readonly Dictionary<string, string[]> Values = new Dictionary<string, string[]> {
            {"media", new[]{"play","spotify","next","prev","stop","volup","voldown","mute"}},
            {"mouse", new[]{"left","right","middle","up","down","zoomin","zoomout"}},
            {"system", new[]{"screenshot","lock","dictate","desktop","taskview","taskmgr","emoji","nextprofile","prevprofile"}},
            {"led", new[]{"ledmode","ledonoff","ledup","leddown"}} };

        string sel = "k1", gest = "short"; bool busy = true; int edit;
        readonly Dictionary<string, Shape> shapes = new Dictionary<string, Shape>(); 
        Action stopRec;
        Config C { get { return App.Cfg; } }
        Profile P { get { return C.Profiles[Math.Min(edit, C.Profiles.Count - 1)]; } }
        Brush B(string k) { return (Brush)FindResource(k); }

        public MainWindow()
        {
            InitializeComponent(); edit = App.Effective;
            foreach (var n in L.Names) LangBox.Items.Add(n);
            var wa = SystemParameters.WorkArea; if (!App.TestMode) { Width = Math.Max(MinWidth, Math.Min(Width, wa.Width - 20)); Height = Math.Max(MinHeight, Math.Min(Height, wa.Height - 20)); }
            BNew.Content = IconEl("plus", 18, B("Fg")); BCopy.Content = IconEl("copy", 17, B("Fg")); BRen.Content = IconEl("pencil", 17, B("Fg")); BDel.Content = IconEl("trash-2", 17, B("Fg"));
            BuildPad(); Fill(); SaveInfo(); var sv = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) }; sv.Tick += (s, e) => SaveInfo(); sv.Start(); Closed += (s, e) => sv.Stop(); if (!C.PadReady && !App.TestMode && !Link.On && App.PadState != Pad.State.Own) N1.IsChecked = true;
            Action ch = () => { if (edit != App.Effective && !IsActive) edit = App.Effective; Fill(); }; App.Changed += ch;
            Action<string, bool> pe = Flash; App.PadEvent += pe;
            Action im = () => App.UI(LoadThumbs); Link.ImagesChanged += im; if (Link.On) LoadThumbs();
            Closed += (s, e) => { Link.ImagesChanged -= im; App.Changed -= ch; App.PadEvent -= pe; };
            Closing += (s, e) => { stopRec?.Invoke(); };
            Deactivated += (s, e) => stopRec?.Invoke();
        }

        // ---------- Anzeige ----------
        static IEnumerable<DependencyObject> Tree(DependencyObject o) { yield return o; foreach (var c in LogicalTreeHelper.GetChildren(o).OfType<DependencyObject>()) foreach (var x in Tree(c)) yield return x; }
        public void Fill()
        {
            busy = true;
            foreach (var o in Tree(this))
            {
                var f = o as FrameworkElement; var k = f?.Tag as string; if (k == null || !L.D.ContainsKey(k)) continue;
                if (o is TextBlock t) t.Text = L.T(k); else if (o is ContentControl c) c.Content = L.T(k);
            }
            BNew.ToolTip = L.T("p_new"); BCopy.ToolTip = L.T("p_copy"); BRen.ToolTip = L.T("p_ren"); BDel.ToolTip = L.T("p_del"); Library();
            Prof.Items.Clear(); foreach (var p in C.Profiles) Prof.Items.Add(p.Name); edit = Math.Min(edit, C.Profiles.Count - 1); Prof.SelectedIndex = edit;
            if (Apps.Text != P.Apps) Apps.Text = P.Apps; Apps.ToolTip = L.T("apps_hint");
            bool pause = App.UserPause || App.GameRunning;
            Status.Text = L.T(App.GameRunning ? "st_game" : App.UserPause ? "st_pause" : App.PadState == Pad.State.Missing ? "st_missing" : App.PadState == Pad.State.Wrong ? "st_wrong" : App.PadState == Pad.State.Own ? "st_ready" : C.PadReady ? "st_ready" : "st_setup");
            Dot.Fill = B(pause ? "Amber" : App.PadState == Pad.State.Own ? "Green" : App.PadState != Pad.State.Ready ? "RedHi" : C.PadReady ? "Green" : "Amber");
            PauseBtn.Content = L.T(App.UserPause ? "btn_resume" : "btn_pause");
            LangBox.SelectedIndex = Array.IndexOf(L.Codes, C.Lang);
            if (!App.TestMode) CAuto.IsChecked = App.AutoStart; COsd.IsChecked = C.Osd; CSwitch.IsChecked = C.AutoSwitch; CSwap.IsChecked = C.SwapKnob; CGame.IsChecked = C.GamePause; if (Games.Text != C.Games) Games.Text = C.Games;
            Dbl.Value = C.DoubleMs; Hld.Value = C.HoldMs; Times();
            PadPage(); busy = false; DrawPad(); Editor(); DispPage(); LedPage(); KeysPage(); DevPage();
        }
        void Times() { DblV.Text = C.DoubleMs + " ms"; HoldV.Text = C.HoldMs + " ms"; }

        T Put<T>(T e, double x, double y) where T : UIElement { Canvas.SetLeft(e, x); Canvas.SetTop(e, y); PadCv.Children.Add(e); return e; }
        Image Art(string n, double x, double y, double w, double h) { var i = new Image { Source = new BitmapImage(new Uri("pack://application:,,,/bild/" + n)), Width = w, Height = h, Stretch = Stretch.Fill, IsHitTestVisible = false, RenderTransform = new TranslateTransform() }; RenderOptions.SetBitmapScalingMode(i, BitmapScalingMode.HighQuality); return Put(i, x, y); }
        readonly Ellipse[] glow = new Ellipse[3]; readonly Dictionary<string, Image> art = new Dictionary<string, Image>(); Grid screen; TextBlock stepT; System.Windows.Controls.Primitives.Popup stepPop;
        void BuildPad()
        {
            Art("gehaeuse.jpg", 0, 0, 460, 440);
            var gl = new Canvas { Width = 460, Height = 440, IsHitTestVisible = false, Clip = new RectangleGeometry(new Rect(12, 10, 436, 416), 25, 25) }; Put(gl, 0, 0);
            for (int i = 0; i < 3; i++) { glow[i] = new Ellipse { Width = 250, Height = 230 }; Canvas.SetLeft(glow[i], 96 + i * 134 - 125); Canvas.SetTop(glow[i], 318 - 115); gl.Children.Add(glow[i]); }
            // Drehknopf
            var dark = new SolidColorBrush(Color.FromArgb(0x70, 0, 0, 0)); art["kp"] = Art("knopf.png", 64, 54, 132, 140.8);
            Zone("kp", new Ellipse { Width = 122, Height = 122, Fill = Brushes.Transparent }, 69, 59);
            Zone("kl", new System.Windows.Shapes.Path { Data = Geometry.Parse("M 34,0 A 78,78 0 0 0 34,110 L 47,99 A 63,63 0 0 1 47,11 Z"), Fill = dark }, 24, 65);
            Zone("kr", new System.Windows.Shapes.Path { Data = Geometry.Parse("M 13,0 A 78,78 0 0 1 13,110 L 0,99 A 63,63 0 0 0 0,11 Z"), Fill = dark }, 189, 65);
            Txt("‹", 28, 102, 22, 24, "Fg"); Txt("›", 210, 102, 22, 24, "Fg");
            FaceSlot("kl", 22, 194, 70, 34); FaceSlot("kp", 95, 194, 70, 34); FaceSlot("kr", 168, 194, 70, 34);
            // Lautstärke-Schritt: aufklappbar direkt am Knopf
            stepT = new TextBlock { FontSize = 12, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            var chip = new Border { Width = 148, Height = 25, CornerRadius = new CornerRadius(12.5), Background = new SolidColorBrush(Color.FromArgb(0xB8, 0x10, 0x12, 0x17)), BorderBrush = new SolidColorBrush(Color.FromArgb(0x60, 255, 255, 255)), BorderThickness = new Thickness(1), Cursor = Cursors.Hand, Child = stepT }; Put(chip, 56, 233); stepChip = chip;
            stepPop = new System.Windows.Controls.Primitives.Popup { PlacementTarget = chip, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom, StaysOpen = false, AllowsTransparency = true, VerticalOffset = 6 };
            chip.MouseEnter += (s, e) => chip.BorderBrush = B("RedHi"); chip.MouseLeave += (s, e) => chip.BorderBrush = new SolidColorBrush(Color.FromArgb(0x60, 255, 255, 255));
            chip.MouseLeftButtonUp += (s, e) => { StepMenu(); stepPop.IsOpen = true; };
            // Display
            screen = new Grid { Width = 176, Height = 92, ClipToBounds = true }; Put(screen, 252, 74);
            // Tasten
            for (int i = 0; i < 3; i++)
            {
                string id = "k" + (i + 1); double x = 34 + i * 134; art[id] = Art("taste.png", x - 10, 260, 144, 160);
                Zone(id, new Rectangle { Width = 124, Height = 136, RadiusX = 16, RadiusY = 16, Fill = Brushes.Transparent }, x, 270);
                FaceSlot(id, x + 12, 276, 100, 100);
            }
        }
        Border stepChip;
        internal FrameworkElement StepMenu()
        {
            var p = new StackPanel { Width = 300 }; p.Children.Add(new TextBlock { Text = L.T("vs_title"), FontSize = 15, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 10) }); var w = new System.Windows.Controls.Primitives.UniformGrid { Columns = 4 };
            foreach (var n in new[] { 1, 2, 5, 10 }) { int k = n; var b = new Button { Content = k + " %", Margin = new Thickness(0, 0, 6, 0), Padding = new Thickness(6, 8, 6, 8) }; if (V.VolStep == k) b.Style = (Style)FindResource("Prim"); b.Click += (s, e) => { V.VolStep = k; C.Save(); stepPop.IsOpen = false; DrawPad(); }; w.Children.Add(b); }
            p.Children.Add(w); p.Children.Add(new TextBlock { Text = L.T("vs_d"), Style = (Style)FindResource("D"), Margin = new Thickness(0, 10, 0, 0) });
            var r = new Border { Background = B("Panel2"), BorderBrush = B("Line"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Padding = new Thickness(16), Child = p }; System.Windows.Documents.TextElement.SetFontFamily(r, FontFamily); stepPop.Child = r; return r;
        }
        void DrawScreen()
        {
            screen.Children.Clear(); var col = Dev.Rgb(P.Color); var ac = new SolidColorBrush(Color.FromRgb(col[0], col[1], col[2])); var d = new DockPanel(); screen.Children.Add(d);
            var top = new DockPanel { Margin = new Thickness(1, 0, 0, 4) }; DockPanel.SetDock(top, Dock.Top); d.Children.Add(top); top.Children.Add(new Border { Background = ac, CornerRadius = new CornerRadius(4), Width = 17, Height = 17, Child = new TextBlock { Text = (Math.Min(edit, C.Profiles.Count - 1) + 1).ToString(), Foreground = Brushes.Black, FontWeight = FontWeights.Bold, FontSize = 12, TextAlignment = TextAlignment.Center } });
            top.Children.Add(new TextBlock { Text = P.Name, FontSize = 14, FontWeight = FontWeights.SemiBold, Margin = new Thickness(6, -1, 0, 0), TextWrapping = TextWrapping.NoWrap, TextTrimming = TextTrimming.CharacterEllipsis });
            var bot = new TextBlock { Text = Link.Label(P.C("kp")), FontSize = 10.5, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 3, 0, 0), TextWrapping = TextWrapping.NoWrap, TextTrimming = TextTrimming.CharacterEllipsis, Height = 15 }; DockPanel.SetDock(bot, Dock.Bottom); d.Children.Add(bot);
            var u = new System.Windows.Controls.Primitives.UniformGrid { Columns = 3 }; d.Children.Add(u);
            foreach (var id in new[] { "k1", "k2", "k3" }) { var t = Link.Label(P.C(id)); u.Children.Add(new Border { Background = new SolidColorBrush(Color.FromRgb(0x23, 0x27, 0x2F)), CornerRadius = new CornerRadius(6), Margin = new Thickness(1.5, 0, 1.5, 0), Child = new TextBlock { Text = t == "" ? "–" : t, FontSize = 10.5, FontWeight = FontWeights.SemiBold, Foreground = ac, TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(2, 0, 2, 0) } }); }
        }
        void DrawGlow()
        {
            var cyc = new[] { "#FF2D5A", "#28E07A", "#2F8DFF" };
            for (int i = 0; i < 3; i++) { var c = Dev.Rgb(V.ColorMode > 0 || V.LedMode == 2 || V.LedMode == 3 || V.Colors == null || V.Colors.Length < 3 ? cyc[i] : V.Colors[i]); byte a = (byte)(V.LedBright <= 0 ? 0 : 90 + V.LedBright * 1.2); var g = new RadialGradientBrush(); g.GradientStops.Add(new GradientStop(Color.FromArgb(a, c[0], c[1], c[2]), .25)); g.GradientStops.Add(new GradientStop(Color.FromArgb((byte)(a / 3), c[0], c[1], c[2]), .68)); g.GradientStops.Add(new GradientStop(Color.FromArgb(0, c[0], c[1], c[2]), 1)); glow[i].Fill = g; }
        }
        void Zone(string id, Shape s, double x, double y)
        {
            s.Stroke = Brushes.Transparent; s.StrokeThickness = 2; s.Cursor = Cursors.Hand; shapes[id] = Put(s, x, y);
            s.MouseLeftButtonDown += (o, e) => Select(id); s.MouseRightButtonUp += (o, e) => { Select(id); var m = CtlMenu(id); m.PlacementTarget = s; m.IsOpen = true; e.Handled = true; };
            DragSource(s, () => "ctl|" + id, null); DropTarget(s, id);
        }
        void Txt(string t, double x, double y, double w, double size, string col = "Dim") { Put(new TextBlock { Text = t, Width = w, TextAlignment = TextAlignment.Center, FontSize = size, Foreground = B(col), IsHitTestVisible = false }, x, y); }
        void DrawPad() { DrawScreen(); DrawGlow(); stepChip.Visibility = Link.On ? Visibility.Visible : Visibility.Hidden; stepT.Text = string.Format(L.T("vs_chip"), V.VolStep) + "  ▾"; foreach (var id in Pad.Ids) { shapes[id].Stroke = id == hover ? B("Green") : id == sel ? B("RedHi") : Brushes.Transparent; shapes[id].StrokeThickness = id == hover ? 4 : id == sel ? 3 : 2; shapes[id].ToolTip = L.T(id) + ": " + App.Describe(P.C(id).Short); } DrawFaces(); Chips(); if (EdIcon != null) EdIcon.Content = Tile(Cur.Empty ? "plus" : IconOf(Cur), ColOf(Cur.Empty ? "none" : Cur.Type), "", 38); }
        public void Select(string id) { stopRec?.Invoke(); sel = id; if (id == "kl" || id == "kr") { gest = "short"; G0.IsChecked = true; } DrawPad(); Editor(); }
        void Flash(string id, bool d)
        {
            if (!d) return; var s = shapes[id]; s.Stroke = B("Green"); s.StrokeThickness = 4; Image im; if (art.TryGetValue(id, out im)) ((TranslateTransform)im.RenderTransform).Y = 4; if (id[1] < 'a') ((TranslateTransform)faces[id].RenderTransform).Y = 4;
            var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(220) }; t.Tick += (o, e) => { t.Stop(); Image i2; if (art.TryGetValue(id, out i2)) ((TranslateTransform)i2.RenderTransform).Y = 0; ((TranslateTransform)faces[id].RenderTransform).Y = 0; DrawPad(); }; t.Start();
        }

        // ---------- Editor ----------
        Act Cur { get { return P.C(sel).Get(gest); } }
        void Store(string type, string val) { P.C(sel).Set(gest, new Act(type, val)); C.Save(); DrawPad(); }
        static readonly HashSet<string> Hints = new HashSet<string> { "disp_label_d", "spot_d", "text_hint", "fk_hint", "fk_hint12", "kb_audio_d", "kb_menu_d", "nohold", "runs_pad", "runs_pc", "runs_part" };
        TextBlock Cap(string k, double top = 14) { return new TextBlock { Uid = Hints.Contains(k) ? "hint" : "cap", Text = L.T(k), Style = (Style)FindResource("D"), Margin = new Thickness(0, top, 0, 5) }; }
        Button Btn(string k, Action a, bool prim = false) { var b = new Button { Content = L.T(k), Margin = new Thickness(0, 0, 8, 8) }; if (prim) b.Style = (Style)FindResource("Prim"); b.Click += (s, e) => a(); return b; }
        void Editor()
        {
            stopRec?.Invoke(); Ed.Children.Clear(); bool turn = sel == "kl" || sel == "kr";
            EdTitle.Text = L.T(sel) + "  ·  " + P.Name; EdIcon.Content = Tile(Cur.Empty ? "plus" : IconOf(Cur), ColOf(Cur.Empty ? "none" : Cur.Type), "", 38); GestBar.Visibility = turn ? Visibility.Collapsed : Visibility.Visible;
            if (Link.On && sel == "kp" && gest != "short")
            {
                bool au = gest == "hold"; Ed.Children.Add(KnobBox(au)); if (au ? V.KnobAudio : V.KnobMenu) { Ed.Children.Add(Cap(au ? "kb_audio_d" : "kb_menu_d", 8)); return; }
            }
            var a = Cur; Ed.Children.Add(Cap("what", 0));
            var ty = new ComboBox(); foreach (var t in Types) ty.Items.Add(L.T("t_" + t)); ty.SelectedIndex = Math.Max(0, Array.IndexOf(Types, FKey(a) > 0 ? "fkey" : a.Type)); Ed.Children.Add(ty);
            ty.SelectionChanged += (s, e) => { if (ty.SelectedIndex < 0) return; var t = Types[ty.SelectedIndex]; if (t == "fkey") Store("keys", "F13"); else Store(t, Values.ContainsKey(t) ? Values[t][0] : t == "appvol" ? "up|" : ""); Dispatcher.BeginInvoke((Action)Editor); };
            switch (a.Type)
            {
                case "keys": if (FKey(a) > 0) EdF(a); else EdKeys(a); break;
                case "text":
                    { Ed.Children.Add(Cap("t_text")); var x = new TextBox { Text = a.Value, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 130, VerticalContentAlignment = VerticalAlignment.Top }; x.TextChanged += (s, e) => Store("text", x.Text); Ed.Children.Add(x); Ed.Children.Add(Cap("text_hint", 8)); break; }
                case "open":
                    {
                        Ed.Children.Add(Cap("open_hint")); var x = new TextBox { Text = a.Value }; x.TextChanged += (s, e) => Store("open", x.Text); Ed.Children.Add(x);
                        var w = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
                        w.Children.Add(Btn("file", () => { var d = new Microsoft.Win32.OpenFileDialog { DereferenceLinks = false, InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms) }; if (d.ShowDialog(this) == true) x.Text = d.FileName; }));
                        w.Children.Add(Btn("folder", () => { using (var d = new WF.FolderBrowserDialog()) if (d.ShowDialog() == WF.DialogResult.OK) x.Text = d.SelectedPath; }));
                        Ed.Children.Add(w); break;
                    }
                case "appvol":
                    {
                        var v = (a.Value + "|").Split('|'); var ks = new[] { "up", "down", "mute" };
                        var c = new ComboBox { Margin = new Thickness(0, 14, 0, 0) }; foreach (var k in ks) c.Items.Add(L.T("av_" + k)); c.SelectedIndex = Math.Max(0, Array.IndexOf(ks, v[0])); Ed.Children.Add(c);
                        Ed.Children.Add(Cap("appvol_hint")); var x = new TextBox { Text = v[1] }; Ed.Children.Add(x);
                        Action st = () => Store("appvol", ks[c.SelectedIndex] + "|" + x.Text.Replace("|", "").Trim()); c.SelectionChanged += (s, e) => st(); x.TextChanged += (s, e) => st();
                        var pick = Btn("apps_add", () => { }); pick.Margin = new Thickness(0, 10, 0, 0); pick.HorizontalAlignment = HorizontalAlignment.Left; pick.Click += (s, e) => AppMenu(pick, n => x.Text = n, true); Ed.Children.Add(pick); break;
                    }
                case "media": case "mouse": case "system": case "led":
                    { var vs = Values[a.Type]; var c = new ComboBox { Margin = new Thickness(0, 14, 0, 0) }; foreach (var k in vs) c.Items.Add(L.T(k)); c.SelectedIndex = Math.Max(0, Array.IndexOf(vs, a.Value)); c.SelectionChanged += (s, e) => { if (c.SelectedIndex >= 0) { Store(a.Type, vs[c.SelectedIndex]); Dispatcher.BeginInvoke((Action)Editor); } }; Ed.Children.Add(c); if (a.Value == "spotify") Ed.Children.Add(Cap("spot_d", 8)); break; }
            }
            if (Link.On && gest == "short" && a.Type != "none")
            {
                Ed.Children.Add(Cap("disp_label")); var lb = new TextBox { Text = P.C(sel).Label, MaxLength = 14, ToolTip = L.T("disp_label_d") }; lb.TextChanged += (s, e) => { P.C(sel).Label = lb.Text; C.Save(); }; Ed.Children.Add(lb); Ed.Children.Add(Cap("disp_label_d", 5));
            }
            if (a.Type != "none")
            {
                var t = Btn("test", () => { }); t.HorizontalAlignment = HorizontalAlignment.Left; t.Margin = new Thickness(0, 18, 0, 0);
                t.Click += async (s, e) => { var act = Cur; t.IsEnabled = false; t.Content = L.T("test_in"); await Task.Delay(2000); App.Acts.Post(act); t.Content = L.T("test"); t.IsEnabled = true; }; Ed.Children.Add(t);
            }
            if (Link.On && a.Type != "none") { var enc = Link.Encode(a); bool pc = enc[0] == 5; var tb = Cap(!pc ? "runs_pad" : enc[1] != 0 ? "runs_part" : "runs_pc", 16); tb.Foreground = B(pc ? "Amber" : "Green"); Ed.Children.Add(tb); }
            if (C.Profiles.Count > 1)
            {
                Ed.Children.Add(Cap("only_here", 18)); var all = Btn("to_all", () => { var c = P.C(sel); var act = c.Get(gest); if (Dlg.Ask(string.Format(L.T("to_all_q"), L.T(sel) + ", " + L.T("g_" + (turn ? "turn" : gest)), App.Describe(act)), L.T("yes"), L.T("no")) != 0) return; foreach (var q in C.Profiles) { q.C(sel).Set(gest, new Act(act.Type, act.Value)); if (gest == "short") q.C(sel).Label = c.Label; } C.Save(); DrawPad(); }); all.HorizontalAlignment = HorizontalAlignment.Left; Ed.Children.Add(all);
            }
            if (!turn && !P.C(sel).Double.Empty) Ed.Children.Add(Cap("nohold", 16));
        }
        /// <summary>Nummer der F-Taste (1..24), wenn die Belegung genau eine F-Taste ist, sonst 0. Gespeichert wird sie als normale Taste.</summary>
        public static int FKey(Act a) { if (a == null || a.Type != "keys") return 0; var s = KeySeq.Parse(a.Value); return s.Count == 1 && s[0].Wait == 0 && s[0].Vk >= 0x70 && s[0].Vk <= 0x87 ? s[0].Vk - 0x6F : 0; }
        void EdF(Act a)
        {
            int m = KeySeq.Parse(a.Value)[0].Mods; Ed.Children.Add(Cap("fk_pick"));
            var c = new ComboBox { Name = "FBox" }; for (int i = 1; i <= 24; i++) c.Items.Add("F" + i + (i > 12 ? "   " + L.T("fk_secret") : "")); c.SelectedIndex = FKey(a) - 1; Ed.Children.Add(c);
            Action st = () => { Store("keys", KeySeq.Format(new[] { new KeyStep { Mods = m, Vk = 0x70 + c.SelectedIndex } })); };
            c.SelectionChanged += (s, e) => { if (c.SelectedIndex < 0) return; st(); Dispatcher.BeginInvoke((Action)Editor); };
            Ed.Children.Add(Cap("fk_mods")); var w = new WrapPanel(); var ns = new[] { L.T("k_ctrl"), L.T("k_shift"), "Alt", "Win" };
            for (int i = 0; i < 4; i++) { int bit = 1 << i; var x = new CheckBox { Content = ns[i], IsChecked = (m & bit) != 0, Margin = new Thickness(0, 4, 20, 4) }; x.Click += (s, e) => { m = x.IsChecked == true ? m | bit : m & ~bit; st(); }; w.Children.Add(x); }
            Ed.Children.Add(w); Ed.Children.Add(Cap(FKey(a) > 12 ? "fk_hint" : "fk_hint12", 8));
        }
        void EdKeys(Act a)
        {
            var steps = KeySeq.Parse(a.Value); Ed.Children.Add(Cap("t_keys"));
            var show = new TextBlock { FontSize = 17, FontWeight = FontWeights.SemiBold, Text = steps.Count == 0 ? "–" : KeySeq.Nice(a.Value) };
            var box = new Border { Background = B("Bg"), BorderBrush = B("Line"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(14), MinHeight = 54, Child = show }; Ed.Children.Add(box);
            Action save = () => { var v = KeySeq.Format(steps); Store("keys", v); show.Text = v == "" ? "–" : KeySeq.Nice(v); };
            var w = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) }; Button rec = null;
            rec = Btn("rec", () =>
            {
                if (stopRec != null) { stopRec(); return; }
                if (App.Hook == null || App.TestMode) return;
                bool fresh = true; bool was = App.Hook.Active; App.Hook.Start(); App.Hook.OnRecord = (m, vk) => Dispatcher.BeginInvoke((Action)(() => { if (fresh && !(steps.Count > 0 && steps.Last().Wait > 0)) steps.Clear(); fresh = false; steps.Add(new KeyStep { Mods = m, Vk = vk }); save(); }));
                App.Hook.Recording = true; rec.Content = L.T("rec_stop"); box.BorderBrush = B("RedHi"); if (steps.Count == 0 || steps.Last().Wait == 0) show.Text = L.T("rec_on");
                var idle = new DispatcherTimer { Interval = TimeSpan.FromSeconds(15) }; idle.Tick += (s, e) => stopRec?.Invoke(); idle.Start();
                stopRec = () => { stopRec = null; idle.Stop(); App.Hook.Recording = false; App.Hook.OnRecord = null; if (!was) App.UpdateHook(); rec.Content = L.T("rec"); box.BorderBrush = B("Line"); save(); };
            }, true);
            w.Children.Add(rec);
            w.Children.Add(Btn("add_wait", () => { stopRec?.Invoke(); var s = Dlg.Input(L.T("wait_q"), "500"); int ms; if (s != null && int.TryParse(s, out ms) && ms > 0) { steps.Add(new KeyStep { Wait = Math.Min(10000, ms) }); save(); } }));
            w.Children.Add(Btn("clear", () => { stopRec?.Invoke(); steps.Clear(); save(); })); Ed.Children.Add(w);
            Ed.Children.Add(Cap("presets", 6)); var pr = new ComboBox(); pr.Items.Add(L.T("pr_pick")); foreach (var p in Presets) pr.Items.Add(L.T(p[0]) + "  (" + KeySeq.Nice(p[1]) + ")"); pr.SelectedIndex = Array.FindIndex(Presets, p => p[1] == a.Value) + 1;
            pr.SelectionChanged += (s, e) => { if (pr.SelectedIndex > 0) { stopRec?.Invoke(); steps.Clear(); steps.AddRange(KeySeq.Parse(Presets[pr.SelectedIndex - 1][1])); save(); } }; Ed.Children.Add(pr);
        }
        void AppMenu(Button at, Action<string> pick, bool audio)
        {
            var m = new ContextMenu(); IEnumerable<string> names;
            if (audio) { try { names = Audio.List().Select(x => x.Item1); } catch { names = new string[0]; } }
            else names = Process.GetProcesses().Where(p => { try { return p.MainWindowHandle != IntPtr.Zero && p.MainWindowTitle != ""; } catch { return false; } }).Select(p => p.ProcessName);
            foreach (var n in names.Distinct().Where(n => n != Process.GetCurrentProcess().ProcessName).OrderBy(n => n)) { var i = new MenuItem { Header = new TextBlock { Text = n } }; i.Click += (s, e) => pick(n); m.Items.Add(i); }
            if (m.Items.Count == 0) m.Items.Add(new MenuItem { Header = "–", IsEnabled = false }); m.PlacementTarget = at; m.IsOpen = true;
        }

        // ---------- Speichern ----------
        string saveMsg; string saveCol = "Green"; DateTime saveTill;
        void SaveInfo()
        {
            string k, c; if (saveMsg != null && DateTime.UtcNow < saveTill) { k = saveMsg; c = saveCol; } else { saveMsg = null; bool wait = Link.On && Link.Pending; k = !Link.On ? "save_off" : wait ? "save_wait" : "save_all"; c = Link.On && !wait ? "Green" : "Amber"; }
            var t = L.T(k); if (SaveSt.Text != t) SaveSt.Text = t; SaveDot.Fill = B(c);
        }
        void SaveMsg(string k, string col, int sec) { saveMsg = k; saveCol = col; saveTill = DateTime.UtcNow.AddSeconds(sec); SaveInfo(); }
        void Save_Click(object s, RoutedEventArgs e)
        {
            stopRec?.Invoke(); App.SetActive(edit); SaveBtn.IsEnabled = false; SaveMsg("save_wait", "Amber", 15);
            Action<bool> done = ok => App.UI(() => { SaveBtn.IsEnabled = true; SaveMsg(ok ? "save_ok" : "save_bad", ok ? "Green" : "RedHi", ok ? 5 : 12); });
            if (!Link.SaveNow(edit, done)) { SaveBtn.IsEnabled = true; SaveMsg("save_off", "Amber", 6); }
        }

        // ---------- Ereignisse ----------
        void Nav(object s, RoutedEventArgs e) { if (P3 == null || PK == null || PG == null || PG.Content == null) return; stopRec?.Invoke(); FrameworkElement[] p = { P0, P1, P2, P3, PD, PL, PK, PG }; RadioButton[] n = { N0, N1, N2, N3, ND, NL, NK, NG }; for (int i = 0; i < 8; i++) p[i].Visibility = n[i] == s ? Visibility.Visible : Visibility.Collapsed; if (s == NK) KeysPage(); if (s == NG) DevPage(); }
        void Gest(object s, RoutedEventArgs e) { gest = s == G1 ? "double" : s == G2 ? "hold" : "short"; if (!busy) Editor(); }
        void Pause_Click(object s, RoutedEventArgs e) { App.TogglePause(); }
        void Prof_Changed(object s, SelectionChangedEventArgs e) { if (busy || Prof.SelectedIndex < 0) return; edit = Prof.SelectedIndex; App.SetActive(edit); }
        bool Full() { if (C.Profiles.Count < Link.MaxProfiles) return false; Dlg.Info(L.T("p_max")); return true; }
        void Add(Profile p) { C.Profiles.Add(p); edit = C.Profiles.Count - 1; App.SetActive(edit); }
        void P_New(object s, RoutedEventArgs e) { if (Full()) return; var n = Dlg.Input(L.T("p_name"), ""); if (n != null) { var p = Config.Standard(); p.Name = n; Add(p); } }
        void P_Copy(object s, RoutedEventArgs e) { if (Full()) return; var j = new System.Web.Script.Serialization.JavaScriptSerializer(); var p = j.Deserialize<Profile>(j.Serialize(P)); p.Name += " " + L.T("copy_suffix"); p.Apps = ""; Add(p); }
        void P_Ren(object s, RoutedEventArgs e) { var n = Dlg.Input(L.T("p_name"), P.Name); if (n != null) { P.Name = n; C.Save(); App.Notify(); } }
        void P_Del(object s, RoutedEventArgs e) { if (C.Profiles.Count < 2) { Dlg.Info(L.T("p_last")); return; } if (Dlg.Ask(string.Format(L.T("p_del_q"), P.Name), L.T("yes"), L.T("no")) != 0) return; C.Profiles.RemoveAt(edit); edit = Math.Max(0, edit - 1); App.SetActive(edit); }
        void Apps_Changed(object s, TextChangedEventArgs e) { if (!busy) { P.Apps = Apps.Text; C.Save(); } }
        void AppPick_Click(object s, RoutedEventArgs e) { AppMenu(AppPick, n => { if (!Config.Split(Apps.Text).Contains(n)) Apps.Text = Apps.Text.Trim() == "" ? n : Apps.Text.TrimEnd(',', ' ') + ", " + n; }, false); }
        void Lang_Changed(object s, SelectionChangedEventArgs e) { if (busy || LangBox.SelectedIndex < 0) return; C.Lang = L.Cur = L.Codes[LangBox.SelectedIndex]; C.Save(); App.Notify(); }
        void Set_Click(object s, RoutedEventArgs e) { if (busy) return; if (s == CAuto) App.AutoStart = CAuto.IsChecked == true; C.Osd = COsd.IsChecked == true; C.AutoSwitch = CSwitch.IsChecked == true; C.SwapKnob = App.Hook.Swap = CSwap.IsChecked == true; C.GamePause = CGame.IsChecked == true; C.Save(); App.Poll(); }
        void Games_Changed(object s, TextChangedEventArgs e) { if (!busy) { C.Games = Games.Text; C.Save(); } }
        void Time_Changed(object s, RoutedPropertyChangedEventArgs<double> e) { if (busy) return; C.DoubleMs = (int)Dbl.Value; C.HoldMs = (int)Hld.Value; Times(); C.Save(); }
        void Setup_Click(object s, RoutedEventArgs e)
        {
            var err = Pad.Write(Pad.TriggerPackets()); if (err != null) { Dlg.Info(err); return; }
            if (App.UserPause) App.TogglePause(); C.Save(); new SetupWizard { Owner = this }.ShowDialog();
        }
        void Direct_Click(object s, RoutedEventArgs e)
        {
            var ok = new List<byte[]>(); var bad = new List<string>();
            foreach (var id in Pad.Ids) { var hw = C.SwapKnob ? (id == "kl" ? "kr" : id == "kr" ? "kl" : id) : id; var a = P.C(id).Short; var p = Pad.Direct(hw, a); if (p == null) { bad.Add(L.T(id) + " (" + App.Describe(a) + ")"); p = Pad.KeyPacket(Pad.Slot(hw), 0, 0); } ok.Add(p); }
            if (bad.Count > 0 && Dlg.Ask(L.T("direct_bad") + "\n\n• " + string.Join("\n• ", bad) + "\n\n" + L.T("direct_go"), L.T("yes"), L.T("no")) != 0) return;
            Done(Pad.Write(ok), "direct_ok");
        }
        void Factory_Click(object s, RoutedEventArgs e) { Done(Pad.Write(Pad.FactoryPackets()), "factory_ok"); }
        void Done(string err, string okKey) { if (err == null) { C.PadReady = false; C.Save(); App.Notify(); } Dlg.Info(err ?? L.T(okKey)); }
        void Export_Click(object s, RoutedEventArgs e) { var d = new Microsoft.Win32.SaveFileDialog { FileName = "Pad-Studio-Sicherung.json", Filter = "JSON|*.json" }; if (d.ShowDialog(this) == true) { File.WriteAllText(d.FileName, C.ToJson(), Encoding.UTF8); Dlg.Info(L.T("exp_ok")); } }
        void Import_Click(object s, RoutedEventArgs e)
        {
            var d = new Microsoft.Win32.OpenFileDialog { Filter = "JSON|*.json" }; if (d.ShowDialog(this) != true) return;
            Config n; try { n = Config.FromJson(File.ReadAllText(d.FileName, Encoding.UTF8)); } catch { Dlg.Info(L.T("imp_bad")); return; }
            n.PadReady = C.PadReady; n.FwSeen = C.FwSeen; Use(n); Dlg.Info(L.T("imp_ok"));
        }
        void Reset_Click(object s, RoutedEventArgs e) { if (Dlg.Ask(L.T("s_reset_q"), L.T("yes"), L.T("no")) != 0) return; var n = Config.Default(); n.Lang = C.Lang; n.PadReady = C.PadReady; n.FwSeen = C.FwSeen; Use(n); C.Save(); }
        void Use(Config n) { App.Cfg = n; L.Cur = n.Lang; App.Hook.Swap = n.SwapKnob; edit = n.Active; App.SetActive(n.Active); App.Poll(); }
    }
}
