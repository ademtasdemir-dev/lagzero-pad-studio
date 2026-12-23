using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;

namespace PadStudio
{
    /// <summary>Einstellungen, die im Pad liegen (settings_t in config.h der Firmware).</summary>
    public class Dev
    {
        public int LedMode { get; set; } = 3;
        public int LedBright { get; set; } = 100;
        public int LedSpeed { get; set; } = 4;
        public string[] Colors { get; set; } = { "#FF1923", "#FF1923", "#FF1923" };
        public int ColorMode { get; set; }
        public int ColorSec { get; set; } = 5;
        public int VolStep { get; set; } = 2;
        public int VisStyle { get; set; }
        public int ClockStyle { get; set; }
        public int ClockPages { get; set; } = 31;
        public int ClockSec { get; set; } = 6;
        public bool ClockSeconds { get; set; } = true;
        public bool KnobAudio { get; set; } = true;
        public bool KnobMenu { get; set; } = true;
        public int IdleMode { get; set; } = 1;
        public int IdleImage { get; set; }
        public int IdleSec { get; set; } = 60;
        public int SlideSec { get; set; } = 8;
        public int DispBright { get; set; } = 100;
        public bool SleepDark { get; set; }
        public int BootImage { get; set; }
        public bool ShowVolume { get; set; } = true;

        static byte B(int v, int lo, int hi) { return (byte)Math.Max(lo, Math.Min(hi, v)); }
        public static byte[] Rgb(string s) { try { var n = Convert.ToInt32((s ?? "").TrimStart('#'), 16); return new[] { (byte)(n >> 16), (byte)(n >> 8), (byte)n }; } catch { return new byte[] { 255, 25, 35 }; } }
        public byte[] Bytes(Config c)
        {
            var b = new byte[32]; b[0] = B(LedMode, 0, 6); b[1] = B(LedBright, 0, 100); b[2] = B(LedSpeed, 1, 10);
            for (int i = 0; i < 3; i++) Rgb(Colors != null && Colors.Length > i ? Colors[i] : "#FF1923").CopyTo(b, 3 + 3 * i);
            b[12] = B(IdleMode, 0, 5); b[13] = B(IdleImage, 0, 12); int s = Math.Max(3, Math.Min(3600, IdleSec)); b[14] = (byte)s; b[15] = (byte)(s >> 8); b[16] = B(SlideSec, 1, 120);
            b[17] = B(DispBright, 5, 100); b[18] = (byte)Math.Max(0, Array.IndexOf(L.Codes, c.Lang)); b[19] = (byte)(c.SwapKnob ? 1 : 0); b[20] = B(c.DoubleMs / 10, 15, 80); b[21] = B(c.HoldMs / 10, 20, 150);
            b[22] = (byte)(SleepDark ? 1 : 0); b[23] = BootImage < 0 ? (byte)255 : B(BootImage, 0, 12); b[24] = B(c.Profiles.Count, 1, 8); b[25] = B(ColorMode, 0, 2); b[26] = B(ColorSec, 1, 60); b[27] = (byte)((KnobAudio ? 0 : 1) | (KnobMenu ? 0 : 2)); b[28] = (byte)(VolStep == 1 || VolStep == 5 || VolStep == 10 ? VolStep : 2); b[29] = B(VisStyle, 0, 2); return b;
        }
    }

    /// <summary>Verbindung zur LAGZERO-Pad-Firmware: Befehle, Ereignisse, automatischer Abgleich.</summary>
    public static class Link
    {
        public const int Vis = 255, ClockImg = 254, MaxProfiles = 8, Images = 13, ImgBytes = 25600; public static readonly Version Latest = new Version(1, 5);
        public static bool On { get; private set; } public static Version Fw = new Version(0, 0); public static int ImageMask; public static bool Busy;
        public static event Action Changed, ImagesChanged; public static Action<int, int, int> HostAction; public static Action<int> ProfileChanged; public static Action<int, int> LedChanged; public static Action<string, bool> Raw;
        static FileStream fs; static readonly object wl = new object(); static int seq; static readonly ConcurrentDictionary<int, TaskCompletionSource<byte[]>> wait = new ConcurrentDictionary<int, TaskCompletionSource<byte[]>>();
        static readonly byte[][] slots = new byte[MaxProfiles * 18][], names = new byte[MaxProfiles][]; static byte[] sets; static long commitAt; static volatile bool dirty; static bool stop; static volatile int padProfile = -1, wantProfile = -1;
        static Config C { get { return App.Cfg; } }

        // ---------- Umrechnung Aktion -> Pad ----------
        static readonly Dictionary<string, int> Media = new Dictionary<string, int> { { "play", 0xCD }, { "next", 0xB5 }, { "prev", 0xB6 }, { "stop", 0xB7 }, { "volup", 0xE9 }, { "voldown", 0xEA }, { "mute", 0xE2 } };
        static readonly Dictionary<string, byte[]> Sys = new Dictionary<string, byte[]> { { "screenshot", new byte[] { 10, 0x16 } }, { "desktop", new byte[] { 8, 0x07 } }, { "taskmgr", new byte[] { 3, 0x29 } }, { "dictate", new byte[] { 8, 0x0B } }, { "emoji", new byte[] { 8, 0x37 } }, { "taskview", new byte[] { 8, 0x2B } }, { "lock", new byte[] { 8, 0x0F } } };
        public static readonly string[] Icons = "none keyboard play next prev stop volup voldown mute copy paste cut selall undo redo save find tab newtab closetab close clip text open web folder mouse left up down zoomin zoomout shot lock mic dictate desktop taskview taskmgr emoji profile led image appvol arrowl arrowr refresh space enter star game heart home mail print del screen camera music rocket zap".Split(' ');
        static readonly Dictionary<string, string> KeyIcon = new Dictionary<string, string> { { "Ctrl+A", "selall" }, { "Ctrl+C", "copy" }, { "Ctrl+X", "cut" }, { "Ctrl+V", "paste" }, { "Ctrl+A; wait 80; Ctrl+C", "copy" }, { "Win+V", "clip" }, { "Ctrl+Z", "undo" }, { "Ctrl+Y", "redo" }, { "Ctrl+S", "save" }, { "Ctrl+F", "find" }, { "Alt+Tab", "tab" }, { "Alt+F4", "close" }, { "Ctrl+T", "newtab" }, { "Ctrl+W", "closetab" }, { "F5", "refresh" }, { "Ctrl+P", "print" }, { "Left", "arrowl" }, { "Right", "arrowr" }, { "Alt+Left", "arrowl" }, { "Alt+Right", "arrowr" }, { "Ctrl+Tab", "arrowr" }, { "Ctrl+Shift+Tab", "arrowl" }, { "Space", "space" }, { "Return", "enter" }, { "Delete", "del" }, { "F11", "screen" }, { "PrintScreen", "shot" }, { "Snapshot", "shot" } };
        static readonly Dictionary<string, string> KeyName = new Dictionary<string, string> { { "Left", "k_left" }, { "Right", "k_right" }, { "Up", "s_up" }, { "Down", "s_down" }, { "Alt+Left", "s_prev" }, { "Alt+Right", "s_next" }, { "Ctrl+Tab", "k_tabn" }, { "Ctrl+Shift+Tab", "k_tabp" }, { "Space", "k_space" }, { "Return", "k_enter" }, { "Delete", "k_del" }, { "Escape", "k_esc" }, { "Ctrl+P", "k_print" }, { "Tab", "k_tab" } };
        static byte Usage(int vk) { if (vk >= 0x7C && vk <= 0x87) return (byte)(0x68 + vk - 0x7C); if (vk == 0x14) return 0x39; if (vk == 0x90) return 0x53; if (vk == 0x91) return 0x47; return Pad.Usage(vk); }
        /// <summary>Typ + 8 Datenbytes; Typ 5 = führt Pad Studio am PC aus.</summary>
        public static byte[] Encode(Act a)
        {
            var b = new byte[9]; if (a == null || a.Empty) return b;
            if (a.Type == "keys")
            {
                var s = KeySeq.Parse(a.Value); if (s.Count == 0) return b;
                byte u = 0; if (s.Count == 1 && s[0].Wait == 0 && (s[0].Vk == 0 || (u = Usage(s[0].Vk)) != 0)) { b[0] = 1; b[1] = (byte)s[0].Mods; b[3] = u; return b; }
            }
            else if (a.Type == "media") { int u; if (Media.TryGetValue(a.Value, out u)) { b[0] = 2; b[1] = (byte)u; b[2] = (byte)(u >> 8); return b; } }
            else if (a.Type == "mouse")
            {
                b[0] = 3; switch (a.Value) { case "left": b[1] = 1; break; case "right": b[1] = 2; break; case "middle": b[1] = 4; break; case "up": b[4] = 1; break; case "down": b[4] = 255; break; case "zoomin": b[2] = 1; b[4] = 1; break; case "zoomout": b[2] = 1; b[4] = 255; break; }
                return b;
            }
            else if (a.Type == "system")
            {
                byte[] k; if (Sys.TryGetValue(a.Value, out k)) { b[0] = 1; b[1] = k[0]; b[3] = k[1]; return b; }
                if (a.Value == "nextprofile" || a.Value == "prevprofile") { b[0] = 4; b[1] = (byte)(a.Value[0] == 'n' ? 1 : 2); return b; }
            }
            else if (a.Type == "led") { b[0] = 6; b[1] = (byte)(1 + Math.Max(0, Array.IndexOf(MainWindow.Values["led"], a.Value))); return b; }
            b[0] = 5; if (a.Type == "media" && a.Value == "spotify") b[1] = 0xCD; else if (a.Type == "appvol") b[1] = (byte)(a.Value.StartsWith("up") ? 0xE9 : a.Value.StartsWith("down") ? 0xEA : 0xE2); // Ersatz, wenn Pad Studio nicht läuft
            return b;
        }
        public static string Icon(Act a)
        {
            if (a == null || a.Empty) return "none"; string i;
            switch (a.Type)
            {
                case "keys": return KeyIcon.TryGetValue(a.Value, out i) ? i : "none";
                case "text": return "text"; case "led": return "led"; case "appvol": return a.Value.StartsWith("mute") ? "mute" : "appvol";
                case "open": return a.Value.Contains("://") || !a.Value.Contains("\\") && a.Value.Contains(".") && !a.Value.EndsWith(".exe") ? "web" : Directory.Exists(a.Value) ? "folder" : "open";
                case "media": return a.Value == "spotify" ? "play" : a.Value;
                case "mouse": return a.Value == "right" || a.Value == "middle" ? "mouse" : a.Value;
                default: return a.Value == "screenshot" ? "shot" : a.Value.EndsWith("profile") ? "profile" : Icons.Contains(a.Value) ? a.Value : "none";
            }
        }
        /// <summary>Kurzer Text für das Pad-Display (höchstens 14 Bytes).</summary>
        public static string Label(Ctl c)
        {
            if (!string.IsNullOrWhiteSpace(c.Label)) return c.Label.Trim();
            var a = c.Short; if (a.Empty) return "";
            string k = null;
            if (a.Type == "keys") { var p = MainWindow.Presets.FirstOrDefault(x => x[1] == a.Value); string nk; if (p != null) k = "s_" + p[0]; else if (KeyName.TryGetValue(a.Value, out nk)) k = nk; else return KeySeq.Nice(a.Value).Replace(" + ", "+").Replace("  →  ", " ").Replace(L.T("k_shift"), L.Cur == "de" ? "Umsch" : "Shift"); }
            else if (a.Type == "appvol") return App.Describe(a).Split(':')[0]; else if (a.Type == "text") return a.Value.Replace("\r", "").Replace("\n", " "); else if (a.Type == "open") { var d = App.Describe(a); if (d.StartsWith("www.")) d = d.Substring(4); int i = d.IndexOf('.'); return i > 1 && !Directory.Exists(a.Value) ? char.ToUpper(d[0]) + d.Substring(1, i - 1) : d; }
            else k = "s_" + a.Value;
            return L.D.ContainsKey(k) ? L.T(k) : App.Describe(a);
        }
        public static byte[] Utf8(string s, int max) { var b = new byte[max]; int n = 0; foreach (var t in Split(s ?? "")) { var x = Encoding.UTF8.GetBytes(t); if (n + x.Length > max) break; x.CopyTo(b, n); n += x.Length; } return b; }
        static IEnumerable<string> Split(string s) { var e = System.Globalization.StringInfo.GetTextElementEnumerator(s); while (e.MoveNext()) yield return e.GetTextElement(); }
        public static byte[] SlotBytes(Profile p, int slot)
        {
            var c = p.C(Pad.Ids[slot / 3]); int g = slot % 3; bool turn = slot / 3 == 3 || slot / 3 == 5; var a = g == 0 ? c.Short : g == 1 ? c.Double : c.Hold; if (turn && g > 0) a = null;
            var b = new byte[24]; Encode(a).CopyTo(b, 0); if (g == 0 && b[0] != 0) { b[9] = (byte)Math.Max(0, Array.IndexOf(Icons, Icon(a))); Utf8(Label(c), 14).CopyTo(b, 10); }
            return b;
        }
        public static int Rgb565(string s) { var c = Dev.Rgb(s); return c[0] >> 3 << 11 | c[1] >> 2 << 5 | c[2] >> 3; }
        public static readonly string[] Palette = { "#FF3B47", "#3BB3FF", "#59D05E", "#FFB400", "#C55CFF", "#00FFC8", "#FF6463", "#FFFF00" };
        static byte[] NameBytes(int i) { var p = C.Profiles[i]; int v = Rgb565(string.IsNullOrEmpty(p.Color) ? Palette[i % 8] : p.Color); var b = new byte[23]; b[0] = (byte)v; b[1] = (byte)(v >> 8); Utf8(p.Name, 20).CopyTo(b, 2); b[22] = (byte)(p.Image == Vis || p.Image == ClockImg ? p.Image : Math.Max(0, Math.Min(Images, p.Image))); return b; }

        // ---------- Übertragung ----------
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] static extern SafeFileHandle CreateFile(string p, uint a, uint s, IntPtr sec, uint c, uint f, IntPtr t);
        static void Send(byte[] m) { lock (wl) { var f = fs; if (f == null) throw new IOException("getrennt"); var b = new byte[65]; Array.Copy(m, 0, b, 1, m.Length); if (!f.WriteAsync(b, 0, 65).Wait(2000)) throw new IOException("Senden"); } }
        public static byte[] Cmd(byte c, byte[] d = null, int ms = 2500)
        {
            int s; lock (wl) s = seq = seq % 250 + 1;
            var t = new TaskCompletionSource<byte[]>(); wait[c << 8 | s] = t; var m = new byte[2 + (d == null ? 0 : d.Length)]; m[0] = c; m[1] = (byte)s; if (d != null) d.CopyTo(m, 2);
            try { Send(m); if (!t.Task.Wait(ms)) throw new IOException("Keine Antwort (" + c.ToString("X") + ")"); return t.Task.Result; } finally { wait.TryRemove(c << 8 | s, out t); }
        }
        public static byte[] Cat(params object[] p) { return p.SelectMany(x => x is byte[] b ? b : new[] { Convert.ToByte(x) }).ToArray(); }
        internal static void TestOn(int mask) { On = true; Fw = Latest; ImageMask = mask; }
        public static void Start() { new Thread(Run) { IsBackground = true, Name = "Pad-Verbindung" }.Start(); }
        public static void Stop() { stop = true; try { if (On && commitAt != 0) Cmd(0xA3); } catch { } }
        static string lastErr = "";
        static void Run()
        {
            long beat = 0;
            while (!stop)
            {
                try
                {
                    if (!On) { if (Busy || !Open()) { Thread.Sleep(700); continue; } }
                    if (Busy) { Thread.Sleep(50); continue; }
                    long now = Environment.TickCount;
                    if (now - beat > 2500 || now < beat) { beat = now; Beat(); }
                    if (dirty) { dirty = false; Sync(); }
                    var sv = saveReq; if (sv != null) { saveReq = null; bool ok = false; try { ok = SaveAll(sv.Item1); } finally { sv.Item2(ok); } }
                    int w = wantProfile; if (w >= 0) { wantProfile = -1; if (w < MaxProfiles && w != padProfile) { Cmd(0xA4, new byte[] { (byte)w, 1 }); padProfile = w; } }
                    if (commitAt != 0 && now - commitAt > 1500) { commitAt = 0; if (Cmd(0xA3, null, 6000)[2] != 0) Log.Write("Pad: Speichern fehlgeschlagen"); }
                    Thread.Sleep(25);
                }
                catch (Exception e) { var t = (On ? "Pad getrennt: " : "Pad-Verbindung: ") + (e.InnerException ?? e).ToString().Replace("\r\n", " | "); if (t != lastErr) Log.Write(lastErr = t); Close(); Thread.Sleep(400); }
            }
        }
        static void Beat() { var d = DateTime.Now; Cmd(0xAC, new[] { (byte)d.Hour, (byte)d.Minute, (byte)d.Second, (byte)d.Day, (byte)d.Month, (byte)d.DayOfWeek }); }
        static bool Open()
        {
            string p; if (Pad.Find(out p) != Pad.State.Own) return false;
            var h = CreateFile(p, 0xC0000000, 3, IntPtr.Zero, 3, 0x40000000, IntPtr.Zero); if (h.IsInvalid) return false;
            var f = new FileStream(h, FileAccess.ReadWrite, 1, true); // Puffergröße 1: sonst hält .NET jeden zweiten Befehl zurück
             fs = f; new Thread(() => Read(f)) { IsBackground = true, Name = "Pad-Empfang" }.Start();
            var r = Cmd(0xA0); if (Encoding.ASCII.GetString(r, 3, 5) != "LZPAD") { Close(); return false; }
            Fw = new Version(r[8], r[9]); padProfile = r[12]; ImageMask = r[13] | r[14] << 8;
            ReadAll(); On = true; dirty = true; Changed?.Invoke(); ImagesChanged?.Invoke(); return true;
        }
        static void ReadAll()
        {
            for (int i = 0; i < slots.Length; i++) slots[i] = Cmd(0xAE, new[] { (byte)(i / 18), (byte)(i % 18) }).Skip(3).Take(24).ToArray();
            for (int i = 0; i < MaxProfiles; i++) names[i] = Cmd(0xB0, new[] { (byte)i }).Skip(3).Take(23).ToArray();
            sets = Cmd(0xA6).Skip(3).Take(32).ToArray();
        }
        /// <summary>Knopf „Speichern“: alles übertragen, zurücklesen und vergleichen, dauerhaft sichern, Profil am Pad zeigen.</summary>
        static bool SaveAll(int profile)
        {
            ReadAll(); Sync(); bool ok = Cmd(0xA3, null, 6000)[2] == 0; commitAt = 0; ReadAll(); if (Sync()) ok = false;
            wantProfile = -1; Cmd(0xA4, new byte[] { (byte)profile, 0 }); padProfile = profile; ok &= Cmd(0xA0)[12] == profile; Cmd(0xB2, Cat(255, Utf8(L.T(ok ? "save_pad" : "save_bad"), 38))); return ok;
        }
        static volatile Tuple<int, Action<bool>> saveReq;
        public static bool Pending { get { return !App.TestMode && (dirty || commitAt != 0 || saveReq != null); } }
        public static bool SaveNow(int profile, Action<bool> done) { if (!On || Busy) return false; saveReq = Tuple.Create(profile, done); return true; }
        public static Action<bool, int> VolumeStep;
        static void Close() { var f = fs; fs = null; try { f?.Dispose(); } catch { } bool was = On; On = false; padProfile = -1; commitAt = 0; if (was) Changed?.Invoke(); }
        static void Read(FileStream f)
        {
            var b = new byte[65];
            try
            {
                while (true)
                {
                    int n = f.ReadAsync(b, 0, 65).Result; if (n < 3) continue; var m = new byte[64]; Array.Copy(b, 1, m, 0, 64);
                    if (m[0] == 0xE1) { try { Event(m); } catch (Exception e) { Log.Write("Ereignis: " + e.Message); } }
                    else { TaskCompletionSource<byte[]> t; if (wait.TryGetValue(m[0] << 8 | m[1], out t)) t.TrySetResult(m); }
                }
            }
            catch (Exception e) { if (fs == f) { Log.Write("Pad-Empfang: " + (e.InnerException ?? e).ToString().Replace("\r\n", " | ")); Close(); } }
        }
        static void Event(byte[] m)
        {
            if (m[2] == 1) HostAction?.Invoke(m[3], m[4], m[5]);
            else if (m[2] == 2) { padProfile = m[3]; ProfileChanged?.Invoke(m[3]); }
            else if (m[2] == 3) { if (sets != null) { sets[0] = m[3]; sets[1] = m[4]; } LedChanged?.Invoke(m[3], m[4]); }
            else if (m[2] == 5) VolumeStep?.Invoke(m[3] != 0, m[4]);
            else if (m[2] == 4) Raw?.Invoke(new[] { "k1", "k2", "k3", "kp", "kl", "kr" }[m[3] % 6], m[4] != 0);
        }
        // ---------- Abgleich: nur Unterschiede schreiben ----------
        public static void Touch() { dirty = true; }
        public static void SetProfile(int i) { wantProfile = i; }
        static bool Sync()
        {
            bool ch = false; var s = C.Dev.Bytes(C); if (!s.SequenceEqual(sets)) { Cmd(0xA5, s); sets = s; ch = true; }
            for (int p = 0; p < Math.Min(MaxProfiles, C.Profiles.Count); p++)
            {
                var n = NameBytes(p); if (!n.SequenceEqual(names[p])) { Cmd(0xA2, Cat(p, n)); names[p] = n; ch = true; }
                for (int i = 0; i < 18; i++) { var b = SlotBytes(C.Profiles[p], i); if (!b.SequenceEqual(slots[p * 18 + i])) { Cmd(0xA1, Cat(p, i, b)); slots[p * 18 + i] = b; ch = true; } }
            }
            if (ch) commitAt = Environment.TickCount | 1; return ch;
        }
        public static void Toast(string text, int pct = -1) { if (!On || Busy) return; Task.Run(() => { try { Cmd(0xB2, Cat(pct < 0 ? 255 : Math.Min(100, pct), Utf8(text, 38))); } catch { } }); }
        public static void Levels(byte a, byte b, byte c) { if (!On || Busy) return; try { Send(new byte[] { 0xAD, 0, a, b, c, Math.Max(a, Math.Max(b, c)) }); } catch { } }
        public static void Bars(byte[] b) { if (!On || Busy) return; try { Send(Cat(0xB6, 0, b)); } catch { } }
        // ---------- Bilder ----------
        public static uint Crc(byte[] d) { uint c = ~0u; foreach (var x in d) { c ^= x; for (int i = 0; i < 8; i++) c = (c & 1) != 0 ? c >> 1 ^ 0xEDB88320 : c >> 1; } return ~c; }
        // Art jedes Platzes: 0 Bild, 1 Animation, 2 weiterer Teil einer Animation. Root = Platz der Animation, zu der er gehört.
        public static readonly byte[] Kind = new byte[Images]; public static readonly int[] Root = Enumerable.Range(0, Images).ToArray(); public static readonly byte[][] Parts = new byte[Images][];
        static readonly uint[] Known = new uint[Images];
        /// <summary>Löscht zwischengespeicherte Bilder, die nicht mehr auf dem Pad sind. Nichts bleibt heimlich auf dem PC liegen.</summary>
        public static void PruneCache() { var keep = new HashSet<string>(Enumerable.Range(0, Images).Where(i => (ImageMask >> i & 1) != 0).Select(i => Known[i].ToString("x8") + ".565")); foreach (var f in Directory.GetFiles(CacheDir)) if (!keep.Contains(Path.GetFileName(f))) try { File.Delete(f); } catch { } }
        static byte[] Head(int slot)
        {
            var r = Cmd(0xB4, new[] { (byte)slot }); Kind[slot] = 0; Root[slot] = slot; Parts[slot] = null; if (r[2] != 0) return null; Known[slot] = BitConverter.ToUInt32(r, 27); if (Fw >= new Version(1, 5)) { Kind[slot] = r[31]; int n = Math.Min((int)r[32], Images); if (r[31] != 0 && n > 0) { Parts[slot] = r.Skip(33).Take(n).ToArray(); if (Parts[slot][0] < Images) Root[slot] = Parts[slot][0]; } } return r;
        }
        /// <summary>Alle Plätze, die zusammen mit diesem gelöscht werden müssen (der erste zuerst).</summary>
        public static int[] Group(int slot) { var p = Kind[slot] == 0 ? null : Parts[Root[slot]]; return p == null ? new[] { slot } : p.Select(x => (int)x).Where(x => x < Images && Root[x] == Root[slot]).DefaultIfEmpty(slot).ToArray(); }
        public static List<int> FreeFor(int slot) { var g = Group(slot); var l = new List<int> { Root[slot] }; for (int i = 0; i < Images; i++) if (i != l[0] && ((ImageMask >> i & 1) == 0 || g.Contains(i))) l.Add(i); return l; }
        static void Clear(int slot) { foreach (var i in Group(slot)) if ((ImageMask >> i & 1) != 0) { Need(Cmd(0xAA, new[] { (byte)i }, 6000)); ImageMask &= ~(1 << i); Kind[i] = 0; Root[i] = i; Parts[i] = null; } }
        public static void PutAnim(int slot, byte[] data, string name, Action<int> progress)
        {
            if (Fw < new Version(1, 5)) throw new IOException(L.T("gif_fw")); int n = Anim.Slots(data.Length); var free = FreeFor(slot); if (n > free.Count) throw new IOException(string.Format(L.T("gif_big"), n, free.Count)); Clear(slot); var use = free.Take(n).ToList(); var list = new byte[13]; for (int i = 0; i < n; i++) list[i] = (byte)use[i];
            for (int k = n - 1; k >= 0; k--) { int q = n - 1 - k; var px = new byte[ImgBytes]; Array.Copy(data, k * ImgBytes, px, 0, Math.Min(ImgBytes, data.Length - k * ImgBytes)); Put(use[k], px, name, Cat(k == 0 ? 1 : 2, n, list), p => progress?.Invoke((q * 100 + p) / n)); } // der erste Platz zuletzt, erst dann ist die Animation gültig
            foreach (var i in use) Head(i); ImagesChanged?.Invoke();
        }
        public static byte[] GetAnim(int slot) { Head(slot); return Parts[slot].SelectMany(i => { string n; return GetImage(i, out n) ?? new byte[ImgBytes]; }).ToArray(); }
        public static void LiveStart(byte[] pal) { Send(new byte[] { 0xB7, 0, 1, 0, 0, 0 }); var c = Anim.Pal565(pal); for (int i = 0; i < c.Length / 2; i += 28) { int n = Math.Min(28, c.Length / 2 - i); Send(Cat(0xB8, 0, i, n, c.Skip(i * 2).Take(n * 2).ToArray())); } }
        public static void LiveDraw(List<Tuple<int, byte[]>> o, bool wipe) { for (int i = 0; i < o.Count; i++) Send(Cat(0xB7, 0, i == o.Count - 1 || wipe && i % 12 == 11 ? 2 : 0, o[i].Item1 & 255, o[i].Item1 >> 8, o[i].Item2.Length, o[i].Item2)); }
        public static void PutImage(int slot, byte[] px, string name, Action<int> progress) { if (Kind[slot] != 0) Clear(slot); Put(slot, px, name, new byte[15], progress); Head(slot); ImagesChanged?.Invoke(); }
        static void Put(int slot, byte[] px, string name, byte[] extra, Action<int> progress)
        {
            if (px.Length != ImgBytes) throw new ArgumentException(); Need(Cmd(0xA7, new[] { (byte)slot }, 9000));
            for (int o = 0; o < px.Length; o += 56) { int n = Math.Min(56, px.Length - o); Need(Cmd(0xA8, Cat(o & 255, o >> 8 & 255, o >> 16, n, px.Skip(o).Take(n).ToArray()), 4000)); if (o % 2240 == 0) progress?.Invoke(o * 100 / px.Length); }
            Need(Cmd(0xA9, Cat(BitConverter.GetBytes(Crc(px)), Utf8(name, 24), extra), 5000)); ImageMask |= 1 << slot; Cache(px); progress?.Invoke(100);
        }
        static void Need(byte[] r) { if (r[2] != 0) throw new IOException(L.T("err_write") + " (" + r[2] + ")"); }
        public static void DelImage(int slot) { Clear(slot); ImagesChanged?.Invoke(); }
        public static void ShowImage(int slot) { Cmd(0xAB, new byte[] { (byte)slot, (byte)(Kind[slot] == 1 ? 10 : 5) }); }
        static string CacheDir { get { var d = Path.Combine(Config.Dir, "bilder"); Directory.CreateDirectory(d); return d; } }
        static void Cache(byte[] px) { try { File.WriteAllBytes(Path.Combine(CacheDir, Crc(px).ToString("x8") + ".565"), px); } catch { } }
        public static byte[] GetImage(int slot, out string name)
        {
            var r = Head(slot); name = ""; if (r == null) return null; name = Encoding.UTF8.GetString(r, 3, 24).TrimEnd('\0'); var f = Path.Combine(CacheDir, BitConverter.ToUInt32(r, 27).ToString("x8") + ".565");
            if (File.Exists(f)) { var c = File.ReadAllBytes(f); if (c.Length == ImgBytes) return c; }
            var b = new byte[ImgBytes]; for (int i = 0; i * 48 < ImgBytes; i++) { var x = Cmd(0xB3, new[] { (byte)slot, (byte)i, (byte)(i >> 8) }); Need(x); Array.Copy(x, 3, b, i * 48, Math.Min(48, ImgBytes - i * 48)); }
            Cache(b); return b;
        }
        /// <summary>Schickt das Pad in den Lade-Modus (nur direkt vor dem Aufspielen).</summary>
        public static void Bootloader() { Busy = true; try { Cmd(0xAF, Encoding.ASCII.GetBytes("BOOT")); } catch { } Close(); }
    }
}
