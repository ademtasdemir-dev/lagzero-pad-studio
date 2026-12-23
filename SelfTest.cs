using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace PadStudio
{
    /// <summary>Aufruf: "LAGZERO Pad Studio.exe" --selftest Ordner. Schreibt nichts ins Pad und tippt nichts.</summary>
    public static class SelfTest
    {
        static readonly StringBuilder R = new StringBuilder(); static int bad, n;
        static void Is(string name, object got, object want) { n++; bool ok = Equals(got?.ToString(), want?.ToString()); if (!ok) bad++; R.AppendLine((ok ? "OK    " : "FEHLER ") + name + (ok ? "" : "  erhalten=" + got + "  erwartet=" + want)); }
        static string Hex(byte[] b) { return b == null ? "null" : BitConverter.ToString(b).Replace("-", " "); }

        public static void Start(string dir)
        {
            dir = dir ?? Path.Combine(Path.GetTempPath(), "PadStudioTest"); Directory.CreateDirectory(dir); Config.Dir = Path.Combine(dir, "cfg");
            try { Logic(); Gesture(); Actions(); Ui(dir); } catch (Exception e) { bad++; R.AppendLine("ABSTURZ " + e); }
            R.AppendLine(n + " Prüfungen, " + bad + " Fehler"); File.WriteAllText(Path.Combine(dir, "ergebnis.txt"), R.ToString(), Encoding.UTF8); Application.Current.Shutdown(bad);
        }
        static void Logic()
        {
            foreach (var kv in L.D) if (kv.Value.Length != 3 || kv.Value.Any(string.IsNullOrWhiteSpace)) Is("Text " + kv.Key, "unvollständig", "3 Sprachen");
            Is("Sprachen vollständig", L.D.Count > 150, true);
            foreach (var k in MainWindow.Types.Select(t => "t_" + t).Concat(MainWindow.Values.SelectMany(v => v.Value)).Concat(MainWindow.Presets.Select(p => p[0])).Concat(Pad.Ids)) Is("Text vorhanden " + k, L.D.ContainsKey(k), true);
            Is("Paket Signal Taste 1", Hex(Pad.TriggerPackets()[0]), "01 01 01 00 05 00 40 00 00 00 00 00");
            Is("Paket Signal Knopf rechts", Hex(Pad.TriggerPackets()[5]), "01 01 67 00 05 00 45 00 00 00 00 00");
            Is("Alle Signal-Codes erlaubt (<= 0x65)", Pad.TriggerPackets().All(p => p[6] <= 0x65), true);
            Is("Werk Strg+V", Hex(Pad.FactoryPackets()[2]), "01 01 03 00 01 00 19 00 00 00 00 00");
            Is("Werk Scroll hoch", Hex(Pad.FactoryPackets()[3]), "03 01 65 00 00 00 00 01 00 00 00 00");
            Is("Werk Scroll runter", Hex(Pad.FactoryPackets()[5]), "03 01 67 00 00 00 00 FF 00 00 00 00");
            Is("Direkt Strg+C", Hex(Pad.Direct("k2", new Act("keys", "Ctrl+C"))), "01 01 02 00 01 00 06 00 00 00 00 00");
            Is("Direkt lauter", Hex(Pad.Direct("kr", new Act("media", "volup"))), "02 01 67 00 80 00 00 00 00 00 00 00");
            Is("Direkt leiser", Hex(Pad.Direct("kl", new Act("media", "voldown"))), "02 01 65 00 00 01 00 00 00 00 00 00");
            Is("Direkt weiter", Hex(Pad.Direct("k3", new Act("media", "next"))), "02 01 03 00 01 00 00 00 00 00 00 00"); Is("Direkt zurück", Hex(Pad.Direct("k1", new Act("media", "prev"))), "02 01 01 00 02 00 00 00 00 00 00 00");
            Is("Direkt Ton aus", Hex(Pad.Direct("kp", new Act("media", "mute"))), "02 01 66 00 10 00 00 00 00 00 00 00");
            Is("Firmware: Strg+C", Hex(Link.Encode(new Act("keys", "Ctrl+C"))), "01 01 00 06 00 00 00 00 00"); Is("Firmware: F9", Hex(Link.Encode(new Act("keys", "F9"))), "01 00 00 42 00 00 00 00 00"); Is("Firmware: F10", Hex(Link.Encode(new Act("keys", "F10"))), "01 00 00 43 00 00 00 00 00"); Is("Firmware: Enter", Hex(Link.Encode(new Act("keys", "Return"))), "01 00 00 28 00 00 00 00 00"); Is("Firmware: F13", Link.Encode(new Act("keys", "F13"))[3], 0x68);
            Is("Firmware: lauter", Hex(Link.Encode(new Act("media", "volup"))), "02 E9 00 00 00 00 00 00 00"); Is("Firmware: Zoom", Hex(Link.Encode(new Act("mouse", "zoomout"))), "03 00 01 00 FF 00 00 00 00"); Is("Firmware: Profil", Hex(Link.Encode(new Act("system", "prevprofile"))), "04 02 00 00 00 00 00 00 00"); Is("Firmware: LED heller", Hex(Link.Encode(new Act("led", "ledup"))), "06 03 00 00 00 00 00 00 00"); Is("Firmware: Ausschnitt", Hex(Link.Encode(new Act("system", "screenshot"))), "01 0A 00 16 00 00 00 00 00");
            foreach (var a in new[] { new Act("text", "x"), new Act("keys", "Ctrl+A; wait 80; Ctrl+C"), new Act("open", "x"), new Act("appvol", "up|x") }) Is("Firmware: macht der PC " + a.Type, Link.Encode(a)[0], 5); Is("Leer", Link.Encode(new Act())[0], 0);
            foreach (var k in MainWindow.Values.SelectMany(v => v.Value).Select(v => "s_" + v).Concat(MainWindow.Presets.Select(p => "s_" + p[0]))) { Is("Kurztext " + k, L.D.ContainsKey(k), true); foreach (var x in L.D[k]) Is("Kurztext passt " + x, Encoding.UTF8.GetByteCount(x) <= 14, true); }
            Is("Einstellungen 32 Bytes", new Dev().Bytes(Config.Default()).Length, 32); Is("Umlaut wird nie halbiert", Encoding.UTF8.GetString(Link.Utf8("aaaaaaaaaaaaaäx", 14)).TrimEnd('\0'), "aaaaaaaaaaaaa"); Is("CRC", Link.Crc(Encoding.ASCII.GetBytes("123456789")), 0xCBF43926u);
            var bd = new Sound.Bands(48000); for (int i = 0; i < 48000; i++) { bd.Add(Math.Sin(i * 2 * Math.PI * 60 / 48000) * .5); if (i % 768 == 767) bd.Flush(); } Is("Musik: Bass links", bd.Out[0] > 150 && bd.Out[2] < 60, true); bd = new Sound.Bands(48000); for (int i = 0; i < 48000; i++) { bd.Add(Math.Sin(i * 2 * Math.PI * 8000 / 48000) * .5); if (i % 768 == 767) bd.Flush(); } Is("Musik: Höhen rechts", bd.Out[2] > 150 && bd.Out[0] < 60, true); for (int i = 0; i < 40; i++) bd.Flush(); var sp = new Sound.Spectrum(48000); Func<double, byte[]> tone = f => { byte[] o = null; for (int i = 0; i < 48000; i++) { sp.Add(f == 0 ? 0 : Math.Sin(i * 2 * Math.PI * f / 48000) * .3); if (i % 1600 == 1599) o = sp.Get(); } return o; }; Func<byte[], int> pk = o => Array.IndexOf(o, o.Max()); var b1 = tone(60); var b2 = tone(1000); var b3 = tone(9000); var b4 = tone(0); Is("Visualisierung: tief links, hoch rechts", pk(b1) <= 2 && pk(b2) > 8 && pk(b2) < 13 && pk(b3) >= 17, true); Is("Visualisierung: volle Höhe", b2.Max() > 65 && b2.Max() <= 76, true); Is("Visualisierung: Stille = leer", b4.Max(), 0); Is("Firmware: Spotify macht der PC", Link.Encode(new Act("media", "spotify"))[0], 5); Is("Musik: Stille geht aus", bd.Out[2] < 5, true);
            foreach (var a in new[] { new Act("text", "x"), new Act("keys", "Ctrl+A; wait 80; Ctrl+C"), new Act("system", "lock"), new Act("open", "x"), new Act("keys", "F13") }) Is("Direkt abgelehnt " + a.Type + " " + a.Value, Pad.Direct("k1", a) == null, true);
            for (int f = 1; f <= 24; f++) { var x = new Act("keys", "F" + f); Is("F" + f + " im Pad", Hex(Link.Encode(x)), "01 00 00 " + (f < 13 ? 0x39 + f : 0x5B + f).ToString("X2") + " 00 00 00 00 00"); Is("F" + f + " erkannt", MainWindow.FKey(x), f); Is("F" + f + " Anzeige", App.Describe(x), "F" + f); }
            for (int f = 13; f <= 24; f++) Is("Windows liest F" + f, Native.MapVirtualKey((uint)(f == 24 ? 0x76 : 0x57 + f), 1), 0x6F + f);
            Is("Strg+Umschalt+F24", Hex(Link.Encode(new Act("keys", "Ctrl+Shift+F24"))), "01 03 00 73 00 00 00 00 00"); foreach (var no in new[] { "Ctrl+A", "F1; F2", "", "F25", "wait 50" }) Is("Keine F-Taste: " + no, MainWindow.FKey(new Act("keys", no)), 0); Is("Text F5 ist keine F-Taste", MainWindow.FKey(new Act("text", "F5")), 0);
            Is("Pfeil links", Pad.Usage(0x25), 0x50); Is("Num 1", Pad.Usage(0x61), 0x59); Is("Num 0", Pad.Usage(0x60), 0x62); Is("Leertaste", Pad.Usage(0x20), 0x2C); Is("F11", Pad.Usage(0x7A), 0x44); Is("Enter", Pad.Usage(0x0D), 0x28);
            Is("Tastenfolge hin/zurück", KeySeq.Format(KeySeq.Parse("Ctrl+Shift+T; wait 200; Win+V; Alt+F4; Win")), "Ctrl+Shift+T; wait 200; Win+V; Alt+F4; Win");
            foreach (var p in MainWindow.Presets) Is("Vorlage " + p[1], KeySeq.Format(KeySeq.Parse(p[1])), p[1]);
            var c = Config.Default(); Is("Einstellungen hin/zurück", Config.FromJson(c.ToJson()).ToJson(), c.ToJson());
            c.Lang = "tr"; c.Save(); c.Lang = "en"; c.Save(); Is("Speichern/Laden", Config.Load().Lang, "en");
            File.WriteAllText(Path.Combine(Config.Dir, "config.json"), "kaputt"); Is("Kaputte Datei -> Sicherung", Config.Load().Lang, "tr");
            bool threw = false; try { Config.FromJson("{}"); } catch { threw = true; } Is("Leere Sicherung abgelehnt", threw, true);
            Is("Programmliste", string.Join("/", Config.Split("chrome.exe, code ; cod")), "chrome/code/cod");
            Is("Profil passt", new Profile { Apps = "Chrome.exe" }.Matches("chrome"), true); Is("Alte Mikrofon-Belegung wird frei", Config.FromJson("{\"Profiles\":[{\"Name\":\"x\",\"Controls\":{\"kp\":{\"Short\":{\"Type\":\"system\",\"Value\":\"micmute\"}}}}]}").Profiles[0].C("kp").Short.Type, "none"); Is("Leeres Profil passt nie", new Profile().Matches("chrome"), false);
        }
        static void Gesture()
        {
            var ev = new List<string>(); var p = new Profile(); var s = new Act("keys", "A");
            var g = new Gestures { Lookup = id => p.C(id), DoubleMs = () => 200, HoldMs = () => 300, Fire = (i, k, a) => { lock (ev) ev.Add(i + ":" + k); } };
            Func<string> take = () => { lock (ev) { var r = string.Join(",", ev); ev.Clear(); return r; } }; Action<string, int> tap = (id, ms) => { g.Press(id); Thread.Sleep(ms); g.Release(id); };
            p.C("k1").Short = s; g.Press("k1"); Is("Nur Kurz: sofort beim Drücken", take(), "k1:short"); g.Release("k1"); Is("Nur Kurz: nicht doppelt", take(), "");
            p.C("k2").Short = s; p.C("k2").Hold = s; tap("k2", 50); Is("Kurz bei Halten-Belegung", take(), "k2:short"); tap("k2", 450); Is("Halten", take(), "k2:hold");
            p.C("k3").Short = s; p.C("k3").Double = s; tap("k3", 30); Is("Doppelt: wartet", take(), ""); Thread.Sleep(320); Is("Doppelt: Einzelklick", take(), "k3:short");
            tap("k3", 30); Thread.Sleep(60); tap("k3", 30); Thread.Sleep(320); Is("Doppelklick", take(), "k3:double");
            p.C("kp").Short = s; p.C("kp").Double = s; p.C("kp").Hold = s; tap("kp", 30); Thread.Sleep(50); tap("kp", 30); Thread.Sleep(300); tap("kp", 450); Thread.Sleep(300); tap("kp", 30); Thread.Sleep(300); Is("Alle drei gemischt", take(), "kp:double,kp:hold,kp:short");
            p.C("kr").Short = s; for (int i = 0; i < 5; i++) g.Press("kr"); Is("5x drehen", take(), "kr:short,kr:short,kr:short,kr:short,kr:short");
            g.Press("k2"); g.Reset(); Thread.Sleep(400); g.Release("k2"); Is("Pause bricht ab", take(), "");
        }
        static void Actions()
        {
            var o = new StringBuilder(); Runner.Sink = x => { foreach (var i in x) o.Append(i.type == 0 ? "M" + i.m.flags.ToString("X") + "/" + i.m.data + " " : (i.k.flags & 4) != 0 ? ((i.k.flags & 2) == 0 ? "U" + (char)i.k.scan + " " : "") : ((i.k.flags & 2) == 0 ? "+" : "-") + i.k.vk.ToString("X2") + " "); };
            var r = new Runner(); Func<string, string, string> run = (t, v) => { o.Clear(); r.Run(new Act(t, v)); return o.ToString().Trim(); };
            Is("Strg+C", run("keys", "Ctrl+C"), "+A2 +43 -43 -A2"); Is("Strg+Umschalt+T", run("keys", "Ctrl+Shift+T"), "+A2 +A0 +54 -54 -A0 -A2"); Is("Nur Win", run("keys", "Win"), "+5B -5B");
            Is("Text mit Umlaut/Türkisch/Zeile", run("text", "äş€\r\nb"), "Uä Uş U€ +0D -0D Ub"); Is("Lauter", run("media", "volup"), "+AF -AF"); Is("Wiedergabe", run("media", "play"), "+B3 -B3");
            Is("Scrollen", run("mouse", "down"), "M800/-120"); Is("Zoom", run("mouse", "zoomin"), "+A2 M800/120 -A2"); Is("Linksklick", run("mouse", "left"), "M2/0 M4/0"); Is("Ausschnitt", run("system", "screenshot"), "+A0 +5B +53 -53 -5B -A0"); Is("Task-Manager", run("system", "taskmgr"), "+A2 +A0 +1B -1B -A0 -A2");
            string pr = ""; r.NextProfile = () => pr += "n"; r.PrevProfile = () => pr += "p"; run("system", "nextprofile"); run("system", "prevprofile"); Is("Profilwechsel", pr, "np");
            Runner.Sink = null; try { var l = Audio.List(); Is("Ton-Programme lesbar", l.All(x => x.Item2 >= 0 && x.Item2 <= 1), true); R.AppendLine("      Ton-Programme: " + string.Join(", ", l.Select(x => x.Item1).Distinct())); } catch (Exception e) { Is("Ton-Programme lesbar", e.Message, "ok"); }
            string path; R.AppendLine("      Pad: " + Pad.Find(out path));
        }
        static void Pump(int ms = 60) { var f = new DispatcherFrame(); var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) }; t.Tick += (s, e) => { t.Stop(); f.Continue = false; }; t.Start(); Dispatcher.PushFrame(f); }
        static void Shot(Window w, string f) { Pump(); w.UpdateLayout(); var c = (FrameworkElement)w.Content; int W = (int)Math.Ceiling(c.ActualWidth + c.Margin.Left + c.Margin.Right), H = (int)Math.Ceiling(c.ActualHeight + c.Margin.Top + c.Margin.Bottom); var v = new DrawingVisual(); using (var d = v.RenderOpen()) { d.DrawRectangle(w.Background, null, new Rect(0, 0, W, H)); d.DrawRectangle(new VisualBrush(c) { Stretch = Stretch.None }, null, new Rect(c.Margin.Left, c.Margin.Top, c.ActualWidth, c.ActualHeight)); } var b = new RenderTargetBitmap(W, H, 96, 96, PixelFormats.Pbgra32); b.Render(v); var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(b)); using (var s = File.Create(f)) e.Save(s); }
        static void Ui(string dir)
        {
            App.Init(Config.Default()); string pth; App.PadState = Pad.Find(out pth); App.Cfg.PadReady = true;
            var w = new MainWindow { WindowStartupLocation = WindowStartupLocation.Manual, Left = -20000, Top = -20000, ShowActivated = false, ShowInTaskbar = false }; w.Show(); Pump(200);
            foreach (var lang in L.Codes)
            {
                App.Cfg.Lang = L.Cur = lang; App.Notify(); w.N0.IsChecked = true; w.Select("k1"); Shot(w, Path.Combine(dir, lang + "_1_belegung.png"));
                w.N1.IsChecked = true; Shot(w, Path.Combine(dir, lang + "_2_pad.png")); w.N2.IsChecked = true; Shot(w, Path.Combine(dir, lang + "_3_einstellungen.png")); w.N3.IsChecked = true; Shot(w, Path.Combine(dir, lang + "_4_hilfe.png"));
                Is("Platzhalter fehlen " + lang, Texts(w).Any(t => t.StartsWith("[")), false);
            }
            // Eigene Firmware: Seiten mit simulierter Verbindung
            Link.TestOn(0x1F); App.PadState = Pad.State.Own; App.Cfg.Profiles[1].Color = "#3BB3FF"; for (int k = 0; k < 5; k++) { var q = new byte[25600]; for (int z = 0; z < 12800; z++) { int v = (z % 160 / 5 + k * 6 & 31) << 11 | (z / 160 * 63 / 80) << 5 | (31 - k * 5); q[z * 2] = (byte)(v >> 8); q[z * 2 + 1] = (byte)v; } w.TestThumb(k, ImageDlg.From565(q), "Bild " + (k + 1)); }
            foreach (var lang in L.Codes)
            {
                App.Cfg.Lang = L.Cur = lang; App.Cfg.Dev.IdleMode = 2; App.Cfg.Dev.LedMode = 6; App.Notify(); w.ND.IsChecked = true; Shot(w, Path.Combine(dir, lang + "_5_display.png")); w.NL.IsChecked = true; Shot(w, Path.Combine(dir, lang + "_6_leds.png")); w.N1.IsChecked = true; Shot(w, Path.Combine(dir, lang + "_7_firmware.png")); w.N0.IsChecked = true; Shot(w, Path.Combine(dir, lang + "_8_belegung.png"));
                Is("Platzhalter fehlen (Firmware) " + lang, Texts(w).Any(t => t.StartsWith("[")), false);
                foreach (var u in new[] { true, false }) { var fd = new FlashDlg(u) { WindowStartupLocation = WindowStartupLocation.Manual, Left = -20000, Top = -20000, ShowActivated = false }; fd.Show(); Shot(fd, Path.Combine(dir, lang + "_9_flash" + (u ? "1" : "2") + ".png")); fd.Close(); }
            }
            App.Cfg.Lang = L.Cur = "de"; w.ND.IsChecked = true; for (int k = 0; k < 6; k++) { App.Cfg.Dev.IdleMode = k; App.Notify(); Pump(); } w.PD.ScrollToEnd(); Shot(w, Path.Combine(dir, "de_5b_display.png")); for (int k = 0; k < 7; k++) { App.Cfg.Dev.LedMode = k; App.Notify(); } App.Cfg.Dev.Colors[1] = "#1E50FF"; w.NL.IsChecked = true; App.Notify(); Shot(w, Path.Combine(dir, "de_6b_leds.png")); App.Cfg.Dev.ColorMode = 2; App.Notify(); Shot(w, Path.Combine(dir, "de_6c_leds.png"));
            var bm = new System.Windows.Media.Imaging.WriteableBitmap(300, 300, 96, 96, PixelFormats.Bgra32, null); var bpx = new byte[360000]; for (int z = 0; z < 90000; z++) { bpx[z * 4] = 0; bpx[z * 4 + 1] = 0; bpx[z * 4 + 2] = 255; bpx[z * 4 + 3] = 255; } bm.WritePixels(new Int32Rect(0, 0, 300, 300), bpx, 1200, 0);
            var idl = new ImageDlg(bm, "Test") { WindowStartupLocation = WindowStartupLocation.Manual, Left = -20000, Top = -20000, ShowActivated = false }; idl.Show(); var r1 = idl.Render(); Is("Bild ausfüllen: Ecke rot", (r1[0] & 0xF8) + "/" + r1.Length, "248/25600"); idl.Reset(false); var r2 = idl.Render(); Is("Bild ganz: Rand schwarz, Mitte rot", r2[0] + "/" + (r2[12880 - 160 * 0] & 0xF8), "0/248"); Shot(idl, Path.Combine(dir, "bild.png")); idl.Close();
            App.Cfg = Config.Default(); App.Cfg.PadReady = true; App.Notify(); w.N0.IsChecked = true;
            var demo = new Dictionary<string, string> { { "text", "Hallo Adem" }, { "open", "youtube.com" }, { "media", "play" }, { "appvol", "up|chrome" }, { "mouse", "zoomin" }, { "system", "lock" }, { "keys", "Ctrl+A; wait 80; Ctrl+C" }, { "none", "" } };
            int i = 0; foreach (var id in Pad.Ids) foreach (var g in id == "kl" || id == "kr" ? new[] { "short" } : new[] { "short", "double", "hold" }) foreach (var d in demo) { App.Cfg.Profiles[0].C(id).Set(g, new Act(d.Key, d.Value)); (g == "short" ? w.G0 : g == "double" ? w.G1 : w.G2).IsChecked = true; w.Select(id); if (id == "k2" && g == "short") Shot(w, Path.Combine(dir, "ed_" + d.Key + ".png")); i++; }
            Is("Editor: alle Element/Geste/Aktion-Kombis", i, (4 * 3 + 2) * 8);
            w.G0.IsChecked = true; App.Cfg.Profiles[0].C("k1").Set("short", new Act("text", "x")); w.Select("k1"); var ty = w.Ed.Children.OfType<ComboBox>().First(); ty.SelectedIndex = Array.IndexOf(MainWindow.Types, "fkey"); Pump(); Is("Liste: F-Taste wählen", App.Cfg.Profiles[0].C("k1").Short.Value, "F13");
            var fb = w.Ed.Children.OfType<ComboBox>().First(x => x.Name == "FBox"); Is("24 F-Tasten", fb.Items.Count, 24); fb.SelectedIndex = 23; Pump(); Is("F24 wählen", App.Cfg.Profiles[0].C("k1").Short.Value, "F24");
            var cb = w.Ed.Children.OfType<WrapPanel>().First().Children.OfType<CheckBox>().First(); cb.IsChecked = true; cb.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); Pump(); Is("Strg dazu", App.Cfg.Profiles[0].C("k1").Short.Value, "Ctrl+F24"); Shot(w, Path.Combine(dir, "ed_fkey.png"));
            foreach (var lang in new[] { "tr", "en" }) { App.Cfg.Lang = L.Cur = lang; App.Notify(); Pump(); Shot(w, Path.Combine(dir, "ed_fkey_" + lang + ".png")); } App.Cfg.Lang = L.Cur = "de"; App.Notify(); Pump();
            ty = w.Ed.Children.OfType<ComboBox>().First(); ty.SelectedIndex = 1; Pump(); Is("Zurück zu Tastenkombination", w.Ed.Children.OfType<ComboBox>().Any(x => x.Name == "FBox"), false);
            foreach (var on in new[] { true, false }) { App.Cfg.Dev.KnobAudio = App.Cfg.Dev.KnobMenu = on; Is("Knopf-Schalter im Pad " + on, App.Cfg.Dev.Bytes(App.Cfg)[27], on ? 0 : 3); foreach (var g in new[] { w.G1, w.G2 }) { g.IsChecked = true; w.Select("kp"); Pump(); Is("Knopf doppelt/halten " + on, w.Ed.Children.OfType<ComboBox>().Any(), !on); if (on) Shot(w, Path.Combine(dir, "ed_knopf_" + (g == w.G1 ? "menue" : "audio") + ".png")); w.Select("k1"); Is("Taste bleibt frei", w.Ed.Children.OfType<ComboBox>().Any(), true); } }
            App.Cfg.Dev.KnobAudio = true; Is("Nur Audio an", App.Cfg.Dev.Bytes(App.Cfg)[27], 2); w.G2.IsChecked = true; w.Select("kp"); var kb = w.Ed.Children.OfType<CheckBox>().First(); kb.IsChecked = false; kb.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); Pump(); Is("Schalter im Editor", App.Cfg.Dev.KnobAudio + "/" + w.Ed.Children.OfType<ComboBox>().Any(), "False/True");
            foreach (var x in new[] { "43 1 5 45", "43 0 5 40", "40 0 5 35", "40 1 10 50", "0 0 5 0", "98 1 5 100", "3 0 10 0", "50 1 1 51", "50 0 1 49", "100 1 1 100" }) { var q = x.Split(' ').Select(int.Parse).ToArray(); Is("Lautstärke-Raster " + x, Sound.NextStep(q[0], q[1] == 1, q[2]), q[3]); }
            foreach (var st in new[] { 1, 5, 10, 2 }) { var m = (StackPanel)((Border)w.StepMenu()).Child; m.Children.OfType<System.Windows.Controls.Primitives.UniformGrid>().First().Children.OfType<Button>().First(b => (string)b.Content == st + " %").RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); Pump(); Is("Schritt " + st, App.Cfg.Dev.VolStep + "/" + App.Cfg.Dev.Bytes(App.Cfg)[28], st + "/" + st); }
            foreach (var lang in new[] { "de", "tr", "en" }) { App.Cfg.Lang = L.Cur = lang; App.Notify(); var f = w.StepMenu(); var h = new Window { WindowStartupLocation = WindowStartupLocation.Manual, Left = -20000, Top = -20000, ShowActivated = false, SizeToContent = SizeToContent.WidthAndHeight, Background = Brushes.Black }; ((System.Windows.Controls.Primitives.Popup)f.Parent).Child = null; h.Content = f; h.Show(); Shot(h, Path.Combine(dir, "schritt_" + lang + ".png")); h.Content = null; h.Close(); } App.Cfg.Lang = L.Cur = "de"; App.Notify();
            Func<string, string> items = id => { w.Select(id); return string.Join("|", w.Ed.Children.OfType<ComboBox>().First().Items.Cast<string>()); };
            foreach (var g in new[] { w.G0, w.G1, w.G2 }) { g.IsChecked = true; Is("Knopf: gleiche Auswahl wie Taste 1", items("kp"), items("k1")); foreach (var t in MainWindow.Types) { w.Select("kp"); w.Ed.Children.OfType<ComboBox>().First().SelectedIndex = Array.IndexOf(MainWindow.Types, t); Pump(); var got = App.Cfg.Profiles[0].C("kp").Get(g == w.G0 ? "short" : g == w.G1 ? "double" : "hold"); Is("Knopf belegbar mit " + t, MainWindow.FKey(got) > 0 ? "fkey" : got.Type, t); } }
            Is("Kein Mikrofon in der Liste", items("kp").Contains("ikrofon"), false); w.G0.IsChecked = true; Pump();
            App.Cfg = Config.Default(); App.Cfg.PadReady = true; foreach (var lang in new[] { "tr", "en", "de" }) { App.Cfg.Lang = L.Cur = lang; App.Notify(); w.NK.IsChecked = true; Pump(); Is("Kürzel-Seite " + lang, w.Keys.Children.Count + "/" + Texts(w).Any(t => t.StartsWith("[")), "6/False"); w.PK.ScrollToTop(); Shot(w, Path.Combine(dir, lang + "_10_kuerzel.png")); w.PK.ScrollToEnd(); Shot(w, Path.Combine(dir, lang + "_11_kuerzel.png")); } w.N0.IsChecked = true; w.G0.IsChecked = true; w.Select("k1"); Shot(w, Path.Combine(dir, "app_belegung.png"));
            w.Prof.SelectedIndex = 1; Pump(); Is("Profil wählen", App.Effective, 1);
            w.SaveBtn.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); Pump(); Is("Speichern-Knopf reagiert", w.SaveSt.Text, L.T("save_wait"));
            w.LangBox.SelectedIndex = 1; Pump(); Is("Sprache umschalten", App.Cfg.Lang + "/" + w.N0.Content, "tr/Atamalar"); w.LangBox.SelectedIndex = 0; Pump();
            var wz = new SetupWizard { WindowStartupLocation = WindowStartupLocation.Manual, Left = -20000, Top = -20000, ShowActivated = false }; wz.Show(); Pump(); Shot(wz, Path.Combine(dir, "wizard_leer.png"));
            foreach (var id in Pad.Ids) { wz.Ev(id, true); if (id != "k1") wz.Ev(id, false); } Pump(1000); Is("Assistent: 6 + Halten", wz.Done, 7); Shot(wz, Path.Combine(dir, "wizard_fertig.png")); wz.Close();
            var os = new Osd { WindowStartupLocation = WindowStartupLocation.Manual, Left = -20000, Top = -20000 }; os.Pop("Kopieren"); Shot(os, Path.Combine(dir, "osd.png")); os.Close(); w.Close();
        }
        static IEnumerable<string> Texts(DependencyObject o) { for (int i = 0; i < VisualTreeHelper.GetChildrenCount(o); i++) { var c = VisualTreeHelper.GetChild(o, i); if (c is TextBlock t) yield return t.Text; foreach (var x in Texts(c)) yield return x; } }
    }
}
