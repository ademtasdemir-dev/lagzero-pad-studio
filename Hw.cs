using System;
using System.Collections.Generic;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace PadStudio
{
    /// <summary>Messwerte des PCs: aus HWiNFO (gemeinsamer Speicher), sonst von NVIDIA-Treiber und Windows. NaN = nicht verfügbar.</summary>
    public class HwData { public double CpuT = double.NaN, CpuMhz = double.NaN, CpuLoad = double.NaN, CpuW = double.NaN, GpuT = double.NaN, GpuMhz = double.NaN, GpuLoad = double.NaN, GpuW = double.NaN, Fps = double.NaN, Low1 = double.NaN, FrameMs = double.NaN, Ram = double.NaN, RamGb = double.NaN; public bool HwInfo; public string CpuName = "CPU", GpuName = "GPU"; }
    public static class Hw
    {
        static HwData last; static int at; static readonly object L0 = new object();
        public static HwData Get() { lock (L0) { if (last != null && unchecked(Environment.TickCount - at) < 900) return last; var d = new HwData(); try { d.HwInfo = HwInfo(d); } catch (Exception e) { Note("HWiNFO", e); } try { Nv(d); } catch (Exception e) { Note("NVIDIA", e); } try { Win(d); } catch (Exception e) { Note("Windows", e); } last = d; at = Environment.TickCount; return d; } }
        static string noted = ""; static void Note(string n, Exception e) { if (noted.Contains(n)) return; noted += n; Log.Write(n + "-Werte: " + e.Message); }

        // ---------- HWiNFO ----------
        public class Reading { public uint Type; public string Sensor, Name, Unit; public double Value; }
        /// <summary>null = „Shared Memory Support“ ist in HWiNFO aus.</summary>
        public static List<Reading> ReadHwInfo()
        {
            MemoryMappedFile m; try { m = MemoryMappedFile.OpenExisting("Global\\HWiNFO_SENS_SM2", MemoryMappedFileRights.Read); } catch (System.IO.FileNotFoundException) { return null; } catch (UnauthorizedAccessException) { return null; }
            using (m) using (var v = m.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read))
            {
                if (v.ReadUInt32(0) != 0x53695748) return null; // „HWiS“, sonst abgelaufen
                long so = v.ReadUInt32(20), ss = v.ReadUInt32(24), sn = v.ReadUInt32(28), ro = v.ReadUInt32(32), rs = v.ReadUInt32(36), rn = v.ReadUInt32(40); if (ss < 264 || rs < 316 || sn > 2000 || rn > 20000) return null;
                var b = new byte[128]; Func<long, int, string> str = (o, n) => { v.ReadArray(o, b, 0, n); int i = Array.IndexOf(b, (byte)0, 0, n); return Encoding.Default.GetString(b, 0, i < 0 ? n : i); };
                var names = new string[sn]; for (long i = 0; i < sn; i++) names[i] = str(so + i * ss + 8, 128); var r = new List<Reading>();
                for (long i = 0; i < rn; i++) { long o = ro + i * rs; uint t = v.ReadUInt32(o), q = v.ReadUInt32(o + 4); if (t == 0) continue; r.Add(new Reading { Type = t, Sensor = q < sn ? names[q] : "", Name = str(o + 12, 128), Unit = str(o + 268, 16), Value = v.ReadDouble(o + 284) }); }
                return r;
            }
        }
        static bool HwInfo(HwData d) { var r = ReadHwInfo(); if (r == null) return false; Fill(d, r); return true; }
        static double First(List<Reading> r, uint type, params string[] pat) { foreach (var p in pat) foreach (var x in r) if ((type == 0 || x.Type == type) && Regex.IsMatch(x.Name, p, RegexOptions.IgnoreCase)) return x.Value; return double.NaN; }
        public static void Fill(HwData d, List<Reading> r)
        {
            d.CpuT = First(r, 1, @"^CPU Package$", @"^CPU \(Tctl/Tdie\)", @"^CPU \(Tctl", @"^CPU Die \(average\)", @"^Core Max$", @"^CPU Entire", @"^CPU$"); d.CpuLoad = First(r, 7, @"^Total CPU Usage$", @"^Total CPU Util"); d.CpuW = First(r, 5, @"^CPU Package Power", @"^CPU PPT");
            double mx = 0; foreach (var x in r) if (x.Type == 6 && Regex.IsMatch(x.Name, @"^(P-core |E-core |Core )\d+( T0)? (Effective )?Clock|^(P-core |E-core |Core )\d+ .*Clock", RegexOptions.IgnoreCase) && !x.Name.Contains("Effective") && x.Value < 9000) mx = Math.Max(mx, x.Value); if (mx > 0) d.CpuMhz = mx;
            d.GpuT = First(r, 1, @"^GPU Temperature$", @"^GPU Temp"); d.GpuMhz = First(r, 6, @"^GPU Clock$", @"^GPU Graphics Clock"); d.GpuLoad = First(r, 7, @"^GPU Core Load$", @"^GPU Utilization", @"^GPU D3D Usage"); d.GpuW = First(r, 5, @"^GPU Power$", @"^Total Graphics Power", @"^Total Board Power");
            d.Fps = Pos(First(r, 0, @"^Framerate \(Displayed\)( \(avg\))?$", @"^Framerate \(Presented\)( \(avg\))?$", @"^Framerate( \(avg\))?$")); d.Low1 = Pos(First(r, 0, @"^Framerate.*\(?1% Low", @"1% Low")); d.FrameMs = Pos(First(r, 0, @"^Frame Time \(Displayed\)", @"^Frame Time \(Presented\)", @"^Frame Time( \(avg\))?$"));
            if (double.IsNaN(d.FrameMs) && d.Fps > 0) d.FrameMs = 1000 / d.Fps;
        }
        static double Pos(double v) { return v > .5 ? v : double.NaN; }

        // ---------- NVIDIA ----------
        [DllImport("nvml.dll")] static extern int nvmlInit_v2(); [DllImport("nvml.dll")] static extern int nvmlDeviceGetHandleByIndex_v2(uint i, out IntPtr h); [DllImport("nvml.dll")] static extern int nvmlDeviceGetTemperature(IntPtr h, int s, out uint t); [DllImport("nvml.dll")] static extern int nvmlDeviceGetClockInfo(IntPtr h, int t, out uint c); [DllImport("nvml.dll")] static extern int nvmlDeviceGetPowerUsage(IntPtr h, out uint mw);
        [StructLayout(LayoutKind.Sequential)] struct Util { public uint gpu, mem; } [DllImport("nvml.dll")] static extern int nvmlDeviceGetUtilizationRates(IntPtr h, out Util u);
        static IntPtr nv; static bool nvTried;
        static void Nv(HwData d)
        {
            if (!nvTried) { nvTried = true; if (nvmlInit_v2() != 0 || nvmlDeviceGetHandleByIndex_v2(0, out nv) != 0) nv = IntPtr.Zero; } if (nv == IntPtr.Zero) return; uint x; Util u;
            if (double.IsNaN(d.GpuT) && nvmlDeviceGetTemperature(nv, 0, out x) == 0) d.GpuT = x; if (double.IsNaN(d.GpuMhz) && nvmlDeviceGetClockInfo(nv, 0, out x) == 0) d.GpuMhz = x; if (double.IsNaN(d.GpuLoad) && nvmlDeviceGetUtilizationRates(nv, out u) == 0) d.GpuLoad = u.gpu; if (double.IsNaN(d.GpuW) && nvmlDeviceGetPowerUsage(nv, out x) == 0) d.GpuW = x / 1000.0;
        }

        // ---------- Windows ----------
        [StructLayout(LayoutKind.Sequential)] struct Mem { public uint len, load; public ulong tot, free, a, b, c, d, e; } [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref Mem m); [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out long idle, out long kernel, out long user);
        [DllImport("pdh.dll", CharSet = CharSet.Unicode)] static extern int PdhOpenQuery(string s, IntPtr u, out IntPtr q); [DllImport("pdh.dll", CharSet = CharSet.Unicode)] static extern int PdhAddEnglishCounter(IntPtr q, string p, IntPtr u, out IntPtr c); [DllImport("pdh.dll")] static extern int PdhCollectQueryData(IntPtr q); [StructLayout(LayoutKind.Explicit)] struct PV { [FieldOffset(0)] public int s; [FieldOffset(8)] public double v; } [DllImport("pdh.dll")] static extern int PdhGetFormattedCounterValue(IntPtr c, int f, IntPtr t, out PV v);
        static long i0, t0; static IntPtr pq, pc; static double baseMhz;
        static void Win(HwData d)
        {
            var m = new Mem { len = (uint)Marshal.SizeOf(typeof(Mem)) }; if (GlobalMemoryStatusEx(ref m)) { d.Ram = m.load; d.RamGb = (m.tot - m.free) / 1073741824.0; }
            long i, k, u; if (GetSystemTimes(out i, out k, out u)) { long t = k + u; if (t0 != 0 && t > t0 && double.IsNaN(d.CpuLoad)) d.CpuLoad = Math.Max(0, 100.0 * (1 - (i - i0) / (double)(t - t0))); i0 = i; t0 = t; }
            if (!double.IsNaN(d.CpuMhz)) return;
            if (pq == IntPtr.Zero) { using (var r = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0")) baseMhz = Convert.ToDouble(r?.GetValue("~MHz") ?? 0); if (PdhOpenQuery(null, IntPtr.Zero, out pq) != 0) pq = new IntPtr(-1); else if (PdhAddEnglishCounter(pq, @"\Processor Information(_Total)\% Processor Performance", IntPtr.Zero, out pc) != 0) pc = IntPtr.Zero; }
            PV v; if (pc != IntPtr.Zero && PdhCollectQueryData(pq) == 0 && PdhGetFormattedCounterValue(pc, 0x200, IntPtr.Zero, out v) == 0 && v.v > 1 && baseMhz > 0) d.CpuMhz = baseMhz * v.v / 100;
        }
    }
}
