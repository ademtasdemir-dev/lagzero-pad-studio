using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Input;
using Microsoft.Win32.SafeHandles;

namespace PadStudio
{
    /// <summary>
    /// USB-Zugriff auf das "LCKEY"-Pad von Lctech (1189:8890, Schnittstelle mi_01).
    /// Eine Belegung = ein Bericht ohne Report-ID: [Typ, Ebene, Platz, 0, Daten x8].
    /// Protokoll-Fakten: github.com/jvspier/macropad-rebind (docs/PROTOCOL.md).
    /// Bewusst NICHT enthalten: Firmware-/Bootloader-Befehle.
    /// </summary>
    public static class Pad
    {
        public enum State { Missing, Wrong, Ready, Own }

        public static readonly string[] Ids = { "k1", "k2", "k3", "kl", "kp", "kr" };
        public static byte Slot(string id)
        {
            switch (id) { case "k1": return 1; case "k2": return 2; case "k3": return 3; case "kl": return 101; case "kp": return 102; default: return 103; }
        }
        // Signale: Strg+Alt+F7..F12. Der USB-Deskriptor des Pads erlaubt nur Codes bis 0x65, F13+ geht nicht.
        public const byte TriggerMods = 0x05;
        public static byte TriggerUsage(string id) { return (byte)(0x40 + Array.IndexOf(Ids, id)); }
        public const int TriggerVk = 0x76; // F7

        public static byte[] KeyPacket(byte slot, byte mods, byte usage) { return new byte[] { 1, 1, slot, 0, mods, 0, usage, 0, 0, 0, 0, 0 }; }
        public static byte[] MediaPacket(byte slot, uint mask) { return new byte[] { 2, 1, slot, 0, (byte)mask, (byte)(mask >> 8), (byte)(mask >> 16), (byte)(mask >> 24), 0, 0, 0, 0 }; }
        public static byte[] MousePacket(byte slot, byte buttons, sbyte wheel) { return new byte[] { 3, 1, slot, 0, buttons, 0, 0, (byte)wheel, 0, 0, 0, 0 }; }

        public static List<byte[]> TriggerPackets() { return Ids.Select(i => KeyPacket(Slot(i), TriggerMods, TriggerUsage(i))).ToList(); }

        public static List<byte[]> FactoryPackets()
        {
            return new List<byte[]> {
                KeyPacket(1, 1, 0x04), KeyPacket(2, 1, 0x06), KeyPacket(3, 1, 0x19), // Strg+A, C, V
                MousePacket(101, 0, 1), KeyPacket(102, 1, 0), MousePacket(103, 0, -1)
            };
        }

        /// <summary>Wandelt eine Aktion in eine direkt im Pad speicherbare Belegung um; null = geht nur mit Programm.</summary>
        public static byte[] Direct(string id, Act a)
        {
            byte s = Slot(id);
            if (a == null || a.Type == "none") return KeyPacket(s, 0, 0);
            if (a.Type == "keys")
            {
                var steps = KeySeq.Parse(a.Value);
                if (steps.Count != 1 || steps[0].Wait > 0) return null;
                byte u = 0;
                if (steps[0].Vk != 0) { u = Usage(steps[0].Vk); if (u == 0) return null; }
                return KeyPacket(s, (byte)steps[0].Mods, u);
            }
            if (a.Type == "media")
            {
                int bit;
                switch (a.Value) { case "next": bit = 0; break; case "prev": bit = 1; break; case "stop": bit = 2; break; case "play": bit = 3; break; case "mute": bit = 4; break; case "volup": bit = 7; break; case "voldown": bit = 8; break; default: return null; }
                return MediaPacket(s, 1u << bit);
            }
            if (a.Type == "mouse")
            {
                switch (a.Value)
                {
                    case "left": return MousePacket(s, 1, 0);
                    case "right": return MousePacket(s, 2, 0);
                    case "middle": return MousePacket(s, 4, 0);
                    case "up": return MousePacket(s, 0, 1);
                    case "down": return MousePacket(s, 0, -1);
                }
            }
            return null;
        }

        // Scancode (Set 1) -> HID-Usage; so stimmt es auch bei deutscher/türkischer Tastatur.
        static readonly Dictionary<uint, byte> ScanToHid = BuildScan();
        static Dictionary<uint, byte> BuildScan()
        {
            var d = new Dictionary<uint, byte>();
            void Row(uint first, params byte[] us) { for (int i = 0; i < us.Length; i++) d[first + (uint)i] = us[i]; }
            Row(0x01, 0x29, 0x1E, 0x1F, 0x20, 0x21, 0x22, 0x23, 0x24, 0x25, 0x26, 0x27, 0x2D, 0x2E, 0x2A, 0x2B);
            Row(0x10, 0x14, 0x1A, 0x08, 0x15, 0x17, 0x1C, 0x18, 0x0C, 0x12, 0x13, 0x2F, 0x30, 0x28);
            Row(0x1E, 0x04, 0x16, 0x07, 0x09, 0x0A, 0x0B, 0x0D, 0x0E, 0x0F, 0x33, 0x34, 0x35);
            Row(0x2B, 0x31, 0x1D, 0x1B, 0x06, 0x19, 0x05, 0x11, 0x10, 0x36, 0x37, 0x38);
            d[0x39] = 0x2C; d[0x56] = 0x64;
            for (uint i = 0; i < 10; i++) d[0x3B + i] = (byte)(0x3A + i);
            d[0x57] = 0x44; d[0x58] = 0x45;
            return d;
        }
        public static byte Usage(int vk)
        {
            switch (vk)
            {
                case 0x21: return 0x4B; case 0x22: return 0x4E; case 0x23: return 0x4D; case 0x24: return 0x4A;
                case 0x25: return 0x50; case 0x26: return 0x52; case 0x27: return 0x4F; case 0x28: return 0x51;
                case 0x2C: return 0x46; case 0x2D: return 0x49; case 0x2E: return 0x4C; case 0x5D: return 0x65;
                case 0x13: return 0x48; case 0x6F: return 0x54; case 0x6A: return 0x55; case 0x6D: return 0x56; case 0x6B: return 0x57;
            }
            if (vk == 0x60) return 0x62;
            if (vk > 0x60 && vk <= 0x69) return (byte)(0x59 + vk - 0x61);
            byte u; return ScanToHid.TryGetValue(Native.MapVirtualKey((uint)vk, 0), out u) ? u : (byte)0;
        }

        // ---------- Windows-HID ----------
        [StructLayout(LayoutKind.Sequential)] struct DID { public int cb; public Guid g; public int f; public IntPtr r; }
        [DllImport("hid.dll")] static extern void HidD_GetHidGuid(out Guid g);
        [DllImport("hid.dll", CharSet = CharSet.Unicode)] static extern bool HidD_GetProductString(SafeFileHandle h, StringBuilder b, int bytes);
        [DllImport("setupapi.dll", CharSet = CharSet.Unicode)] static extern IntPtr SetupDiGetClassDevs(ref Guid g, string e, IntPtr w, int f);
        [DllImport("setupapi.dll")] static extern bool SetupDiEnumDeviceInterfaces(IntPtr s, IntPtr d, ref Guid g, int i, ref DID did);
        [DllImport("setupapi.dll", CharSet = CharSet.Unicode)] static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr s, ref DID did, IntPtr b, int n, out int req, IntPtr d);
        [DllImport("setupapi.dll")] static extern bool SetupDiDestroyDeviceInfoList(IntPtr s);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] static extern SafeFileHandle CreateFile(string p, uint a, uint s, IntPtr sec, uint c, uint f, IntPtr t);
        [DllImport("kernel32.dll", SetLastError = true)] static extern bool WriteFile(SafeFileHandle h, byte[] b, int n, out int w, IntPtr o);

        public static State Find(out string path, string mi = "mi_01")
        {
            path = null; bool other = false; Guid g; HidD_GetHidGuid(out g);
            IntPtr set = SetupDiGetClassDevs(ref g, null, IntPtr.Zero, 0x12);
            if (set == new IntPtr(-1)) return State.Missing;
            try
            {
                var d = new DID { cb = Marshal.SizeOf(typeof(DID)) };
                for (int i = 0; SetupDiEnumDeviceInterfaces(set, IntPtr.Zero, ref g, i, ref d); i++)
                {
                    int n; SetupDiGetDeviceInterfaceDetail(set, ref d, IntPtr.Zero, 0, out n, IntPtr.Zero);
                    if (n <= 0) continue;
                    IntPtr b = Marshal.AllocHGlobal(n);
                    try
                    {
                        Marshal.WriteInt32(b, IntPtr.Size == 8 ? 8 : 6);
                        int x; if (!SetupDiGetDeviceInterfaceDetail(set, ref d, b, n, out x, IntPtr.Zero)) continue;
                        string p = Marshal.PtrToStringUni(b + 4);
                        string l = p.ToLowerInvariant();
                        if (!l.Contains("vid_1189&pid_8890") || !l.Contains(mi)) continue;
                        using (var h = CreateFile(p, 0, 3, IntPtr.Zero, 3, 0, IntPtr.Zero))
                        {
                            if (h.IsInvalid) continue;
                            var sb = new StringBuilder(126);
                            HidD_GetProductString(h, sb, 252);
                            if (sb.ToString().Trim() == "LAGZERO Pad") { path = p; return State.Own; }
                            if (sb.ToString().Trim() == "LCKEY") { path = p; return State.Ready; }
                            other = true;
                        }
                    }
                    finally { Marshal.FreeHGlobal(b); }
                }
            }
            finally { SetupDiDestroyDeviceInfoList(set); }
            return other ? State.Wrong : State.Missing;
        }

        /// <summary>Schreibt Belegungen. Liefert null bei Erfolg, sonst eine Fehlerbeschreibung.</summary>
        public static string Write(IEnumerable<byte[]> packets)
        {
            string path; var st = Find(out path);
            if (st == State.Missing) return L.T("err_missing");
            if (st != State.Ready) return L.T("err_wrong");
            using (var h = CreateFile(path, 0xC0000000, 3, IntPtr.Zero, 3, 0, IntPtr.Zero))
            {
                if (h.IsInvalid) return L.T("err_open") + " (" + Marshal.GetLastWin32Error() + ")";
                foreach (var p in packets)
                {
                    if (p.Length != 12 || p[0] < 1 || p[0] > 3) throw new InvalidOperationException("Unzulässiger Befehl blockiert");
                    var buf = new byte[65]; Array.Copy(p, 0, buf, 1, 12); // Byte 0 = "keine Report-ID"
                    int w; if (!WriteFile(h, buf, 65, out w, IntPtr.Zero)) return L.T("err_write") + " (" + Marshal.GetLastWin32Error() + ")";
                    Thread.Sleep(60);
                }
            }
            return null;
        }
    }

    public class KeyStep { public int Mods; public int Vk; public int Wait; }

    /// <summary>Tastenfolgen als Text: "Ctrl+A; wait 200; Win+V". Tastennamen = WPF-Key-Namen.</summary>
    public static class KeySeq
    {
        public static List<KeyStep> Parse(string s)
        {
            var r = new List<KeyStep>();
            foreach (var part in (s ?? "").Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var t = part.Trim(); if (t == "") continue;
                int ms;
                if (t.StartsWith("wait ")) { if (int.TryParse(t.Substring(5), out ms)) r.Add(new KeyStep { Wait = Math.Max(1, Math.Min(10000, ms)) }); continue; }
                var k = new KeyStep();
                foreach (var n in t.Split('+'))
                {
                    if (n == "Ctrl") k.Mods |= 1; else if (n == "Shift") k.Mods |= 2; else if (n == "Alt") k.Mods |= 4; else if (n == "Win") k.Mods |= 8;
                    else { Key key; if (Enum.TryParse(n, out key)) k.Vk = KeyInterop.VirtualKeyFromKey(key); }
                }
                if (k.Mods != 0 || k.Vk != 0) r.Add(k);
            }
            return r;
        }
        public static string Format(IEnumerable<KeyStep> steps)
        {
            return string.Join("; ", steps.Select(k => k.Wait > 0 ? "wait " + k.Wait : string.Join("+", Mods(k.Mods, false).Concat(k.Vk == 0 ? new string[0] : new[] { KeyInterop.KeyFromVirtualKey(k.Vk).ToString() }))));
        }
        static IEnumerable<string> Mods(int m, bool nice)
        {
            if ((m & 1) != 0) yield return nice ? L.T("k_ctrl") : "Ctrl";
            if ((m & 2) != 0) yield return nice ? L.T("k_shift") : "Shift";
            if ((m & 4) != 0) yield return "Alt";
            if ((m & 8) != 0) yield return "Win";
        }
        public static string Nice(string s)
        {
            return string.Join("  →  ", Parse(s).Select(k => k.Wait > 0 ? L.T("pause") + " " + k.Wait + " ms" : string.Join(" + ", Mods(k.Mods, true).Concat(k.Vk == 0 ? new string[0] : new[] { VkName(k.Vk) }))));
        }
        static string VkName(int vk)
        {
            if (vk >= 0x30 && vk <= 0x5A) return ((char)vk).ToString();
            if (vk >= 0x70 && vk <= 0x87) return "F" + (vk - 0x6F);
            uint sc = Native.MapVirtualKey((uint)vk, 0);
            var sb = new StringBuilder(64);
            int l = (int)(sc << 16) | (Native.IsExtended(vk) ? 1 << 24 : 0);
            return sc != 0 && Native.GetKeyNameText(l, sb, 64) > 0 ? sb.ToString() : KeyInterop.KeyFromVirtualKey(vk).ToString();
        }
    }
}
