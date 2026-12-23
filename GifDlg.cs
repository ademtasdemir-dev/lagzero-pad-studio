using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace PadStudio
{
    /// <summary>GIF zuschneiden, kürzen und so zeigen, wie es auf dem Pad aussieht.</summary>
    public class GifDlg : Window
    {
        const int Z = 3; readonly Anim.Source src; readonly int room; readonly Canvas cv = new Canvas { Width = 160 * Z, Height = 80 * Z, Background = Brushes.Black, ClipToBounds = true, Cursor = Cursors.SizeAll }; readonly Image im = new Image { Stretch = Stretch.Fill }, pv = new Image { Width = 320, Height = 160, Stretch = Stretch.Fill };
        readonly Slider zoom = new Slider { Minimum = 0, Maximum = 1 }, start = new Slider { Minimum = 0 }, len = new Slider { Minimum = 1 }; readonly ComboBox fps = new ComboBox { Width = 200 }, col = new ComboBox { Width = 200 }; readonly CheckBox soft; readonly TextBlock info = new TextBlock { FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 0) }, tS = new TextBlock(), tL = new TextBlock(); readonly Button ok;
        static readonly int[] Steps = { 50, 70, 100, 130, 200 }, Cols = { 16, 32, 64 }; double x, y, old; Point? grab; int gen, pi; bool auto; List<byte[]> shown; List<int> ms; byte[] pal; readonly DispatcherTimer play = new DispatcherTimer(), wait = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(220) };
        public byte[] Result; public string ImageName; public bool Working { get { return wait.IsEnabled || busy; } } bool busy;
        BitmapSource B0 { get { return src.Pics[0]; } }
        double Fit { get { return Math.Min(160.0 * Z / B0.PixelWidth, 80.0 * Z / B0.PixelHeight); } } double Cover { get { return Math.Max(160.0 * Z / B0.PixelWidth, 80.0 * Z / B0.PixelHeight); } } double S { get { return Fit * Math.Pow(Math.Max(Cover / Fit, 1) * 4, zoom.Value); } }
        static object R(string k) { return Application.Current.Resources[k]; }
        static TextBlock Cap(string k, double top = 12) { return new TextBlock { Text = L.T(k), Style = (Style)R("D"), Margin = new Thickness(0, top, 0, 5) }; }
        public GifDlg(Anim.Source s, string name, int slots)
        {
            src = s; room = slots; ImageName = name; Title = "LAGZERO Pad Studio"; Background = (Brush)R("Panel"); SizeToContent = SizeToContent.WidthAndHeight; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; FontFamily = new FontFamily("Segoe UI"); UseLayoutRounding = true; WindowStartupLocation = WindowStartupLocation.CenterOwner;
            RenderOptions.SetBitmapScalingMode(im, BitmapScalingMode.HighQuality); RenderOptions.SetBitmapScalingMode(pv, BitmapScalingMode.NearestNeighbor); im.Source = B0; cv.Children.Add(im);
            var p = new StackPanel { Margin = new Thickness(26) }; p.Children.Add(new TextBlock { Text = L.T("gif_title"), Style = (Style)R("H"), FontSize = 22 }); p.Children.Add(new TextBlock { Text = L.T("gif_d"), Style = (Style)R("D"), Margin = new Thickness(0, 4, 0, 12) });
            var g = new Grid(); g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) }); g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(330) }); p.Children.Add(g);
            var l = new StackPanel(); g.Children.Add(l); l.Children.Add(new Border { BorderBrush = (Brush)R("Line"), BorderThickness = new Thickness(1), Child = cv }); l.Children.Add(Cap("img_zoom")); l.Children.Add(zoom);
            Func<string, TextBlock, UIElement> two = (k, t) => { var d = new DockPanel { Margin = new Thickness(0, 12, 0, 5) }; DockPanel.SetDock(t, Dock.Right); d.Children.Add(t); d.Children.Add(new TextBlock { Text = L.T(k), Style = (Style)R("D") }); return d; };
            l.Children.Add(two("gif_start", tS)); l.Children.Add(start); l.Children.Add(two("gif_len", tL)); l.Children.Add(len);
            var r = new StackPanel(); Grid.SetColumn(r, 2); g.Children.Add(r); r.Children.Add(Cap("gif_prev", 0)); r.Children.Add(new Border { Background = Brushes.Black, BorderBrush = (Brush)R("RedHi"), BorderThickness = new Thickness(2), CornerRadius = new CornerRadius(6), Padding = new Thickness(3), Child = pv, HorizontalAlignment = HorizontalAlignment.Left });
            var w2 = new WrapPanel(); r.Children.Add(w2); var a = new StackPanel { Width = 160 }; a.Children.Add(Cap("gif_fps")); fps.Width = 150; fps.HorizontalAlignment = HorizontalAlignment.Left; a.Children.Add(fps); w2.Children.Add(a); var b = new StackPanel { Width = 160 }; b.Children.Add(Cap("l_cols")); col.Width = 150; col.HorizontalAlignment = HorizontalAlignment.Left; b.Children.Add(col); w2.Children.Add(b);
            foreach (var q in Steps) fps.Items.Add(Math.Round(1000.0 / q) + " " + L.T("gif_pps")); foreach (var q in Cols) col.Items.Add(q.ToString()); fps.SelectedIndex = 2; col.SelectedIndex = 2; soft = new CheckBox { Content = L.T("gif_soft"), Margin = new Thickness(0, 14, 0, 0) }; r.Children.Add(soft); r.Children.Add(info);
            var nm = new TextBox { Text = name, MaxLength = 24 }; p.Children.Add(Cap("img_name")); p.Children.Add(nm);
            var w = new DockPanel { Margin = new Thickness(0, 20, 0, 0), LastChildFill = false }; ok = new Button { Content = L.T("img_save"), Style = (Style)R("Prim"), MinWidth = 160, IsDefault = true, Margin = new Thickness(8, 0, 0, 0), IsEnabled = false }; var no = new Button { Content = L.T("cancel"), IsCancel = true, MinWidth = 100 }; DockPanel.SetDock(ok, Dock.Right); DockPanel.SetDock(no, Dock.Right); w.Children.Add(ok); w.Children.Add(no);
            var a1 = new Button { Content = L.T("img_cover"), Margin = new Thickness(0, 0, 8, 0) }; var a2 = new Button { Content = L.T("img_fit"), Margin = new Thickness(0, 0, 8, 0) }; var a3 = new Button { Content = L.T("gif_auto") }; w.Children.Add(a1); w.Children.Add(a2); w.Children.Add(a3); p.Children.Add(w); Content = p;
            start.Maximum = Math.Max(0, src.Total - 200); len.Maximum = src.Total; len.Minimum = Math.Min(200, src.Total); len.Value = src.Total;
            a1.Click += (o, e) => { Reset(true); Later(); }; a2.Click += (o, e) => { Reset(false); Later(); }; a3.Click += (o, e) => Auto(); ok.Click += (o, e) => { ImageName = nm.Text.Trim(); DialogResult = true; };
            zoom.ValueChanged += (o, e) => { double n = S, k = old > 0 ? n / old : 1; x = 80 * Z + (x - 80 * Z) * k; y = 40 * Z + (y - 40 * Z) * k; Place(); Later(); };
            cv.MouseLeftButtonDown += (o, e) => { grab = e.GetPosition(cv); cv.CaptureMouse(); }; cv.MouseLeftButtonUp += (o, e) => { grab = null; cv.ReleaseMouseCapture(); Later(); }; cv.MouseMove += (o, e) => { if (grab == null) return; var q = e.GetPosition(cv); x += q.X - grab.Value.X; y += q.Y - grab.Value.Y; grab = q; Place(); }; cv.MouseWheel += (o, e) => zoom.Value += e.Delta / 2400.0;
            start.ValueChanged += (o, e) => Later(); len.ValueChanged += (o, e) => Later(); fps.SelectionChanged += (o, e) => Later(); col.SelectionChanged += (o, e) => Later(); soft.Click += (o, e) => Later();
            wait.Tick += (o, e) => { wait.Stop(); Make(); }; play.Tick += (o, e) => { if (shown == null) return; pi = (pi + 1) % shown.Count; pv.Source = Anim.Show(shown[pi], pal); play.Interval = TimeSpan.FromMilliseconds(Math.Max(20, ms[pi])); }; Closed += (o, e) => { play.Stop(); wait.Stop(); gen++; };
            Reset(true); Auto();
        }
        public void Auto() { auto = true; start.Value = 0; len.Value = src.Total; fps.SelectedIndex = 2; col.SelectedIndex = 2; Later(); auto = true; }
        void Later() { tS.Text = Sec(start.Value); tL.Text = Sec(Math.Min(len.Value, src.Total - start.Value)); auto = false; wait.Stop(); wait.Start(); }
        static string Sec(double v) { return (v / 1000).ToString("0.0") + " s"; }
        void Reset(bool cover) { old = 0; zoom.Value = cover && Cover / Fit > 1.001 ? Math.Log(Cover / Fit) / Math.Log(Cover / Fit * 4) : 0; double s = S; x = (160 * Z - B0.PixelWidth * s) / 2; y = (80 * Z - B0.PixelHeight * s) / 2; Place(); }
        void Place() { old = S; im.Width = B0.PixelWidth * old; im.Height = B0.PixelHeight * old; Canvas.SetLeft(im, x); Canvas.SetTop(im, y); }
        class Out { public byte[] Data, Pal; public List<byte[]> Shown; public List<int> Ms; public int Step, Colors, Len; }
        void Make()
        {
            int my = ++gen, st = (int)start.Value, ln = (int)Math.Min(len.Value, src.Total - st), step = Steps[fps.SelectedIndex], colors = Cols[col.SelectedIndex]; bool sf = soft.IsChecked == true, au = auto; auto = false; double s = S / Z, ox = x / Z, oy = y / Z; busy = true; info.Text = L.T("gif_calc"); info.Foreground = (Brush)R("Dim");
            var dst = new Rect(ox, oy, B0.PixelWidth * s, B0.PixelHeight * s); var cache = new Dictionary<int, byte[]>();
            Func<int, byte[]> pic = i => { byte[] q; if (!cache.TryGetValue(i, out q)) cache[i] = q = Anim.Bgra(d => d.DrawImage(src.Pics[i], dst)); return q; };
            Func<int, int, int, Out> enc = (len_, step_, col_) => { var pk = Anim.Pick(src.Ms, st, len_, step_); var c = new Anim.Clip(); foreach (var q in pk) { c.Frames.Add(pic(q.Item1)); c.Ms.Add(q.Item2); } var o = new Out { Ms = c.Ms, Step = step_, Colors = col_, Len = len_ }; o.Data = Anim.Encode(c, col_, sf, out o.Pal, out o.Shown); return o; };
            var th = new System.Threading.Thread(() =>
            {
                Out o = null; try
                {
                    o = enc(ln, step, colors);
                    if (au) // passend machen: erst weniger Bilder pro Sekunde, dann weniger Farben, dann kürzer
                    {
                        foreach (var t in new[] { new[] { 130, 64 }, new[] { 130, 32 }, new[] { 200, 32 }, new[] { 200, 16 } }) { if (Anim.Slots(o.Data.Length) <= room || my != gen) break; o = enc(ln, t[0], t[1]); }
                        if (Anim.Slots(o.Data.Length) > room) { int l2 = ln; for (int i = 0; i < 6 && my == gen; i++) { l2 = (int)(l2 * Math.Min(.9, room * (double)Link.ImgBytes / o.Data.Length * .97)); if (l2 < 200) break; o = enc(l2, l2 < 4000 ? 130 : 200, 32); if (Anim.Slots(o.Data.Length) <= room) break; } }
                    }
                }
                catch (Exception e) { Log.Write("GIF: " + e.Message); }
                Dispatcher.BeginInvoke((Action)(() =>
                {
                    if (my != gen) return; busy = false; if (o == null) { info.Text = L.T("img_bad"); ok.IsEnabled = false; return; }
                    if (au) { fps.SelectedIndex = Array.IndexOf(Steps, o.Step); col.SelectedIndex = Array.IndexOf(Cols, o.Colors); len.Value = o.Len; wait.Stop(); tL.Text = Sec(o.Len); }
                    int n = Anim.Slots(o.Data.Length); bool fits = n <= room; Result = fits ? o.Data : null; shown = o.Shown; ms = o.Ms; pal = o.Pal; pi = -1; play.Interval = TimeSpan.FromMilliseconds(1); play.Start(); ok.IsEnabled = fits; info.Text = string.Format(L.T(fits ? "gif_fits" : "gif_big"), n, room); info.Foreground = (Brush)R(fits ? "Green" : "RedHi");
                }));
            }) { IsBackground = true }; th.SetApartmentState(System.Threading.ApartmentState.STA); th.Start();
        }
    }

    /// <summary>Animation aus Symbol und Text oder die Filmklappe.</summary>
    public class MakeDlg : Window
    {
        readonly Image pv = new Image { Width = 480, Height = 240, Stretch = Stretch.Fill }; readonly TextBox t1 = new TextBox { MaxLength = 18 }, t2 = new TextBox { MaxLength = 22 }; readonly TextBlock info = new TextBlock { FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 0) }; readonly Button ok; readonly DispatcherTimer play = new DispatcherTimer(), wait = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) }; readonly int room; readonly StackPanel logo = new StackPanel();
        BitmapSource icon; Color color = Color.FromRgb(255, 59, 71); bool film; List<byte[]> shown; List<int> ms; byte[] pal; int pi; public byte[] Result; public string ImageName;
        static object R(string k) { return Application.Current.Resources[k]; } static TextBlock Cap(string k) { return new TextBlock { Text = L.T(k), Style = (Style)R("D"), Margin = new Thickness(0, 12, 0, 5) }; }
        public MakeDlg(int slots, string profile, Color c)
        {
            room = slots; color = c; Title = "LAGZERO Pad Studio"; Background = (Brush)R("Panel"); Width = 590; SizeToContent = SizeToContent.Height; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; FontFamily = new FontFamily("Segoe UI"); UseLayoutRounding = true; WindowStartupLocation = WindowStartupLocation.CenterOwner; RenderOptions.SetBitmapScalingMode(pv, BitmapScalingMode.NearestNeighbor);
            var p = new StackPanel { Margin = new Thickness(26) }; p.Children.Add(new TextBlock { Text = L.T("mk_title"), Style = (Style)R("H"), FontSize = 22 }); p.Children.Add(new TextBlock { Text = L.T("mk_d"), Style = (Style)R("D"), Margin = new Thickness(0, 4, 0, 12) });
            var sub = new StackPanel(); var k = new WrapPanel(); var r1 = new RadioButton { Content = L.T("mk_logo"), GroupName = "mk", IsChecked = true, Margin = new Thickness(0, 0, 8, 10) }; var r2 = new RadioButton { Content = L.T("mk_film"), GroupName = "mk", Margin = new Thickness(0, 0, 8, 10) }; k.Children.Add(r1); k.Children.Add(r2); p.Children.Add(k); r1.Checked += (s, e) => { film = false; logo.Visibility = sub.Visibility = Visibility.Visible; Later(); }; r2.Checked += (s, e) => { film = true; logo.Visibility = sub.Visibility = Visibility.Collapsed; Later(); };
            p.Children.Add(new Border { Background = Brushes.Black, BorderBrush = (Brush)R("Line"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), Padding = new Thickness(4), Child = pv, HorizontalAlignment = HorizontalAlignment.Left });
            logo.Children.Add(Cap("mk_icon")); var ic = new WrapPanel(); logo.Children.Add(ic);
            foreach (var a in new[] { "chrome.exe|Chrome", "msedge.exe|Edge", "firefox.exe|Firefox" }) { var q = a.Split('|'); var path = Vorlage.AppPath(q[0]); var b = new Button { Content = q[1], IsEnabled = path != null, ToolTip = path ?? L.T("mk_none"), Margin = new Thickness(0, 0, 8, 8) }; ToolTipService.SetShowOnDisabled(b, true); b.Click += (s, e) => SetIcon(path, q[1], ""); ic.Children.Add(b); }
            var f = new Button { Content = L.T("mk_file"), Margin = new Thickness(0, 0, 8, 8) }; f.Click += (s, e) => { var d = new Microsoft.Win32.OpenFileDialog { Filter = "Programm, Bild|*.exe;*.ico;*.png;*.jpg;*.jpeg;*.bmp|*.*|*.*" }; if (d.ShowDialog(this) == true) SetIcon(d.FileName, null, null); }; ic.Children.Add(f); var n0 = new Button { Content = L.T("mk_noicon"), Margin = new Thickness(0, 0, 8, 8) }; n0.Click += (s, e) => { icon = null; Later(); }; ic.Children.Add(n0);
            p.Children.Add(logo); p.Children.Add(Cap("mk_t1")); p.Children.Add(t1); sub.Children.Add(Cap("mk_t2")); sub.Children.Add(t2); p.Children.Add(sub); t1.Text = profile; p.Children.Add(info);
            var w = new DockPanel { Margin = new Thickness(0, 18, 0, 0), LastChildFill = false }; ok = new Button { Content = L.T("img_save"), Style = (Style)R("Prim"), MinWidth = 160, IsDefault = true, Margin = new Thickness(8, 0, 0, 0), IsEnabled = false }; var no = new Button { Content = L.T("cancel"), IsCancel = true, MinWidth = 100 }; DockPanel.SetDock(ok, Dock.Right); DockPanel.SetDock(no, Dock.Right); w.Children.Add(ok); w.Children.Add(no); p.Children.Add(w); Content = p;
            t1.TextChanged += (s, e) => Later(); t2.TextChanged += (s, e) => Later(); ok.Click += (s, e) => { ImageName = t1.Text.Trim() == "" ? "Animation" : t1.Text.Trim(); DialogResult = true; }; wait.Tick += (s, e) => { wait.Stop(); Make(); }; play.Tick += (s, e) => { if (shown == null) return; pi = (pi + 1) % shown.Count; pv.Source = Anim.Show(shown[pi], pal); play.Interval = TimeSpan.FromMilliseconds(ms[pi]); }; Closed += (s, e) => { play.Stop(); wait.Stop(); }; Later();
        }
        public void SetIcon(string file, string name, string sub) { var b = file == null ? null : Vorlage.Icon(file); if (b == null) { Dlg.Info(L.T("img_bad")); return; } icon = b; color = Vorlage.MainColor(b); if (name != null) t1.Text = name; if (sub != null) t2.Text = sub; Later(); }
        void Later() { wait.Stop(); wait.Start(); }
        void Make() { var c = film ? Vorlage.Film(t1.Text.Trim(), color) : Vorlage.Logo(icon, t1.Text.Trim(), t2.Text.Trim(), color); var d = Anim.Encode(c, 64, !film, out pal, out shown, film ? 5 : 0); if (Anim.Slots(d.Length) > room) d = Anim.Encode(c, 32, false, out pal, out shown, 0); int n = Anim.Slots(d.Length); bool f = n <= room; ms = c.Ms; pi = -1; play.Interval = TimeSpan.FromMilliseconds(1); play.Start(); Result = f ? d : null; ok.IsEnabled = f; info.Text = string.Format(L.T(f ? "gif_fits" : "gif_big"), n, room); info.Foreground = (Brush)R(f ? "Green" : "RedHi"); }
    }
}
