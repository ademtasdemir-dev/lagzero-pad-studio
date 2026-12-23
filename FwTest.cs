using System;
using System.Collections.Generic;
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
        /// <summary>--bilder Protokoll "Profil|film|Titel" "Profil|logo|Symboldatei|Titel|Zeile 2" ...: legt Animationen aufs Pad und trägt sie im Profil ein.</summary>
        public static void Fill(string[] a)
        {
            var r = new StringBuilder(); var c = Config.Load(); App.Cfg = c; L.Cur = c.Lang;
            new Thread(() =>
            {
                try
                {
                    Link.Start(); for (int i = 0; i < 100 && !Link.On; i++) Thread.Sleep(100); if (!Link.On) throw new IOException("kein Pad"); Thread.Sleep(1500); string nm; for (int i = 0; i < 13; i++) if ((Link.ImageMask >> i & 1) != 0) Link.GetImage(i, out nm);
                    foreach (var x in a.Skip(2))
                    {
                        var q = x.Split('|'); var p = c.Profiles.First(z => z.Name == q[0]); byte[] d = null, pal; List<byte[]> sh; Exception er = null;
                        if (q[1] != "roh") App.Current.Dispatcher.Invoke(() => { try { var k = Dev.Rgb(p.Color); Anim.Clip cl; if (q[1] == "film") cl = Vorlage.Film(q[2], System.Windows.Media.Color.FromRgb(k[0], k[1], k[2])); else { var ic = Vorlage.Icon(q[2]); if (ic == null) throw new IOException("Symbol fehlt: " + q[2]); cl = Vorlage.Logo(ic, q[3], q.Length > 4 ? q[4] : "", Vorlage.MainColor(ic)); } d = Anim.Encode(cl, 64, q[1] != "film", out pal, out sh, q[1] == "film" ? 5 : 0); } catch (Exception e) { er = e; } }); if (er != null) throw er;
                        if (q[1] == "roh") { int z = Enumerable.Range(0, 13).First(i => (Link.ImageMask >> i & 1) == 0); Link.PutImage(z, File.ReadAllBytes(q[2]), q[3], null); p.Image = z + 1; c.Dev.IdleImage = c.Dev.BootImage = z; r.AppendLine(q[0] + ": Bild auf Platz " + (z + 1)); continue; }
                        int slot = p.Image > 0 && p.Image <= 13 ? p.Image - 1 : Enumerable.Range(0, 13).First(i => (Link.ImageMask >> i & 1) == 0); Link.PutAnim(slot, d, q[1] == "film" ? q[2] : q[3], null); p.Image = slot + 1; r.AppendLine(q[0] + ": Platz " + (slot + 1) + ", " + Anim.Slots(d.Length) + " belegt, " + d.Length + " Byte");
                    }
                    c.Save(); Thread.Sleep(3500);
                }
                catch (Exception e) { r.AppendLine("FEHLER " + e.Message); }
                finally { File.WriteAllText(a[1], r.ToString(), Encoding.UTF8); App.UI(() => Application.Current.Shutdown()); }
            }) { IsBackground = true }.Start();
        }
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
                    var t = DateTime.UtcNow; if (Link.ImageMask == 0x1FFF) r.AppendLine("       Alle Plätze belegt: Bild- und Animationstest übersprungen");
                    else
                    {
                    var px = new byte[25600]; new Random(5).NextBytes(px); int slot = Enumerable.Range(0, 13).Reverse().First(i => (Link.ImageMask >> i & 1) == 0); t = DateTime.UtcNow; Link.PutImage(slot, px, "Test äöü", null); ok("Bild schreiben Platz " + (slot + 1), true, (int)(DateTime.UtcNow - t).TotalMilliseconds + " ms");
                    string nm; foreach (var f in Directory.GetFiles(Path.Combine(Config.Dir, "bilder"))) File.Delete(f); var back = Link.GetImage(slot, out nm); ok("Bild zurücklesen", back.SequenceEqual(px) && nm == "Test äöü", nm); Link.DelImage(slot); ok("Bild löschen", Link.Cmd(0xB4, new[] { (byte)slot })[2] == 1, "");
                    byte[] ap; List<byte[]> ash; var ad = (byte[])null; App.Current.Dispatcher.Invoke(() => { ad = Anim.Encode(Vorlage.Film("Test", System.Windows.Media.Colors.OrangeRed), 64, false, out ap, out ash); }); int need = Anim.Slots(ad.Length), fs0 = Enumerable.Range(0, 13).First(i => (Link.ImageMask >> i & 1) == 0); int m0 = Link.ImageMask;
                    if (Link.FreeFor(fs0).Count >= need) { t = DateTime.UtcNow; Link.PutAnim(fs0, ad, "Testfilm", null); int ts = (int)(DateTime.UtcNow - t).TotalMilliseconds; ok("Animation schreiben", Link.Kind[fs0] == 1, need + " Plätze, " + ts + " ms"); foreach (var f in Directory.GetFiles(Path.Combine(Config.Dir, "bilder"))) File.Delete(f); ok("Animation zurücklesen", Link.GetAnim(fs0).Take(ad.Length).SequenceEqual(ad), ""); Link.ShowImage(fs0); Thread.Sleep(300); t = DateTime.UtcNow; for (int i = 0; i < 300; i++) Link.Cmd(0xA0); int qs = (int)(DateTime.UtcNow - t).TotalMilliseconds; ok("Pad bleibt schnell, während sie läuft", qs < 6000, "300 Abfragen " + qs + " ms"); Thread.Sleep(3000); Link.DelImage(fs0); Link.PruneCache(); ok("Zwischenspeicher aufgeräumt", Directory.GetFiles(Path.Combine(Config.Dir, "bilder")).Length <= 13, ""); ok("Animation löschen", Link.ImageMask == m0 && (Link.Cmd(0xA0)[13] | Link.Cmd(0xA0)[14] << 8) == m0, ""); }
                    }
                    int im0 = App.Cfg.Dev.IdleMode, ae = App.Effective; App.Cfg.Dev.IdleMode = 4; App.Cfg.Profiles[0].Image = 0; App.Effective = 0; Link.Touch(); Link.SetProfile(0); Live.Start(); Thread.Sleep(9000); ok("Uhr wird gesendet", Link.Cmd(0xA0)[17] == 1, ""); App.Cfg.Dev.IdleMode = im0; App.Effective = ae; Link.SetProfile(ae); Link.Touch();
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
