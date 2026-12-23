using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SD = System.Drawing;

namespace PadStudio
{
    /// <summary>Animationen für das Pad: Farben reduzieren, packen, entpacken. Aufbau siehe anim.c der Firmware.</summary>
    public static class Anim
    {
        public const int W = 160, H = 80, N = W * H;
        public class Clip { public List<byte[]> Frames = new List<byte[]>(); public List<int> Ms = new List<int>(); public int Total { get { return Ms.Sum(); } } }

        // ---------- GIF lesen ----------
        public class Source { public List<BitmapSource> Pics = new List<BitmapSource>(); public List<int> Ms = new List<int>(); public int Total { get { return Ms.Sum(); } } }
        /// <summary>Alle Bilder eines GIFs, fertig zusammengesetzt; null, wenn es nur ein Bild hat.</summary>
        public static Source LoadGif(string file)
        {
            using (var g = SD.Image.FromFile(file))
            {
                if (!g.RawFormat.Equals(SD.Imaging.ImageFormat.Gif)) return null; var dim = new SD.Imaging.FrameDimension(g.FrameDimensionsList[0]); int n = g.GetFrameCount(dim); if (n < 2) return null;
                byte[] d = null; try { d = g.GetPropertyItem(0x5100).Value; } catch { }
                double k = Math.Min(1, 480.0 / Math.Max(g.Width, g.Height)); int w = Math.Max(1, (int)(g.Width * k)), h = Math.Max(1, (int)(g.Height * k)); var s = new Source(); n = Math.Min(n, 600);
                for (int i = 0; i < n; i++)
                {
                    g.SelectActiveFrame(dim, i); int ms = d != null && d.Length >= i * 4 + 4 ? BitConverter.ToInt32(d, i * 4) * 10 : 100; if (ms < 20) ms = 100;
                    using (var b = new SD.Bitmap(w, h, SD.Imaging.PixelFormat.Format32bppPArgb))
                    {
                        using (var c = SD.Graphics.FromImage(b)) { c.Clear(SD.Color.Black); c.InterpolationMode = k < 1 ? SD.Drawing2D.InterpolationMode.HighQualityBicubic : SD.Drawing2D.InterpolationMode.NearestNeighbor; c.PixelOffsetMode = SD.Drawing2D.PixelOffsetMode.Half; c.DrawImage(g, 0, 0, w, h); }
                        var l = b.LockBits(new SD.Rectangle(0, 0, w, h), SD.Imaging.ImageLockMode.ReadOnly, SD.Imaging.PixelFormat.Format32bppPArgb); var o = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgr32, null, l.Scan0, l.Stride * h, l.Stride); b.UnlockBits(l); o.Freeze(); s.Pics.Add(o); s.Ms.Add(ms);
                    }
                }
                return s;
            }
        }
        /// <summary>Welche Bilder im gewählten Ausschnitt gezeigt werden: (Bildnummer, Dauer).</summary>
        public static List<Tuple<int, int>> Pick(IList<int> ms, int start, int len, int step)
        {
            var r = new List<Tuple<int, int>>(); int total = ms.Sum(); len = Math.Max(20, Math.Min(len, total - start));
            for (int t = 0; t < len; t += step) { int a = start + t, i = 0; while (i < ms.Count - 1 && a >= ms[i]) a -= ms[i++]; int d = Math.Min(step, len - t); if (r.Count > 0 && r[r.Count - 1].Item1 == i && r[r.Count - 1].Item2 + d <= 2500) r[r.Count - 1] = Tuple.Create(i, r[r.Count - 1].Item2 + d); else r.Add(Tuple.Create(i, d)); }
            return r;
        }

        // ---------- Farben ----------
        public static byte[] Palette(IEnumerable<byte[]> frames, int colors)
        {
            var hist = new Dictionary<int, int>(); int fc = 0; foreach (var f in frames) { fc++; for (int i = fc * 7 % 3; i < N; i += 3) { int k = f[i * 4 + 2] >> 3 << 10 | f[i * 4 + 1] >> 3 << 5 | f[i * 4] >> 3, c; hist.TryGetValue(k, out c); hist[k] = c + 1; } }
            var px = hist.Select(h => new double[] { (h.Key >> 10) * 8 + 4, (h.Key >> 5 & 31) * 8 + 4, (h.Key & 31) * 8 + 4, Math.Pow(h.Value, .6) }).ToArray(); var boxes = new List<double[][]> { px };
            while (boxes.Count < colors)
            {
                int bi = -1, ch = 0; double best = 0; for (int b = 0; b < boxes.Count; b++) if (boxes[b].Length > 1) for (int c = 0; c < 3; c++) { double sp = (boxes[b].Max(p => p[c]) - boxes[b].Min(p => p[c])) * Math.Pow(boxes[b].Sum(p => p[3]), .35); if (sp > best) { best = sp; bi = b; ch = c; } }
                if (bi < 0) break; var s = boxes[bi].OrderBy(p => p[ch]).ToArray(); double half = s.Sum(p => p[3]) / 2, sum = 0; int m = 0; while (m < s.Length - 1 && sum < half) sum += s[m++][3]; m = Math.Max(1, m); boxes[bi] = s.Take(m).ToArray(); boxes.Add(s.Skip(m).ToArray());
            }
            var pal = boxes.Where(b => b.Length > 0).Select(b => { double w = b.Sum(p => p[3]); return new[] { b.Sum(p => p[0] * p[3]) / w, b.Sum(p => p[1] * p[3]) / w, b.Sum(p => p[2] * p[3]) / w }; }).ToArray();
            for (int it = 0; it < 5; it++) { var a = new double[pal.Length, 4]; foreach (var p in px) { int j = Near(pal, p[0], p[1], p[2]); a[j, 0] += p[0] * p[3]; a[j, 1] += p[1] * p[3]; a[j, 2] += p[2] * p[3]; a[j, 3] += p[3]; } for (int j = 0; j < pal.Length; j++) if (a[j, 3] > 0) for (int c = 0; c < 3; c++) pal[j][c] = a[j, c] / a[j, 3]; }
            pal = pal.OrderBy(p => p[0] * 3 + p[1] * 6 + p[2]).ToArray(); var o = new byte[colors * 3]; for (int i = 0; i < colors; i++) { var p = pal[Math.Min(i, pal.Length - 1)]; for (int c = 0; c < 3; c++) o[i * 3 + c] = (byte)Math.Max(0, Math.Min(255, p[c])); } if (o[0] + o[1] + o[2] < 40) o[0] = o[1] = o[2] = 0; return o;
        }
        static int Near(double[][] pal, double r, double g, double b) { int j = 0; double best = 1e9; for (int i = 0; i < pal.Length; i++) { double x = pal[i][0] - r, y = pal[i][1] - g, z = pal[i][2] - b, d = x * x * 3 + y * y * 5 + z * z * 2; if (d < best) { best = d; j = i; } } return j; }
        static readonly int[] Bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
        /// <summary>Ordnet Farben zu. Fast gleiche Punkte behalten die alte Farbe: ruhigeres Bild, weniger Daten.</summary>
        public class Mapper
        {
            readonly byte[] pal; readonly int n, dith, keep; readonly short[] cache = new short[32768]; byte[] last;
            public Mapper(byte[] pal, int dither, int keep) { this.pal = pal; n = pal.Length / 3; dith = dither; this.keep = keep * keep * 10; for (int i = 0; i < cache.Length; i++) cache[i] = -1; }
            int Err(int j, int r, int g, int b) { int x = pal[j * 3] - r, y = pal[j * 3 + 1] - g, z = pal[j * 3 + 2] - b; return x * x * 3 + y * y * 5 + z * z * 2; }
            public byte[] Map(byte[] f)
            {
                var o = new byte[N];
                for (int i = 0; i < N; i++)
                {
                    int t = dith == 0 ? 0 : (Bayer[(i / W & 3) * 4 + (i % W & 3)] * 2 - 15) * dith / 30, r = C(f[i * 4 + 2] + t), g = C(f[i * 4 + 1] + t), b = C(f[i * 4] + t), k = r >> 3 << 10 | g >> 3 << 5 | b >> 3, j = cache[k];
                    if (j < 0) { int best = int.MaxValue; for (int q = 0; q < n; q++) { int e = Err(q, r | 4, g | 4, b | 4); if (e < best) { best = e; j = q; } } cache[k] = (short)j; }
                    if (last != null && last[i] != j && Err(last[i], r, g, b) <= Err(j, r, g, b) + keep) j = last[i]; o[i] = (byte)j;
                }
                last = o; return o;
            }
            static int C(int v) { return v < 0 ? 0 : v > 255 ? 255 : v; }
        }
        public static byte[] Pal565(byte[] pal) { var o = new byte[pal.Length / 3 * 2]; for (int i = 0; i < o.Length / 2; i++) { int v = pal[i * 3] >> 3 << 11 | pal[i * 3 + 1] >> 2 << 5 | pal[i * 3 + 2] >> 3; o[i * 2] = (byte)(v >> 8); o[i * 2 + 1] = (byte)v; } return o; }

        // ---------- Packen ----------
        /// <summary>Wandelt ein Bild in Anweisungen um. max > 0: Stücke höchstens so groß, jedes mit eigener Startposition (für Live-Bilder).</summary>
        public static List<Tuple<int, byte[]>> Ops(byte[] cur, byte[] old, bool packed, int max = 0)
        {
            var res = new List<Tuple<int, byte[]>>(); var buf = new List<byte>(); int start = 0, p = 0, lit = 0, lim = max > 0 ? 40 : 319;
            Action<int, int, int, int> emit = (op, n, from, v) =>
            {
                var b = new List<byte>(); b.Add((byte)(op << 6 | Math.Min(n - 1, 63))); if (n >= 64) b.Add((byte)(n - 64)); if (op == 1) b.Add((byte)v);
                if (op == 2) { if (packed) for (int i = 0; i < n; i += 2) b.Add((byte)(cur[from + i] << 4 | (i + 1 < n ? cur[from + i + 1] : 0))); else for (int i = 0; i < n; i++) b.Add(cur[from + i]); }
                if (max > 0 && buf.Count + b.Count > max) { res.Add(Tuple.Create(start, buf.ToArray())); buf.Clear(); start = from; }
                buf.AddRange(b);
            };
            Action flush = () => { if (lit > 0) emit(2, lit, p - lit, 0); lit = 0; };
            while (p < N)
            {
                int a = 0, r = 1, u = 0; while (a < 319 && p + a < N && cur[p + a] == old[p + a]) a++; while (r < 319 && p + r < N && cur[p + r] == cur[p]) r++; if (p >= W) while (u < 319 && p + u < N && cur[p + u] == cur[p + u - W]) u++;
                if (a >= 2 && a >= r - 1 && a >= u) { flush(); emit(0, a, p, 0); p += a; } else if (u >= 3 && u >= r - 1) { flush(); emit(3, u, p, 0); p += u; } else if (r >= 4) { flush(); emit(1, r, p, cur[p]); p += r; }
                else { p++; if (++lit == lim) flush(); }
            }
            flush(); res.Add(Tuple.Create(start, buf.ToArray())); return res;
        }
        public static byte[] Pack(List<byte[]> idx, IList<int> ms, byte[] pal)
        {
            int n = pal.Length / 3; bool packed = n <= 16; var o = new List<byte> { (byte)idx.Count, (byte)(idx.Count >> 8), (byte)n, (byte)(packed ? 1 : 0) }; o.AddRange(Pal565(pal)); var old = new byte[N];
            for (int i = 0; i < idx.Count; i++) { o.Add((byte)Math.Max(2, Math.Min(255, ms[i] / 10))); o.AddRange(Ops(idx[i], old, packed)[0].Item2); old = idx[i]; } return o.ToArray();
        }
        /// <summary>Komplett: Bilder (BGRA 160 x 80) zu Pad-Daten. shown = so sieht es auf dem Pad aus.</summary>
        public static byte[] Encode(Clip c, int colors, bool soft, out byte[] pal, out List<byte[]> shown, int keep = -1) { pal = Palette(c.Frames, colors); var m = new Mapper(pal, soft ? colors <= 16 ? 34 : colors <= 32 ? 22 : 14 : 0, keep >= 0 ? keep : colors <= 16 ? 7 : 5); shown = c.Frames.Select(m.Map).ToList(); return Pack(shown, c.Ms, pal); }
        public static int Slots(int bytes) { return (bytes + Link.ImgBytes - 1) / Link.ImgBytes; }
        public static BitmapSource Show(byte[] idx, byte[] pal) { var b = BitmapSource.Create(W, H, 96, 96, PixelFormats.Indexed8, new BitmapPalette(Enumerable.Range(0, pal.Length / 3).Select(i => Color.FromRgb(pal[i * 3], pal[i * 3 + 1], pal[i * 3 + 2])).ToList()), idx, W); b.Freeze(); return b; }
        /// <summary>Entpackt wie die Firmware (für Vorschau und Prüfung).</summary>
        public static List<byte[]> Unpack(byte[] d, out byte[] pal, out List<int> ms, int maxFrames = 9999)
        {
            int q = 0; Func<int> rd = () => q < d.Length ? d[q++] : 0; int n = rd(); n |= rd() << 8; int c = rd(), pk = rd(); pal = new byte[Math.Max(1, c) * 3]; for (int i = 0; i < c; i++) { int v = rd() << 8; v |= rd(); pal[i * 3] = (byte)((v >> 11) * 255 / 31); pal[i * 3 + 1] = (byte)((v >> 5 & 63) * 255 / 63); pal[i * 3 + 2] = (byte)((v & 31) * 255 / 31); }
            ms = new List<int>(); var r = new List<byte[]>(); var cv = new byte[N];
            for (int f = 0; f < n && f < maxFrames && q < d.Length; f++)
            {
                ms.Add(rd() * 10);
                for (int p = 0; p < N && q < d.Length;) { int k = rd(), op = k >> 6, l = (k & 63) + 1; if (l == 64) l += rd(); l = Math.Min(l, N - p); int v = op == 1 ? rd() : 0; for (int i = 0; i < l; i++, p++) if (op == 1) cv[p] = (byte)v; else if (op == 2) { if (pk == 0) cv[p] = (byte)rd(); else if ((i & 1) == 0) { v = rd(); cv[p] = (byte)(v >> 4); } else cv[p] = (byte)(v & 15); } else if (op == 3 && p >= W) cv[p] = cv[p - W]; }
                r.Add((byte[])cv.Clone());
            }
            return r;
        }
        public static byte[] Bgra(Action<DrawingContext> draw)
        {
            var v = new DrawingVisual(); RenderOptions.SetBitmapScalingMode(v, BitmapScalingMode.HighQuality); using (var d = v.RenderOpen()) { d.DrawRectangle(Brushes.Black, null, new Rect(0, 0, W, H)); draw(d); }
            var b = new RenderTargetBitmap(W, H, 96, 96, PixelFormats.Pbgra32); b.Render(v); var px = new byte[N * 4]; b.CopyPixels(px, W * 4, 0); return px;
        }
    }

    /// <summary>Fertige Animationen, die Pad Studio selbst zeichnet.</summary>
    public static class Vorlage
    {
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)] static extern uint PrivateExtractIcons(string f, int i, int cx, int cy, IntPtr[] h, uint[] id, uint n, uint fl);
        [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
        /// <summary>Symbol aus einem Programm auf diesem PC oder ein eigenes Bild.</summary>
        public static BitmapSource Icon(string file)
        {
            try
            {
                var x = System.IO.Path.GetExtension(file).ToLowerInvariant(); if (x != ".exe" && x != ".ico" && x != ".dll") return ImageDlg.Load(file);
                var h = new IntPtr[1]; if (PrivateExtractIcons(file, 0, 256, 256, h, new uint[1], 1, 0) == 0 || h[0] == IntPtr.Zero) return null;
                try { var b = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(h[0], Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions()); b.Freeze(); return b; } finally { DestroyIcon(h[0]); }
            }
            catch (Exception e) { Log.Write("Symbol: " + e.Message); return null; }
        }
        public static string AppPath(string exe)
        {
            foreach (var r in new[] { Microsoft.Win32.Registry.CurrentUser, Microsoft.Win32.Registry.LocalMachine }) using (var k = r.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\" + exe)) { var p = (k?.GetValue("") as string ?? "").Trim('"'); if (p != "" && System.IO.File.Exists(p)) return p; }
            return null;
        }
        static readonly Typeface Bold = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal), Semi = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
        public static FormattedText Ft(string s, double size, Brush b, bool bold = true) { return new FormattedText(s, System.Globalization.CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, bold ? Bold : Semi, size, b, 1.0); }
        static double E(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }
        static double FitSize(string s, double w, double max) { if (string.IsNullOrEmpty(s)) return max; double k = Ft(s, 100, Brushes.White).WidthIncludingTrailingWhitespace / 100; return Math.Max(8, Math.Min(max, w / k)); }
        static Brush Bg(Color c, double x) { var g = new RadialGradientBrush { Center = new Point(x, .5), GradientOrigin = new Point(x, .5), RadiusX = .75, RadiusY = 1.1 }; g.GradientStops.Add(new GradientStop(Color.FromRgb((byte)(c.R * .34 + 6), (byte)(c.G * .34 + 6), (byte)(c.B * .34 + 8)), 0)); g.GradientStops.Add(new GradientStop(Color.FromRgb(6, 7, 11), 1)); return g; }

        /// <summary>Symbol dreht sich ein, danach erscheint der Name Buchstabe für Buchstabe.</summary>
        public static Anim.Clip Logo(BitmapSource icon, string title, string sub, Color c)
        {
            title = title ?? ""; sub = sub ?? ""; var a = new SolidColorBrush(Light(c)); var clip = new Anim.Clip(); double x0 = icon != null ? 63 : 12, w = 160 - x0 - 7, s1 = FitSize(title, w, sub == "" ? 24 : 21), s2 = FitSize(sub, w, 13); var bg = Bg(c, icon != null ? .2 : .5);
            double h1 = Ft("Ag", s1, a).Height, h2 = sub == "" ? 0 : Ft("Ag", s2, a, false).Height, y1 = 40 - (h1 + h2) / 2;
            Action<double, int, int, bool, int> add = (rot, n1, n2, caret, ms) =>
            {
                clip.Frames.Add(Anim.Bgra(d =>
                {
                    d.DrawRectangle(bg, null, new Rect(0, 0, 160, 80));
                    if (icon != null) { double k = Math.Cos(rot), z = Math.Max(.05, Math.Abs(k)), iw = 46 * z, sc = Math.Min(1, 46.0 / Math.Max(icon.PixelWidth, icon.PixelHeight)); double r = icon.PixelWidth / (double)icon.PixelHeight, wi = r >= 1 ? 46 : 46 * r, hi = r >= 1 ? 46 / r : 46; d.DrawEllipse(new SolidColorBrush(Color.FromArgb(110, 0, 0, 0)), null, new Point(32, 67), 16 * z + 4, 3.2); d.PushTransform(new ScaleTransform(z, 1, 32, 39)); d.DrawImage(icon, new Rect(32 - wi / 2, 39 - hi / 2, wi, hi)); d.Pop(); }
                    var t = Ft(title.Substring(0, n1), s1, Brushes.White); d.DrawText(Ft(title.Substring(0, n1), s1, new SolidColorBrush(Color.FromArgb(150, 0, 0, 0))), new Point(x0 + 1.2, y1 + 1.4)); d.DrawText(t, new Point(x0, y1));
                    if (sub != "") d.DrawText(Ft(sub.Substring(0, n2), s2, a, false), new Point(x0 + .5, y1 + h1 - 1));
                    if (caret) { bool two = n1 == title.Length && sub != "" && n2 > 0; double cx = two ? x0 + 2 + Ft(sub.Substring(0, n2), s2, a, false).WidthIncludingTrailingWhitespace : x0 + 2 + t.WidthIncludingTrailingWhitespace; d.DrawRectangle(a, null, new Rect(Math.Round(cx), two ? y1 + h1 + 1 : y1 + s1 * .32, 2, two ? s2 : s1 * .86)); }
                })); clip.Ms.Add(ms);
            };
            if (icon != null) for (int i = 0; i < 18; i++) add(Math.PI * 2 * E(i / 18.0), 0, 0, false, 70);
            for (int b = 0; b < 2; b++) { add(0, 0, 0, true, 260); add(0, 0, 0, false, 200); }
            for (int i = 1; i <= title.Length; i++) add(0, i, 0, true, 110); for (int i = 1; i <= sub.Length; i++) add(0, title.Length, i, true, 80);
            for (int b = 0; b < 4; b++) { add(0, title.Length, sub.Length, false, 420); add(0, title.Length, sub.Length, true, 420); } add(0, title.Length, sub.Length, false, 1200);
            for (int i = title.Length - 2; i > 0; i -= 2) add(0, i, 0, true, 50); return clip;
        }
        /// <summary>Filmklappe schlägt zu, Filmstreifen läuft, der Fortschritt wandert.</summary>
        public static Anim.Clip Film(string title, Color c)
        {
            var clip = new Anim.Clip(); var a = new SolidColorBrush(Light(c)); var bg = new SolidColorBrush(Color.FromRgb((byte)(c.R * .10 + 15), (byte)(c.G * .10 + 16), (byte)(c.B * .10 + 22))); double s1 = FitSize(title, 82, 24); var dark = new SolidColorBrush(Color.FromRgb(38, 42, 52)); var edge = new SolidColorBrush(Color.FromRgb(72, 78, 94)); const int F = 48;
            for (int f = 0; f < F; f++)
            {
                double t = f / (double)F, ang = f < 6 ? -26 * E(f / 5.0) : f < 9 ? -26 * (1 - (f - 5) / 3.0) : f == 9 ? -5 : 0; int fi = f;
                clip.Frames.Add(Anim.Bgra(d =>
                {
                    d.DrawRectangle(bg, null, new Rect(0, 0, 160, 80));
                    foreach (var y in new[] { 0.0, 70.0 }) { d.DrawRectangle(new SolidColorBrush(Color.FromRgb(14, 15, 20)), null, new Rect(0, y, 160, 10)); for (int i = -1; i < 14; i++) d.DrawRoundedRectangle(edge, null, new Rect(i * 12 + 12 - fi % 12 + (y > 0 ? 0 : 4), y + 2.5, 7, 5), 1.5, 1.5); }
                    d.DrawRoundedRectangle(dark, new Pen(edge, 1), new Rect(12.5, 34.5, 46, 28), 3, 3); Stripes(d, 12.5, 27.5, 0, dark, edge); d.PushTransform(new RotateTransform(ang, 14, 27)); Stripes(d, 12.5, 19.5, 1, dark, edge); d.Pop();
                    double pu = fi > 9 && fi < 16 ? 1 + .22 * Math.Sin((fi - 9) / 7.0 * Math.PI) : 1; d.PushTransform(new ScaleTransform(pu, pu, 36, 48.5)); d.DrawGeometry(a, null, Geometry.Parse("M 31,41.5 L 43.5,48.5 L 31,55.5 Z")); d.Pop();
                    var tx = Ft(title, s1, Brushes.White); d.DrawText(Ft(title, s1, new SolidColorBrush(Color.FromArgb(150, 0, 0, 0))), new Point(68.2, 38.4 - tx.Height / 2)); d.DrawText(tx, new Point(67, 37 - tx.Height / 2));
                    d.DrawRoundedRectangle(edge, null, new Rect(68, 57, 82, 4), 2, 2); double pr = Math.Max(4, 82 * Math.Max(0, (fi - 9) / (double)(F - 10))); d.DrawRoundedRectangle(a, null, new Rect(68, 57, pr, 4), 2, 2); d.DrawEllipse(Brushes.White, null, new Point(68 + pr - 1, 59), 3.4, 3.4);
                })); clip.Ms.Add(100);
            }
            return clip;
        }
        static void Stripes(DrawingContext d, double x, double y, int o, Brush dark, Brush edge) { var r = new Rect(x, y, 46, 7); d.DrawRoundedRectangle(dark, new Pen(edge, 1), r, 1.5, 1.5); d.PushClip(new RectangleGeometry(r, 1.5, 1.5)); for (int i = 0; i < 5; i++) { double a = x + i * 11 + (o == 1 ? 2 : 5); d.DrawGeometry(Brushes.White, null, Geometry.Parse(FormattableString.Invariant($"M {a},{y} L {a + 5.5},{y} L {a + (o == 1 ? 1.5 : 9.5)},{y + 7} L {a - (o == 1 ? 4 : -4)},{y + 7} Z"))); } d.Pop(); }
        public static Color Light(Color c) { double m = Math.Max(c.R, Math.Max((int)c.G, c.B)); if (m < 1) return Colors.White; double k = Math.Max(1, 235 / m); return Color.FromRgb((byte)Math.Min(255, c.R * k), (byte)Math.Min(255, c.G * k), (byte)Math.Min(255, c.B * k)); }
        /// <summary>Kräftige Hauptfarbe eines Symbols.</summary>
        public static Color MainColor(BitmapSource b)
        {
            if (b == null) return Color.FromRgb(255, 59, 71); var s = new FormatConvertedBitmap(new TransformedBitmap(b, new ScaleTransform(32.0 / b.PixelWidth, 32.0 / b.PixelHeight)), PixelFormats.Bgra32, null, 0); int w = s.PixelWidth, h = s.PixelHeight; var px = new byte[w * h * 4]; s.CopyPixels(px, w * 4, 0); double r = 0, g = 0, bl = 0, sum = 0;
            for (int i = 0; i < w * h; i++) { int B = px[i * 4], G = px[i * 4 + 1], R = px[i * 4 + 2]; double q = (Math.Max(R, Math.Max(G, B)) - Math.Min(R, Math.Min(G, B))) / 255.0; q = q * q * px[i * 4 + 3]; r += R * q; g += G * q; bl += B * q; sum += q; }
            return sum < 5 ? Color.FromRgb(120, 170, 255) : Color.FromRgb((byte)(r / sum), (byte)(g / sum), (byte)(bl / sum));
        }
    }
}
