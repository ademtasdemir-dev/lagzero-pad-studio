using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WF = System.Windows.Forms;

namespace PadStudio
{
    /// <summary>Seiten „Display“, „LEDs“ und die Firmware-Karte.</summary>
    public partial class MainWindow
    {
        readonly Dictionary<int, BitmapSource> thumbs = new Dictionary<int, BitmapSource>(); readonly Dictionary<int, string> thumbNames = new Dictionary<int, string>();
        int imgSel; bool loading, moving; string upText; static int loadGen;
        Dev V { get { return C.Dev; } }
        Style St(string k) { return (Style)FindResource(k); }
        TextBlock Head(string k, double size = 19) { return new TextBlock { Text = L.T(k), Style = St("H"), FontSize = size, Margin = new Thickness(0, 0, 0, size > 20 ? 14 : 4) }; }
        Border Card(params UIElement[] c) { var p = new StackPanel(); foreach (var x in c) if (x != null) p.Children.Add(x); return new Border { Style = St("Card"), Margin = new Thickness(0, 0, 0, 12), Child = p }; }
        TextBlock Sub(string k) { return new TextBlock { Text = L.T(k), Style = St("D"), Margin = new Thickness(0, 0, 0, 12) }; }
        ComboBox Pick(IEnumerable<string> items, int sel, Action<int> set, double w = 220) { var c = new ComboBox { Width = w, HorizontalAlignment = HorizontalAlignment.Left }; foreach (var i in items) c.Items.Add(i); c.SelectedIndex = sel; c.SelectionChanged += (s, e) => { if (c.SelectedIndex >= 0) set(c.SelectedIndex); }; return c; }
        FrameworkElement Slide(string k, int min, int max, int v, string unit, Action<int> set)
        {
            var t = new TextBlock { Text = v + unit }; var d = new DockPanel(); DockPanel.SetDock(t, Dock.Right); d.Children.Add(t); d.Children.Add(new TextBlock { Text = L.T(k) });
            var s = new Slider { Minimum = min, Maximum = max, Value = v, TickFrequency = 1, IsSnapToTickEnabled = true, LargeChange = Math.Max(1, (max - min) / 10), Margin = new Thickness(0, 8, 0, 0) }; s.ValueChanged += (o, e) => { t.Text = (int)s.Value + unit; set((int)s.Value); };
            return new StackPanel { Children = { d, s }, Margin = new Thickness(0, 0, 0, 14) };
        }
        FrameworkElement Field(string k, UIElement e) { return new StackPanel { Margin = new Thickness(0, 0, 24, 14), Children = { new TextBlock { Text = L.T(k), Style = St("D"), Margin = new Thickness(0, 0, 0, 5) }, e } }; }
        CheckBox Check(string k, bool v, Action<bool> set) { var c = new CheckBox { Content = L.T(k), IsChecked = v }; c.Click += (s, e) => set(c.IsChecked == true); return c; }
        bool NeedPad(StackPanel p, string title)
        {
            p.Children.Clear(); p.Children.Add(Head(title, 24)); if (Link.On) return false;
            bool none = App.PadState == Pad.State.Missing || App.PadState == Pad.State.Own; var t = new TextBlock { Text = L.T(none ? "need_pad" : "need_fw"), FontSize = 16 }; var b = none ? null : Btn("to_pad", () => N1.IsChecked = true, true); if (b != null) { b.HorizontalAlignment = HorizontalAlignment.Left; b.Margin = new Thickness(0, 14, 0, 0); }
            p.Children.Add(Card(t, b)); return true;
        }
        static Color Col(string s) { var c = Dev.Rgb(s); return Color.FromRgb(c[0], c[1], c[2]); }
        static string Hex(Color c) { return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2"); }
        Border Swatch(string col, double w, double h, Action<string> set, bool pick)
        {
            var b = new Border { Width = w, Height = h, CornerRadius = new CornerRadius(8), Background = new SolidColorBrush(Col(col)), BorderBrush = B("Line"), BorderThickness = new Thickness(2), Cursor = Cursors.Hand, Margin = new Thickness(0, 0, 8, 8), Focusable = true };
            b.MouseEnter += (s, e) => b.BorderBrush = Brushes.White; b.MouseLeave += (s, e) => b.BorderBrush = B("Line");
            b.MouseLeftButtonUp += (s, e) => { if (!pick) { set(col); return; } using (var d = new WF.ColorDialog { FullOpen = true, Color = System.Drawing.Color.FromArgb(Col(col).R, Col(col).G, Col(col).B) }) if (d.ShowDialog() == WF.DialogResult.OK) set("#" + d.Color.R.ToString("X2") + d.Color.G.ToString("X2") + d.Color.B.ToString("X2")); };
            return b;
        }

        // ---------- Display ----------
        void DispPage()
        {
            if (NeedPad(Disp, "nav_disp")) return;
            var row = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) }; row.Children.Add(Pick(Enumerable.Range(0, 6).Select(i => L.T("d_i" + i)), V.IdleMode, i => { V.IdleMode = i; C.Save(); App.MusicState(); DispPage(); })); ((FrameworkElement)row.Children[0]).Margin = new Thickness(0, 22, 24, 14);
            if (V.IdleMode != 0) { var t = new[] { 5, 15, 30, 60, 120, 300, 600, 1800 }; int k = Array.FindIndex(t, x => x >= V.IdleSec); row.Children.Add(Field("d_after", Pick(t.Select(x => x < 60 ? x + " " + L.T("sec") : x / 60 + " " + L.T("min")), k < 0 ? 7 : k, i => { V.IdleSec = t[i]; C.Save(); }, 170))); }
            if (V.IdleMode == 5) row.Children.Add(new TextBlock { Text = L.T("vis_d"), Style = St("D"), MaxWidth = 520, VerticalAlignment = VerticalAlignment.Center });
            if (V.IdleMode == 2) { var t = new[] { 2, 3, 5, 8, 15, 30, 60 }; int k = Array.FindIndex(t, x => x >= V.SlideSec); row.Children.Add(Field("d_slide", Pick(t.Select(x => x + " " + L.T("sec")), k < 0 ? 6 : k, i => { V.SlideSec = t[i]; C.Save(); }, 170))); }
            Disp.Children.Add(Card(Head("d_idle"), row, Slide("d_bright", 5, 100, V.DispBright, " %", v => { V.DispBright = v; C.Save(); }), Check("d_vol", V.ShowVolume, v => { V.ShowVolume = v; C.Save(); })));
            // Uhr und Sensoren, Musik
            if (V.IdleMode == 4 || C.Profiles.Any(p => p.Image == Link.ClockImg)) Disp.Children.Add(ClockCard());
            if (V.IdleMode == 5 || C.Profiles.Any(p => p.Image == Link.Vis)) Disp.Children.Add(Card(Head("v_title"), Sub("v_d"), Choice(new[] { "v_0", "v_1", "v_2" }, V.VisStyle, i => { V.VisStyle = i; C.Save(); DispPage(); })));
            // Bilder
            var g = new WrapPanel(); for (int i = 0; i < Link.Images; i++) g.Children.Add(Tile(i));
            bool has = thumbs.ContainsKey(imgSel); var a = new WrapPanel { Margin = new Thickness(0, 10, 0, 0) };
            a.Children.Add(Btn("img_pick", PickImage, true)); a.Children.Add(Btn("mk_btn", MakeImage));
            if (has) { a.Children.Add(Btn("img_show", () => Do(() => Link.ShowImage(imgSel)))); a.Children.Add(Btn("img_idle", () => { V.IdleMode = 1; V.IdleImage = imgSel; C.Save(); DispPage(); })); a.Children.Add(Btn("img_boot", () => { V.BootImage = imgSel; C.Save(); DispPage(); })); a.Children.Add(Btn("img_del", () => { if (Dlg.Ask(L.T("img_delq"), L.T("yes"), L.T("no")) == 0) Do(() => Link.DelImage(imgSel)); })); }
            if (moving) a.IsEnabled = false;
            Disp.Children.Add(Card(Head("d_imgs"), Sub("d_imgs_d"), g, a, upText != null || loading ? new TextBlock { Text = upText ?? L.T("img_load"), Foreground = B("Amber"), Margin = new Thickness(0, 4, 0, 0) } : null));
            // Profile
            var ps = new StackPanel();
            for (int i = 0; i < C.Profiles.Count; i++)
            {
                int k = i; var p = C.Profiles[i]; var d = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
                d.Children.Add(Swatch(string.IsNullOrEmpty(p.Color) ? Link.Palette[k % 8] : p.Color, 38, 38, c => { p.Color = c; C.Save(); DispPage(); }, true)); ((FrameworkElement)d.Children[0]).Margin = new Thickness(0, 0, 10, 0);
                var nm = new TextBox { Text = p.Name, MaxLength = 20, Width = 260 }; nm.TextChanged += (s, e) => { if (nm.Text.Trim() == "") return; p.Name = nm.Text.Trim(); C.Save(); }; nm.LostFocus += (s, e) => App.Notify(); d.Children.Add(nm);
                var im = new List<int>(); for (int j = 0; j < Link.Images; j++) if (thumbs.ContainsKey(j) && Link.Kind[j] != 2 || p.Image == j + 1) im.Add(j); var pk = Pick(new[] { L.T("d_noimg"), L.T("d_i5"), L.T("d_clock") }.Concat(im.Select(j => (j + 1) + "  " + (thumbNames.ContainsKey(j) ? thumbNames[j] : ""))), p.Image == 0 ? 0 : p.Image == Link.Vis ? 1 : p.Image == Link.ClockImg ? 2 : im.IndexOf(p.Image - 1) + 3, j => { p.Image = j == 0 ? 0 : j == 1 ? Link.Vis : j == 2 ? Link.ClockImg : im[j - 3] + 1; C.Save(); App.MusicState(); Dispatcher.BeginInvoke((Action)DispPage); }, 260); pk.Margin = new Thickness(10, 0, 0, 0); d.Children.Add(pk); ps.Children.Add(d);
            }
            Disp.Children.Add(Card(Head("d_prof"), Sub("d_prof_d"), ps));
        }
        FrameworkElement Tile(int i)
        {
            BitmapSource b; bool has = thumbs.TryGetValue(i, out b); var g = new Grid { Width = 160, Height = 80, Background = Brushes.Black };
            if (has) g.Children.Add(new Image { Source = b, Width = 160, Height = 80 }); else g.Children.Add(new TextBlock { Text = (Link.ImageMask >> i & 1) != 0 ? "…" : L.T("d_empty"), Style = St("D"), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center });
            var tags = new List<string>(); if (has && V.IdleMode == 1 && V.IdleImage == i) tags.Add(L.T("img_isidle")); if (has && V.BootImage == i) tags.Add(L.T("img_isboot"));
            if (tags.Count > 0) g.Children.Add(new Border { Background = B("Red"), CornerRadius = new CornerRadius(4), Padding = new Thickness(6, 1, 6, 2), Margin = new Thickness(5), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Child = new TextBlock { Text = string.Join(" · ", tags), FontSize = 11, FontWeight = FontWeights.SemiBold } });
            if (Link.Kind[i] == 1 && has) g.Children.Add(new Border { Background = B("Panel2"), CornerRadius = new CornerRadius(4), Padding = new Thickness(6, 1, 6, 2), Margin = new Thickness(5), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom, Child = new TextBlock { Text = "GIF", FontSize = 11, FontWeight = FontWeights.SemiBold } });
            if (Link.Kind[i] == 2) { g.Children.Clear(); has = false; g.Children.Add(new TextBlock { Text = string.Format(L.T("gif_part"), Link.Root[i] + 1), Style = St("D"), TextAlignment = TextAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }); }
            var box = new Border { BorderBrush = B(i == imgSel ? "RedHi" : "Line"), BorderThickness = new Thickness(i == imgSel ? 3 : 1), Padding = new Thickness(i == imgSel ? 0 : 2), CornerRadius = new CornerRadius(4), Child = g };
            var s = new StackPanel { Margin = new Thickness(0, 0, 12, 10), Cursor = Cursors.Hand, Background = Brushes.Transparent, Children = { box, new TextBlock { Text = (i + 1) + (thumbNames.ContainsKey(i) && has ? "  " + thumbNames[i] : ""), Style = St("D"), Width = 164, TextWrapping = TextWrapping.NoWrap, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(2, 4, 0, 0) } } };
            s.MouseLeftButtonUp += (o, e) => { imgSel = Link.Root[i]; DispPage(); }; return s;
        }
        public void TestThumb(int i, BitmapSource b, string n) { thumbs[i] = b; thumbNames[i] = n; }
        void Do(Action a) { Task.Run(() => { try { a(); } catch (Exception e) { App.UI(() => Dlg.Info(L.T("failed") + " " + (e.InnerException ?? e).Message)); } }); }
        public void LoadThumbs()
        {
            int gen = ++loadGen; loading = true; int mask = Link.ImageMask; foreach (var k in thumbs.Keys.Where(k => (mask >> k & 1) == 0).ToList()) thumbs.Remove(k); DispPage();
            Task.Run(() =>
            {
                try { for (int i = 0; i < Link.Images && gen == loadGen; i++) if ((mask >> i & 1) != 0) { string n; var d = Link.GetImage(i, out n); if (d == null) continue; BitmapSource b; if (Link.Kind[i] == 1) { byte[] pl; List<int> pm; var fr = Anim.Unpack(Link.GetAnim(i), out pl, out pm); if (fr.Count == 0) continue; b = Anim.Show(fr[fr.Count * 2 / 3], pl); } else b = Link.Kind[i] == 2 ? BitmapSource.Create(1, 1, 96, 96, PixelFormats.Bgr32, null, new byte[4], 4) : ImageDlg.From565(d); if (!b.IsFrozen) b.Freeze(); int k = i; App.UI(() => { thumbs[k] = b; thumbNames[k] = n; }); } if (gen == loadGen && Link.On && mask == Link.ImageMask) Link.PruneCache(); } catch (Exception e) { Log.Write("Bilder: " + e.Message); }
                App.UI(() => { if (gen != loadGen) return; loading = false; DispPage(); });
            });
        }
        void PickImage()
        {
            if (thumbs.ContainsKey(imgSel) && Dlg.Ask(L.T("img_over"), L.T("yes"), L.T("no")) != 0) return;
            var d = new Microsoft.Win32.OpenFileDialog { Filter = "Bilder|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.webp;*.tif;*.ico|*.*|*.*", InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures) }; if (d.ShowDialog(this) != true) return;
            if (d.FileName.EndsWith(".gif", StringComparison.OrdinalIgnoreCase)) { Anim.Source gs = null; try { gs = Anim.LoadGif(d.FileName); } catch { Dlg.Info(L.T("img_bad")); return; } if (gs != null) { if (!AnimOk()) return; var gd = new GifDlg(gs, System.IO.Path.GetFileNameWithoutExtension(d.FileName), Link.FreeFor(imgSel).Count) { Owner = this }; if (gd.ShowDialog() == true && gd.Result != null) Upload(imgSel, gd.Result, gd.ImageName, true); return; } }
            BitmapSource b; try { b = ImageDlg.Load(d.FileName); } catch { Dlg.Info(L.T("img_bad")); return; }
            var w = new ImageDlg(b, System.IO.Path.GetFileNameWithoutExtension(d.FileName)) { Owner = this }; if (w.ShowDialog() == true) Upload(imgSel, w.Result, w.ImageName);
        }
        bool AnimOk() { if (Link.Fw >= new Version(1, 5)) return true; Dlg.Info(L.T("gif_fw")); return false; }
        void MakeImage()
        {
            if (!AnimOk() || thumbs.ContainsKey(imgSel) && Dlg.Ask(L.T("img_over"), L.T("yes"), L.T("no")) != 0) return; var c = Dev.Rgb(P.Color);
            var d = new MakeDlg(Link.FreeFor(imgSel).Count, P.Name, Color.FromRgb(c[0], c[1], c[2])) { Owner = this }; if (d.ShowDialog() == true && d.Result != null) Upload(imgSel, d.Result, d.ImageName, true);
        }
        FrameworkElement Choice(string[] keys, int sel, Action<int> set) { var w = new WrapPanel { Margin = new Thickness(0, 4, 0, 0) }; for (int i = 0; i < keys.Length; i++) { int k = i; var b = Btn(keys[i], () => set(k), i == sel); w.Children.Add(b); } return w; }
        internal FrameworkElement ClockCard()
        {
            var im = new Image { Width = 320, Height = 160, Stretch = Stretch.Fill }; RenderOptions.SetBitmapScalingMode(im, BitmapScalingMode.NearestNeighbor); int pg = 0; var hw = Live.Demo;
            Action show = () => { var on = Live.Pages.Where(p => (V.ClockPages & p) != 0).DefaultIfEmpty(1).ToArray(); var pal = Live.MakePalette(V.ClockStyle); im.Source = Anim.Show(new Anim.Mapper(pal, 7, 0).Map(Live.Draw(V.ClockStyle, on[pg++ % on.Length], DateTime.Now, hw, V.ClockSeconds)), pal); };
            show(); var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(2) }; t.Tick += (s, e) => { if (!im.IsVisible) { t.Stop(); return; } show(); }; im.IsVisibleChanged += (s, e) => { if (im.IsVisible && !App.TestMode) t.Start(); }; im.Unloaded += (s, e) => t.Stop();
            var g = new Grid(); g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); g.ColumnDefinitions.Add(new ColumnDefinition()); g.Children.Add(new Border { BorderBrush = B("Line"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), Padding = new Thickness(3), Background = Brushes.Black, Child = im, VerticalAlignment = VerticalAlignment.Top });
            var p2 = new StackPanel { Margin = new Thickness(24, 0, 0, 0) }; Grid.SetColumn(p2, 1); g.Children.Add(p2); p2.Children.Add(Choice(new[] { "c_s0", "c_s1", "c_s2" }, V.ClockStyle, i => { V.ClockStyle = i; C.Save(); DispPage(); }));
            var w = new WrapPanel(); foreach (var q in Live.Pages) { int k = q; var c = Check("c_p" + k, (V.ClockPages & k) != 0, v => { V.ClockPages = v ? V.ClockPages | k : V.ClockPages & ~k; if (V.ClockPages == 0) V.ClockPages = 1; C.Save(); DispPage(); }); ((FrameworkElement)c).Margin = new Thickness(0, 4, 22, 4); w.Children.Add(c); } p2.Children.Add(w);
            p2.Children.Add(Slide("c_sec", 3, 30, V.ClockSec, " s", v => { V.ClockSec = v; C.Save(); })); p2.Children.Add(Check("c_seconds", V.ClockSeconds, v => { V.ClockSeconds = v; C.Save(); DispPage(); }));
            bool hi = App.TestMode || Hw.ReadHwInfo() != null; var n = new TextBlock { Text = L.T(hi ? "hw_ok" : "hw_no"), Style = St("D"), Foreground = B(hi ? "Green" : "Amber"), Margin = new Thickness(0, 12, 0, 0) }; return Card(Head("c_title"), Sub("c_d"), g, n);
        }

        // ---------- Geräte ----------
        /// <summary>Geräteliste aus geraete.txt: „# Gruppe | Stand | Seite“, darunter „Name | Ausstattung | Seite | USB-Nummern“.</summary>
        internal class DevRow { public string Group, State, Name, Spec, Url, Ids, Price = ""; }
        internal static readonly List<DevRow> DevAll = LoadDevs(); internal static List<string> TestIds;
        static List<DevRow> LoadDevs()
        {
            var r = new List<DevRow>(); string gr = "", st = "";
            using (var s = new StreamReader(Application.GetResourceStream(new Uri("pack://application:,,,/geraete.txt")).Stream, System.Text.Encoding.UTF8))
                for (string z; (z = s.ReadLine()) != null;)
                {
                    if (z.Trim() == "") continue; bool h = z.StartsWith("# "); var t = (h ? z.Substring(2) : z).Split('|').Select(x => x.Trim()).ToArray();
                    if (h) { gr = t[0]; st = t[1]; } else r.Add(new DevRow { Group = gr, State = st, Name = t[0], Spec = t[1], Url = t[2], Ids = t.Length > 3 ? t[3] : "", Price = t.Length > 4 ? t[4] : "" });
                }
            return r;
        }
        internal static string DevSpec(string s)
        {
            var r = new List<string>();
            foreach (var x in s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var m = System.Text.RegularExpressions.Regex.Match(x, "^([0-9][0-9d/]*?)?([a-z]+)$"); if (!m.Success) continue; var n = m.Groups[1].Value.Replace("d", ""); var k = m.Groups[2].Value;
                r.Add(n == "" ? L.T("ds_" + k) : n + " " + L.T("ds_" + k + (n == "1" ? "1" : "n")));
            }
            return string.Join(", ", r);
        }
        static bool Has(string want, List<string> ids) { return want != "" && want.Split(',').Any(ids.Contains); }
        static List<string> UsbIds() { var r = new List<string>(); try { foreach (var bus in new[] { "HID", "USB" }) using (var k = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\" + (bus == "HID" ? "HidUsb" : "usbccgp") + @"\Enum")) if (k != null) foreach (var n in k.GetValueNames()) { var m = System.Text.RegularExpressions.Regex.Match(k.GetValue(n) as string ?? "", "VID_([0-9A-F]{4})&PID_([0-9A-F]{4})", System.Text.RegularExpressions.RegexOptions.IgnoreCase); if (m.Success) r.Add((m.Groups[1].Value + ":" + m.Groups[2].Value).ToUpperInvariant()); } } catch (Exception e) { Log.Write("Geräte: " + e.Message); } return r.Distinct().ToList(); }
        static void Open(string url) { try { System.Diagnostics.Process.Start(url); } catch (Exception e) { Log.Write("Link: " + e.Message); } }
        Border Badge(string st) { return new Border { Background = B(st == "ok" ? "Green" : st == "part" ? "Amber" : "Panel2"), CornerRadius = new CornerRadius(12), Padding = new Thickness(12, 4, 12, 5), MinWidth = 130, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right, Child = new TextBlock { Text = L.T("dv_" + st), FontSize = 13, FontWeight = FontWeights.SemiBold, TextAlignment = TextAlignment.Center, Foreground = st == "ok" || st == "part" ? Brushes.Black : B("Fg") } }; }
        FrameworkElement DevLine(string name, string text, string url, string key, bool here, bool first, string badge = null, string spec = null, string price = null)
        {
            var g = new DockPanel(); FrameworkElement right;
            if (badge != null) right = Badge(badge);
            else if (url == "") right = new TextBlock { Text = L.T("dv_nolink"), Style = St("D"), VerticalAlignment = VerticalAlignment.Center };
            else { var b = new Button { Content = L.T(key), ToolTip = url, VerticalAlignment = VerticalAlignment.Center }; b.Click += (s, e) => Open(url); right = b; }
            DockPanel.SetDock(right, Dock.Right); g.Children.Add(right); if (!string.IsNullOrEmpty(price)) { var pt = new TextBlock { Text = Money(price), FontSize = 16, FontWeight = FontWeights.SemiBold, Foreground = B("Green"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 18, 0), TextWrapping = TextWrapping.NoWrap }; DockPanel.SetDock(pt, Dock.Right); g.Children.Add(pt); }
            if (spec != null) g.Children.Add(At(Mini(spec, 104, 62), 0, 0, 18, 0));
            var t = new StackPanel { Margin = new Thickness(0, 0, 20, 0), VerticalAlignment = VerticalAlignment.Center }; var hd = new WrapPanel(); hd.Children.Add(new TextBlock { Text = name, FontSize = 16, FontWeight = FontWeights.SemiBold }); if (here) hd.Children.Add(new TextBlock { Text = "●  " + L.T("dv_here"), Foreground = B("Green"), Margin = new Thickness(14, 2, 0, 0) }); t.Children.Add(hd);
            if (text != "") t.Children.Add(new TextBlock { Text = text, Style = St("D"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) }); g.Children.Add(t);
            return new Border { BorderBrush = B("Line"), BorderThickness = new Thickness(0, first ? 0 : 1, 0, 0), Padding = new Thickness(0, 10, 0, 10), Child = g };
        }
        static string LinkKey(DevRow d) { return DevAll.Count(x => x.Url == d.Url) > 1 || new Uri(d.Url + "x").AbsolutePath == "/x" ? "dv_site" : "dv_page"; }
        internal TextBox DevFind; internal StackPanel DevOut;
        void DevFill(List<string> ids)
        {
            DevOut.Children.Clear(); var q = DevFind.Text.Trim();
            foreach (var gr in DevAll.Where(d => q == "" || (d.Group + " " + d.Name + " " + DevSpec(d.Spec)).IndexOf(q, StringComparison.CurrentCultureIgnoreCase) >= 0).GroupBy(d => d.Group))
            {
                var h = new DockPanel { Margin = new Thickness(0, 22, 0, 4) }; var bd = Badge(gr.First().State); DockPanel.SetDock(bd, Dock.Right); h.Children.Add(bd); h.Children.Add(new TextBlock { Text = gr.Key, FontSize = 19, FontWeight = FontWeights.Bold, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center }); DevOut.Children.Add(h);
                foreach (var d in gr) DevOut.Children.Add(DevLine(d.Name, DevSpec(d.Spec), d.Url, d.Url == "" ? "" : LinkKey(d), Has(d.Ids, ids), false, null, d.Spec, d.Price));
            }
            if (DevOut.Children.Count == 0) DevOut.Children.Add(new TextBlock { Text = L.T("dv_none"), Style = St("D"), Margin = new Thickness(0, 12, 0, 0) });
        }
        void Upload(int slot, byte[] px, string name, bool anim = false)
        {
            moving = true; upText = L.T("img_up"); DispPage();
            Task.Run(() =>
            {
                Exception err = null; int last = -10; Action<int, byte[], string, Action<int>> put = Link.PutImage; if (anim) put = Link.PutAnim; try { put(slot, px, name, p => { if (p - last < 9 && p < 100) return; last = p; App.UI(() => { upText = L.T("img_up") + " " + p + " %"; DispPage(); }); }); } catch (Exception e) { err = e; }
                App.UI(() => { moving = false; upText = null; DispPage(); if (err != null) Dlg.Info(L.T("failed") + " " + (err.InnerException ?? err).Message); });
            });
        }

        // ---------- Kürzel ----------
        CheckBox KnobBox(bool audio)
        {
            var c = new CheckBox { Content = L.T(audio ? "kb_audio" : "kb_menu"), IsChecked = audio ? V.KnobAudio : V.KnobMenu, Margin = new Thickness(0, 0, 0, 8) };
            c.Click += (s, e) => { if (audio) V.KnobAudio = c.IsChecked == true; else V.KnobMenu = c.IsChecked == true; C.Save(); Dispatcher.BeginInvoke((Action)(() => { Editor(); KeysPage(); })); }; return c;
        }
        void KeysPage()
        {
            if (PK.Visibility != Visibility.Visible) { Keys.Children.Clear(); return; }
            Keys.Children.Clear(); Keys.Children.Add(Head("nav_keys", 24));
            foreach (var x in new[] { "tasten", "profilmenue", "audio", "rettung" })
            {
                var g = new Grid(); g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(330) }); g.ColumnDefinitions.Add(new ColumnDefinition());
                var im = new Border { CornerRadius = new CornerRadius(10), Height = 310, Background = new ImageBrush(new BitmapImage(new Uri("pack://application:,,,/docs/" + x + ".jpg"))) { Stretch = Stretch.UniformToFill } }; g.Children.Add(im);
                var p = new StackPanel { Margin = new Thickness(24, 6, 0, 0) }; Grid.SetColumn(p, 1); g.Children.Add(p); p.Children.Add(Head("sc_" + x)); p.Children.Add(new TextBlock { Text = L.T("sc_" + x + "_d"), FontSize = 15, LineHeight = 25, Margin = new Thickness(0, 4, 0, 12) });
                if (Link.On && (x == "audio" || x == "profilmenue")) p.Children.Add(KnobBox(x == "audio")); Keys.Children.Add(Card(g));
            }
            // Übersicht: was liegt wo?
            var ids = new[] { "k1", "k2", "k3", "kp", "kl", "kr" }; var t = new Grid(); for (int c = 0; c < 7; c++) t.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(c == 0 ? 1.1 : 1, GridUnitType.Star) });
            Action<int, int, UIElement> put = (r, c, u) => { while (t.RowDefinitions.Count <= r) t.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); var b = new Border { BorderBrush = B("Line"), BorderThickness = new Thickness(0, r == 0 ? 0 : 1, 0, 0), Padding = new Thickness(0, 8, 10, 8), Child = u }; Grid.SetRow(b, r); Grid.SetColumn(b, c); t.Children.Add(b); };
            for (int c = 0; c < 6; c++) put(0, c + 1, new TextBlock { Text = L.T(ids[c]), Style = St("D") });
            for (int r = 0; r < C.Profiles.Count; r++)
            {
                var q = C.Profiles[r]; put(r + 1, 0, new TextBlock { Text = (r + 1) + "  " + q.Name, FontWeight = FontWeights.SemiBold });
                for (int c = 0; c < 6; c++)
                {
                    var k = q.C(ids[c]); var l = new List<string> { App.Describe(k.Short) }; bool kp = ids[c] == "kp" && Link.On, turn = ids[c] == "kl" || ids[c] == "kr";
                    if (!turn && !k.Double.Empty && !(kp && V.KnobMenu)) l.Add(L.T("g_double") + ": " + App.Describe(k.Double)); if (!turn && !k.Hold.Empty && !(kp && V.KnobAudio)) l.Add(L.T("g_hold") + ": " + App.Describe(k.Hold));
                    var s = new StackPanel(); for (int i = 0; i < l.Count; i++) s.Children.Add(i == 0 ? new TextBlock { Text = l[0] } : new TextBlock { Text = l[i], Style = St("D"), FontSize = 12, Margin = new Thickness(0, 3, 0, 0) }); put(r + 1, c + 1, s);
                }
            }
            Keys.Children.Add(Card(Head("sc_all"), Sub("sc_all_d"), t));
        }

        // ---------- LEDs ----------
        void LedPage()
        {
            if (NeedPad(Leds, "nav_led")) return;
            var m = new WrapPanel { Margin = new Thickness(0, 8, 0, 6) };
            for (int i = 0; i < 7; i++) { int k = i; m.Children.Add(Btn("l_m" + i, () => { V.LedMode = k; if (V.LedBright == 0) V.LedBright = 100; C.Save(); App.Notify(); }, i == V.LedMode)); }
            Leds.Children.Add(Card(Head("l_mode"), m, V.LedMode == 6 ? Sub("l_music") : null, Slide("d_bright", 0, 100, V.LedBright, " %", v => { V.LedBright = v; C.Save(); }), V.LedMode > 0 && V.LedMode < 5 ? Slide("l_speed", 1, 10, V.LedSpeed, "", v => { V.LedSpeed = v; C.Save(); }) : null));
            bool same = V.Colors.Distinct().Count() == 1; if (!ledSame.HasValue || !same) ledSame = same; var c3 = new WrapPanel { Margin = new Thickness(0, 4, 0, 6) }; int n = ledSame == true ? 1 : 3;
            Action<int, string> set = (i, col) => { for (int j = 0; j < 3; j++) if (ledSame == true || j == i) V.Colors[j] = col; C.Save(); LedPage(); };
            for (int i = 0; i < n; i++) { int k = i; var s = new StackPanel { Margin = new Thickness(0, 0, 26, 8), Children = { new TextBlock { Text = n == 1 ? L.T("k1") + " – 3" : L.T("k" + (i + 1)), Style = St("D"), Margin = new Thickness(0, 0, 0, 5) }, Swatch(V.Colors[i], n == 1 ? 262 : 118, 46, col => set(k, col), true) } }; ((FrameworkElement)s.Children[1]).HorizontalAlignment = HorizontalAlignment.Left; var w = new WrapPanel { Width = n == 1 ? 340 : 150 }; foreach (var q in new[] { "#FF1923", "#FF7A00", "#FFD000", "#30FF40", "#00E0FF", "#1E50FF", "#A030FF", "#FFFFFF" }) w.Children.Add(Swatch(q, 26, 26, col => set(k, col), false)); s.Children.Add(w); c3.Children.Add(s); }
            var cm = new WrapPanel { Margin = new Thickness(0, 2, 0, 6) }; for (int i = 0; i < 3; i++) { int k = i; cm.Children.Add(Btn("l_c" + i, () => { V.ColorMode = k; C.Save(); LedPage(); }, i == V.ColorMode)); }
            if (V.ColorMode == 0) Leds.Children.Add(Card(Head("l_cols"), Sub("l_cols_d"), cm, Check("l_same", ledSame == true, v => { ledSame = v; if (!v) V.Colors[1] = V.Colors[0] == "#1E50FF" ? "#30FF40" : "#1E50FF"; if (v) { V.Colors[1] = V.Colors[2] = V.Colors[0]; } C.Save(); LedPage(); }), c3));
            else Leds.Children.Add(Card(Head("l_cols"), Sub("l_cols_d"), cm, Sub("l_cyc_d"), Slide("l_hold", 1, 30, V.ColorSec, " s", v => { V.ColorSec = v; C.Save(); })));
            Leds.Children.Add(Card(Check("l_sleep", V.SleepDark, v => { V.SleepDark = v; C.Save(); })));
        }
        bool? ledSame;

        // ---------- Firmware ----------
        void PadPage()
        {
            bool own = Link.On || App.PadState == Pad.State.Own; OldPad.Visibility = own ? Visibility.Collapsed : Visibility.Visible; bool old = Link.On && Link.Fw < Link.Latest;
            FwT.Text = own ? string.Format(L.T("fw_have"), Link.On ? Link.Fw.ToString() : "") : L.T("fw_install"); FwD.Text = L.T(!own ? "fw_install_d" : old ? "fw_new_d" : "fw_have_d"); FwBtn.Content = L.T(!own ? "fw_install" : old ? "fw_update" : "fw_again");
        }
        void Fw_Click(object s, RoutedEventArgs e) { new FlashDlg(Link.On) { Owner = this }.ShowDialog(); App.Notify(); }
    }
}
