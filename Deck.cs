using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace PadStudio
{
    /// <summary>Ordnet Einstellungen in Spalten nebeneinander an. Überschriften bleiben bei ihrem Feld, Hinweise auch.</summary>
    public class Cols : Panel
    {
        public double ColWidth { get; set; } = 330; public double Gap { get; set; } = 28;
        int Count(double w) { return double.IsInfinity(w) ? 1 : Math.Max(1, (int)((w + Gap) / (ColWidth + Gap))); }
        double Width1(double w) { int n = Count(w); return double.IsInfinity(w) ? ColWidth : (w - Gap * (n - 1)) / n; }
        List<List<UIElement>> Blocks()
        {
            var r = new List<List<UIElement>>(); bool open = false;
            foreach (UIElement e in InternalChildren) { bool cap = e.Uid == "cap", hint = e.Uid == "hint" || e is WrapPanel; if (r.Count == 0 || !open && !hint) r.Add(new List<UIElement>()); r.Last().Add(e); open = cap; }
            return r;
        }
        double[] cut; double High(List<UIElement> b) { return b.Sum(e => e.DesiredSize.Height); }
        int Need(List<List<UIElement>> bl, double h) { int n = 1; double y = 0; foreach (var b in bl) { var k = High(b); if (y > 0 && y + k > h) { n++; y = 0; } y += k; } return n; }
        protected override Size MeasureOverride(Size a)
        {
            double w = Width1(a.Width); foreach (UIElement e in InternalChildren) e.Measure(new Size(w, double.PositiveInfinity));
            var bl = Blocks(); if (bl.Count == 0) return new Size(0, 0); int n = Count(a.Width); double lo = bl.Max(b => High(b)), hi = bl.Sum(b => High(b)); for (int i = 0; i < 24 && hi - lo > 1; i++) { double m = (lo + hi) / 2; if (Need(bl, m) <= n) hi = m; else lo = m; }
            if (Need(bl, lo) <= n) hi = lo; cut = new[] { hi }; return new Size(double.IsInfinity(a.Width) ? w : a.Width, Math.Ceiling(hi));
        }
        protected override Size ArrangeOverride(Size a)
        {
            double w = Width1(a.Width), x = 0, y = 0, h = cut == null ? a.Height : cut[0];
            foreach (var b in Blocks()) { var k = High(b); if (y > 0 && y + k > h + .5) { x += w + Gap; y = 0; } foreach (var e in b) { e.Arrange(new Rect(x, y, w, e.DesiredSize.Height)); y += e.DesiredSize.Height; } }
            return a;
        }
    }

    /// <summary>Kacheln mit Symbolen, Aktionsliste, Ziehen und Ablegen, Profil-Leiste.</summary>
    public partial class MainWindow
    {
        // ---------- Symbole ----------
        static readonly Dictionary<string, string> Ico = new Dictionary<string, string> {
            {"play","play"},{"spotify","audio-lines"},{"next","skip-forward"},{"prev","skip-back"},{"stop","square"},{"volup","volume-2"},{"voldown","volume-1"},{"mute","volume-x"},
            {"left","mouse-left"},{"right","mouse-right"},{"middle","mouse"},{"up","chevrons-up"},{"down","chevrons-down"},{"zoomin","zoom-in"},{"zoomout","zoom-out"},
            {"screenshot","crop"},{"lock","lock"},{"dictate","mic"},{"desktop","monitor"},{"taskview","layout-grid"},{"taskmgr","activity"},{"emoji","smile"},{"nextprofile","arrow-right-to-line"},{"prevprofile","arrow-left-to-line"},
            {"ledmode","lightbulb"},{"ledonoff","power"},{"ledup","sun"},{"leddown","sun-dim"},
            {"pr_selall","text-select"},{"pr_copy","copy"},{"pr_cut","scissors"},{"pr_paste","clipboard-paste"},{"pr_allcopy","copy-check"},{"pr_clip","clipboard-list"},{"pr_undo","undo-2"},{"pr_redo","redo-2"},{"pr_save","save"},{"pr_find","search"},{"pr_alttab","panels-top-left"},{"pr_close","x"},{"pr_newtab","square-plus"},{"pr_closetab","square-x"} };
        static readonly Dictionary<string, string> TypeCol = new Dictionary<string, string> { {"none","#6C7482"},{"keys","#5AA9FF"},{"fkey","#5AA9FF"},{"text","#FFC04D"},{"open","#4FD6E0"},{"media","#3DDC97"},{"appvol","#3DDC97"},{"mouse","#C08BFF"},{"system","#FF7A85"},{"led","#FFD84D"} };
        internal static string IconOf(Act a)
        {
            if (a == null || a.Type == "none") return "plus"; string n;
            if (a.Type == "keys") { var p = Presets.FirstOrDefault(x => x[1] == a.Value); return p != null ? Ico[p[0]] : "keyboard"; }
            if (a.Type == "text") return "type"; if (a.Type == "appvol") return a.Value.StartsWith("down") ? "volume-1" : a.Value.StartsWith("mute") ? "volume-x" : "volume-2";
            if (a.Type == "open") { var v = a.Value.Trim(); return v.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || v.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) || v == "" ? "app-window" : v.Length > 1 && (v[1] == ':' || v.StartsWith("\\\\")) ? System.IO.Path.HasExtension(v) ? "file-text" : "folder" : "globe"; }
            return Ico.TryGetValue(a.Value ?? "", out n) ? n : "plus";
        }
        internal static Brush ColOf(string type) { string c; var b = new SolidColorBrush(Col(TypeCol.TryGetValue(type ?? "none", out c) ? c : "#6C7482")); b.Freeze(); return b; }
        internal static FrameworkElement IconEl(string n, double size, Brush col, double thick = 2)
        {
            var c = new Canvas { Width = 24, Height = 24 }; c.Children.Add(new Path { Data = Icons.Get(n), Stroke = col, StrokeThickness = thick, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round, Fill = n == "play" || n == "square" ? col : null });
            return new Viewbox { Width = size, Height = size, Child = c, IsHitTestVisible = false };
        }
        static Brush Face(Color a, Color b) { var g = new LinearGradientBrush(a, b, 90); g.Freeze(); return g; }
        static readonly Brush TileBg = Face(Color.FromRgb(0x2B, 0x2F, 0x39), Color.FromRgb(0x14, 0x16, 0x1B));
        /// <summary>Quadratische Kachel wie auf einem Deck: Symbol oben, Text unten.</summary>
        internal static Border Tile(string icon, Brush col, string text, double size)
        {
            var g = new Grid(); bool txt = !string.IsNullOrEmpty(text); g.RowDefinitions.Add(new RowDefinition()); g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(txt ? size * .33 : 0) });
            g.Children.Add(IconEl(icon, size * (txt ? .4 : .5), col)); if (txt) { ((FrameworkElement)g.Children[0]).Margin = new Thickness(0, size * .07, 0, 0); var t = new TextBlock { Text = text, FontSize = Math.Max(9.5, size * .118), FontWeight = FontWeights.SemiBold, Foreground = Brushes.White, TextAlignment = TextAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(3, 0, 3, size * .05), LineHeight = Math.Max(11, size * .135), LineStackingStrategy = LineStackingStrategy.BlockLineHeight, MaxHeight = Math.Max(11, size * .135) * 2 }; Grid.SetRow(t, 1); g.Children.Add(t); }
            return new Border { Width = size, Height = size, CornerRadius = new CornerRadius(size * .13), Background = TileBg, BorderBrush = new SolidColorBrush(Color.FromArgb(0x55, 0xFF, 0xFF, 0xFF)), BorderThickness = new Thickness(1), Child = g };
        }
        /// <summary>Kurzer Text für die Kachel: eigener Text, sonst die kurze Fassung.</summary>
        string TileText(string id) { var c = P.C(id); if (c.Short.Empty) return ""; return !string.IsNullOrWhiteSpace(c.Label) ? c.Label : App.Describe(c.Short); }

        // ---------- Tasten auf dem Pad ----------
        readonly Dictionary<string, Grid> faces = new Dictionary<string, Grid>(); string clip, hover;
        void FaceSlot(string id, double x, double y, double w, double h) { var g = new Grid { Width = w, Height = h, IsHitTestVisible = false, RenderTransform = new TranslateTransform() }; faces[id] = Put(g, x, y); }
        void DrawFaces()
        {
            foreach (var f in faces)
            {
                var c = P.C(f.Key); var a = c.Short; f.Value.Children.Clear(); bool key = f.Key[1] < 'a'; var col = ColOf(a.Empty ? "none" : a.Type);
                if (key)
                {
                    var t = Tile(a.Empty ? "plus" : IconOf(a), col, a.Empty ? L.T("tile_empty") : TileText(f.Key), 100); if (a.Empty) t.Opacity = .75; f.Value.Children.Add(t);
                    var n = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 7, 8, 0) }; if (!c.Double.Empty) n.Children.Add(Mark("2×")); if (!c.Hold.Empty) n.Children.Add(Mark("▬")); f.Value.Children.Add(n);
                    f.Value.Children.Add(new TextBlock { Text = f.Key.Substring(1), FontSize = 11, Foreground = B("Dim"), Margin = new Thickness(9, 5, 0, 0) });
                }
                else f.Value.Children.Add(new Border { Background = new SolidColorBrush(Color.FromArgb(0xC8, 0x12, 0x14, 0x19)), CornerRadius = new CornerRadius(8), Child = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Children = { IconEl(a.Empty ? "plus" : IconOf(a), 16, col), new TextBlock { Text = a.Empty ? "–" : TileText(f.Key), FontSize = 10, TextAlignment = TextAlignment.Center, TextWrapping = TextWrapping.NoWrap, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(3, 1, 3, 0) } } } });
            }
        }
        Border Mark(string t) { return new Border { Background = B("Red"), CornerRadius = new CornerRadius(4), Padding = new Thickness(4, 0, 4, 1), Margin = new Thickness(3, 0, 0, 0), Child = new TextBlock { Text = t, FontSize = 9.5, FontWeight = FontWeights.Bold } }; }

        // ---------- Zuweisen, Ziehen, Kopieren ----------
        internal void Assign(string id, string type, string val)
        {
            stopRec?.Invoke(); if (id == "kl" || id == "kr") { gest = "short"; } sel = id;
            if (Link.On && id == "kp" && gest != "short" && (gest == "hold" ? V.KnobAudio : V.KnobMenu)) gest = "short";
            P.C(id).Set(gest, new Act(type, val)); (gest == "double" ? G1 : gest == "hold" ? G2 : G0).IsChecked = true; C.Save(); DrawPad(); Editor();
        }
        /// <summary>Tauscht zwei Bedienelemente. Drehrichtungen kennen nur „kurz“, deshalb wird dorthin nur die kurze Belegung getauscht.</summary>
        internal void Swap(string a, string b)
        {
            if (a == b) return; bool ta = a == "kl" || a == "kr", tb = b == "kl" || b == "kr"; var x = P.C(a); var y = P.C(b);
            if (ta == tb) { P.Controls[a] = y; P.Controls[b] = x; } else { var s = x.Short; x.Short = y.Short; y.Short = s; var l = x.Label; x.Label = y.Label; y.Label = l; }
            C.Save(); Select(b);
        }
        internal void DropOn(string id, string data)
        {
            var p = (data ?? "").Split(new[] { '|' }, 3); if (p.Length < 2) return; hover = null;
            if (p[0] == "ctl" && Pad.Ids.Contains(p[1])) Swap(p[1], id); else if (p[0] == "act" && p.Length == 3 && Types.Contains(p[1])) Assign(id, p[1], p[2]);
        }
        internal void CopyCtl(string id) { clip = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(P.C(id)); }
        internal void PasteCtl(string id) { if (clip == null) return; var c = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<Ctl>(clip); if (id == "kl" || id == "kr") { c.Double = new Act(); c.Hold = new Act(); } P.Controls[id] = c; C.Save(); Select(id); }
        internal void ClearCtl(string id) { P.Controls[id] = new Ctl(); C.Save(); Select(id); }
        Point dragAt; bool dragging;
        void DragSource(FrameworkElement e, Func<string> data, Action click)
        {
            bool down = false; e.PreviewMouseLeftButtonDown += (s, a) => { down = true; dragAt = a.GetPosition(this); };
            e.MouseMove += (s, a) => { if (!down || dragging || a.LeftButton != MouseButtonState.Pressed) return; var q = a.GetPosition(this); if (Math.Abs(q.X - dragAt.X) < 6 && Math.Abs(q.Y - dragAt.Y) < 6) return; down = false; dragging = true; try { DragDrop.DoDragDrop(e, new DataObject("PadStudio", data()), DragDropEffects.Move); } finally { dragging = false; hover = null; DrawPad(); } };
            e.MouseLeftButtonUp += (s, a) => { if (down) { down = false; click?.Invoke(); } };
        }
        void DropTarget(FrameworkElement e, string id)
        {
            e.AllowDrop = true; e.DragEnter += (s, a) => { if (a.Data.GetDataPresent("PadStudio")) { hover = id; DrawPad(); } }; e.DragLeave += (s, a) => { if (hover == id) { hover = null; DrawPad(); } };
            e.DragOver += (s, a) => { a.Effects = a.Data.GetDataPresent("PadStudio") ? DragDropEffects.Move : DragDropEffects.None; a.Handled = true; }; e.Drop += (s, a) => { DropOn(id, a.Data.GetData("PadStudio") as string); a.Handled = true; };
        }
        internal ContextMenu CtlMenu(string id)
        {
            var m = new ContextMenu(); Action<string, string, Action, bool> add = (k, ic, f, on) => { var i = new MenuItem { Header = L.T(k), Icon = IconEl(ic, 16, B("Fg")), IsEnabled = on }; i.Click += (s, e) => f(); m.Items.Add(i); };
            add("p_copy", "copy", () => CopyCtl(id), !P.C(id).Short.Empty || !P.C(id).Double.Empty || !P.C(id).Hold.Empty); add("ctx_paste", "clipboard-paste", () => PasteCtl(id), clip != null); add("clear", "trash-2", () => ClearCtl(id), true); return m;
        }

        // ---------- Aktionsliste ----------
        internal class LibItem { public string Cat, Text, Icon, Type, Value; }
        static readonly string[] Cats = { "lb_keys", "lb_open", "lb_media", "lb_mouse", "lb_sys", "lb_led", "lb_pre" };
        static readonly HashSet<string> shut = new HashSet<string> { "lb_mouse", "lb_sys", "lb_led", "lb_pre" };
        internal static List<LibItem> LibItems()
        {
            var r = new List<LibItem>(); Action<string, string, string, string> add = (c, k, t, v) => r.Add(new LibItem { Cat = c, Text = L.T(k), Icon = t == "fkey" ? "square-function" : IconOf(new Act(t, v)), Type = t == "fkey" ? "keys" : t, Value = v });
            add("lb_keys", "t_keys", "keys", ""); add("lb_keys", "t_fkey", "fkey", "F13"); add("lb_keys", "t_text", "text", ""); add("lb_open", "lb_app", "open", ""); r.Add(new LibItem { Cat = "lb_open", Text = L.T("lb_web"), Icon = "globe", Type = "open", Value = "youtube.com" });
            foreach (var v in Values["media"]) add("lb_media", v, "media", v); foreach (var v in new[] { "up", "down", "mute" }) r.Add(new LibItem { Cat = "lb_media", Text = L.T("lb_one") + " " + L.T("av_" + v), Icon = IconOf(new Act("appvol", v + "|")), Type = "appvol", Value = v + "|" });
            foreach (var v in Values["mouse"]) add("lb_mouse", v, "mouse", v); foreach (var v in Values["system"]) add("lb_sys", v, "system", v); foreach (var v in Values["led"]) add("lb_led", v, "led", v); foreach (var p in Presets) add("lb_pre", p[0], "keys", p[1]); return r;
        }
        void Library()
        {
            if (LibList == null) return; var q = LibFind.Text.Trim(); LibHint.Visibility = LibFind.Text == "" ? Visibility.Visible : Visibility.Collapsed; LibList.Children.Clear(); int n = 0;
            foreach (var c in Cats)
            {
                var it = LibItems().Where(x => x.Cat == c && (q == "" || (x.Text + " " + L.T(c)).IndexOf(q, StringComparison.CurrentCultureIgnoreCase) >= 0)).ToList(); if (it.Count == 0) continue; n += it.Count; bool open = q != "" || !shut.Contains(c); string k = c;
                var h = new DockPanel(); h.Children.Add(IconEl(open ? "chevron-down" : "chevron-right", 16, B("Dim"))); h.Children.Add(new TextBlock { Text = L.T(c), FontWeight = FontWeights.SemiBold, Margin = new Thickness(8, 0, 0, 0) });
                var hb = new Button { Content = h, HorizontalContentAlignment = HorizontalAlignment.Left, Background = Brushes.Transparent, BorderBrush = Brushes.Transparent, Padding = new Thickness(6, 8, 6, 8), Margin = new Thickness(0, 4, 0, 0) }; hb.Click += (s, e) => { if (!shut.Remove(k)) shut.Add(k); Library(); }; LibList.Children.Add(hb); if (!open) continue;
                foreach (var x in it)
                {
                    var i = x; var g = new DockPanel(); g.Children.Add(Tile(i.Icon, ColOf(i.Type), "", 34)); g.Children.Add(new TextBlock { Text = i.Text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(11, 0, 0, 0), FontSize = 13.5 });
                    var b = new Border { Child = g, Padding = new Thickness(8, 5, 8, 5), CornerRadius = new CornerRadius(8), Background = Brushes.Transparent, Cursor = Cursors.Hand, Tag = i }; b.MouseEnter += (s, e) => b.Background = B("Panel2"); b.MouseLeave += (s, e) => b.Background = Brushes.Transparent;
                    DragSource(b, () => "act|" + i.Type + "|" + i.Value, () => Assign(sel, i.Type, i.Value)); LibList.Children.Add(b);
                }
            }
            if (n == 0) LibList.Children.Add(new TextBlock { Text = L.T("dv_none"), Style = St("D"), Margin = new Thickness(8, 14, 0, 0) });
        }
        void LibFind_Changed(object s, TextChangedEventArgs e) { Library(); }

        // ---------- Profil-Leiste unter dem Pad ----------
        void Chips()
        {
            ProfChips.Children.Clear();
            for (int i = 0; i < C.Profiles.Count; i++)
            {
                int k = i; var p = C.Profiles[i]; var col = new SolidColorBrush(Col(string.IsNullOrEmpty(p.Color) ? Link.Palette[k % 8] : p.Color)); bool on = k == Math.Min(edit, C.Profiles.Count - 1);
                var c = new StackPanel { Orientation = Orientation.Horizontal, Children = { new Border { Width = 20, Height = 20, CornerRadius = new CornerRadius(5), Background = col, Child = new TextBlock { Text = (k + 1).ToString(), FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Brushes.Black, TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center } }, new TextBlock { Text = p.Name, TextWrapping = TextWrapping.NoWrap, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 110, Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center, FontWeight = on ? FontWeights.SemiBold : FontWeights.Normal } } };
                var b = new Button { Content = c, Margin = new Thickness(3), Padding = new Thickness(8, 5, 11, 5), Background = B(on ? "Panel2" : "Panel"), BorderBrush = on ? col : B("Line"), Tag = k }; b.Click += (s, e) => { edit = k; App.SetActive(k); }; ProfChips.Children.Add(b);
            }
            if (C.Profiles.Count < Link.MaxProfiles) { var a = new Button { Content = IconEl("plus", 16, B("Fg")), Margin = new Thickness(3), Padding = new Thickness(9, 7, 9, 7), ToolTip = L.T("p_new") }; a.Click += P_New; ProfChips.Children.Add(a); }
        }
    }
}
