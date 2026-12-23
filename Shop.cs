using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PadStudio
{
    /// <summary>Seite „Hardware“: eigene Geräte, Kaufhilfe, Pad-Erkennung, Stream-Deck-Ratgeber, Tastaturen, Gesamtliste.</summary>
    public partial class MainWindow
    {
        internal const string PriceDate = "2026-12-23";
        internal static readonly string[] HwTabs = { "hw_mine", "hw_buy", "hw_which", "hw_sd", "hw_kb", "hw_all" }; static readonly string[] HwIcons = { "usb", "shopping-cart", "circle-help", "grid-3x3", "keyboard", "list-checks" };
        internal int HwTab, SdPlan, SdTile = -1;
        static string Day() { var d = DateTime.ParseExact(PriceDate, "yyyy-MM-dd", CultureInfo.InvariantCulture); return L.Cur == "en" ? d.ToString("d MMM yyyy", CultureInfo.GetCultureInfo("en-GB")) : d.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture); }
        /// <summary>„69.99+ USD“ wird je nach Sprache zu „ab 69,99 $“ oder „from $69.99“.</summary>
        internal static string Money(string s)
        {
            var m = Regex.Match(s ?? "", @"^([\d.]+)(\+?) (\w+)$"); if (!m.Success) return ""; var sym = m.Groups[3].Value == "EUR" ? "€" : m.Groups[3].Value == "GBP" ? "£" : "$";
            var n = L.Cur == "en" ? sym + m.Groups[1].Value : m.Groups[1].Value.Replace('.', ',') + " " + sym; return m.Groups[2].Value == "+" ? string.Format(L.T("pr_from"), n) : n;
        }
        /// <summary>Eigene Zeichnung des Geräts aus seiner Ausstattung, zum Beispiel „6d 3k 3r“.</summary>
        internal static FrameworkElement Mini(string spec, double w, double h)
        {
            var c = new Canvas { Width = 200, Height = 130 }; var p = (spec ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); Func<string, int> num = k => { foreach (var x in p) { var m = Regex.Match(x, "^(\\d+)[\\dd/]*?" + k + "$"); if (m.Success) return int.Parse(m.Groups[1].Value); } return p.Contains(k) ? 1 : 0; };
            Func<double, double, double, double, double, Brush, Rectangle> box = (x, y, a, b, r, f) => { var e = new Rectangle { Width = a, Height = b, RadiusX = r, RadiusY = r, Fill = f }; Canvas.SetLeft(e, x); Canvas.SetTop(e, y); c.Children.Add(e); return e; };
            Action<double, double, double> knob = (x, y, r) => { foreach (var t in new[] { 1.0, .74 }) { var e = new Ellipse { Width = 2 * r * t, Height = 2 * r * t, Fill = t == 1 ? Face(Color.FromRgb(0x3A, 0x40, 0x4C), Color.FromRgb(0x1A, 0x1D, 0x23)) : Face(Color.FromRgb(0x8A, 0x92, 0xA0), Color.FromRgb(0x44, 0x4A, 0x56)) }; Canvas.SetLeft(e, x - r * t); Canvas.SetTop(e, y - r * t); c.Children.Add(e); } box(x - 1, y - r * .66, 2, r * .34, 1, Brushes.White); };
            var hues = new[] { "#FF4D5E", "#FFB547", "#3DDC97", "#4FA8FF", "#B07CFF", "#4FD6E0" }; int d = num("d"), k0 = num("k"), kn = num("r"), pe = num("p"); bool tb = p.Contains("t"), kb = p.Contains("kb") || p.Contains("num");
            if (p.Contains("app")) { box(68, 8, 64, 114, 10, TileBg); for (int i = 0; i < 6; i++) box(75 + i % 2 * 27, 20 + i / 2 * 29, 23, 23, 5, new SolidColorBrush(Col(hues[i]))); }
            else if (pe > 0) { double g = 160.0 / Math.Max(pe, 2); double x0 = 100 - g * pe / 2; box(x0 - 6, 22, g * pe + 12, 88, 10, TileBg); for (int i = 0; i < pe; i++) { box(x0 + i * g + 3, 30, g - 6, 70, 6, new SolidColorBrush(Col("#3A404C"))); for (int j = 0; j < 4; j++) box(x0 + i * g + 12, 41 + j * 13, g - 24, 4, 2, new SolidColorBrush(Col("#1B1E24"))); } }
            else if (kb)
            {
                bool nb = p.Contains("num"); int cols = nb ? 4 : 14; double z = nb ? 19 : 10.6, gx = nb ? 4 : 2.4, W = cols * (z + gx), x0 = 100 - W / 2, y0 = nb ? 8 : 26; box(x0 - 7, y0 - 6, W + 12, 5 * (z + gx) + 12, 8, TileBg);
                for (int j = 0; j < 5; j++) for (int i = 0; i < cols; i++) { if (kn > 0 && j == 0 && i == cols - 1) continue; bool lcd = d > 0 && j == 0 && i >= cols - d - (kn > 0 ? 1 : 0); box(x0 + i * (z + gx), y0 + j * (z + gx), z, z, 2.5, lcd ? (Brush)new SolidColorBrush(Col(hues[i % 6])) : new SolidColorBrush(Col("#464D5A"))); }
                if (kn > 0) knob(x0 + (cols - 1) * (z + gx) + z / 2, y0 + z / 2, z * .56);
            }
            else if (d + k0 + kn == 0) { box(30, 25, 140, 80, 12, TileBg); box(44, 38, 112, 54, 5, new SolidColorBrush(Col("#12305A"))); box(52, 46, 46, 6, 3, new SolidColorBrush(Col("#4FA8FF"))); box(52, 60, 80, 4, 2, Brushes.White).Opacity = .6; box(52, 72, 64, 4, 2, Brushes.White).Opacity = .4; }
            else if (d == 0 && k0 == 0) { box(48, 10, 104, 110, 20, TileBg); if (kn == 1) knob(100, 65, 42); else for (int i = 0; i < kn; i++) knob(100 - (kn - 1) * 14 + i * 28, 65, 12); }
            else
            {
                int n = d > 0 ? d : k0, cols = n > 20 ? 8 : n > 8 ? (n == 12 || n == 16 ? 4 : n == 9 ? 3 : 5) : n > 5 ? (n == 8 ? 4 : 3) : n; if (n == 36) cols = 9; if (n == 14 || n == 18) cols = n == 14 ? 5 : 6; int rows = (n + cols - 1) / cols; bool side = d == 0 && kn > 0; int extra = d > 0 && (kn > 0 || k0 > 0) ? 1 : 0; double foot = extra * 26 + (tb && d > 0 ? 11 : 0), sw = side || tb && d == 0 ? 42 : 0;
                double z = Math.Min((176 - sw) / cols, (112 - foot) / rows), W = z * cols + sw, H = z * rows + foot, x0 = 100 - W / 2, y0 = 65 - H / 2; box(x0 - 8, y0 - 8, W + 16, H + 16, 10, TileBg).Stroke = new SolidColorBrush(Col("#4A5160"));
                for (int i = 0; i < n; i++) { var q = box(x0 + i % cols * z + z * .07, y0 + i / cols * z + z * .07, z * .86, z * .86, z * .16, d > 0 ? (Brush)new SolidColorBrush(Col(hues[(i * 5 + i / cols) % 6])) : Face(Color.FromRgb(0x5A, 0x62, 0x70), Color.FromRgb(0x35, 0x3A, 0x45))); if (d > 0) box(x0 + i % cols * z + z * .36, y0 + i / cols * z + z * .36, z * .28, z * .28, z * .06, Brushes.White).Opacity = .85; }
                double yy = y0 + z * rows + 3; if (tb && d > 0) { box(x0 + 3, yy, W - 6, 7, 3, new SolidColorBrush(Col("#4FA8FF"))); yy += 11; }
                if (extra > 0) { int m = kn + (kn > 0 && k0 <= 3 ? k0 : 0); if (kn == 0) m = k0; for (int i = 0; i < m; i++) { double x = x0 + W * (i + .5) / m; if (i < k0 && m > kn) box(x - 6, yy + 5, 12, 12, 3, new SolidColorBrush(Col("#5A6270"))); else knob(x, yy + 11, 10); } }
                if (side) { double dy = tb ? 0 : 0; double r = Math.Min(15, H / kn / 2 - 1.5); for (int i = 0; i < kn; i++) knob(x0 + W - 19, y0 + dy + H * (tb ? .28 : (i + .5) / kn), tb ? Math.Min(r, 12) : r); if (tb) box(x0 + W - 37, y0 + H * .58, 36, H * .38, 3, new SolidColorBrush(Col("#2F8DFF"))); }
            }
            return new Viewbox { Width = w, Height = h, Child = c, IsHitTestVisible = false };
        }

        // ---------- Seite ----------
        void DevPage()
        {
            if (PG.Visibility != Visibility.Visible) { Devs.Children.Clear(); return; }
            var find = DevFind == null ? "" : DevFind.Text; Devs.Children.Clear(); var ids = TestIds ?? UsbIds();
            var tabs = new WrapPanel { Margin = new Thickness(0, 0, 0, 14) };
            for (int i = 0; i < HwTabs.Length; i++) { int k = i; var col = B("Fg"); var b = new Button { Content = new StackPanel { Orientation = Orientation.Horizontal, Children = { IconEl(HwIcons[i], 17, col), new TextBlock { Text = L.T(HwTabs[i]), Margin = new Thickness(9, 0, 0, 0) } } }, Margin = new Thickness(0, 0, 8, 8), Padding = new Thickness(14, 9, 16, 9) }; if (i == HwTab) b.Style = St("Prim"); b.Click += (s, e) => { HwTab = k; DevPage(); PG.ScrollToTop(); }; tabs.Children.Add(b); }
            Devs.Children.Add(tabs); if (HwTab == 0) Mine(ids); else if (HwTab == 1) Buy(); else if (HwTab == 2) Which(ids); else if (HwTab == 3) Guide(ids); else if (HwTab == 4) Boards(); else AllDevs(ids, find);
        }
        TextBlock Txt2(string t, double size = 14, bool dim = false) { return new TextBlock { Text = t, FontSize = size, LineHeight = size * 1.55, Foreground = B(dim ? "Dim" : "Fg") }; }
        Button LinkBtn(string text, string url, bool prim = false) { var b = new Button { Content = text, ToolTip = url, Margin = new Thickness(0, 0, 8, 8), Padding = new Thickness(12, 7, 12, 7), FontSize = 13.5 }; if (prim) b.Style = St("Prim"); b.Click += (s, e) => Open(url); return b; }
        static FrameworkElement At(FrameworkElement e, double l, double t, double r, double b) { e.Margin = new Thickness(l, t, r, b); return e; }
        /// <summary>Karten gleichmäßig auf Spalten verteilt.</summary>
        static Grid Tiles(int cols, IEnumerable<FrameworkElement> items) { var g = new Grid { Margin = new Thickness(-6, 0, -6, 6) }; for (int i = 0; i < cols; i++) g.ColumnDefinitions.Add(new ColumnDefinition()); int n = 0; foreach (var x in items) { if (n % cols == 0) g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); Grid.SetRow(x, n / cols); Grid.SetColumn(x, n % cols); x.Margin = new Thickness(6); g.Children.Add(x); n++; } return g; }
        Border Box(FrameworkElement c, double pad = 16) { return new Border { Style = St("Card"), Padding = new Thickness(pad), Child = c }; }

        void Mine(List<string> ids)
        {
            var now = new StackPanel(); now.Children.Add(DevLine("SmartKeyBoard_X3_LCD", L.T("dv_n1"), "", "", Link.On, true, "ok", "3k 1r t"));
            now.Children.Add(DevLine("CH57x-Pads", L.T("dv_n2"), "", "", ids.Any(i => i.StartsWith("514C:") || i.StartsWith("1189:88") && i != "1189:8890"), false, "part", "12k 2r"));
            foreach (var d in DevAll.Where(d => Has(d.Ids, ids))) now.Children.Add(DevLine(d.Group.Contains(",") ? d.Name : d.Group + " " + d.Name, DevSpec(d.Spec), "", "", true, false, d.State, d.Spec));
            Devs.Children.Add(Card(Head("dv_title"), Sub("dv_d"), now));
            if (ids.Any(i => i.StartsWith("0FD9:"))) { var go = Btn("sd_go", () => { HwTab = 3; DevPage(); PG.ScrollToTop(); }, true); go.HorizontalAlignment = HorizontalAlignment.Left; Devs.Children.Add(Card(Head("sd_found"), Sub("sd_found_d"), go)); }
            var ask = Btn("dv_ask", () => Open("https://github.com/ademtasdemir-dev/lagzero-pad-studio/issues")); ask.HorizontalAlignment = HorizontalAlignment.Left; Devs.Children.Add(Card(Head("dv_more"), Sub("dv_more_d"), ask));
        }

        // ---------- Kaufhilfe ----------
        internal class BuyRow { public string Spec, Chip, Ebay, Sikai, Page, De, En; }
        internal static readonly List<BuyRow> BuyAll = Lines("kauf.txt").Where(x => !x.StartsWith("#")).Select(x => x.Split('|').Select(y => y.Trim()).ToArray()).Select(t => new BuyRow { Spec = t[0], Chip = t[1], Ebay = t[2], Sikai = t[3], Page = t[4], De = t[5], En = t[6] }).ToList();
        static List<string> Lines(string f) { using (var s = new StreamReader(Application.GetResourceStream(new Uri("pack://application:,,,/" + f)).Stream, System.Text.Encoding.UTF8)) return s.ReadToEnd().Split('\n').Select(x => x.Trim()).Where(x => x != "").ToList(); }
        static string Q(string s) { return Uri.EscapeDataString(s).Replace("%20", "+"); }
        FrameworkElement Price(string label, string money) { var d = new DockPanel { Margin = new Thickness(0, 3, 0, 0) }; var v = new TextBlock { Text = Money(money), FontWeight = FontWeights.SemiBold, Foreground = B("Green") }; DockPanel.SetDock(v, Dock.Right); d.Children.Add(v); d.Children.Add(new TextBlock { Text = label, Style = St("D") }); return d; }
        FrameworkElement BuyCard(BuyRow r, string tag)
        {
            var p = new StackPanel(); if (tag != null) p.Children.Add(new Border { Background = B("Red"), CornerRadius = new CornerRadius(6), Padding = new Thickness(9, 3, 9, 4), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 6), Child = new TextBlock { Text = L.T(tag), FontSize = 12.5, FontWeight = FontWeights.SemiBold } });
            p.Children.Add(Mini(r.Spec, 190, 118)); p.Children.Add(new TextBlock { Text = DevSpec(r.Spec.Replace(" t", " lcd")), FontSize = 15.5, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 8, 0, 2) }); p.Children.Add(new TextBlock { Text = L.T("by_" + r.Chip), Style = St("D") });
            if (r.Ebay != "") p.Children.Add(Price(L.T("by_ebay"), r.Ebay)); if (r.Sikai != "") p.Children.Add(Price(L.T("by_sikai"), r.Sikai)); if (r.Ebay + r.Sikai == "") p.Children.Add(new TextBlock { Text = L.T("by_noprice"), Style = St("D"), Margin = new Thickness(0, 3, 0, 0) });
            var de = L.Cur == "de"; var w = new WrapPanel { Margin = new Thickness(0, 11, 0, -8) }; w.Children.Add(LinkBtn("eBay", (de ? "https://www.ebay.de/sch/i.html?_nkw=" : "https://www.ebay.com/sch/i.html?_nkw=") + Q(de ? r.De : r.En) + "&LH_BIN=1&_sop=15")); w.Children.Add(LinkBtn("Amazon", "https://www.amazon." + (de ? "de" : L.Cur == "tr" ? "com.tr" : "com") + "/s?k=" + Q(de ? r.De : r.En))); w.Children.Add(LinkBtn("AliExpress", "https://" + (de ? "de" : L.Cur == "tr" ? "tr" : "www") + ".aliexpress.com/w/wholesale-" + r.En.Replace(' ', '-') + ".html")); if (r.Page != "") w.Children.Add(LinkBtn("SikaiCase", "https://sikaicase.com/products/" + r.Page)); p.Children.Add(w); return Box(p);
        }
        void Buy()
        {
            Devs.Children.Add(Card(Head("by_title"), Txt2(string.Format(L.T("by_d"), Day()), 14, true)));
            Devs.Children.Add(At(Head("by_rec"), 2, 6, 0, 8)); var ms = DevAll.First(d => d.Name == "MSD-TWO"); var own = new StackPanel(); own.Children.Add(new Border { Background = B("Red"), CornerRadius = new CornerRadius(6), Padding = new Thickness(9, 3, 9, 4), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 6), Child = new TextBlock { Text = L.T("by_r_pic"), FontSize = 12.5, FontWeight = FontWeights.SemiBold } });
            own.Children.Add(Mini(ms.Spec, 190, 118)); own.Children.Add(new TextBlock { Text = "Mars Gaming MSD-TWO", FontSize = 15.5, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 8, 0, 2) }); own.Children.Add(new TextBlock { Text = DevSpec(ms.Spec) + ". " + L.T("by_msd"), Style = St("D") }); own.Children.Add(Price(L.T("by_maker"), ms.Price)); own.Children.Add(At(LinkBtn(L.T("dv_page"), ms.Url), 0, 11, 0, 0)); ((FrameworkElement)own.Children[own.Children.Count - 1]).HorizontalAlignment = HorizontalAlignment.Left;
            Func<string, BuyRow> row = s => BuyAll.First(x => x.Spec == s); Devs.Children.Add(Tiles(4, new[] { BuyCard(row("3k 1r t"), "by_r_own"), BuyCard(row("3k 1r"), "by_r_cheap"), BuyCard(row("12k 2r"), "by_r_many"), Box(own) }));
            Devs.Children.Add(At(Head("by_all"), 2, 14, 0, 8)); Devs.Children.Add(Tiles(4, BuyAll.Where(r => r.Spec != "3k 1r t").Select(r => BuyCard(r, null)))); Devs.Children.Add(Card(Head("by_tip"), Txt2(L.T("by_tip_d"))));
        }

        // ---------- Welches Pad? ----------
        internal static readonly string[][] Fam = {
            new[]{"1189:8890","fm_small","3k 1r","Wildpad","https://github.com/OldBavarian/wildpad","macropad","https://github.com/rezgalis/macropad"},
            new[]{"1189:8840,1189:8842,1189:8850,1189:8851,514C:8850,514C:8851","fm_big","12k 3r","macropad-rebind","https://jvspier.github.io/macropad-rebind/","GitHub","https://github.com/jvspier/macropad-rebind"},
            new[]{"8089:*","fm_sayo","6k","sayo-open","https://tangled.org/une-tasse-de.cafe/sayo-open/blob/main/tools/sayo-cli/README.md","O3C-Firmware","https://github.com/PacAnimal/o3c-firmware"},
            new[]{"0483:5752","fm_vay","9k","ninekeypad","https://github.com/pienzo/ninekeypad"},
            new[]{"3553:B001,0C45:7403,0C45:7404,413D:2107,1A86:E026","fm_ped","3p","Treadle","https://github.com/thekdence/treadle-footswitch"},
            new[]{"0300:*,5548:*,6602:*,6603:*,1500:*","fm_deck","15d","OpenDeck AKP153","https://github.com/4ndv/opendeck-akp153","OpenDeck AKP03","https://github.com/4ndv/opendeck-akp03"},
            new[]{"0FD9:*","fm_elg","15d","Elgato","https://www.elgato.com/us/en/s/downloads"},
            new[]{"4348:55E0","fm_boot","3k"} };
        internal static bool FamHit(string[] f, List<string> ids) { return f[0].Split(',').Any(x => x.EndsWith("*") ? ids.Any(i => i.StartsWith(x.Substring(0, 5))) : ids.Contains(x)); }
        void Which(List<string> ids)
        {
            var hit = Fam.Where(f => FamHit(f, ids)).ToList(); var top = new StackPanel(); if (hit.Count == 0) top.Children.Add(Txt2(L.T("wh_none"), 15));
            foreach (var f in hit) { bool own = f[1] == "fm_small" && (Link.On || App.PadState == Pad.State.Own || App.PadState == Pad.State.Ready); var d = new DockPanel { Margin = new Thickness(0, 4, 0, 4) }; d.Children.Add(IconEl("circle-check", 20, B("Green"))); d.Children.Add(new TextBlock { Text = ids.First(i => FamHit(f, new List<string> { i })) + "   " + L.T(own ? "wh_own" : f[1]), FontSize = 15.5, FontWeight = FontWeights.SemiBold, Margin = new Thickness(10, 0, 0, 0) }); top.Children.Add(d); }
            var again = Btn("wh_scan", () => DevPage()); again.HorizontalAlignment = HorizontalAlignment.Left; again.Margin = new Thickness(0, 12, 0, 0); Devs.Children.Add(Card(Head("wh_title"), Sub("wh_d"), top, again));
            var l = new StackPanel(); bool first = true;
            foreach (var f in Fam)
            {
                var g = new DockPanel(); bool on = hit.Contains(f); g.Children.Add(At(Mini(f[2], 104, 68), 0, 0, 18, 0)); var t = new StackPanel(); g.Children.Add(t); var hd = new WrapPanel(); hd.Children.Add(new TextBlock { Text = L.T(f[1]), FontSize = 16, FontWeight = FontWeights.SemiBold }); if (on) hd.Children.Add(new TextBlock { Text = "●  " + L.T("dv_here"), Foreground = B("Green"), Margin = new Thickness(14, 2, 0, 0) }); t.Children.Add(hd);
                t.Children.Add(new TextBlock { Text = f[0].Replace(":*", ":…").Replace(",", "   "), FontFamily = new FontFamily("Consolas"), Foreground = B("Dim"), Margin = new Thickness(0, 3, 0, 3) }); t.Children.Add(Txt2(L.T(f[1] + "_d"))); var w = new WrapPanel { Margin = new Thickness(0, 9, 0, -8) }; for (int i = 3; i + 1 < f.Length; i += 2) w.Children.Add(LinkBtn(f[i], f[i + 1])); if (w.Children.Count > 0) t.Children.Add(w);
                l.Children.Add(new Border { BorderBrush = B("Line"), BorderThickness = new Thickness(0, first ? 0 : 1, 0, 0), Padding = new Thickness(0, 14, 0, 14), Child = g }); first = false;
            }
            Devs.Children.Add(Card(Head("wh_fam"), Sub("wh_fam_d"), l)); Devs.Children.Add(Card(Head("wh_hand"), Txt2(L.T("wh_hand_d")))); Devs.Children.Add(Card(Head("wh_warn"), Txt2(L.T("wh_warn_d"))));
        }

        // ---------- Stream Deck ----------
        internal static readonly string[][] SdCan = { new[]{"app-window","sc1"}, new[]{"keyboard","sc2"}, new[]{"type","sc3"}, new[]{"music","sc4"}, new[]{"video","sc5"}, new[]{"message-square","sc6"}, new[]{"workflow","sc7"}, new[]{"folder","sc8"}, new[]{"layers","sc9"}, new[]{"lamp","sc10"}, new[]{"gauge","sc11"}, new[]{"timer","sc12"} };
        // Symbol | Farbe | Text | Anleitung
        internal static readonly string[][] SdPlans = {
            new[]{"globe|#4FA8FF|sp_browser|app","mail|#FFC04D|sp_mail|web","calendar|#FF7A85|sp_cal|web","folder|#FFC04D|sp_files|open","calculator|#3DDC97|sp_calc|app", "copy|#5AA9FF|pr_copy|key","clipboard-paste|#5AA9FF|pr_paste|key","undo-2|#5AA9FF|pr_undo|key","crop|#FF7A85|sp_snip|key","power|#FF4D5E|sp_sleep|sleep", "skip-back|#3DDC97|prev|media","play|#3DDC97|sp_play|media","skip-forward|#3DDC97|next|media","volume-1|#3DDC97|voldown|media","volume-2|#3DDC97|volup|media"},
            new[]{"monitor|#4FA8FF|sp_s1|plug","camera|#4FA8FF|sp_s2|plug","coffee|#4FA8FF|sp_break|plug","circle-dot|#FF4D5E|sp_rec|plug","radio|#FF4D5E|sp_live|plug", "mic|#3DDC97|sp_mic|plug","video|#3DDC97|sp_cam|plug","music|#B07CFF|sp_cheer|sound","audio-lines|#B07CFF|sp_fail|sound","timer|#FFC04D|sp_timer|timer", "message-square|#4FD6E0|sp_chat|web","scissors|#5AA9FF|sp_clip|key","lamp|#FFD84D|sp_light|plug","play|#3DDC97|sp_play|media","workflow|#FF7A85|sp_start|multi"},
            new[]{"folder-open|#FFC04D|sp_docs|open","book-open|#4FA8FF|sp_learn|web","pencil|#FFD84D|sp_notes|app","calculator|#3DDC97|sp_calc|app","timer|#FF7A85|sp_focus|timer", "type|#FFC04D|sp_block|text","mail|#FFC04D|sp_addr|text","mic|#FF7A85|sp_dict|key","languages|#4FD6E0|sp_trans|web","file-text|#5AA9FF|sp_print|key", "phone-off|#FF4D5E|sp_meet|folder","copy-check|#5AA9FF|sp_logic|logic","workflow|#FF7A85|sp_work|multi","layers|#B07CFF|sp_prof|prof","arrow-right-to-line|#B9C0CC|sp_more|page"} };
        internal static readonly string[] SdHow = { "app", "open", "web", "key", "text", "media", "sleep", "sound", "timer", "plug", "multi", "folder", "logic", "prof", "page" };
        void Guide(List<string> ids)
        {
            bool on = ids.Any(i => i.StartsWith("0FD9:")); var dl = new WrapPanel { Margin = new Thickness(0, 12, 0, -8) }; dl.Children.Add(LinkBtn(L.T("sd_dl"), "https://www.elgato.com/us/en/s/downloads", true)); dl.Children.Add(LinkBtn(L.T("sd_mk"), "https://marketplace.elgato.com/stream-deck")); dl.Children.Add(LinkBtn(L.T("sd_help"), "https://help.elgato.com/hc/en-us"));
            var it = new Grid(); it.ColumnDefinitions.Add(new ColumnDefinition()); it.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); var l = new StackPanel(); l.Children.Add(Head("sd_title", 22)); l.Children.Add(At(Txt2(L.T("sd_intro"), 15), 0, 4, 0, 0)); if (on) l.Children.Add(At(new TextBlock { Text = "●  " + L.T("sd_on"), Foreground = B("Green") }, 0, 10, 0, 0)); l.Children.Add(dl); it.Children.Add(l); var pic = At(Mini("15d", 250, 162), 26, 0, 0, 0); Grid.SetColumn(pic, 1); it.Children.Add(pic); Devs.Children.Add(Card(it));
            // Was geht
            Devs.Children.Add(At(Head("sd_can"), 2, 8, 0, 8)); Devs.Children.Add(Tiles(3, SdCan.Select((x, i) => { var d = new DockPanel(); d.Children.Add(At(Tile(x[0], new SolidColorBrush(Col(new[] { "#4FD6E0", "#5AA9FF", "#FFC04D", "#3DDC97", "#FF4D5E", "#B07CFF" }[i % 6])), "", 46), 0, 0, 14, 0)); ((FrameworkElement)d.Children[0]).VerticalAlignment = VerticalAlignment.Top; d.Children.Add(new StackPanel { Children = { new TextBlock { Text = L.T(x[1]), FontSize = 15.5, FontWeight = FontWeights.SemiBold }, At(new TextBlock { Text = L.T(x[1] + "_d"), Style = St("D"), LineHeight = 19 }, 0, 3, 0, 0) } }); return (FrameworkElement)Box(d); })));
            // Schritt für Schritt
            var st = new StackPanel(); for (int i = 1; i <= 8; i++) { var d = new DockPanel { Margin = new Thickness(0, i == 1 ? 6 : 14, 0, 0) }; d.Children.Add(new Border { Width = 32, Height = 32, CornerRadius = new CornerRadius(16), Background = B("Red"), VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 0, 14, 0), Child = new TextBlock { Text = i.ToString(), FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center } }); d.Children.Add(new StackPanel { Children = { new TextBlock { Text = L.T("ss" + i), FontSize = 15.5, FontWeight = FontWeights.SemiBold }, At(Txt2(L.T("ss" + i + "_d")), 0, 2, 0, 0) } }); st.Children.Add(d); }
            Devs.Children.Add(Card(Head("sd_steps"), Sub("sd_steps_d"), st));
            // Beispiel-Belegungen
            var pk = new WrapPanel { Margin = new Thickness(0, 0, 0, 6) }; for (int i = 0; i < 3; i++) { int k = i; pk.Children.Add(Btn("sd_p" + i, () => { SdPlan = k; SdTile = -1; Keep(DevPage); }, i == SdPlan)); }
            var gd = new Grid(); gd.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); gd.ColumnDefinitions.Add(new ColumnDefinition()); var deck = new System.Windows.Controls.Primitives.UniformGrid { Columns = 5 };
            for (int i = 0; i < 15; i++) { int k = i; var x = SdPlans[SdPlan][i].Split('|'); var t = Tile(x[0], new SolidColorBrush(Col(x[1])), L.T(x[2]), 96); t.Margin = new Thickness(5); t.Cursor = Cursors.Hand; if (i == SdTile) { t.BorderBrush = B("RedHi"); t.BorderThickness = new Thickness(3); } t.MouseLeftButtonUp += (s, e) => { SdTile = k; Keep(DevPage); }; deck.Children.Add(t); }
            gd.Children.Add(new Border { Background = Face(Color.FromRgb(0x30, 0x34, 0x3E), Color.FromRgb(0x0E, 0x0F, 0x13)), BorderBrush = B("Line"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(20), Padding = new Thickness(14), Child = deck, VerticalAlignment = VerticalAlignment.Top });
            var ex = new StackPanel { Margin = new Thickness(26, 4, 0, 0) }; Grid.SetColumn(ex, 1); gd.Children.Add(ex); if (SdTile < 0) ex.Children.Add(Txt2(L.T("sd_click"), 15, true)); else { var x = SdPlans[SdPlan][SdTile].Split('|'); ex.Children.Add(new TextBlock { Text = L.T(x[2]).Replace("\n", " "), Style = St("H") }); ex.Children.Add(At(new TextBlock { Text = L.T("sd_action") + " " + L.T("sh_" + x[3]), Foreground = B("Green"), FontWeight = FontWeights.SemiBold }, 0, 6, 0, 8)); ex.Children.Add(Txt2(L.T("sh_" + x[3] + "_d"), 15)); }
            Devs.Children.Add(Card(Head("sd_plans"), Sub("sd_plans_d"), pk, gd));
            // Modelle
            var md = new StackPanel(); bool f = true; foreach (var d in DevAll.Where(d => d.Group == "Elgato" && d.Price != "")) { md.Children.Add(DevLine(d.Name, DevSpec(d.Spec) + ". " + L.T("sm_" + d.Spec.Split(' ')[0] + (d.Name.EndsWith("+") ? "p" : "") + (d.Name.EndsWith("Studio") ? "s" : "")), d.Url, "dv_page", Has(d.Ids, ids), f, null, d.Spec, d.Price)); f = false; } Devs.Children.Add(Card(Head("sd_models"), Txt2(string.Format(L.T("sd_models_d"), Day()), 13, true), md));
            var pr = new StackPanel(); for (int i = 1; i <= 5; i++) pr.Children.Add(new StackPanel { Margin = new Thickness(0, 6, 0, 8), Children = { new TextBlock { Text = L.T("sx" + i), FontSize = 15, FontWeight = FontWeights.SemiBold }, Txt2(L.T("sx" + i + "_d")) } }); Devs.Children.Add(Card(Head("sd_trouble"), pr)); Devs.Children.Add(Card(Head("sd_honest"), Txt2(L.T("sd_honest_d"))));
        }
        /// <summary>Baut die Seite neu und bleibt an derselben Stelle.</summary>
        void Keep(Action a) { double y = PG.VerticalOffset; a(); PG.UpdateLayout(); PG.ScrollToVerticalOffset(y); }

        // ---------- Tastaturen ----------
        internal static readonly string[][] Kbs = {
            new[]{"Ajazz AK820 Pro","kb 1d 1r","79.90+ USD","https://ajazzbrand.com/products/ajazz-ak820-pro-keyboard","kt_pro","https://github.com/jdlien/ak820-pro"},
            new[]{"Royal Kludge R65","kb 1r","59.99 USD","https://rkgamingstore.com/products/r65-wired-gaming-mechanical-keyboard","kt_rk",""},
            new[]{"Royal Kludge R75","kb 1r","59.99 USD","https://rkgamingstore.com/products/r75-75-wired-gaming-keyboard","kt_rk",""},
            new[]{"Epomaker EK21","num 1r","33.99 USD","https://epomaker.com/products/epomaker-ek21","kt_via",""},
            new[]{"Ajazz AK820","kb 1r","49.90+ USD","https://ajazzbrand.com/products/ajazz-ak820-keyboard","kt_ak","https://github.com/dvino/ak820"} };
        void Boards()
        {
            var l = new StackPanel(); bool f = true; foreach (var k in Kbs) { l.Children.Add(DevLine(k[0], DevSpec(k[1]) + "\n" + L.T(k[4]), k[3], "dv_page", false, f, null, k[1], k[2])); if (k[5] != "") l.Children.Add(At(LinkBtn(L.T("kt_fw"), k[5]), 122, -4, 0, 8)); f = false; } foreach (var b in l.Children.OfType<Button>()) b.HorizontalAlignment = HorizontalAlignment.Left;
            var so = LinkBtn(L.T("kt_list"), "https://sonixqmk.github.io/SonixDocs/compatible_kb/"); so.HorizontalAlignment = HorizontalAlignment.Left; so.Margin = new Thickness(0, 10, 0, 0); Devs.Children.Add(Card(Head("kt_title"), Txt2(string.Format(L.T("kt_d"), Day()), 14, true), l)); Devs.Children.Add(Card(Head("kt_old"), Txt2(L.T("kt_old_d")), so)); Devs.Children.Add(Card(Head("kt_logi"), Txt2(L.T("kt_logi_d")))); Devs.Children.Add(Card(Head("kt_warn"), Txt2(L.T("kt_warn_d"))));
        }

        // ---------- Alle Geräte ----------
        void AllDevs(List<string> ids, string find)
        {
            DevFind = new TextBox { Text = find, Height = 38 }; DevOut = new StackPanel { Margin = new Thickness(0, 6, 0, 0) }; DevFind.TextChanged += (s, e) => DevFill(ids);
            Devs.Children.Add(Card(Head("dv_all"), new TextBlock { Text = string.Format(L.T("dv_all_d"), DevAll.Count) + " " + string.Format(L.T("dv_price"), Day()), Style = St("D"), Margin = new Thickness(0, 4, 0, 12) }, DevFind, DevOut)); DevFill(ids);
        }
    }
}
