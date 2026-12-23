using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace PadStudio
{
    /// <summary>--livetest Datei: echter Windows-Weg (Hook -> Geste -> Aktion) mit nachgestellten Pad-Signalen in einem eigenen Fenster.
    /// --padtest Datei: schreibt nur die Werksbelegung von Taste 1 (Strg+A) neu, um den USB-Weg zu prüfen.</summary>
    public static class LiveTest
    {
        static void Pump(int ms) { var f = new DispatcherFrame(); var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) }; t.Tick += (s, e) => { t.Stop(); f.Continue = false; }; t.Start(); Dispatcher.PushFrame(f); }
        static void Raw(int vk, bool up) { var i = Native.K(vk, up); i.k.extra = IntPtr.Zero; Native.SendInput(1, new[] { i }, Marshal.SizeOf(typeof(Native.INPUT))); }
        static void PadKey(string id, int ms) { int vk = Pad.TriggerVk + Array.IndexOf(Pad.Ids, id); Raw(0xA2, false); Raw(0xA4, false); Raw(vk, false); Pump(ms); Raw(vk, true); Raw(0xA4, true); Raw(0xA2, true); Pump(40); }
        public static void PadWrite(string file) { var e = Pad.Write(new[] { Pad.FactoryPackets()[0] }); File.WriteAllText(file, e ?? "OK geschrieben", Encoding.UTF8); Application.Current.Shutdown(); }
        public static void Start(string file)
        {
            var r = new StringBuilder(); int bad = 0; Config.Dir = Path.Combine(Path.GetTempPath(), "PadStudioLive");
            Action<string, object, object> Is = (n, g, w) => { bool ok = Equals(g + "", w + ""); if (!ok) bad++; r.AppendLine((ok ? "OK    " : "FEHLER ") + n + (ok ? "" : "  erhalten=[" + g + "] erwartet=[" + w + "]")); };
            try
            {
                var c = Config.Default(); var p = c.Profiles[0]; c.AutoSwitch = false; c.Osd = false; App.Init(c);
                p.C("k1").Short = new Act("text", "Grüße ğış €"); p.C("k1").Hold = new Act("text", "[halten]"); p.C("k1").Double = new Act("text", "[doppelt]");
                p.C("k2").Short = new Act("keys", "Ctrl+A; wait 50; Ctrl+C"); p.C("k2").Hold = new Act();
                p.C("k3").Short = new Act("keys", "End; Ctrl+V"); p.C("k3").Hold = new Act();
                p.C("kl").Short = new Act("text", "<"); p.C("kr").Short = new Act("text", ">"); p.C("kp").Short = new Act("keys", "Ctrl+A; Delete"); p.C("kp").Hold = new Act("system", "nextprofile");
                var box = new TextBox { FontSize = 18, Margin = new Thickness(12) }; var w = new Window { Title = "Pad Studio Test (schließt sich selbst)", Width = 520, Height = 120, Topmost = true, WindowStartupLocation = WindowStartupLocation.CenterScreen, Content = box, Background = (System.Windows.Media.Brush)Application.Current.Resources["Bg"] };
                w.Show(); w.Activate(); box.Focus(); Pump(400); var h = new System.Windows.Interop.WindowInteropHelper(w).Handle;
                Func<bool> front = () => Native.GetForegroundWindow() == h && box.IsKeyboardFocused;
                string clip = null; try { clip = Clipboard.ContainsText() ? Clipboard.GetText() : null; } catch { }
                bool keepClip = clip != null || !Safe(() => Clipboard.GetDataObject()?.GetFormats().Length > 0);
                if (!front()) { File.WriteAllText(file, "ABBRUCH: Testfenster nicht im Vordergrund"); Application.Current.Shutdown(); return; }
                App.Hook.Start(); Is("Hook aktiv", App.Hook.Active, true);
                Action<string, string, object> step = (n, id, want) => { }; Action guard = () => { if (!front()) throw new Exception("Fokus verloren"); };
                guard(); PadKey("k1", 60); Pump(450); Is("Kurz -> Text mit Umlauten", box.Text, "Grüße ğış €"); box.Clear();
                guard(); PadKey("k1", 650); Pump(200); Is("Halten -> Text", box.Text, "[halten]"); box.Clear();
                guard(); PadKey("k1", 50); PadKey("k1", 50); Pump(450); Is("Doppelt -> Text", box.Text, "[doppelt]"); box.Clear();
                guard(); for (int i = 0; i < 3; i++) PadKey("kl", 10); PadKey("kr", 10); Pump(200); Is("Drehen", box.Text, "<<<>");
                if (keepClip) { guard(); PadKey("k2", 60); Pump(300); PadKey("k3", 60); Pump(300); Is("Kopieren + Einfügen", box.Text, "<<<><<<>"); }
                guard(); PadKey("kp", 60); Pump(250); Is("Makro Alles löschen", box.Text, "");
                guard(); PadKey("kp", 700); Pump(200); Is("Halten -> nächstes Profil", App.Effective, 1); App.SetActive(0);
                Is("Strg/Alt hängen nicht", (Native.GetAsyncKeyState(0xA2) | Native.GetAsyncKeyState(0xA4)) & 0x8000, 0);
                var rec = new List<string>(); App.Hook.OnRecord = (m, vk) => rec.Add(KeySeq.Format(new[] { new KeyStep { Mods = m, Vk = vk } })); App.Hook.Recording = true;
                guard(); Raw(0xA2, false); Raw(0xA0, false); Raw(0x53, false); Raw(0x53, true); Raw(0xA0, true); Raw(0xA2, true); Raw(0x5B, false); Raw(0x5B, true); Raw(0x74, false); Raw(0x74, true); Pump(150); App.Hook.Recording = false;
                Is("Aufnahme", string.Join("; ", rec), "Ctrl+Shift+S; Win; F5"); Is("Aufnahme tippt nichts", box.Text, "");
                App.Hook.Stop(); guard(); PadKey("k1", 60); Pump(400); Is("Pausiert: keine Reaktion", box.Text, "");
                if (clip != null) try { Clipboard.SetText(clip); } catch { }
                w.Close();
            }
            catch (Exception e) { bad++; r.AppendLine("ABBRUCH " + e.Message); foreach (var k in new[] { 0xA2, 0xA4, 0xA0, 0x5B }) if ((Native.GetAsyncKeyState(k) & 0x8000) != 0) Raw(k, true); }
            finally { App.Hook?.Dispose(); }
            r.AppendLine(bad + " Fehler"); File.WriteAllText(file, r.ToString(), Encoding.UTF8); Application.Current.Shutdown();
        }
        static bool Safe(Func<bool> f) { try { return f(); } catch { return true; } }
    }
}
