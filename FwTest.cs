using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;

namespace PadStudio
{
    /// <summary>Aufruf: --fwtest Datei. Prüft die Verbindung am echten Pad (eigene Firmware) und stellt danach alles zurück.</summary>
    public static class FwTest
    {
        public static void Start(string file)
        {
            var r = new StringBuilder(); int bad = 0; Action<string, bool, string> ok = (n, b, x) => { if (!b) bad++; r.AppendLine((b ? "OK     " : "FEHLER ") + n + "  " + x); };
            var real = Config.Load(); var j = real.ToJson(); Config.Dir = Path.Combine(Path.GetTempPath(), "PadStudioFw"); App.Cfg = Config.FromJson(j); L.Cur = App.Cfg.Lang;
            new Thread(() =>
            {
                try
                {
                    Link.Start(); for (int i = 0; i < 100 && !Link.On; i++) Thread.Sleep(100); ok("Verbunden", Link.On, "Firmware " + Link.Fw); if (!Link.On) return;
                    Thread.Sleep(1500); var p = App.Cfg.Profiles[0]; for (int i = 0; i < 18; i++) if (!Link.Cmd(0xAE, new[] { (byte)0, (byte)i }).Skip(3).Take(24).SequenceEqual(Link.SlotBytes(p, i))) ok("Belegung " + i, false, ""); ok("Profil 1 im Pad", Encoding.UTF8.GetString(Link.Cmd(0xB0, new byte[] { 0 }), 5, 20).TrimEnd('\0') == p.Name, p.Name);
                    for (int m = 0; m < 7; m++) { App.Cfg.Dev.LedMode = m; Link.Touch(); Thread.Sleep(350); ok("LED-Effekt " + m, Link.Cmd(0xA6)[3] == m, ""); }
                    var px = new byte[25600]; new Random(5).NextBytes(px); int slot = Enumerable.Range(0, 13).Reverse().First(i => (Link.ImageMask >> i & 1) == 0); var t = DateTime.UtcNow; Link.PutImage(slot, px, "Test äöü", null); ok("Bild schreiben Platz " + (slot + 1), true, (int)(DateTime.UtcNow - t).TotalMilliseconds + " ms");
                    string nm; foreach (var f in Directory.GetFiles(Path.Combine(Config.Dir, "bilder"))) File.Delete(f); var back = Link.GetImage(slot, out nm); ok("Bild zurücklesen", back.SequenceEqual(px) && nm == "Test äöü", nm); Link.DelImage(slot); ok("Bild löschen", Link.Cmd(0xB4, new[] { (byte)slot })[2] == 1, "");
                    int v0 = Sound.Master(); if (v0 >= 5 && v0 <= 95) { Sound.StepMaster(false, 1); int v1 = Sound.Master(); Sound.StepMaster(true, 1); ok("Lautstärke in 1er-Schritten", v1 == v0 - 1 && Sound.Master() == v0, v0 + ">" + v1 + ">" + Sound.Master()); }
                    bool? sok = null; int back0 = Link.Cmd(0xA0)[12]; for (int q = 0; q < 2; q++) { sok = null; int want = q == 0 ? 1 : back0; Link.SaveNow(want, x => sok = x); for (int i = 0; i < 100 && sok == null; i++) Thread.Sleep(50); ok("Speichern + zurücklesen, Profil " + (want + 1), sok == true && Link.Cmd(0xA0)[12] == want, ""); }
                    ok("Lautstärke lesbar", Sound.Master() >= -1, Sound.Master().ToString()); Link.Toast("Test 50 %", 50); Thread.Sleep(300);
                    if (Spot.Running) { bool a = Spot.Playing; var fg = Native.GetForegroundWindow(); Spot.Toggle(); Thread.Sleep(1800); bool b = Spot.Playing; Spot.Toggle(); Thread.Sleep(1800); ok("Spotify Play/Pause hin und zurück", a != b && Spot.Playing == a, a + ">" + b + ">" + Spot.Playing); ok("Kein Fenster nach vorne", Native.GetForegroundWindow() == fg, ""); }
                    int pk = 0; App.Cfg.Dev.LedMode = 6; Link.Touch(); Sound.Music(true); Thread.Sleep(2500); ok("Musik-Aufnahme läuft", Sound.Running, ""); Sound.Music(false);
                    t = DateTime.UtcNow; for (int i = 0; i < 500; i++) Link.Cmd(0xA0); ok("500 Abfragen", true, (int)(DateTime.UtcNow - t).TotalMilliseconds + " ms"); App.Cfg = real; Link.Touch(); Thread.Sleep(2600); ok("Zurückgestellt", Link.Cmd(0xA6)[3] == real.Dev.LedMode, ""); GC.KeepAlive(pk);
                }
                catch (Exception e) { bad++; r.AppendLine("ABSTURZ " + e); }
                finally { r.AppendLine(bad + " Fehler"); File.WriteAllText(file, r.ToString(), Encoding.UTF8); App.UI(() => Application.Current.Shutdown(bad)); }
            }) { IsBackground = true }.Start();
        }
    }
}
