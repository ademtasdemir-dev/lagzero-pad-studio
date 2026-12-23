using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace PadStudio
{
    /// <summary>Gesamtlautstärke und Musik-Pegel für die LEDs. Es wird nichts aufgenommen oder gespeichert.</summary>
    public static class Sound
    {
        [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class Enumerator { }
        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IEnum { [PreserveSig] int EnumAudioEndpoints(int f, int m, out ICol c); [PreserveSig] int GetDefault(int flow, int role, out IDev d); [PreserveSig] int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IDev d); }
        [ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface ICol { [PreserveSig] int GetCount(out int n); [PreserveSig] int Item(int i, out IDev d); }
        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IDev { [PreserveSig] int Activate(ref Guid id, int ctx, IntPtr p, [MarshalAs(UnmanagedType.IUnknown)] out object o); [PreserveSig] int OpenProps(int m, out IntPtr p); [PreserveSig] int GetId([MarshalAs(UnmanagedType.LPWStr)] out string id); }
        [ComImport, Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IVol { [PreserveSig] int a(); [PreserveSig] int b(); [PreserveSig] int c(); [PreserveSig] int d(); [PreserveSig] int SetScalar(float v, ref Guid c); [PreserveSig] int f(); [PreserveSig] int GetScalar(out float v); [PreserveSig] int h(); [PreserveSig] int i(); [PreserveSig] int j(); [PreserveSig] int k(); [PreserveSig] int SetMute(bool m, ref Guid c); [PreserveSig] int GetMute(out bool m); }
        [ComImport, Guid("1CB9AD4C-DBFA-4C32-B178-C2F568A703B2"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IClient { [PreserveSig] int Initialize(int mode, int flags, long dur, long per, IntPtr fmt, IntPtr sess); [PreserveSig] int GetBufferSize(out uint n); [PreserveSig] int GetStreamLatency(out long l); [PreserveSig] int GetCurrentPadding(out uint n); [PreserveSig] int IsFormatSupported(int m, IntPtr f, out IntPtr c); [PreserveSig] int GetMixFormat(out IntPtr f); [PreserveSig] int GetDevicePeriod(out long a, out long b); [PreserveSig] int Start(); [PreserveSig] int Stop(); [PreserveSig] int Reset(); [PreserveSig] int SetEventHandle(IntPtr h); [PreserveSig] int GetService(ref Guid id, [MarshalAs(UnmanagedType.IUnknown)] out object o); }
        [ComImport, Guid("C8ADBD64-E71E-48A0-A4DE-185C395CD317"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface ICapture { [PreserveSig] int GetBuffer(out IntPtr d, out uint n, out uint flags, out ulong a, out ulong b); [PreserveSig] int ReleaseBuffer(uint n); [PreserveSig] int GetNextPacketSize(out uint n); }

        static IVol Vol(IDev d) { object o; var g = typeof(IVol).GUID; return d != null && d.Activate(ref g, 23, IntPtr.Zero, out o) == 0 ? (IVol)o : null; }
        /// <summary>Gesamtlautstärke 0..100, -1 = stumm, -2 = kein Gerät.</summary>
        public static int Master() { try { IDev d; if (((IEnum)new Enumerator()).GetDefault(0, 1, out d) != 0) return -2; var v = Vol(d); if (v == null) return -2; bool m; v.GetMute(out m); float f; v.GetScalar(out f); return m ? -1 : (int)Math.Round(f * 100); } catch { return -2; } }

        /// <summary>Nächster Rasterwert: 43 % lauter in 5er-Schritten = 45 %, leiser = 40 %.</summary>
        public static int NextStep(int now, bool up, int step) { step = Math.Max(1, step); return Math.Max(0, Math.Min(100, up ? (now / step + 1) * step : now <= 0 ? 0 : (now - 1) / step * step)); }
        public static void StepMaster(bool up, int step)
        {
            try { IDev d; if (((IEnum)new Enumerator()).GetDefault(0, 1, out d) != 0) return; var v = Vol(d); if (v == null) return; float f; v.GetScalar(out f); var g = Guid.Empty; v.SetScalar(NextStep((int)Math.Round(f * 100), up, step) / 100f, ref g); bool m; v.GetMute(out m); if (up && m) v.SetMute(false, ref g); } catch (Exception e) { Log.Write("Lautstärke: " + e.Message); }
        }

        // ---------- Musik ----------
        public class Bands
        {
            double a, b, k1, k2; readonly double[] e = new double[3], top = { .02, .01, .006 }; int n; public readonly byte[] Out = new byte[3];
            public Bands(int rate) { k1 = 1 - Math.Exp(-2 * Math.PI * 160 / rate); k2 = 1 - Math.Exp(-2 * Math.PI * 2200 / rate); }
            public void Add(double x) { a += k1 * (x - a); b += k2 * (x - b); double m = b - a, h = x - b; e[0] += a * a; e[1] += m * m; e[2] += h * h; n++; }
            public void Flush()
            {
                for (int i = 0; i < 3; i++)
                {
                    double r = n > 0 ? Math.Sqrt(e[i] / n) : 0; e[i] = 0; top[i] = Math.Max(Math.Max(top[i] * .997, r), Math.Max(.0015 / (1 + i), top.Max() * .09)); // leise Bänder nicht künstlich hochziehen
                    int v = r < .0004 ? 0 : (int)(255 * Math.Pow(r / top[i], 1.7)); Out[i] = (byte)Math.Max(v, Out[i] * 78 / 100);
                }
                n = 0;
            }
        }
        /// <summary>20 Balken (0..76) aus 2048 Werten, tiefe Töne links.</summary>
        public class Spectrum
        {
            const int N = 2048; readonly double[] ring = new double[N], re = new double[N], im = new double[N], win = new double[N]; readonly int[] lo = new int[21]; int pos; double top = -34; readonly double[] cur = new double[20], mean = new double[20], dev = new double[20]; bool init;
            public Spectrum(int rate) { for (int i = 0; i < N; i++) win[i] = .5 - .5 * Math.Cos(2 * Math.PI * i / (N - 1)); for (int i = 0; i <= 20; i++) lo[i] = Math.Max(1, (int)Math.Round(45 * Math.Pow(14000.0 / 45, i / 20.0) * N / rate)); for (int i = 1; i <= 20; i++) if (lo[i] <= lo[i - 1]) lo[i] = lo[i - 1] + 1; }
            public void Add(double x) { ring[pos] = x; pos = (pos + 1) & (N - 1); }
            public byte[] Get()
            {
                for (int i = 0; i < N; i++) { int r = 0; for (int b = 0, v = i; b < 11; b++, v >>= 1) r = r << 1 | v & 1; re[r] = ring[(pos + i) & (N - 1)] * win[i]; im[r] = 0; }
                for (int s = 2; s <= N; s <<= 1) { double w = -2 * Math.PI / s; for (int k = 0; k < s / 2; k++) { double c = Math.Cos(w * k), d = Math.Sin(w * k); for (int i = k; i < N; i += s) { int j = i + s / 2; double x = re[j] * c - im[j] * d, y = re[j] * d + im[j] * c; re[j] = re[i] - x; im[j] = im[i] - y; re[i] += x; im[i] += y; } } }
                var o = new byte[20]; var db = new double[20]; double mx = -120;
                for (int b = 0; b < 20; b++) { double e = 0; for (int i = lo[b]; i < lo[b + 1] && i < N / 2; i++) e = Math.Max(e, re[i] * re[i] + im[i] * im[i]); db[b] = 10 * Math.Log10(e / (N * N / 16.0) + 1e-12) + b * 1.1; mx = Math.Max(mx, db[b]); }
                top = Math.Max(mx, Math.Max(-46, top - .06)); bool snd = mx > -75;
                // Jede Tonlage wird an ihrem eigenen Mittelwert gemessen: So bewegt sich auch laute, dichte Musik, statt oben zu kleben.
                if (snd && !init) { init = true; for (int b = 0; b < 20; b++) { mean[b] = db[b]; dev[b] = 5; } }
                for (int b = 0; b < 20; b++) { double v = 0; if (snd) { double e = db[b] - mean[b]; mean[b] += e * (Math.Abs(e) > 12 ? .05 : .018); dev[b] += (Math.Abs(e) - dev[b]) * .018; v = Math.Max(0, Math.Min(1, .32 + e / (Math.Max(dev[b], 2.5) * 4))) * (.55 + .45 * Math.Max(0, Math.Min(1, (db[b] - top + 45) / 45))) * 76; } cur[b] = v > cur[b] ? cur[b] + (v - cur[b]) * .7 : Math.Max(v, cur[b] * .84); o[b] = (byte)(cur[b] < 1 ? 0 : cur[b]); }
                return o;
            }
        }
        public static volatile bool WantBars; static Thread th; static volatile bool run;
        public static bool Running { get { return run; } }
        public static void Music(bool on)
        {
            if (on == run) return; run = on; if (!on) return;
            th = new Thread(() => { while (run) { try { Capture(); } catch (Exception e) { Log.Write("Musik: " + e.Message); } if (run) Thread.Sleep(1500); } }) { IsBackground = true, Name = "Musik" }; th.Start();
        }
        static string DefOut() { IDev d; string id; return ((IEnum)new Enumerator()).GetDefault(0, 1, out d) == 0 && d.GetId(out id) == 0 ? id : ""; }
        static void Capture()
        {
            IDev d; if (((IEnum)new Enumerator()).GetDefault(0, 1, out d) != 0) return; string id; d.GetId(out id);
            object o; var g = typeof(IClient).GUID; Check(d.Activate(ref g, 23, IntPtr.Zero, out o)); var c = (IClient)o; IntPtr f; Check(c.GetMixFormat(out f));
            int ch = Marshal.ReadInt16(f, 2), rate = Marshal.ReadInt32(f, 4), bits = Marshal.ReadInt16(f, 14), tag = (ushort)Marshal.ReadInt16(f, 0); bool fl = tag == 3 || tag == 0xFFFE && Marshal.ReadInt16(f, 24) == 3;
            Check(c.Initialize(0, 0x20000, 1000000, 0, f, IntPtr.Zero)); Marshal.FreeCoTaskMem(f); g = typeof(ICapture).GUID; Check(c.GetService(ref g, out o)); var cap = (ICapture)o; Check(c.Start());
            var b = new Bands(rate); var sp = new Spectrum(rate); float[] buf = new float[0]; int loop = 0, got = 0, quiet = 0;
            try
            {
                while (run)
                {
                    Thread.Sleep(16); uint n;
                    while (cap.GetNextPacketSize(out n) == 0 && n > 0)
                    {
                        IntPtr p; uint k, fg; ulong x, y; Check(cap.GetBuffer(out p, out k, out fg, out x, out y));
                        if ((fg & 2) == 0 && fl && bits == 32) { int t = (int)k * ch; if (buf.Length < t) buf = new float[t]; Marshal.Copy(p, buf, 0, t); for (int i = 0; i < t; i += ch) { double v = ch > 1 ? (buf[i] + buf[i + 1]) * .5 : buf[i]; b.Add(v); sp.Add(v); } }
                        else if ((fg & 2) == 0 && bits == 16) for (int i = 0; i < k; i++) { double v = Marshal.ReadInt16(p, i * ch * 2) / 32768.0; b.Add(v); sp.Add(v); }
                        Check(cap.ReleaseBuffer(k)); got += (int)k;
                    }
                    if (got == 0) { if (++quiet > 3) for (int i = 0; i < rate / 60; i++) sp.Add(0); } else quiet = 0; got = 0;
                    b.Flush(); if (App.Cfg.Dev.LedMode == 6) Link.Levels(b.Out[0], b.Out[1], b.Out[2]); if (WantBars && loop % 2 == 0) Link.Bars(sp.Get()); if (++loop % 120 == 0 && DefOut() != id) return;
                }
            }
            finally { c.Stop(); Marshal.ReleaseComObject(cap); Marshal.ReleaseComObject(c); }
        }
        static void Check(int hr) { if (hr != 0) Marshal.ThrowExceptionForHR(hr); }
    }
}
