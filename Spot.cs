using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PadStudio
{
    /// <summary>Eine Taste für Spotify: läuft es nicht, wird es geöffnet und spielt los; läuft es schon, nur Play / Pause ohne Fenster nach vorne.</summary>
    public static class Spot
    {
        delegate bool EnumProc(IntPtr h, IntPtr l);
        [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc p, IntPtr l);
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
        [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, int m, IntPtr w, IntPtr l);
        static int busy;
        /// <summary>Hauptfenster von Spotify, auch wenn es minimiert oder im Infobereich ist.</summary>
        static IntPtr Win(out string title)
        {
            var ids = new HashSet<uint>(); foreach (var p in Process.GetProcessesByName("Spotify")) { ids.Add((uint)p.Id); p.Dispose(); }
            IntPtr hit = IntPtr.Zero; string t = "";
            if (ids.Count > 0) EnumWindows((h, l) =>
            {
                uint pid; GetWindowThreadProcessId(h, out pid); if (!ids.Contains(pid)) return true;
                var c = new StringBuilder(64); GetClassName(h, c, 64); var s = new StringBuilder(256); GetWindowText(h, s, 256);
                if (!c.ToString().StartsWith("Chrome_WidgetWin") || s.Length == 0) return true; hit = h; t = s.ToString(); return false;
            }, IntPtr.Zero);
            title = t; return hit;
        }
        public static bool Running { get { string t; return Win(out t) != IntPtr.Zero; } }
        /// <summary>Beim Abspielen steht „Interpret - Titel“ im Fenstertitel, sonst „Spotify …“.</summary>
        public static bool Playing { get { string t; return Win(out t) != IntPtr.Zero && !t.StartsWith("Spotify", StringComparison.OrdinalIgnoreCase); } }
        public static void PlayPause() { string t; var h = Win(out t); if (h != IntPtr.Zero) PostMessage(h, 0x319, h, (IntPtr)(14 << 16)); else Runner.Chord(0, 0xB3); }
        public static void Toggle()
        {
            if (Running) { PlayPause(); return; }
            if (Interlocked.Exchange(ref busy, 1) == 1) return; // startet gerade schon
            Task.Run(() =>
            {
                try
                {
                    var exe = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Spotify", "Spotify.exe");
                    Process.Start(new ProcessStartInfo(File.Exists(exe) ? exe : "spotify:") { UseShellExecute = true });
                    var end = DateTime.UtcNow.AddSeconds(30); while (!Running && DateTime.UtcNow < end) Thread.Sleep(250);
                    for (int i = 0; i < 5 && Running && !Playing; i++) { Thread.Sleep(i == 0 ? 2500 : 500); if (Playing) break; PlayPause(); for (int k = 0; k < 12 && !Playing; k++) Thread.Sleep(250); }
                }
                catch (Exception e) { Log.Write("Spotify: " + e.Message); Audio.Info?.Invoke(L.T("spot_no")); }
                finally { busy = 0; }
            });
        }
    }
}
