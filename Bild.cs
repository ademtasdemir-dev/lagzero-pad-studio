using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PadStudio
{
    /// <summary>Bild zuschneiden: ziehen, zoomen, fertig. Ergebnis 160 x 80 im Format des Displays.</summary>
    public class ImageDlg : Window
    {
        const int Z = 4; readonly BitmapSource src; readonly Canvas cv = new Canvas { Width = 160 * Z, Height = 80 * Z, Background = Brushes.Black, ClipToBounds = true, Cursor = Cursors.SizeAll }; readonly Image im = new Image(); readonly Slider zoom = new Slider { Minimum = 0, Maximum = 1, Margin = new Thickness(0, 6, 0, 0) };
        double x, y; Point? grab; public byte[] Result; public string ImageName;
        double Fit { get { return Math.Min(160.0 * Z / src.PixelWidth, 80.0 * Z / src.PixelHeight); } }
        double Cover { get { return Math.Max(160.0 * Z / src.PixelWidth, 80.0 * Z / src.PixelHeight); } }
        double S { get { return Fit * Math.Pow(Math.Max(Cover / Fit, 1) * 4, zoom.Value); } }
        public static BitmapSource Load(string f) { var b = new BitmapImage(); b.BeginInit(); b.CacheOption = BitmapCacheOption.OnLoad; b.CreateOptions = BitmapCreateOptions.IgnoreColorProfile; b.UriSource = new Uri(f); b.EndInit(); if (b.PixelWidth > 2400) { b = new BitmapImage(); b.BeginInit(); b.CacheOption = BitmapCacheOption.OnLoad; b.DecodePixelWidth = 2000; b.UriSource = new Uri(f); b.EndInit(); } return b; }
        public ImageDlg(BitmapSource s, string name)
        {
            src = s; ImageName = name; var r = Application.Current.Resources; Title = "LAGZERO Pad Studio"; Background = (Brush)r["Panel"]; SizeToContent = SizeToContent.WidthAndHeight; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; FontFamily = new FontFamily("Segoe UI"); UseLayoutRounding = true; WindowStartupLocation = WindowStartupLocation.CenterOwner;
            im.Source = src; im.Stretch = Stretch.Fill; RenderOptions.SetBitmapScalingMode(im, BitmapScalingMode.HighQuality); cv.Children.Add(im);
            var p = new StackPanel { Margin = new Thickness(26) }; p.Children.Add(new TextBlock { Text = L.T("img_crop"), Style = (Style)r["H"], FontSize = 22 }); p.Children.Add(new TextBlock { Text = L.T("img_crop_d"), Style = (Style)r["D"], Margin = new Thickness(0, 4, 0, 12) });
            p.Children.Add(new Border { BorderBrush = (Brush)r["Line"], BorderThickness = new Thickness(1), Child = cv, HorizontalAlignment = HorizontalAlignment.Left }); p.Children.Add(new TextBlock { Text = L.T("img_zoom"), Style = (Style)r["D"], Margin = new Thickness(0, 12, 0, 0) }); p.Children.Add(zoom);
            var nm = new TextBox { Text = name, MaxLength = 24 }; p.Children.Add(new TextBlock { Text = L.T("img_name"), Style = (Style)r["D"], Margin = new Thickness(0, 12, 0, 5) }); p.Children.Add(nm);
            var w = new DockPanel { Margin = new Thickness(0, 20, 0, 0) }; var ok = new Button { Content = L.T("img_save"), Style = (Style)r["Prim"], MinWidth = 160, IsDefault = true, Margin = new Thickness(8, 0, 0, 0) }; var no = new Button { Content = L.T("cancel"), IsCancel = true, MinWidth = 100 }; var a1 = new Button { Content = L.T("img_cover"), Margin = new Thickness(0, 0, 8, 0) }; var a2 = new Button { Content = L.T("img_fit") };
            DockPanel.SetDock(ok, Dock.Right); DockPanel.SetDock(no, Dock.Right); w.Children.Add(ok); w.Children.Add(no); var l = new StackPanel { Orientation = Orientation.Horizontal }; l.Children.Add(a1); l.Children.Add(a2); w.Children.Add(l); p.Children.Add(w); Content = p;
            a1.Click += (o, e) => Reset(true); a2.Click += (o, e) => Reset(false); ok.Click += (o, e) => { ImageName = nm.Text.Trim(); Result = Render(); DialogResult = true; };
            zoom.ValueChanged += (o, e) => { double n = S, k = old > 0 ? n / old : 1; x = 80 * Z + (x - 80 * Z) * k; y = 40 * Z + (y - 40 * Z) * k; Place(); };
            cv.MouseLeftButtonDown += (o, e) => { grab = e.GetPosition(cv); cv.CaptureMouse(); }; cv.MouseLeftButtonUp += (o, e) => { grab = null; cv.ReleaseMouseCapture(); }; cv.MouseMove += (o, e) => { if (grab == null) return; var q = e.GetPosition(cv); x += q.X - grab.Value.X; y += q.Y - grab.Value.Y; grab = q; Place(); }; cv.MouseWheel += (o, e) => zoom.Value += e.Delta / 2400.0;
            Reset(true);
        }
        double old;
        public void Reset(bool cover) { old = 0; double v = cover ? Math.Log(Cover / Fit) / Math.Log(Math.Max(Cover / Fit, 1) * 4) : 0; zoom.Value = v; double s = S; x = (160 * Z - src.PixelWidth * s) / 2; y = (80 * Z - src.PixelHeight * s) / 2; Place(); }
        void Place() { old = S; im.Width = src.PixelWidth * old; im.Height = src.PixelHeight * old; Canvas.SetLeft(im, x); Canvas.SetTop(im, y); }
        public byte[] Render()
        {
            var v = new DrawingVisual(); RenderOptions.SetBitmapScalingMode(v, BitmapScalingMode.HighQuality); double s = S;
            using (var d = v.RenderOpen()) { d.DrawRectangle(Brushes.Black, null, new Rect(0, 0, 160, 80)); d.DrawImage(src, new Rect(x / Z, y / Z, src.PixelWidth * s / Z, src.PixelHeight * s / Z)); }
            var b = new RenderTargetBitmap(160, 80, 96, 96, PixelFormats.Pbgra32); b.Render(v); var px = new byte[160 * 80 * 4]; b.CopyPixels(px, 640, 0); return To565(px);
        }
        static readonly int[] M = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
        public static byte[] To565(byte[] bgra)
        {
            var o = new byte[25600];
            for (int i = 0; i < 12800; i++) { double t = M[(i / 160 & 3) * 4 + (i % 160 & 3)] / 16.0 - .47; Func<int, int, int> q = (c, st) => Math.Max(0, Math.Min(255, (int)(bgra[i * 4 + c] + t * st))); int v = q(2, 8) >> 3 << 11 | q(1, 4) >> 2 << 5 | q(0, 8) >> 3; o[i * 2] = (byte)(v >> 8); o[i * 2 + 1] = (byte)v; }
            return o;
        }
        public static BitmapSource From565(byte[] d) { var s = new byte[d.Length]; for (int i = 0; i < d.Length; i += 2) { s[i] = d[i + 1]; s[i + 1] = d[i]; } var b = BitmapSource.Create(160, 80, 96, 96, PixelFormats.Bgr565, null, s, 320); b.Freeze(); return b; }
    }
}
