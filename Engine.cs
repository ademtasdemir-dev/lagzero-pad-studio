using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Input;

namespace PadStudio
{
    // ---------------- Einstellungen ----------------
    public class Act
    {
        public string Type { get; set; } = "none";
        public string Value { get; set; } = "";
        public Act() { }
        public Act(string t, string v) { Type = t; Value = v; }
        [ScriptIgnore] public bool Empty { get { return Type == "none" || string.IsNullOrEmpty(Value); } }
    }
    public class Ctl
    {
        public Act Short { get; set; } = new Act();
        public Act Double { get; set; } = new Act();
        public Act Hold { get; set; } = new Act();
        public string Label { get; set; } = "";
        public Act Get(string g) { return g == "double" ? Double : g == "hold" ? Hold : Short; }
        public void Set(string g, Act a) { if (g == "double") Double = a; else if (g == "hold") Hold = a; else Short = a; }
    }
    public class Profile
    {
        public string Name { get; set; } = "Standard";
        public string Apps { get; set; } = "";
        public string Color { get; set; } = "";
        public int Image { get; set; }
        public Dictionary<string, Ctl> Controls { get; set; } = new Dictionary<string, Ctl>();
        public Ctl C(string id) { Ctl c; if (!Controls.TryGetValue(id, out c) || c == null) Controls[id] = c = new Ctl(); return c; }
        public bool Matches(string proc) { return Config.Split(Apps).Any(a => a.Equals(proc, StringComparison.OrdinalIgnoreCase)); }
    }
    public class Config
    {
        public string Lang { get; set; } = "de";
        public bool Osd { get; set; } = true;
        public bool AutoSwitch { get; set; } = true;
        public bool GamePause { get; set; } = true;
        public string Games { get; set; } = "cod, cod_hq, cod22-cod, cod23-cod, cod24-cod, cod25-cod, cod26-cod, ModernWarfare, BlackOpsColdWar";
        public int DoubleMs { get; set; } = 280;
        public int HoldMs { get; set; } = 450;
        public bool SwapKnob { get; set; }
        public bool PadReady { get; set; }
        public int Active { get; set; }
        public Dev Dev { get; set; } = new Dev();
        public bool FwSeen { get; set; }
        public List<Profile> Profiles { get; set; } = new List<Profile>();

        public static string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LAGZERO Pad Studio");
        static string File_ { get { return Path.Combine(Dir, "config.json"); } }

        public static IEnumerable<string> Split(string s)
        {
            return (s ?? "").Split(new[] { ',', ';', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(x => { x = x.Trim(); return x.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? x.Substring(0, x.Length - 4) : x; }).Where(x => x != "");
        }
        public string ToJson() { return new JavaScriptSerializer().Serialize(this); }
        public static Config FromJson(string j)
        {
            var c = new JavaScriptSerializer().Deserialize<Config>(j);
            if (c == null || c.Profiles == null || c.Profiles.Count == 0) throw new InvalidDataException();
            foreach (var p in c.Profiles)
            {
                if (string.IsNullOrWhiteSpace(p.Name)) p.Name = "Profil";
                if (p.Controls == null) p.Controls = new Dictionary<string, Ctl>();
                foreach (var x in p.Controls.Values.Where(v => v != null)) foreach (var a in new[] { x.Short, x.Double, x.Hold }) if (a != null && (a.Type == "mic" || a.Value == "micmute")) { a.Type = "none"; a.Value = ""; } // Mikrofon-Funktion gibt es seit 2.3 nicht mehr
                foreach (var id in Pad.Ids) { var x = p.C(id); x.Short = x.Short ?? new Act(); x.Double = x.Double ?? new Act(); x.Hold = x.Hold ?? new Act(); }
            }
            c.Active = Math.Max(0, Math.Min(c.Active, c.Profiles.Count - 1));
            c.DoubleMs = Math.Max(150, Math.Min(800, c.DoubleMs)); c.HoldMs = Math.Max(200, Math.Min(1500, c.HoldMs));
            if (!L.Codes.Contains(c.Lang)) c.Lang = "de";
            if (c.Dev == null) c.Dev = new Dev(); if (c.Dev.Colors == null || c.Dev.Colors.Length != 3) c.Dev.Colors = new Dev().Colors;
            return c;
        }
        public static Config Load()
        {
            foreach (var f in new[] { File_, File_ + ".bak" })
                try { if (File.Exists(f)) return FromJson(File.ReadAllText(f, Encoding.UTF8)); } catch { }
            return Default();
        }
        public void Save()
        {
            Link.Touch();
            try
            {
                Directory.CreateDirectory(Dir);
                string t = File_ + ".tmp"; File.WriteAllText(t, ToJson(), Encoding.UTF8);
                if (File.Exists(File_)) File.Replace(t, File_, File_ + ".bak"); else File.Move(t, File_);
            }
            catch (Exception e) { Log.Write("Speichern: " + e.Message); }
        }
        public static Profile NewProfile(string name, string apps, params string[] v)
        {
            // v: id, geste, typ, wert ...
            var p = new Profile { Name = name, Apps = apps };
            foreach (var id in Pad.Ids) p.C(id);
            for (int i = 0; i + 3 < v.Length; i += 4) p.C(v[i]).Set(v[i + 1], new Act(v[i + 2], v[i + 3]));
            return p;
        }
        public static Profile Standard()
        {
            return NewProfile("Standard", "",
                "k1", "short", "keys", "Ctrl+A", "k1", "hold", "system", "screenshot",
                "k2", "short", "keys", "Ctrl+C", "k2", "hold", "keys", "Ctrl+X",
                "k3", "short", "keys", "Ctrl+V", "k3", "hold", "keys", "Win+V",
                "kl", "short", "media", "voldown", "kr", "short", "media", "volup",
                "kp", "short", "media", "mute", "kp", "hold", "system", "nextprofile");
        }
        public static Config Default()
        {
            var c = new Config();
            c.Profiles.Add(Standard());
            c.Profiles.Add(NewProfile("Browser", "",
                "k1", "short", "keys", "Ctrl+T", "k1", "hold", "keys", "Ctrl+Shift+T",
                "k2", "short", "keys", "Ctrl+W", "k2", "hold", "keys", "Ctrl+L",
                "k3", "short", "keys", "Alt+Left", "k3", "hold", "keys", "Alt+Right",
                "kl", "short", "keys", "Ctrl+Shift+Tab", "kr", "short", "keys", "Ctrl+Tab",
                "kp", "short", "keys", "F5", "kp", "hold", "system", "nextprofile"));
            c.Profiles.Add(NewProfile("Video", "",
                "k1", "short", "keys", "Ctrl+Z", "k1", "hold", "keys", "Ctrl+Y",
                "k2", "short", "keys", "Space",
                "k3", "short", "keys", "Ctrl+S",
                "kl", "short", "keys", "Left", "kr", "short", "keys", "Right",
                "kp", "short", "media", "mute", "kp", "hold", "system", "nextprofile"));
            c.Profiles.Add(NewProfile("Medien", "", "k1", "short", "media", "prev", "k2", "short", "media", "spotify", "k3", "short", "media", "next", "kl", "short", "media", "voldown", "kr", "short", "media", "volup", "kp", "short", "media", "mute")); c.Profiles[3].Image = Link.Vis;
            return c;
        }
    }
    public static class Log
    {
        static readonly object Lock = new object();
        public static void Write(string s)
        {
            try
            {
                lock (Lock)
                {
                    Directory.CreateDirectory(Config.Dir); var f = Path.Combine(Config.Dir, "log.txt");
                    if (File.Exists(f) && new FileInfo(f).Length > 200000) File.Delete(f);
                    File.AppendAllText(f, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss ") + s + Environment.NewLine);
                }
            }
            catch { }
        }
    }

    // ---------------- Kurz / Doppelt / Halten ----------------
    public class Gestures
    {
        class St { public bool Down, HoldFired, Second; public Timer HoldT, DblT; public int Gen; }
        readonly Dictionary<string, St> S = Pad.Ids.ToDictionary(i => i, i => new St());
        readonly object Lock = new object();
        public Func<string, Ctl> Lookup; public Action<string, string, Act> Fire; public Func<int> DoubleMs, HoldMs;

        public void Press(string id)
        {
            lock (Lock)
            {
                var c = Lookup(id); var s = S[id];
                if (id == "kl" || id == "kr") { Do(id, "short", c.Short); return; }
                if (s.Down) return;
                s.Down = true; s.HoldFired = false; int g = ++s.Gen;
                if (s.DblT != null) { s.DblT.Dispose(); s.DblT = null; s.Second = true; }
                if (c.Hold.Empty && c.Double.Empty) { s.HoldFired = true; Do(id, "short", c.Short); return; }
                if (!c.Hold.Empty && !s.Second)
                    s.HoldT = new Timer(_ => { lock (Lock) { if (s.Gen == g && s.Down && !s.HoldFired) { s.HoldFired = true; Do(id, "hold", c.Hold); } } }, null, HoldMs(), Timeout.Infinite);
            }
        }
        public void Release(string id)
        {
            lock (Lock)
            {
                if (id == "kl" || id == "kr") return;
                var c = Lookup(id); var s = S[id];
                if (!s.Down) return;
                s.Down = false; if (s.HoldT != null) { s.HoldT.Dispose(); s.HoldT = null; }
                bool second = s.Second; s.Second = false;
                if (s.HoldFired) return;
                if (second) { Do(id, "double", c.Double); return; }
                if (c.Double.Empty) { Do(id, "short", c.Short); return; }
                int g = s.Gen;
                s.DblT = new Timer(_ => { lock (Lock) { if (s.Gen == g && s.DblT != null) { s.DblT.Dispose(); s.DblT = null; Do(id, "short", c.Short); } } }, null, DoubleMs(), Timeout.Infinite);
            }
        }
        public void Reset() { lock (Lock) foreach (var s in S.Values) { s.Gen++; s.Down = s.Second = false; if (s.HoldT != null) s.HoldT.Dispose(); if (s.DblT != null) s.DblT.Dispose(); s.HoldT = s.DblT = null; } }
        void Do(string id, string g, Act a) { Fire(id, g, a); }
    }

    // ---------------- Tastatur-Hook ----------------
    public class Hook : IDisposable
    {
        readonly Native.HookProc proc; IntPtr h;
        public Action<string, bool> OnPad;              // (Element, gedrückt)
        public Action<int, int> OnRecord;               // (Mods, Vk) im Aufnahme-Modus
        public bool Swap; bool recording; int recMods, lastMods; readonly HashSet<string> down = new HashSet<string>();
        public Hook() { proc = Proc; }
        public bool Active { get { return h != IntPtr.Zero; } }
        public void Start() { if (h == IntPtr.Zero) { down.Clear(); h = Native.SetWindowsHookEx(13, proc, Native.GetModuleHandle(null), 0); if (h == IntPtr.Zero) Log.Write("Hook-Fehler " + Marshal.GetLastWin32Error()); } }
        public void Stop() { if (h != IntPtr.Zero) { Native.UnhookWindowsHookEx(h); h = IntPtr.Zero; } }
        public bool Recording { get { return recording; } set { recording = value; recMods = lastMods = 0; } }
        public void Dispose() { Stop(); }

        IntPtr Proc(int code, IntPtr w, IntPtr l)
        {
            if (code == 0)
            {
                var k = (Native.KBD)Marshal.PtrToStructure(l, typeof(Native.KBD));
                if (k.extra != Native.Marker)
                {
                    bool dn = (k.flags & 0x80) == 0; int vk = (int)k.vk;
                    int i = vk - Pad.TriggerVk;
                    if (i >= 0 && i < 6)
                    {
                        string id = Pad.Ids[i];
                        if (Swap) id = id == "kl" ? "kr" : id == "kr" ? "kl" : id;
                        bool mods = (Native.GetAsyncKeyState(0xA2) & 0x8000) != 0 && (Native.GetAsyncKeyState(0xA4) & 0x8000) != 0 || recording && (recMods & 5) == 5;
                        if (dn && mods)
                        {
                            bool first = down.Add(id);
                            if (!recording && (first || id == "kl" || id == "kr")) OnPad?.Invoke(id, true);
                            return (IntPtr)1;
                        }
                        if (!dn && down.Remove(id)) { OnPad?.Invoke(id, false); return (IntPtr)1; }
                    }
                    if (recording)
                    {
                        int m = vk == 0xA2 || vk == 0xA3 || vk == 0x11 ? 1 : vk == 0xA0 || vk == 0xA1 || vk == 0x10 ? 2 : vk == 0xA4 || vk == 0xA5 || vk == 0x12 ? 4 : vk == 0x5B || vk == 0x5C ? 8 : 0;
                        if (m != 0)
                        {
                            if (dn) { recMods |= m; lastMods = recMods; }
                            else { if (lastMods != 0 && recMods == m) OnRecord?.Invoke(lastMods, 0); recMods &= ~m; if (recMods != 0 && lastMods != 0) { } }
                        }
                        else if (dn) { lastMods = 0; OnRecord?.Invoke(recMods, vk); }
                        return (IntPtr)1;
                    }
                }
            }
            return Native.CallNextHookEx(h, code, w, l);
        }
    }

    // ---------------- Aktionen ----------------
    public class Runner
    {
        readonly BlockingCollection<Action> q = new BlockingCollection<Action>(40);
        public Action NextProfile, PrevProfile; public Action<string> Error;
        public static Action<Native.INPUT[]> Sink = null;   // nur für Selbsttest
        public Runner() { new Thread(() => { foreach (var a in q.GetConsumingEnumerable()) try { a(); } catch (Exception e) { Log.Write("Aktion: " + e.Message); Error?.Invoke(e.Message); } }) { IsBackground = true, Name = "Aktionen" }.Start(); }
        public void Post(Act a) { if (a != null && !a.Empty) q.TryAdd(() => Run(a)); }

        public void Run(Act a)
        {
            if (Sink == null) ReleasePadMods();
            switch (a.Type)
            {
                case "keys": foreach (var k in KeySeq.Parse(a.Value)) { if (k.Wait > 0) Thread.Sleep(k.Wait); else { Chord(k.Mods, k.Vk); Thread.Sleep(15); } } break;
                case "text": Text(a.Value); break;
                case "open": Open(a.Value); break;
                case "media":
                    switch (a.Value)
                    {
                        case "play": Chord(0, 0xB3); break; case "next": Chord(0, 0xB0); break; case "prev": Chord(0, 0xB1); break; case "stop": Chord(0, 0xB2); break;
                        case "volup": Chord(0, 0xAF); break; case "voldown": Chord(0, 0xAE); break; case "mute": Chord(0, 0xAD); break; case "spotify": Spot.Toggle(); break;
                    }
                    break;
                case "appvol": { var p = a.Value.Split(new[] { '|' }, 2); Audio.App(p.Length > 1 && p[1].Trim() != "" ? Config.Split(p[1]).First() : Fore.Name(), p[0]); break; }
                case "mouse":
                    switch (a.Value)
                    {
                        case "left": Mouse(2, 0); Mouse(4, 0); break; case "right": Mouse(8, 0); Mouse(16, 0); break; case "middle": Mouse(32, 0); Mouse(64, 0); break;
                        case "up": Mouse(0x800, 120); break; case "down": Mouse(0x800, -120); break;
                        case "zoomin": Zoom(120); break; case "zoomout": Zoom(-120); break;
                    }
                    break;
                case "system":
                    switch (a.Value)
                    {
                        case "screenshot": Chord(10, 0x53); break; case "desktop": Chord(8, 0x44); break; case "taskmgr": Chord(3, 0x1B); break;
                        case "dictate": Chord(8, 0x48); break; case "emoji": Chord(8, 0xBE); break; case "taskview": Chord(8, 0x09); break;
                        case "lock": Native.LockWorkStation(); break; 
                        case "nextprofile": NextProfile?.Invoke(); break; case "prevprofile": PrevProfile?.Invoke(); break;
                    }
                    break;
            }
        }
        static void Open(string v)
        {
            v = Environment.ExpandEnvironmentVariables(v.Trim().Trim('"'));
            if (!v.Contains("://") && !File.Exists(v) && !Directory.Exists(v) && v.Contains(".") && !v.Contains("\\") && !v.Contains(" ") && !v.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) v = "https://" + v;
            var i = new ProcessStartInfo(v) { UseShellExecute = true };
            if (File.Exists(v)) i.WorkingDirectory = Path.GetDirectoryName(v);
            Process.Start(i);
        }
        static void Send(params Native.INPUT[] x) { if (Sink != null) { Sink(x); return; } if (Native.SendInput((uint)x.Length, x, Marshal.SizeOf(typeof(Native.INPUT))) != x.Length) Log.Write("SendInput blockiert (Admin-Fenster?)"); }
        static void ReleasePadMods()
        {
            var l = new List<Native.INPUT>();
            foreach (int vk in new[] { 0xA2, 0xA4 }) if ((Native.GetAsyncKeyState(vk) & 0x8000) != 0) l.Add(Native.K(vk, true));
            if (l.Count > 0) { l.Insert(0, Native.K(0xE8, false)); l.Insert(1, Native.K(0xE8, true)); Send(l.ToArray()); }
        }
        static readonly int[] ModVk = { 0xA2, 0xA0, 0xA4, 0x5B };
        public static void Chord(int mods, int vk)
        {
            var l = new List<Native.INPUT>();
            for (int i = 0; i < 4; i++) if ((mods >> i & 1) != 0) l.Add(Native.K(ModVk[i], false));
            if (vk != 0) { l.Add(Native.K(vk, false)); l.Add(Native.K(vk, true)); }
            for (int i = 3; i >= 0; i--) if ((mods >> i & 1) != 0) l.Add(Native.K(ModVk[i], true));
            Send(l.ToArray());
        }
        static void Text(string s)
        {
            foreach (char c in s.Replace("\r\n", "\n"))
            {
                if (c == '\n') Chord(0, 0x0D); else if (c == '\t') Chord(0, 0x09); else Send(Native.U(c, false), Native.U(c, true));
                if (Sink == null) Thread.Sleep(2);
            }
        }
        static void Mouse(uint f, int d) { Send(Native.M(f, d)); }
        static void Zoom(int d) { Send(Native.K(0xA2, false), Native.M(0x800, d), Native.K(0xA2, true)); }
    }

    public static class Fore
    {
        public static string Name()
        {
            try { uint pid; Native.GetWindowThreadProcessId(Native.GetForegroundWindow(), out pid); if (pid == 0) return ""; using (var p = Process.GetProcessById((int)pid)) return p.ProcessName; } catch { return ""; }
        }
    }

    // ---------------- Lautstärke pro Programm ----------------
    public static class Audio
    {
        [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class Enumerator { }
        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IMMDeviceEnumerator { int EnumAudioEndpoints(int f, int m, out IMMDeviceCollection c); int GetDefaultAudioEndpoint(int flow, int role, out IMMDevice d); }
        [ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IMMDeviceCollection { int GetCount(out int n); int Item(int i, out IMMDevice d); }
        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IMMDevice { int Activate(ref Guid id, int ctx, IntPtr p, [MarshalAs(UnmanagedType.IUnknown)] out object o); }
        [ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IAudioSessionManager2 { int a(); int b(); int GetSessionEnumerator(out IAudioSessionEnumerator e); }
        [ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IAudioSessionEnumerator { int GetCount(out int n); int GetSession(int i, [MarshalAs(UnmanagedType.IUnknown)] out object s); }
        [ComImport, Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IAudioSessionControl2 { int a(); int b(); int c(); int d(); int e(); int f(); int g(); int h(); int i(); int j(); int k(); int GetProcessId(out uint pid); }
        [ComImport, Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface ISimpleAudioVolume { int SetMasterVolume(float v, ref Guid c); int GetMasterVolume(out float v); int SetMute(bool m, ref Guid c); int GetMute(out bool m); }

        public static Action<string> Info;
        /// <summary>Alle Audio-Programme (Name, Lautstärke 0..1).</summary>
        public static List<Tuple<string, float>> List() { var l = new List<Tuple<string, float>>(); Each((n, v) => { float x; v.GetMasterVolume(out x); l.Add(Tuple.Create(n, x)); }); return l; }
        static void Each(Action<string, ISimpleAudioVolume> f)
        {
            var en = (IMMDeviceEnumerator)new Enumerator(); IMMDeviceCollection col; if (en.EnumAudioEndpoints(0, 1, out col) != 0) return;
            int nd; col.GetCount(out nd);
            for (int d = 0; d < nd; d++)
            {
                IMMDevice dev; col.Item(d, out dev); object o; var id = typeof(IAudioSessionManager2).GUID;
                if (dev.Activate(ref id, 23, IntPtr.Zero, out o) != 0) continue;
                IAudioSessionEnumerator e; if (((IAudioSessionManager2)o).GetSessionEnumerator(out e) != 0) continue;
                int n; e.GetCount(out n);
                for (int i = 0; i < n; i++)
                {
                    object s; if (e.GetSession(i, out s) != 0) continue;
                    uint pid; ((IAudioSessionControl2)s).GetProcessId(out pid); if (pid == 0) continue;
                    string name; try { using (var p = Process.GetProcessById((int)pid)) name = p.ProcessName; } catch { continue; }
                    f(name, (ISimpleAudioVolume)s);
                }
            }
        }
        public static void App(string proc, string dir)
        {
            bool hit = false; float show = 0; bool mu = false; var g = Guid.Empty;
            Each((n, v) =>
            {
                if (!n.Equals(proc, StringComparison.OrdinalIgnoreCase)) return;
                if (dir == "mute") { bool m; v.GetMute(out m); if (!hit) mu = !m; v.SetMute(mu, ref g); }
                else { float x; v.GetMasterVolume(out x); x = Math.Max(0, Math.Min(1, (float)Math.Round(x + (dir == "up" ? 0.05f : -0.05f), 2))); v.SetMasterVolume(x, ref g); show = x; }
                hit = true;
            });
            Info?.Invoke(!hit ? proc + ": " + L.T("no_audio") : proc + ": " + (dir == "mute" ? L.T(mu ? "muted" : "unmuted") : (int)Math.Round(show * 100) + " %"));
        }
    }

    // ---------------- Windows-Aufrufe ----------------
    public static class Native
    {
        public static readonly IntPtr Marker = (IntPtr)0x4C5A5053; // "LZPS"
        public delegate IntPtr HookProc(int c, IntPtr w, IntPtr l);
        [StructLayout(LayoutKind.Sequential)] public struct KBD { public uint vk, scan, flags, time; public IntPtr extra; }
        [StructLayout(LayoutKind.Sequential)] public struct MI { public int dx, dy; public int data; public uint flags, time; public IntPtr extra; }
        [StructLayout(LayoutKind.Sequential)] public struct KI { public ushort vk, scan; public uint flags, time; public IntPtr extra; }
        [StructLayout(LayoutKind.Explicit)] public struct INPUT { [FieldOffset(0)] public uint type; [FieldOffset(8)] public MI m; [FieldOffset(8)] public KI k; }
        public static bool IsExtended(int vk) { return vk >= 0x21 && vk <= 0x28 || vk == 0x2D || vk == 0x2E || vk == 0x5B || vk == 0x5C || vk == 0x5D || vk == 0x6F || vk == 0xA3 || vk == 0xA5 || vk == 0x2C || vk >= 0xA6 && vk <= 0xB7; }
        public static INPUT K(int vk, bool up) { var i = new INPUT { type = 1 }; i.k = new KI { vk = (ushort)vk, scan = (ushort)MapVirtualKey((uint)vk, 0), flags = (IsExtended(vk) ? 1u : 0) | (up ? 2u : 0), extra = Marker }; return i; }
        public static INPUT U(char c, bool up) { var i = new INPUT { type = 1 }; i.k = new KI { scan = c, flags = 4u | (up ? 2u : 0), extra = Marker }; return i; }
        public static INPUT M(uint f, int d) { var i = new INPUT { type = 0 }; i.m = new MI { data = d, flags = f, extra = Marker }; return i; }
        [DllImport("user32.dll", SetLastError = true)] public static extern IntPtr SetWindowsHookEx(int id, HookProc p, IntPtr m, uint t);
        [DllImport("user32.dll")] public static extern bool UnhookWindowsHookEx(IntPtr h);
        [DllImport("user32.dll")] public static extern IntPtr CallNextHookEx(IntPtr h, int c, IntPtr w, IntPtr l);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr GetModuleHandle(string n);
        [DllImport("user32.dll", SetLastError = true)] public static extern uint SendInput(uint n, INPUT[] i, int cb);
        [DllImport("user32.dll")] public static extern uint MapVirtualKey(uint c, uint t);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetKeyNameText(int l, StringBuilder s, int n);
        [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int vk);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [DllImport("user32.dll")] public static extern bool LockWorkStation();
        [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int i);
        [DllImport("user32.dll")] public static extern int SetWindowLong(IntPtr h, int i, int v);
    }
}
