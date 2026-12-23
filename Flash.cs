using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PadStudio
{
    /// <summary>Spielt die LAGZERO-Pad-Firmware auf: Update ohne Werkzeug, erstes Mal mit Brücke an „P1 Down“.</summary>
    public class FlashDlg : Window
    {
        readonly TextBlock st = new TextBlock { FontSize = 16, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 16, 0, 0) }; readonly ProgressBar bar = new ProgressBar { Height = 8, IsIndeterminate = true, Visibility = Visibility.Collapsed, Margin = new Thickness(0, 12, 0, 0), Foreground = Res("Red"), Background = Res("Panel2"), BorderThickness = new Thickness(0) };
        readonly Button go, close, drv; volatile bool stop, critical; readonly bool own;
        static Brush Res(string k) { return (Brush)Application.Current.Resources[k]; }
        public FlashDlg(bool update)
        {
            own = update; Title = "LAGZERO Pad Studio"; Background = Res("Panel"); Width = 620; SizeToContent = SizeToContent.Height; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; FontFamily = new FontFamily("Segoe UI"); UseLayoutRounding = true; WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var p = new StackPanel { Margin = new Thickness(26) }; p.Children.Add(new TextBlock { Text = L.T(own ? "fw_update" : "fw_install"), Style = (Style)Application.Current.Resources["H"], FontSize = 22 });
            go = new Button { Content = L.T("fw_start"), Style = (Style)Application.Current.Resources["Prim"], MinWidth = 130, Margin = new Thickness(8, 0, 0, 0) }; close = new Button { Content = L.T("cancel"), MinWidth = 100, IsCancel = true }; drv = new Button { Content = L.T("fw_driver"), Visibility = Visibility.Collapsed, Margin = new Thickness(0, 0, 8, 0) };
            if (own) p.Children.Add(new TextBlock { Text = L.T("fw_update_d"), FontSize = 15, Margin = new Thickness(0, 8, 0, 0) });
            else
            {
                p.Children.Add(new TextBlock { Text = L.T("fw_board"), FontSize = 14, Margin = new Thickness(0, 8, 0, 10) });
                p.Children.Add(new Border { CornerRadius = new CornerRadius(8), ClipToBounds = true, Child = new Image { Source = new BitmapImage(new Uri("pack://application:,,,/pins.png")), Height = 250 } });
                p.Children.Add(new TextBlock { Text = L.T("fw_steps"), FontSize = 14, LineHeight = 22, Margin = new Thickness(0, 10, 0, 8) });
                var a = new CheckBox { Content = L.T("fw_c1") }; var b = new CheckBox { Content = L.T("fw_c2") }; go.IsEnabled = false; RoutedEventHandler h = (s, e) => go.IsEnabled = a.IsChecked == true && b.IsChecked == true; a.Click += h; b.Click += h; p.Children.Add(a); p.Children.Add(b);
            }
            p.Children.Add(st); p.Children.Add(bar); st.Visibility = Visibility.Collapsed;
            var w = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 20, 0, 0) }; w.Children.Add(drv); w.Children.Add(close); w.Children.Add(go); p.Children.Add(w); Content = p;
            drv.Click += (s, e) => Process.Start("https://www.wch-ic.com/downloads/CH372DRV_EXE.html"); close.Click += (s, e) => Close(); go.Click += async (s, e) => { go.IsEnabled = false; await Task.Run((Action)Work); };
            Closing += (s, e) => { if (critical) { e.Cancel = true; return; } stop = true; };
        }
        void Say(string t, string col = "Fg", bool busy = true) { Dispatcher.Invoke(() => { st.Visibility = Visibility.Visible; st.Text = t; st.Foreground = Res(col); bar.Visibility = busy ? Visibility.Visible : Visibility.Collapsed; close.IsEnabled = !critical; }); }
        public static string Dir { get { var d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LAGZERO Pad Studio", "Firmware"); Directory.CreateDirectory(d); return d; } }
        public static string Extract(string n) { var f = Path.Combine(Dir, n); using (var s = Application.GetResourceStream(new Uri("fw/" + n, UriKind.Relative)).Stream) using (var m = new MemoryStream()) { s.CopyTo(m); var b = m.ToArray(); if (!File.Exists(f) || new FileInfo(f).Length != b.Length || Link.Crc(File.ReadAllBytes(f)) != Link.Crc(b)) File.WriteAllBytes(f, b); } return f; }
        public static bool Isp(string args, out string text, int ms = 90000)
        {
            var i = new ProcessStartInfo(Extract("wchisp.exe"), args) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
            using (var p = Process.Start(i)) { var o = p.StandardOutput.ReadToEndAsync(); var e = p.StandardError.ReadToEndAsync(); if (!p.WaitForExit(ms)) { p.Kill(); text = "Zeit abgelaufen"; return false; } text = Regex.Replace(o.Result + e.Result, "\x1b\\[[0-9;]*m", ""); return p.ExitCode == 0; }
        }
        void Work()
        {
            string t = "", path; bool ok = false; Link.Busy = true;
            try
            {
                if (own) { critical = true; Say(L.T("fw_enter")); Link.Bootloader(); } else Say(L.T("fw_wait"), "Amber");
                var end = DateTime.UtcNow.AddMinutes(own ? 1 : 15); int seen = 0;
                while (!stop && DateTime.UtcNow < end) { if (Isp("info", out t, 15000)) { ok = true; break; } if (IspPresent()) { if (++seen == 8) { critical = false; Say(L.T("fw_nodriver"), "Amber"); Dispatcher.Invoke(() => drv.Visibility = Visibility.Visible); } } else seen = 0; Thread.Sleep(400); }
                if (stop) return; if (!ok) { critical = false; Say(L.T("fw_nochip"), "RedHi", false); return; }
                if (!t.Contains("CH582[0x8216]")) { critical = false; Say(L.T("fw_wrongchip"), "RedHi", false); return; }
                critical = true; Say(L.T("fw_write"), "Amber"); string x; if (!own) Isp("eeprom dump \"" + Path.Combine(Dir, "original-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".bin") + "\"", out x, 20000);
                ok = false; for (int i = 0; i < 3 && !ok; i++) { ok = Isp("flash \"" + Extract(own ? "lagzero-pad.bin" : "lagzero-pad-komplett.bin") + "\"", out t); Log.Write("Firmware: " + (ok ? "ok" : t)); if (!ok) Thread.Sleep(1000); }
                critical = false; if (!ok) { Say(L.T("fw_fail"), "RedHi", false); Dispatcher.Invoke(() => { go.IsEnabled = true; }); return; }
                Say(L.T("fw_restart")); Link.Busy = false; end = DateTime.UtcNow.AddSeconds(20); while (DateTime.UtcNow < end && !Link.On) Thread.Sleep(200);
                Say(L.T(Link.On || Pad.Find(out path) == Pad.State.Own ? "fw_done" : "fw_replug"), "Green", false); Dispatcher.Invoke(() => { close.Content = L.T("ok"); close.IsEnabled = true; });
            }
            catch (Exception e) { critical = false; Log.Write("Firmware: " + e); Say(L.T("failed") + " " + e.Message, "RedHi", false); }
            finally { critical = false; Link.Busy = false; }
        }
        [DllImport("setupapi.dll", CharSet = CharSet.Unicode)] static extern IntPtr SetupDiGetClassDevs(IntPtr g, string e, IntPtr w, int f);
        [StructLayout(LayoutKind.Sequential)] struct DD { public int cb; public Guid g; public int inst; public IntPtr r; }
        [DllImport("setupapi.dll")] static extern bool SetupDiEnumDeviceInfo(IntPtr s, int i, ref DD d);
        [DllImport("setupapi.dll", CharSet = CharSet.Unicode)] static extern bool SetupDiGetDeviceInstanceId(IntPtr s, ref DD d, StringBuilder b, int n, out int r);
        [DllImport("setupapi.dll")] static extern bool SetupDiDestroyDeviceInfoList(IntPtr s);
        public static bool IspPresent()
        {
            var s = SetupDiGetClassDevs(IntPtr.Zero, "USB", IntPtr.Zero, 6); if (s == new IntPtr(-1)) return false;
            try { var d = new DD { cb = Marshal.SizeOf(typeof(DD)) }; for (int i = 0; SetupDiEnumDeviceInfo(s, i, ref d); i++) { int r; var b = new StringBuilder(260); if (SetupDiGetDeviceInstanceId(s, ref d, b, 260, out r) && Regex.IsMatch(b.ToString(), "VID_(4348|1A86)&PID_55E0", RegexOptions.IgnoreCase)) return true; } return false; } finally { SetupDiDestroyDeviceInfoList(s); }
        }
    }
}
