using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PadStudio
{
    /// <summary>Uhr und Messwerte: Pad Studio zeichnet, das Pad bekommt nur die Änderungen.</summary>
    public static class Live
    {
        public const int Clock = 1, Cpu = 2, Gpu = 4, Ram = 8, Game = 16; public static readonly int[] Pages = { Clock, Cpu, Gpu, Ram, Game };
        static Dev V { get { return App.Cfg.Dev; } }
        /// <summary>Wird die Uhr gerade gebraucht?</summary>
        public static bool Wanted { get { if (!Link.On || Link.Fw < new Version(1, 5)) return false; var p = App.Cfg.Profiles[Math.Min(App.Effective, App.Cfg.Profiles.Count - 1)]; return p.Image == Link.ClockImg || V.IdleMode == 4 && (p.Image == 0 || p.Image == Link.Vis); } }
        static byte[] pal, shown; static string key = ""; static Anim.Mapper map; static int page, since; static Thread th;
        public static void Start()
        {
            if (th != null) return;
            th = new Thread(() =>
            {
                while (true)
                {
                    int wait = 1000 - DateTime.Now.Millisecond + 15; Thread.Sleep(wait); if (!Wanted || Link.Busy) { shown = null; continue; }
                    try { Tick(); } catch (Exception e) { shown = null; if (Link.On) Log.Write("Uhr: " + (e.InnerException ?? e).Message); Thread.Sleep(2000); }
                }
            }) { IsBackground = true, Name = "Uhr" }; th.Start();
        }
        static void Tick()
        {
            var hw = Hw.Get(); int now = Environment.TickCount, old = page; var on = Active(V.ClockPages, hw);
            if (!on.Contains(page) || unchecked(now - since) >= V.ClockSec * 1000) { int i = on.IndexOf(page); page = on[(i + 1) % on.Count]; since = now; }
            string k = V.ClockStyle + App.Cfg.Lang; byte[] f = null; var time = DateTime.Now;
            App.Current.Dispatcher.Invoke(() => { if (k != key || pal == null) { pal = MakePalette(V.ClockStyle); map = new Anim.Mapper(pal, 7, 3); key = k; shown = null; } f = Draw(V.ClockStyle, page, time, hw, V.ClockSeconds); });
            bool full = shown == null || Link.Cmd(0xA0)[17] == 0; var idx = map.Map(f); if (full) { Link.LiveStart(pal); shown = new byte[Anim.N]; }
            Link.LiveDraw(Anim.Ops(idx, shown, false, 58), page != old && !full); shown = idx;
        }
        public static List<int> Active(int mask, HwData h) { var r = Pages.Where(p => (mask & p) != 0 && (p != Game || h.Fps > 0) && (p != Gpu || !double.IsNaN(h.GpuT) || !double.IsNaN(h.GpuLoad))).ToList(); if (r.Count == 0) r.Add(Clock); return r; }
        public static HwData Demo { get { return new HwData { CpuT = 52, CpuMhz = 5180, CpuLoad = 23, CpuW = 68, GpuT = 64, GpuMhz = 2745, GpuLoad = 97, GpuW = 285, Fps = 165, Low1 = 118, FrameMs = 6.1, Ram = 47, RamGb = 30.2, HwInfo = true }; } }
        public static byte[] MakePalette(int style)
        {
            var l = new List<byte[]>(); var h = Demo; var t = new DateTime(2026, 12, 23, 20, 48, 36); foreach (var p in Pages) { h.CpuT = 52; l.Add(Draw(style, p, t, h, true)); } h.CpuT = 78; h.GpuT = 88; h.Low1 = 40; l.Add(Draw(style, Cpu, t, h, true)); l.Add(Draw(style, Gpu, t.AddHours(-7), h, true)); l.Add(Draw(style, Clock, t.AddMinutes(-31).AddHours(-11), h, true)); return Anim.Palette(l, 64);
        }

        // ---------- Zeichnen ----------
        static Color C(int rgb) { return Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb); }
        static Brush S(int rgb, int a = 255) { var c = C(rgb); c.A = (byte)a; var b = new SolidColorBrush(c); b.Freeze(); return b; }
        static Brush Lin(double ang, params object[] s) { var g = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = ang == 90 ? new Point(0, 1) : ang == 0 ? new Point(1, 0) : new Point(1, 1) }; for (int i = 0; i < s.Length; i += 2) { g.GradientStops.Add(new GradientStop(C((int)s[i]), Convert.ToDouble(s[i + 1]))); } g.Freeze(); return g; }
        static Brush Blob(int rgb, int a) { var c = C(rgb); var g = new RadialGradientBrush(); g.GradientStops.Add(new GradientStop(Color.FromArgb((byte)a, c.R, c.G, c.B), 0)); g.GradientStops.Add(new GradientStop(Color.FromArgb(0, c.R, c.G, c.B), 1)); return g; }
        static readonly int[] Acc = { 0xFF4A55, 0x7CE7FF, 0x36F1CD };
        static void Back(DrawingContext d, int st)
        {
            var r = new Rect(0, 0, 160, 80);
            if (st == 0) { d.DrawRectangle(Lin(90, 0x2A2F3A, 0.0, 0x12141A, .55, 0x0A0B0F, 1.0), null, r); d.DrawEllipse(Blob(0xFF3B47, 70), null, new Point(80, 84), 90, 26); }
            else if (st == 1) { d.DrawRectangle(Lin(45, 0x101B4A, 0.0, 0x3A1C71, .5, 0x7A1F5C, 1.0), null, r); d.DrawEllipse(Blob(0x1FC8FF, 150), null, new Point(18, 74), 62, 40); d.DrawEllipse(Blob(0xFF5FA2, 150), null, new Point(146, 6), 58, 42); d.DrawEllipse(Blob(0x7B5CFF, 120), null, new Point(86, 40), 50, 40); }
            else { d.DrawRectangle(Lin(90, 0x05070F, 0.0, 0x0B0F24, .6, 0x1B0B2E, 1.0), null, r); var p = new Pen(S(0xB026FF, 95), 1); for (int i = -7; i <= 7; i++) d.DrawLine(p, new Point(80 + i * 9, 56), new Point(80 + i * 26, 80)); foreach (var y in new[] { 56.5, 60.5, 66.5, 74.5 }) d.DrawLine(p, new Point(0, y), new Point(160, y)); d.DrawRectangle(Lin(90, 0x0B0F24, 0.0, 0x1B0B2E, 1.0), null, new Rect(0, 52, 160, 4)); }
        }
        static void Text(DrawingContext d, string s, double size, Brush b, double x, double y, int align = 0, bool bold = true, double shadow = 1) { var t = Vorlage.Ft(s, size, b, bold); double w = t.WidthIncludingTrailingWhitespace, q = align == 1 ? x - w / 2 : align == 2 ? x - w : x; if (shadow > 0) d.DrawText(Vorlage.Ft(s, size, S(0, 150), bold), new Point(q + shadow, y + shadow)); d.DrawText(t, new Point(q, y)); }
        /// <summary>Ziffer als Fläche, mittig um x, Höhe h, oben y.</summary>
        static Geometry Digit(string s, double x, double y, double h, double maxW)
        {
            var g = Vorlage.Ft(s, 100, Brushes.White).BuildGeometry(new Point()); var o = Vorlage.Ft("0", 100, Brushes.White).BuildGeometry(new Point()).Bounds; double k = h / o.Height, kx = Math.Min(k, maxW / o.Width); var b = g.Bounds; var t = new TransformGroup(); t.Children.Add(new TranslateTransform(-(b.Left + b.Width / 2), -o.Top)); t.Children.Add(new ScaleTransform(kx, k)); t.Children.Add(new TranslateTransform(x, y)); g = g.Clone(); g.Transform = t; return g;
        }
        public static byte[] Draw(int st, int page, DateTime t, HwData h, bool sec)
        {
            return Anim.Bgra(d =>
            {
                Back(d, st);
                if (page == Clock) Time(d, st, t, sec);
                else if (page == Cpu) Gauge(d, st, h.CpuName, h.CpuT, h.CpuLoad, h.CpuMhz, h.CpuW);
                else if (page == Gpu) Gauge(d, st, h.GpuName, h.GpuT, h.GpuLoad, h.GpuMhz, h.GpuW);
                else if (page == Ram) { Ring(d, st, h.Ram, 100, F0(h.Ram), "%", Acc[st]); Text(d, "RAM", 17, Brushes.White, 78, 12); Text(d, h.RamGb.ToString("0.0", Cul) + " GB", 19, S(Acc[st]), 78, 30); Text(d, L.T("hw_used"), 11, S(0xC9D0DC), 78, 55, 0, false); }
                else { Text(d, F0(h.Fps), 46, Lin(90, 0xFFFFFF, .2, st == 0 ? 0xAEB6C4 : Acc[st], 1.0), 46, 3, 1, true, 2); Text(d, "FPS", 12, S(Acc[st]), 46, 57, 1); Text(d, "1 % Low", 11, S(0xC9D0DC), 152, 8, 2, false); Text(d, F0(h.Low1), 20, S(h.Low1 < 60 ? 0xFF5B5B : h.Low1 < 90 ? 0xFFC247 : 0x5BE58A), 152, 18, 2); Text(d, L.T("hw_frame"), 11, S(0xC9D0DC), 152, 44, 2, false); Text(d, (double.IsNaN(h.FrameMs) ? "–" : h.FrameMs.ToString("0.0", Cul)) + " ms", 14, Brushes.White, 152, 55, 2); }
            });
        }
        static CultureInfo Cul { get { return CultureInfo.GetCultureInfo(L.Cur == "en" ? "en-US" : L.Cur == "tr" ? "tr-TR" : "de-DE"); } }
        static string F0(double v) { return double.IsNaN(v) ? "–" : Math.Round(v).ToString("0"); }
        static void Time(DrawingContext d, int st, DateTime t, bool sec)
        {
            var s = t.ToString("HHmm"); double p = t.Second / 59.0; var date = t.ToString("dddd, d. MMMM", Cul); if (L.Cur == "en") date = t.ToString("dddd, MMMM d", Cul); if (Vorlage.Ft(date, 12, Brushes.White, false).Width > 150) date = t.ToString("ddd, d. MMMM", Cul);
            if (st == 0)
            {
                double[] xs = { 10, 42, 86, 118 };
                for (int i = 0; i < 4; i++)
                {
                    var r = new Rect(xs[i], 7, 31, 46); d.DrawRoundedRectangle(S(0, 130), null, new Rect(r.X + 1, r.Y + 3, 31, 46), 5, 5); d.DrawRoundedRectangle(Lin(90, 0x4A505E, 0.0, 0x2C303A, .5, 0x1D2027, .5, 0x343945, 1.0), new Pen(S(0x000000, 160), 1), r, 5, 5); d.DrawLine(new Pen(S(0xFFFFFF, 90), 1), new Point(r.X + 4, 7.8), new Point(r.Right - 4, 7.8));
                    d.DrawGeometry(S(0, 150), null, Digit(s[i].ToString(), r.X + 16.5, 15.5, 31, 21)); d.DrawGeometry(Lin(90, 0xFFFFFF, 0.0, 0xE6EAF2, .49, 0xB9C0CE, .5, 0xF4F6FA, 1.0), null, Digit(s[i].ToString(), r.X + 15.5, 14.5, 31, 21));
                    d.DrawRectangle(S(0x0A0B0F, 220), null, new Rect(r.X, 29.4, 31, 1.3)); d.DrawRectangle(S(0xFFFFFF, 34), null, new Rect(r.X, 30.8, 31, .8)); d.DrawRectangle(S(0x8A91A0), null, new Rect(r.X - .5, 27, 2, 6)); d.DrawRectangle(S(0x8A91A0), null, new Rect(r.Right - 1.5, 27, 2, 6));
                }
                var dot = S(Acc[0], t.Second % 2 == 0 || !sec ? 255 : 90); d.DrawEllipse(dot, null, new Point(79.5, 23), 2.3, 2.3); d.DrawEllipse(dot, null, new Point(79.5, 37), 2.3, 2.3);
                Text(d, date, 12, S(0xDDE2EA), 80, 56, 1, false); if (sec) { d.DrawRoundedRectangle(S(0x3A3F4B), null, new Rect(10, 75, 139, 2.4), 1.2, 1.2); d.DrawRoundedRectangle(S(Acc[0]), null, new Rect(10, 75, Math.Max(3, 139 * p), 2.4), 1.2, 1.2); }
            }
            else
            {
                double[] xs = { 25, 53, 107, 135 }; var geo = new GeometryGroup { FillRule = FillRule.Nonzero }; for (int i = 0; i < 4; i++) geo.Children.Add(Digit(s[i].ToString(), xs[i], 9, 38, 25));
                if (st == 1)
                {
                    d.DrawRoundedRectangle(S(0xFFFFFF, 26), new Pen(S(0xFFFFFF, 70), 1), new Rect(5.5, 3.5, 149, 50), 9, 9);
                    for (int i = 5; i > 0; i--) { d.PushTransform(new TranslateTransform(i * .55, i * .75)); d.DrawGeometry(i == 5 ? S(0, 90) : S(0x5B4A9C), null, geo); d.Pop(); } d.DrawGeometry(Lin(90, 0xFFFFFF, 0.0, 0xF3EEFF, .5, 0xA9D8FF, 1.0), null, geo);
                }
                else { foreach (var w in new[] { 6.0, 3.4 }) d.DrawGeometry(null, new Pen(S(0x18E0FF, w > 4 ? 46 : 95), w) { LineJoin = PenLineJoin.Round }, geo); d.DrawGeometry(Lin(90, 0xC9FBFF, 0.0, 0x36F1CD, .45, 0xFF3FD0, 1.0), null, geo); }
                var dc = S(st == 1 ? 0xFFFFFF : 0xFF3FD0, t.Second % 2 == 0 || !sec ? 255 : 90); d.DrawRoundedRectangle(dc, null, new Rect(77.5, 18, 5, 5), st == 1 ? 2.5 : 1, st == 1 ? 2.5 : 1); d.DrawRoundedRectangle(dc, null, new Rect(77.5, 33, 5, 5), st == 1 ? 2.5 : 1, st == 1 ? 2.5 : 1);
                Text(d, date, 12, Brushes.White, 80, 57, 1, false); if (sec) { d.DrawRoundedRectangle(S(0xFFFFFF, 50), null, new Rect(10, 75.5, 140, 2.4), 1.2, 1.2); d.DrawRoundedRectangle(S(Acc[st]), null, new Rect(10, 75.5, Math.Max(3, 140 * p), 2.4), 1.2, 1.2); }
            }
        }
        static int Heat(double t) { return t >= 82 ? 0xFF4D4D : t >= 68 ? 0xFFB547 : 0x5BE58A; }
        static void Ring(DrawingContext d, int st, double v, double max, string big, string unit, int col)
        {
            Point c = new Point(37, 40); const double R = 27; Func<double, Point> at = a => new Point(c.X + R * Math.Cos(a * Math.PI / 180), c.Y + R * Math.Sin(a * Math.PI / 180));
            Action<double, Brush, double> arc = (deg, b, w) => { if (deg <= 0) return; var f = new PathFigure { StartPoint = at(135) }; f.Segments.Add(new ArcSegment(at(135 + deg), new Size(R, R), 0, deg > 180, SweepDirection.Clockwise, true)); d.DrawGeometry(null, new Pen(b, w) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, new PathGeometry(new[] { f })); };
            d.DrawEllipse(S(0, 90), null, new Point(38, 42), 32, 32); d.DrawEllipse(S(st == 1 ? 0x20204F : 0x15181F, 235), null, c, 32, 32); arc(270, S(st == 1 ? 0x4A4A86 : 0x3A404C), 6.5); double q = double.IsNaN(v) ? 0 : Math.Max(.02, Math.Min(1, v / max)); arc(270 * q, S(col, 60), 10); arc(270 * q, S(col), 6.5);
            Text(d, big, 22, Brushes.White, 37, 22, 1); Text(d, unit, 11, S(col), 37, 49, 1);
        }
        static void Gauge(DrawingContext d, int st, string name, double temp, double load, double mhz, double watt)
        {
            bool has = !double.IsNaN(temp); int col = has ? Heat(temp) : Acc[st]; Ring(d, st, has ? temp : load, 100, F0(has ? temp : load), has ? "°C" : "%", col);
            Text(d, name, 16, Brushes.White, 78, 4); Text(d, F0(watt) + (double.IsNaN(watt) ? "" : " W"), 11, S(0xC9D0DC), 153, 9, 2, false);
            Text(d, double.IsNaN(mhz) ? "–" : (mhz / 1000).ToString("0.00", Cul), 22, S(Acc[st]), 78, 22); Text(d, "GHz", 12, S(0xDDE2EA), 153, 32, 2, false);
            Text(d, L.T("hw_load"), 11, S(0xC9D0DC), 78, 51, 0, false); Text(d, F0(load) + " %", 12, Brushes.White, 153, 50, 2); d.DrawRoundedRectangle(S(0xFFFFFF, 45), null, new Rect(78, 69, 75, 4.5), 2.2, 2.2); if (load > 0) d.DrawRoundedRectangle(S(Acc[st]), null, new Rect(78, 69, Math.Max(4.5, 75 * Math.Min(1, load / 100)), 4.5), 2.2, 2.2);
        }
    }
}
