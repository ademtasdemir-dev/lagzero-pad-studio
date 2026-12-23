using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using WF = System.Windows.Forms;

namespace PadStudio
{
    public partial class App : Application
    {
        public static Config Cfg; public static Hook Hook; public static Gestures Gest; public static Runner Acts; public static bool TestMode;
        public static bool UserPause, GameRunning; public static Pad.State PadState; public static int Effective;
        public static event Action Changed; public static event Action<string, bool> PadEvent;
        public static bool Wizard;
        static WF.NotifyIcon tray; static MainWindow win; static Osd osd; static Mutex mutex;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DispatcherUnhandledException += (s, x) => { Log.Write("Fehler: " + x.Exception); x.Handled = true; if (!TestMode) Dlg.Info(L.T("failed") + " " + x.Exception.Message); };
            if (e.Args.Length > 0 && e.Args[0] == "--selftest") { TestMode = true; SelfTest.Start(e.Args.Length > 1 ? e.Args[1] : null); return; }
            if (e.Args.Length > 1 && e.Args[0] == "--livetest") { TestMode = true; LiveTest.Start(e.Args[1]); return; }
            if (e.Args.Length > 1 && e.Args[0] == "--fwtest") { TestMode = true; FwTest.Start(e.Args[1]); return; }
            if (e.Args.Length > 2 && e.Args[0] == "--bilder") { TestMode = true; FwTest.Fill(e.Args); return; }
            if (e.Args.Length > 1 && e.Args[0] == "--padtest") { TestMode = true; LiveTest.PadWrite(e.Args[1]); return; }
            bool first; mutex = new Mutex(true, "LAGZERO.PadStudio", out first);
            var show = new EventWaitHandle(false, EventResetMode.AutoReset, "LAGZERO.PadStudio.Show");
            if (!first) { show.Set(); Shutdown(); return; }
            ThreadPool.RegisterWaitForSingleObject(show, (o, t) => Dispatcher.BeginInvoke((Action)ShowWin), null, -1, false);

            Init(Config.Load());
            tray = new WF.NotifyIcon { Icon = new System.Drawing.Icon(GetResourceStream(new Uri("app.ico", UriKind.Relative)).Stream, 32, 32), Text = "LAGZERO Pad Studio", Visible = true };
            tray.MouseClick += (s, x) => { if (x.Button == WF.MouseButtons.Left) ShowWin(); };
            BuildTray(); Changed += BuildTray;
            SystemEvents.PowerModeChanged += (s, x) => { if (x.Mode == PowerModes.Resume) Dispatcher.BeginInvoke((Action)Rehook); };
            var t1 = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) }; t1.Tick += (s, x) => AutoProfile(); t1.Start();
            var t2 = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) }; t2.Tick += (s, x) => Poll(); t2.Start(); Poll();
            Link.Changed += () => UI(LinkChanged); Link.VolumeStep = (u, n) => UI(() => Sound.StepMaster(u, n)); Link.HostAction = (p, c, g) => UI(() => FromPad(p, c, g)); Link.Raw = (id, d) => UI(() => PadEvent?.Invoke(id, d));
            Link.ProfileChanged = i => UI(() => { if (i >= Cfg.Profiles.Count) return; Effective = Cfg.Active = i; lastFore = Fore.Name(); Cfg.Save(); Changed?.Invoke(); });
            Link.LedChanged = (m, b) => UI(() => { Cfg.Dev.LedMode = m; Cfg.Dev.LedBright = b; Cfg.Save(); Changed?.Invoke(); }); Link.Start(); Live.Start(); Changed += MusicState;
            var t3 = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(120) }; int vol = -3; t3.Tick += (s, x) => { if (!Link.On || !Cfg.Dev.ShowVolume) { vol = -3; return; } int v = Sound.Master(); if (v == vol) return; bool first = vol == -3; vol = v; if (!first && v != -2) Link.Toast(v < 0 ? L.T("muted_all") : L.T("volume") + " " + v + " %", v < 0 ? 0 : v); }; t3.Start();
            if (!e.Args.Contains("--tray")) ShowWin(); else Slim(8);
        }
        public static void Init(Config c)
        {
            Cfg = c; L.Cur = c.Lang; Effective = c.Active;
            Acts = new Runner(); osd = new Osd();
            Acts.NextProfile = () => UI(() => Step(1)); Acts.PrevProfile = () => UI(() => Step(-1));
            Acts.Error = m => UI(() => osd.Pop(L.T("failed") + " " + m, true)); Audio.Info = m => { Link.Toast(m); UI(() => { if (!Link.On || Cfg.Osd) osd.Pop(m); }); };
            Gest = new Gestures { Lookup = id => Cfg.Profiles[Math.Min(Effective, Cfg.Profiles.Count - 1)].C(id), DoubleMs = () => Cfg.DoubleMs, HoldMs = () => Cfg.HoldMs, Fire = OnFire };
            Hook = new Hook { Swap = c.SwapKnob, OnPad = (id, d) => { if (d && !Cfg.PadReady && !TestMode) UI(() => { Cfg.PadReady = true; Cfg.Save(); Changed?.Invoke(); }); if (!Wizard) { if (d) Gest.Press(id); else Gest.Release(id); } PadEvent?.Invoke(id, d); } };
            UpdateHook();
        }
        static void OnFire(string id, string g, Act a)
        {
            if (a == null || a.Empty) return;
            Acts.Post(a);
            if (Cfg.Osd && a.Type != "appvol" && !(a.Type == "system" && (a.Value.EndsWith("profile") || a.Value == "screenshot")) && !(a.Type == "media" && a.Value.StartsWith("vol")))
                UI(() => osd.Pop(Describe(a), false, a));
        }
        public static void MusicState() { Sound.WantBars = Link.On && (Cfg.Dev.IdleMode == 5 || Cfg.Profiles[Math.Min(Effective, Cfg.Profiles.Count - 1)].Image == Link.Vis); Sound.Music(Link.On && (Cfg.Dev.LedMode == 6 || Sound.WantBars) && !Quitting); }
        static void LinkChanged()
        {
            Pad.State s; string p; s = Pad.Find(out p); PadState = Link.On ? Pad.State.Own : s; UpdateHook();
            if (Link.On) { if (!Cfg.FwSeen) { Cfg.FwSeen = true; Cfg.Save(); } Link.SetProfile(Effective); }
            Changed?.Invoke();
        }
        static void FromPad(int p, int c, int g)
        {
            if (UserPause || GameRunning || p >= Cfg.Profiles.Count || c > 5) return;
            var a = Cfg.Profiles[p].C(Pad.Ids[c]).Get(g == 1 ? "double" : g == 2 ? "hold" : "short"); OnFire(Pad.Ids[c], g == 1 ? "double" : g == 2 ? "hold" : "short", a);
        }
        public static void UI(Action a) { Current?.Dispatcher.BeginInvoke(a); }
        public static string Describe(Act a)
        {
            if (a == null || a.Empty) return "–";
            switch (a.Type)
            {
                case "keys": { var p = PadStudio.MainWindow.Presets.FirstOrDefault(x => x[1] == a.Value); return p != null ? L.T(p[0]) : KeySeq.Nice(a.Value); }
                case "text": { var t = a.Value.Replace("\r", "").Replace("\n", " ↵ "); return "„" + (t.Length > 26 ? t.Substring(0, 26) + "…" : t) + "“"; }
                case "open": { var v = a.Value.Trim().Trim('"').TrimEnd('\\', '/'); if (v.Contains("://")) return v.Substring(v.IndexOf("://") + 3); int i = v.LastIndexOf('\\'); v = i >= 0 ? v.Substring(i + 1) : v; foreach (var x in new[] { ".exe", ".lnk" }) if (v.EndsWith(x, StringComparison.OrdinalIgnoreCase)) v = v.Substring(0, v.Length - 4); return v; }
                case "appvol": { var p = a.Value.Split('|'); return (p.Length > 1 && p[1] != "" ? p[1] + ": " : "") + L.T("av_" + p[0]); }
                default: return L.T(a.Value);
            }
        }
        static void Step(int d) { int n = Cfg.Profiles.Count; Effective = Cfg.Active = (Effective + d + n) % n; Link.SetProfile(Effective); lastFore = Fore.Name(); Cfg.Save(); osd.Pop(L.T("profile") + ": " + Cfg.Profiles[Effective].Name); Changed?.Invoke(); }
        public static void SetActive(int i) { Cfg.Active = Effective = i; Link.SetProfile(i); lastFore = Fore.Name(); Cfg.Save(); Changed?.Invoke(); }
        static string lastFore = "";
        static void AutoProfile()
        {
            if (!Cfg.AutoSwitch) { if (Effective != Cfg.Active) { Effective = Cfg.Active; Changed?.Invoke(); } return; }
            var n = Fore.Name(); if (n == "" || n == lastFore || n == Process.GetCurrentProcess().ProcessName) return;
            lastFore = n; int i = Cfg.Profiles.FindIndex(p => p.Matches(n)); if (i < 0) i = Cfg.Active;
            if (i != Effective) { Effective = i; Link.SetProfile(i); if (Cfg.Osd) osd.Pop(L.T("profile") + ": " + Cfg.Profiles[i].Name); Changed?.Invoke(); }
        }
        public static void Poll()
        {
            string p; var s = Link.On ? Pad.State.Own : Pad.Find(out p); bool g = false;
            if (Cfg.GamePause) { var games = new HashSet<string>(Config.Split(Cfg.Games), StringComparer.OrdinalIgnoreCase); var all = Process.GetProcesses(); foreach (var x in all) { if (games.Contains(x.ProcessName)) g = true; x.Dispose(); } }
            if (s != PadState || g != GameRunning) { PadState = s; GameRunning = g; UpdateHook(); Changed?.Invoke(); }
        }
        public static void UpdateHook() { if (TestMode) return; if (UserPause || GameRunning || Link.On || PadState == Pad.State.Own) { Hook.Stop(); Gest.Reset(); } else Hook.Start(); }
        public static void Rehook() { Hook.Stop(); Gest.Reset(); UpdateHook(); }
        public static void TogglePause() { UserPause = !UserPause; UpdateHook(); Changed?.Invoke(); }
        public static void Notify() { Changed?.Invoke(); }

        static void BuildTray()
        {
            if (tray == null) return;
            var m = new WF.ContextMenuStrip(); m.Items.Add(L.T("tray_open"), null, (s, e) => ShowWin()); m.Items.Add(new WF.ToolStripSeparator());
            for (int i = 0; i < Cfg.Profiles.Count; i++) { int k = i; m.Items.Add(new WF.ToolStripMenuItem(Cfg.Profiles[i].Name, null, (s, e) => SetActive(k)) { Checked = i == Effective }); }
            m.Items.Add(new WF.ToolStripSeparator()); m.Items.Add(L.T(UserPause ? "btn_resume" : "btn_pause"), null, (s, e) => TogglePause()); m.Items.Add(L.T("tray_exit"), null, (s, e) => Quit());
            var old = tray.ContextMenuStrip; tray.ContextMenuStrip = m; if (old != null && !old.Visible) old.Dispose();
        }
        static void ShowWin() { if (win == null) { win = new MainWindow(); win.Closed += (s, e) => { win = null; Slim(4); }; } win.Show(); if (win.WindowState == WindowState.Minimized) win.WindowState = WindowState.Normal; win.Activate(); }
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool SetProcessWorkingSetSize(IntPtr p, IntPtr a, IntPtr b);
        /// <summary>Im Hintergrund: Fenster ist weg, Speicher an Windows zurückgeben.</summary>
        static void Slim(int sec) { var t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(sec) }; t.Tick += (s, e) => { t.Stop(); if (win != null) return; GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); using (var p = Process.GetCurrentProcess()) SetProcessWorkingSetSize(p.Handle, (IntPtr)(-1), (IntPtr)(-1)); }; t.Start(); }
        public static bool Quitting;
        public static void Quit()
        {
            if (Cfg.PadReady && PadState == Pad.State.Ready)
            {
                int r = Dlg.Ask(L.T("exit_q"), L.T("exit_yes"), L.T("exit_no"), L.T("cancel")); if (r < 0 || r == 2) return;
                if (r == 0) { var err = Pad.Write(Pad.FactoryPackets()); if (err != null) { Dlg.Info(err); return; } Cfg.PadReady = false; }
            }
            Quitting = true; Cfg.Save(); Sound.Music(false); Link.Stop(); Hook.Dispose(); tray.Visible = false; tray.Dispose(); Current.Shutdown();
        }
        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        public static bool AutoStart
        {
            get { using (var k = Registry.CurrentUser.OpenSubKey(RunKey)) return k != null && k.GetValue("LAGZERO Pad Studio") != null; }
            set { using (var k = Registry.CurrentUser.CreateSubKey(RunKey)) if (value) k.SetValue("LAGZERO Pad Studio", "\"" + System.Reflection.Assembly.GetExecutingAssembly().Location + "\" --tray"); else k.DeleteValue("LAGZERO Pad Studio", false); }
        }
    }

    // ---------- Einblendung ----------
    public class Osd : Window
    {
        readonly TextBlock t = new TextBlock { FontSize = 20, FontWeight = FontWeights.SemiBold, Foreground = Brushes.White, TextWrapping = TextWrapping.NoWrap, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 600, VerticalAlignment = VerticalAlignment.Center }; readonly ContentControl ic = new ContentControl { Focusable = false };
        readonly DispatcherTimer d = new DispatcherTimer();
        public Osd()
        {
            WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent; Topmost = true; ShowInTaskbar = false; ShowActivated = false; Focusable = false; IsHitTestVisible = false; SizeToContent = SizeToContent.WidthAndHeight; FontFamily = new FontFamily("Segoe UI");
            Content = new Border { Background = new SolidColorBrush(Color.FromArgb(235, 21, 23, 29)), BorderBrush = (Brush)Application.Current.Resources["Red"], BorderThickness = new Thickness(0, 0, 0, 3), CornerRadius = new CornerRadius(12), Padding = new Thickness(18, 12, 26, 12), Child = new StackPanel { Orientation = Orientation.Horizontal, Children = { ic, t } } };
            SourceInitialized += (s, e) => { var h = new WindowInteropHelper(this).Handle; Native.SetWindowLong(h, -20, Native.GetWindowLong(h, -20) | 0x08000000 | 0x20 | 0x80); };
            d.Tick += (s, e) => { d.Stop(); Hide(); };
        }
        public void Pop(string s, bool slow = false, Act a0 = null)
        {
            if (App.TestMode && Left > -10000) return;
            t.Text = s; ic.Content = a0 == null ? null : MainWindow.Tile(MainWindow.IconOf(a0), MainWindow.ColOf(a0.Type), "", 46); ic.Margin = new Thickness(a0 == null ? 8 : 0, 0, a0 == null ? 0 : 14, 0); if (!IsVisible) Show(); UpdateLayout();
            var a = SystemParameters.WorkArea; if (!App.TestMode) { Left = a.Left + (a.Width - ActualWidth) / 2; Top = a.Bottom - ActualHeight - 70; }
            d.Stop(); d.Interval = TimeSpan.FromMilliseconds(slow ? 4000 : 1100); d.Start();
        }
    }

    // ---------- Dialoge ----------
    public class Dlg : Window
    {
        int res = -1; TextBox box;
        Dlg(string text, string input, string[] btns)
        {
            Title = "LAGZERO Pad Studio"; Background = (Brush)Application.Current.Resources["Panel"]; Width = 500; SizeToContent = SizeToContent.Height; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; FontFamily = new FontFamily("Segoe UI"); UseLayoutRounding = true;
            var o = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault(w => w.IsVisible); if (o != null) { Owner = o; WindowStartupLocation = WindowStartupLocation.CenterOwner; } else { WindowStartupLocation = WindowStartupLocation.CenterScreen; Topmost = true; }
            var p = new StackPanel { Margin = new Thickness(24) }; p.Children.Add(new TextBlock { Text = text, FontSize = 15, LineHeight = 23 });
            if (input != null) { box = new TextBox { Text = input, Margin = new Thickness(0, 12, 0, 0) }; p.Children.Add(box); Loaded += (s, e) => { box.Focus(); box.SelectAll(); }; }
            var b = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 22, 0, 0) };
            for (int i = 0; i < btns.Length; i++) { int k = i; var x = new Button { Content = btns[i], Margin = new Thickness(8, 0, 0, 0), MinWidth = 90, IsDefault = i == 0, IsCancel = i == btns.Length - 1 }; if (i == 0) x.Style = (Style)Application.Current.Resources["Prim"]; x.Click += (s, e) => { res = k; Close(); }; b.Children.Add(x); }
            p.Children.Add(b); Content = p;
        }
        public static int Ask(string text, params string[] btns) { var d = new Dlg(text, null, btns); d.ShowDialog(); return d.res; }
        public static void Info(string text) { Ask(text, L.T("ok")); }
        public static string Input(string text, string val) { var d = new Dlg(text, val, new[] { L.T("ok"), L.T("cancel") }); d.ShowDialog(); return d.res == 0 && d.box.Text.Trim() != "" ? d.box.Text.Trim() : null; }
    }

    // ---------- Einrichten mit Live-Prüfung ----------
    public class SetupWizard : Window
    {
        readonly Dictionary<string, TextBlock> rows = new Dictionary<string, TextBlock>(); readonly HashSet<string> ok = new HashSet<string>();
        readonly TextBlock end = new TextBlock { FontSize = 15, Margin = new Thickness(0, 14, 0, 0) }; readonly Button go; DispatcherTimer hold;
        public SetupWizard()
        {
            Title = "LAGZERO Pad Studio"; Background = (Brush)Application.Current.Resources["Panel"]; Width = 540; SizeToContent = SizeToContent.Height; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; FontFamily = new FontFamily("Segoe UI"); UseLayoutRounding = true; WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var p = new StackPanel { Margin = new Thickness(26) }; p.Children.Add(new TextBlock { Text = L.T("pad_setup"), Style = (Style)Application.Current.Resources["H"], FontSize = 22 });
            p.Children.Add(new TextBlock { Text = L.T("wiz_1"), Margin = new Thickness(0, 6, 0, 12), FontSize = 15 });
            foreach (var id in Pad.Ids.Concat(new[] { "hold" })) { var t = new TextBlock { FontSize = 16, Margin = new Thickness(4, 4, 0, 4) }; rows[id] = t; p.Children.Add(t); Draw(id); }
            p.Children.Add(end); end.Text = L.T("wiz_none"); end.Foreground = (Brush)Application.Current.Resources["Dim"]; end.FontSize = 13;
            var b = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 20, 0, 0) };
            go = new Button { Content = L.T("wiz_later"), Style = (Style)Application.Current.Resources["Prim"], MinWidth = 110 }; go.Click += (s, e) => { App.Cfg.PadReady = ok.Count > 0; App.Cfg.Save(); Close(); };
            var back = new Button { Content = L.T("pad_factory"), Margin = new Thickness(0, 0, 8, 0) }; back.Click += (s, e) => { var err = Pad.Write(Pad.FactoryPackets()); if (err != null) { Dlg.Info(err); return; } App.Cfg.PadReady = false; App.Cfg.Save(); Close(); };
            b.Children.Add(back); b.Children.Add(go); p.Children.Add(b); Content = p;
            Loaded += (s, e) => { App.Wizard = true; App.PadEvent += Ev; }; Closed += (s, e) => { App.Wizard = false; App.PadEvent -= Ev; hold?.Stop(); App.Notify(); };
        }
        void Draw(string id) { bool k = ok.Contains(id); rows[id].Text = (k ? "✔   " : "○   ") + (id == "hold" ? L.T("wiz_hold") : L.T(id)); rows[id].Foreground = (Brush)Application.Current.Resources[k ? "Green" : "Fg"]; }
        public void Ev(string id, bool down)
        {
            if (down) Tick(id);
            if (id == "k1") { hold?.Stop(); if (down) { hold = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(800) }; hold.Tick += (s, e) => { hold.Stop(); Tick("hold"); }; hold.Start(); } }
        }
        void Tick(string id) { ok.Add(id); Draw(id); if (ok.Count == rows.Count) { end.Text = L.T("wiz_ok"); end.Foreground = (Brush)Application.Current.Resources["Green"]; end.FontSize = 15; } }
        public int Done { get { return ok.Count; } }
    }
}
