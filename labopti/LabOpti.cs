using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Windows.Forms;

class Tw { public string Name, Desc, On, Off; public bool Rec; public int Cat; }

// Тема в стиле сайта RustLab: тёплый тёмный фон (#151412), оранжевый акцент (#ff8059),
// стеклянные карточки с тонкой тёплой рамкой. Фон кэшируется в Bitmap.
static class Palette {
    public static readonly Color Bg = Color.FromArgb(21, 20, 18);
    public static readonly Color BgDeep = Color.FromArgb(14, 14, 13);
    public static readonly Color Ink = Color.FromArgb(250, 244, 233);
    public static readonly Color Muted = Color.FromArgb(199, 189, 178);
    public static readonly Color Dim = Color.FromArgb(172, 161, 151);
    public static readonly Color Line = Color.FromArgb(74, 64, 56);
    public static readonly Color Rust = Color.FromArgb(255, 128, 89);
    public static readonly Color RustLight = Color.FromArgb(255, 176, 145);
    public static readonly Color RustSoft = Color.FromArgb(255, 206, 175);
    public static readonly Color RustInk = Color.FromArgb(38, 16, 8);
    public static readonly string TitleFamily = Pick("Bahnschrift", "Segoe UI", "Tahoma");
    public static readonly string MonoFamily = Pick("Cascadia Mono", "Consolas", "Courier New");
    public static readonly string BodyFamily = Pick("Segoe UI", "Tahoma");
    static string Pick(params string[] names) {
        foreach (string n in names) { try { using (FontFamily f = new FontFamily(n)) { return n; } } catch { } }
        return FontFamily.GenericSansSerif.Name;
    }
    public static GraphicsPath Round(RectangleF r, float rad) {
        GraphicsPath p = new GraphicsPath();
        float d = rad * 2f;
        if (d > r.Width) d = r.Width; if (d > r.Height) d = r.Height;
        if (d <= 0) { p.AddRectangle(r); return p; }
        p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure(); return p;
    }
}

static class Theme {
    public static Bitmap Bg;
    public static void Build(Size s) {
        if (s.Width <= 0 || s.Height <= 0) return;
        Bitmap b = new Bitmap(s.Width, s.Height);
        using (Graphics g = Graphics.FromImage(b)) {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Palette.Bg);
            Glow(g, new RectangleF(s.Width * .36f, -s.Height * .55f, s.Width * .95f, s.Height * 1.15f), Color.FromArgb(74, 97, 66, 49));
            Glow(g, new RectangleF(-s.Width * .42f, s.Height * .28f, s.Width * 1.05f, s.Height * 1.05f), Color.FromArgb(38, 85, 64, 49));
            Glow(g, new RectangleF(s.Width * .55f, s.Height * .62f, s.Width * .7f, s.Height * .7f), Color.FromArgb(20, 181, 87, 50));
        }
        Bitmap old = Bg; Bg = b; if (old != null) old.Dispose();
    }
    static void Glow(Graphics g, RectangleF r, Color c) {
        using (GraphicsPath p = new GraphicsPath()) {
            p.AddEllipse(r);
            using (PathGradientBrush b = new PathGradientBrush(p)) {
                b.CenterColor = c; b.SurroundColors = new Color[] { Color.FromArgb(0, c) };
                g.FillPath(b, p);
            }
        }
    }
    public static void PaintBg(Control c, Graphics g) {
        Form f = c.FindForm();
        if (f == null || Bg == null) { g.Clear(Palette.Bg); return; }
        Point o = f.PointToClient(c.PointToScreen(Point.Empty));
        g.DrawImageUnscaled(Bg, -o.X, -o.Y);
    }
}

// Иконка бренда: тёмный квадрат со скруглением и оранжевая «R» из favicon сайта.
class BrandIcon : Control {
    public BrandIcon() {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent; Size = new Size(46, 46);
    }
    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Min(Width, Height); float k = s / 64f; float ox = (Width - s) / 2f, oy = (Height - s) / 2f;
        RectangleF rr = new RectangleF(ox + 2 * k, oy + 2 * k, 60 * k, 60 * k);
        using (GraphicsPath bg = Palette.Round(rr, 12 * k)) {
            using (SolidBrush b = new SolidBrush(Color.FromArgb(16, 22, 20))) g.FillPath(b, bg);
            using (Pen p = new Pen(Color.FromArgb(84, 64, 57), Math.Max(1.4f, 2 * k))) g.DrawPath(p, bg);
        }
        PointF[] outer = new PointF[] {
            new PointF(ox + 14 * k, oy + 49 * k), new PointF(ox + 14 * k, oy + 15 * k), new PointF(ox + 39 * k, oy + 15 * k),
            new PointF(ox + 48 * k, oy + 24 * k), new PointF(ox + 48 * k, oy + 36 * k), new PointF(ox + 42 * k, oy + 42 * k),
            new PointF(ox + 50 * k, oy + 49 * k), new PointF(ox + 37 * k, oy + 49 * k), new PointF(ox + 29 * k, oy + 41 * k),
            new PointF(ox + 24 * k, oy + 41 * k), new PointF(ox + 24 * k, oy + 49 * k)
        };
        PointF[] hole = new PointF[] {
            new PointF(ox + 24 * k, oy + 24 * k), new PointF(ox + 24 * k, oy + 32 * k), new PointF(ox + 36 * k, oy + 32 * k),
            new PointF(ox + 39 * k, oy + 29 * k), new PointF(ox + 39 * k, oy + 27 * k), new PointF(ox + 36 * k, oy + 24 * k)
        };
        using (GraphicsPath mark = new GraphicsPath(FillMode.Alternate)) {
            mark.AddPolygon(outer); mark.AddPolygon(hole);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(255, 114, 72))) g.FillPath(b, mark);
        }
    }
}

// Заголовок «LabOpti»: Lab — цвет текста, Opti — оранжевый акцент, как «RustLab» на сайте.
class BrandTitle : Control {
    public BrandTitle() {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        BackColor = Color.Transparent; Size = new Size(210, 40); Font = new Font(Palette.TitleFamily, 23f, FontStyle.Bold, GraphicsUnit.Point);
    }
    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics;
        Size a = TextRenderer.MeasureText(g, "Lab", Font, new Size(2000, 100), TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, "Lab", Font, new Point(0, 2), Palette.Ink, Color.Transparent, TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, "Opti", Font, new Point(a.Width, 2), Palette.Rust, Color.Transparent, TextFormatFlags.NoPadding);
    }
}

// Строка-кикер в стиле сайта: оранжевая точка + моноширинный текст.
class Kicker : Control {
    public Kicker(string text) {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        BackColor = Color.Transparent; Text = text; Font = new Font(Palette.MonoFamily, 8.25f, FontStyle.Bold, GraphicsUnit.Point); Height = 20;
    }
    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        using (SolidBrush b = new SolidBrush(Palette.Rust)) g.FillEllipse(b, 1, (Height - 6) / 2f, 6, 6);
        TextRenderer.DrawText(g, Text, Font, new Point(15, (Height - 15) / 2), Palette.RustLight, Color.Transparent, TextFormatFlags.NoPadding);
    }
}

// Переключатель-пилюля в стиле сайта.
class Toggle : Control {
    public bool Checked;
    public event EventHandler Changed;
    public Toggle() {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        BackColor = Color.Transparent; Size = new Size(62, 34); Cursor = Cursors.Hand;
    }
    protected override void OnClick(EventArgs e) { Checked = !Checked; Invalidate(); if (Changed != null) Changed(this, e); base.OnClick(e); }
    public void Set(bool v) { Checked = v; Invalidate(); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        RectangleF r = new RectangleF(3, 5, Width - 6, Height - 10);
        using (GraphicsPath p = Palette.Round(r, r.Height / 2f)) {
            if (Checked) {
                using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2), Color.FromArgb(255, 176, 134), Color.FromArgb(255, 128, 89), 15f)) g.FillPath(b, p);
                using (Pen pn = new Pen(Color.FromArgb(190, 255, 176, 145), 1.4f)) g.DrawPath(pn, p);
            } else {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(255, 36, 31, 27))) g.FillPath(b, p);
                using (Pen pn = new Pen(Color.FromArgb(130, 90, 75, 64), 1.2f)) g.DrawPath(pn, p);
            }
        }
        float k = r.Height - 8f;
        float kx = Checked ? r.Right - k - 4f : r.X + 4f;
        RectangleF knob = new RectangleF(kx, r.Y + 4f, k, k);
        if (Checked) using (SolidBrush gl = new SolidBrush(Color.FromArgb(60, 0, 0, 0))) g.FillEllipse(gl, new RectangleF(knob.X + 1, knob.Y + 2, k, k));
        using (SolidBrush kb = new SolidBrush(Checked ? Palette.Ink : Color.FromArgb(160, 132, 121, 110))) g.FillEllipse(kb, knob);
    }
}

// Стеклянная карточка твика: тёплая рамка, при включении — оранжевая подсветка.
class Card : Panel {
    bool lit; bool rec;
    public bool Lit { get { return lit; } set { if (lit != value) { lit = value; Invalidate(true); } } }
    public bool Rec { get { return rec; } set { if (rec != value) { rec = value; Invalidate(); } } }
    public Card() { SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true); }
    protected override void OnPaintBackground(PaintEventArgs e) {
        Graphics g = e.Graphics;
        Theme.PaintBg(this, g);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        RectangleF r = new RectangleF(2, 2, Width - 5, Height - 5);
        using (GraphicsPath p = Palette.Round(r, 15)) {
            if (lit) {
                using (LinearGradientBrush b = new LinearGradientBrush(r, Color.FromArgb(255, 50, 35, 27), Color.FromArgb(255, 36, 28, 23), 90f)) g.FillPath(b, p);
            } else {
                using (LinearGradientBrush b = new LinearGradientBrush(r, Color.FromArgb(255, 32, 28, 24), Color.FromArgb(255, 25, 22, 19), 90f)) g.FillPath(b, p);
                using (LinearGradientBrush sheen = new LinearGradientBrush(new RectangleF(r.X, r.Y, r.Width, Math.Max(1, r.Height / 2)), Color.FromArgb(16, 255, 230, 205), Color.FromArgb(0, 255, 230, 205), 90f)) {
                    Region old = g.Clip; g.SetClip(p, CombineMode.Intersect); g.FillRectangle(sheen, r.X, r.Y, r.Width, r.Height / 2); g.Clip = old;
                }
            }
            using (Pen pn = new Pen(lit ? Color.FromArgb(215, Palette.Rust) : Color.FromArgb(105, 105, 86, 72), lit ? 1.6f : 1f)) g.DrawPath(pn, p);
        }
        if (lit) {
            RectangleF gr = RectangleF.Inflate(r, 1.5f, 1.5f);
            using (GraphicsPath gp = Palette.Round(gr, 16)) using (Pen gl = new Pen(Color.FromArgb(42, Palette.Rust), 3f)) g.DrawPath(gl, gp);
        }
    }
    protected override void OnPaint(PaintEventArgs e) {
        if (!rec) return;
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        string s = "РЕКОМЕНДУЕТСЯ";
        using (Font f = new Font(Palette.MonoFamily, 7.2f, FontStyle.Bold, GraphicsUnit.Point)) {
            Size sz = TextRenderer.MeasureText(g, s, f, new Size(500, 40), TextFormatFlags.NoPadding);
            RectangleF br = new RectangleF(Width - 100 - 14 - (sz.Width + 16), 21, sz.Width + 16, 23);
            using (GraphicsPath p = Palette.Round(br, 11.5f)) {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(58, 219, 135, 84))) g.FillPath(b, p);
                using (Pen pn = new Pen(Color.FromArgb(112, 219, 135, 84), 1f)) g.DrawPath(pn, p);
            }
            Rectangle tr = Rectangle.Round(br);
            tr.Y += 1;
            TextRenderer.DrawText(g, s, f, tr, Palette.RustSoft, Color.Transparent, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}

// Прокручиваемый список: фон окна «просвечивает» сквозь него.
class GPanel : Panel {
    public GPanel() { SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true); }
    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    protected override void OnScroll(ScrollEventArgs se) { base.OnScroll(se); Invalidate(true); }
    protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); Invalidate(true); }
    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string id);
    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); try { SetWindowTheme(Handle, "DarkMode_Explorer", null); } catch { } }
}

// Кнопка в стиле сайта: Primary — оранжевая градиентная, Secondary — полупрозрачная с тёплой рамкой.
class SiteButton : Control {
    public bool Primary;
    bool hov, down;
    public SiteButton(string t, bool primary) {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent; Text = t; Primary = primary; Height = 46; Cursor = Cursors.Hand;
        Font = new Font(Palette.BodyFamily, primary ? 10.5f : 9.75f, FontStyle.Bold, GraphicsUnit.Point);
    }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { down = true; Invalidate(); } base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        RectangleF r = new RectangleF(2, 2, Width - 5, Height - 5);
        using (GraphicsPath p = Palette.Round(r, 13)) {
            if (!Enabled) {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(255, 30, 26, 23))) g.FillPath(b, p);
                using (Pen pn = new Pen(Color.FromArgb(90, Palette.Line), 1f)) g.DrawPath(pn, p);
            } else if (Primary) {
                Color c1 = down ? Color.FromArgb(255, 154, 108) : hov ? Color.FromArgb(255, 172, 131) : Color.FromArgb(255, 176, 134);
                Color c2 = down ? Color.FromArgb(255, 112, 66) : Color.FromArgb(255, 128, 89);
                using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2), c1, c2, 12f)) g.FillPath(b, p);
                using (Pen pn = new Pen(Color.FromArgb(255, 158, 117), 1.1f)) g.DrawPath(pn, p);
            } else {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(hov ? 38 : 20, 249, 215, 190))) g.FillPath(b, p);
                using (Pen pn = new Pen(hov ? Palette.RustLight : Color.FromArgb(80, 221, 184, 155), 1.1f)) g.DrawPath(pn, p);
            }
        }
        Color tc = !Enabled ? Palette.Dim : Primary ? Palette.RustInk : (hov ? Palette.Ink : Color.FromArgb(238, 228, 216));
        TextRenderer.DrawText(g, Text, Font, Rectangle.Round(r), tc, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

// Сегментированные вкладки категорий, как переключатель режимов на сайте.
class Tabs : Control {
    public int Selected; public string[] Labels = new string[0]; public event EventHandler Changed;
    int hover = -1;
    public Tabs() {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent; Height = 44; Cursor = Cursors.Hand; Font = new Font(Palette.BodyFamily, 9.5f, FontStyle.Bold, GraphicsUnit.Point);
    }
    int Hit(int x) {
        if (Labels.Length == 0) return -1;
        float inner = Width - 8f; float w = (inner - (Labels.Length - 1) * 4f) / Labels.Length;
        for (int i = 0; i < Labels.Length; i++) { float l = 4f + i * (w + 4f); if (x >= l - 2 && x <= l + w + 2) return i; }
        return -1;
    }
    protected override void OnMouseMove(MouseEventArgs e) { int h = Hit(e.X); if (h != hover) { hover = h; Invalidate(); } base.OnMouseMove(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = -1; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) {
        int h = Hit(e.X);
        if (h >= 0 && h != Selected) { Selected = h; Invalidate(); if (Changed != null) Changed(this, EventArgs.Empty); }
        base.OnMouseDown(e);
    }
    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        RectangleF all = new RectangleF(2, 2, Width - 5, Height - 5);
        using (GraphicsPath p = Palette.Round(all, 12)) {
            using (SolidBrush b = new SolidBrush(Color.FromArgb(240, 23, 18, 15))) g.FillPath(b, p);
            using (Pen pn = new Pen(Color.FromArgb(122, 118, 91, 72), 1f)) g.DrawPath(pn, p);
        }
        if (Labels.Length == 0) return;
        float inner = Width - 8f; float w = (inner - (Labels.Length - 1) * 4f) / Labels.Length;
        for (int i = 0; i < Labels.Length; i++) {
            RectangleF r = new RectangleF(4f + i * (w + 4f), 5f, w, Height - 11f);
            using (GraphicsPath p = Palette.Round(r, 9)) {
                if (i == Selected) {
                    using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2), Color.FromArgb(107, 168, 88, 60), Color.FromArgb(100, 174, 82, 55), 35f)) g.FillPath(b, p);
                    using (Pen pn = new Pen(Color.FromArgb(170, 223, 148, 107), 1.1f)) g.DrawPath(pn, p);
                } else if (i == hover) {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(22, 255, 188, 144))) g.FillPath(b, p);
                }
            }
            Color tc = i == Selected ? Color.FromArgb(255, 228, 209) : Palette.Muted;
            TextRenderer.DrawText(g, Labels[i], Font, Rectangle.Round(r), tc, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}

class MainForm : Form {
    const int CatWin = 0, CatGame = 1, CatStart = 2;
    List<Tw> tws = new List<Tw>(); List<Toggle> togs = new List<Toggle>(); List<Card> cards = new List<Card>();
    Label status, countLabel; Tabs tabs; string stateFile; HashSet<string> applied = new HashSet<string>(); int activeTab = 0;

    static string R(string key, string name, string type, string val) { return "reg add \"" + key + "\" /v \"" + name + "\" /t " + type + " /d " + val + " /f"; }
    static string D(string key, string name) { return "reg delete \"" + key + "\" /v \"" + name + "\" /f"; }
    static string J(params string[] c) { return string.Join(" & ", c); }
    void T(int cat, string n, string d, bool rec, string on, string off) { Tw t = new Tw(); t.Cat = cat; t.Name = n; t.Desc = d; t.Rec = rec; t.On = on; t.Off = off; tws.Add(t); }

    void Defs() {
        string gfx = @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers";
        string sp = @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile";
        string gc = @"HKCU\System\GameConfigStore";
        string dc = @"HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection";
        string ms = @"HKCU\Control Panel\Mouse";
        string ds = @"HKCU\Control Panel\Desktop";
        string pf = @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\RustClient.exe\PerfOptions";
        T(CatGame, "Планирование GPU (HAGS)", "Аппаратное ускорение планировщика графики: меньше задержка кадра. Нужна перезагрузка.", true, R(gfx, "HwSchMode", "REG_DWORD", "2"), R(gfx, "HwSchMode", "REG_DWORD", "1"));
        T(CatGame, "MMCSS: приоритет игр", "Отклик системы 0 и приоритет GPU/CPU для игр в профиле мультимедиа.", true,
            J(R(sp, "SystemResponsiveness", "REG_DWORD", "0"), R(sp, "NetworkThrottlingIndex", "REG_DWORD", "4294967295"), R(sp + @"\Tasks\Games", "GPU Priority", "REG_DWORD", "8"), R(sp + @"\Tasks\Games", "Priority", "REG_DWORD", "6"), R(sp + @"\Tasks\Games", "Scheduling Category", "REG_SZ", "High")),
            J(R(sp, "SystemResponsiveness", "REG_DWORD", "20"), R(sp, "NetworkThrottlingIndex", "REG_DWORD", "10"), R(sp + @"\Tasks\Games", "GPU Priority", "REG_DWORD", "2"), R(sp + @"\Tasks\Games", "Priority", "REG_DWORD", "2"), R(sp + @"\Tasks\Games", "Scheduling Category", "REG_SZ", "Medium")));
        T(CatGame, "Приоритет активного окна", "Win32PrioritySeparation = 0x26: больше процессорного времени игре на переднем плане.", true,
            R(@"HKLM\SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", "REG_DWORD", "38"),
            R(@"HKLM\SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", "REG_DWORD", "2"));
        T(CatGame, "Отключить Game DVR / запись", "Выключает фоновую запись Xbox Game Bar, которая отнимает FPS.", true,
            J(R(gc, "GameDVR_Enabled", "REG_DWORD", "0"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", "REG_DWORD", "0"), R(@"HKLM\SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR", "REG_DWORD", "0")),
            J(R(gc, "GameDVR_Enabled", "REG_DWORD", "1"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", "REG_DWORD", "1"), D(@"HKLM\SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR")));
        T(CatGame, "Игровой режим Windows", "Включает Game Mode: меньше фоновой активности во время игры.", true,
            R(@"HKCU\Software\Microsoft\GameBar", "AutoGameModeEnabled", "REG_DWORD", "1"), R(@"HKCU\Software\Microsoft\GameBar", "AutoGameModeEnabled", "REG_DWORD", "0"));
        T(CatGame, "Без оптимизации полного экрана", "Отключает fullscreen optimizations: стабильнее кадры в играх.", true,
            J(R(gc, "GameDVR_FSEBehaviorMode", "REG_DWORD", "2"), R(gc, "GameDVR_DXGIHonorFSEWindowsCompatible", "REG_DWORD", "1")),
            J(R(gc, "GameDVR_FSEBehaviorMode", "REG_DWORD", "0"), R(gc, "GameDVR_DXGIHonorFSEWindowsCompatible", "REG_DWORD", "0")));
        T(CatWin, "Телеметрия выкл.", "Отключает сбор данных и службы DiagTrack / dmwappushservice.", true,
            J(R(dc, "AllowTelemetry", "REG_DWORD", "0"), "sc config DiagTrack start= disabled", "sc stop DiagTrack", "sc config dmwappushservice start= disabled", "sc stop dmwappushservice"),
            J(D(dc, "AllowTelemetry"), "sc config DiagTrack start= auto", "sc start DiagTrack", "sc config dmwappushservice start= demand"));
        T(CatWin, "Схема питания: макс. производительность", "Включает план «Высокая производительность».", true,
            "powercfg /setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c", "powercfg /setactive 381b4222-f694-41f0-9685-ff5bb260df2e");
        T(CatGame, "Rust: высокий приоритет процесса", "RustClient.exe всегда запускается с высоким приоритетом CPU.", true,
            R(pf, "CpuPriorityClass", "REG_DWORD", "3"), "reg delete \"" + pf + "\" /f");
        T(CatGame, "Мышь без ускорения", "Отключает «повышенную точность указателя» — ровный прицел.", true,
            J(R(ms, "MouseSpeed", "REG_SZ", "0"), R(ms, "MouseThreshold1", "REG_SZ", "0"), R(ms, "MouseThreshold2", "REG_SZ", "0")),
            J(R(ms, "MouseSpeed", "REG_SZ", "1"), R(ms, "MouseThreshold1", "REG_SZ", "6"), R(ms, "MouseThreshold2", "REG_SZ", "10")));
        T(CatWin, "Меню без задержки", "Контекстные меню открываются мгновенно.", false, R(ds, "MenuShowDelay", "REG_SZ", "0"), R(ds, "MenuShowDelay", "REG_SZ", "400"));
        T(CatWin, "Без анимации окон", "Отключает анимацию сворачивания/разворачивания окон.", false, R(ds + @"\WindowMetrics", "MinAnimate", "REG_SZ", "0"), R(ds + @"\WindowMetrics", "MinAnimate", "REG_SZ", "1"));
        T(CatStart, "Быстрый запуск программ", "Убирает задержку автозагрузки после входа в систему.", false,
            R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec", "REG_DWORD", "0"), D(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec"));
        T(CatStart, "Отключить гибернацию", "Освобождает место на диске (размером с оперативную память).", false, "powercfg -h off", "powercfg -h on");
        T(CatWin, "Без советов и рекламы Windows", "Отключает рекомендации и рекламу в меню Пуск и на экране блокировки.", false,
            J(R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338388Enabled", "REG_DWORD", "0"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SilentInstalledAppsEnabled", "REG_DWORD", "0"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", "REG_DWORD", "0")),
            J(R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338388Enabled", "REG_DWORD", "1"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SilentInstalledAppsEnabled", "REG_DWORD", "1"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", "REG_DWORD", "1")));
        T(CatWin, "Показывать расширения файлов", "Удобнее и безопаснее: видно .exe, .zip и т.д.", false,
            R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", "REG_DWORD", "0"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", "REG_DWORD", "1"));
    }

    static void Run(string cmd, bool ps) {
        ProcessStartInfo si = ps ? new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command \"" + cmd + "\"") : new ProcessStartInfo("cmd.exe", "/c " + cmd);
        si.CreateNoWindow = true; si.UseShellExecute = false; si.WindowStyle = ProcessWindowStyle.Hidden;
        try { Process p = Process.Start(si); p.WaitForExit(120000); } catch { }
    }

    Panel list;
    public MainForm() {
        Text = "LabOpti"; ClientSize = new Size(1100, 840); StartPosition = FormStartPosition.CenterScreen; DoubleBuffered = true; ResizeRedraw = true;
        BackColor = Palette.Bg; ForeColor = Palette.Ink; Font = new Font(Palette.BodyFamily, 9.75f, FontStyle.Regular, GraphicsUnit.Point);
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        MinimumSize = new Size(880, 600); Opacity = 0;
        Theme.Build(ClientSize);
#if PREVIEW
        stateFile = Path.Combine(Path.GetTempPath(), "labopti-preview-state.txt");
        int initTab = 0; int.TryParse(Environment.GetEnvironmentVariable("LABOPTI_PREVIEW_TAB") ?? "0", out initTab);
        if (initTab >= 0 && initTab <= 2) activeTab = initTab;
#else
        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LabOpti");
        Directory.CreateDirectory(dir); stateFile = Path.Combine(dir, "state.txt");
#endif
        Defs();
        HashSet<string> on = applied;
        if (File.Exists(stateFile)) foreach (string l in File.ReadAllLines(stateFile)) on.Add(l);

        BrandIcon icon = new BrandIcon(); icon.Location = new Point(30, 20); Controls.Add(icon);
        BrandTitle logo = new BrandTitle(); logo.Location = new Point(90, 14); Controls.Add(logo);
        Kicker kick = new Kicker("RUSTLAB / УТИЛИТА ДЛЯ WINDOWS"); kick.Location = new Point(92, 56); kick.Width = 420; Controls.Add(kick);

        SiteButton b1 = new SiteButton("Точка восстановления", false); b1.Width = 232; b1.Location = new Point(30, 100); Controls.Add(b1);
        SiteButton b2 = new SiteButton("Рекомендованные", false); b2.Width = 190; b2.Location = new Point(272, 100); Controls.Add(b2);
        SiteButton b3 = new SiteButton("Очистить временные файлы", false); b3.Width = 252; b3.Location = new Point(472, 100); Controls.Add(b3);
        SiteButton bA = new SiteButton("Применить", true); bA.Width = 200; bA.Height = 48; bA.Location = new Point(ClientSize.Width - 230, 100); bA.Anchor = AnchorStyles.Top | AnchorStyles.Right; Controls.Add(bA);
        bA.Click += delegate { ApplyAll(); };

        tabs = new Tabs(); tabs.Labels = new string[] { "Windows", "Игры", "Запуск" }; tabs.Location = new Point(30, 168); tabs.Size = new Size(384, 44); Controls.Add(tabs);
        tabs.Changed += delegate { activeTab = tabs.Selected; Relayout(); };

        countLabel = new Label(); countLabel.AutoSize = false; countLabel.Size = new Size(300, 22); countLabel.Location = new Point(430, 179); countLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left; countLabel.BackColor = Color.Transparent; countLabel.ForeColor = Palette.Dim; countLabel.Font = new Font(Palette.MonoFamily, 8.25f, FontStyle.Bold, GraphicsUnit.Point); countLabel.TextAlign = ContentAlignment.MiddleLeft; Controls.Add(countLabel);

        list = new GPanel(); list.AutoScroll = true; list.Location = new Point(26, 230); list.Size = new Size(ClientSize.Width - 52, ClientSize.Height - 230 - 62);
        list.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; Controls.Add(list);

        status = new Label(); status.AutoSize = false; status.Size = new Size(ClientSize.Width - 60, 28); status.Location = new Point(30, ClientSize.Height - 44); status.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; status.ForeColor = Palette.Muted; status.BackColor = Color.Transparent; status.Font = new Font(Palette.MonoFamily, 8.5f, FontStyle.Regular, GraphicsUnit.Point); status.TextAlign = ContentAlignment.MiddleLeft; status.Text = "Готово. Выберите параметры и нажмите «Применить»."; Controls.Add(status);

        int y = 2;
        for (int i = 0; i < tws.Count; i++) {
            Tw t = tws[i]; int idx = i;
            Card c = new Card(); c.Rec = t.Rec; c.Location = new Point(0, y); c.Size = new Size(list.Width - 28, 84); c.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Label n = new Label(); n.Text = t.Name; n.Font = new Font(Palette.TitleFamily, 12.5f, FontStyle.Bold, GraphicsUnit.Point); n.ForeColor = Palette.Ink; n.BackColor = Color.Transparent; n.AutoSize = true; n.Location = new Point(24, 14); c.Controls.Add(n);
            Label d = new Label(); d.Text = t.Desc; d.ForeColor = Palette.Muted; d.BackColor = Color.Transparent; d.AutoSize = false; d.Font = new Font(Palette.BodyFamily, 9.5f, FontStyle.Regular, GraphicsUnit.Point); d.Size = new Size(c.Width - 160, 32); d.Location = new Point(24, 42); d.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; c.Controls.Add(d);
            Toggle tg = new Toggle(); tg.Location = new Point(c.Width - 98, 24); tg.Anchor = AnchorStyles.Top | AnchorStyles.Right; tg.Set(on.Contains(t.Name)); c.Lit = tg.Checked;
            tg.Changed += delegate { if (!IsAdmin()) { togs[idx].Set(!togs[idx].Checked); AdminErr(); return; } status.Text = "Изменения отмечены, но не применены. Нажмите «Применить»."; };
            tg.Changed += delegate { ((Card)togs[idx].Parent).Lit = togs[idx].Checked; };
            c.Controls.Add(tg); togs.Add(tg); cards.Add(c); list.Controls.Add(c); y += 90;
        }
        tabs.Selected = activeTab; Relayout();

        Timer fade = new Timer(); fade.Interval = 15;
        fade.Tick += delegate { Opacity = Math.Min(1.0, Opacity + 0.07); if (Opacity >= 1.0) fade.Stop(); };
        Shown += delegate { fade.Start(); };
        b1.Click += delegate { status.Text = "Создаю точку восстановления..."; Application.DoEvents(); Run("Enable-ComputerRestore -Drive 'C:\\'; Checkpoint-Computer -Description 'LabOpti' -RestorePointType MODIFY_SETTINGS", true); status.Text = "Точка восстановления создана (если Windows не ограничила частоту)."; };
        b2.Click += delegate { if (!IsAdmin()) { AdminErr(); return; } for (int i = 0; i < tws.Count; i++) if (tws[i].Rec && !togs[i].Checked) { togs[i].Set(true); cards[i].Lit = true; } status.Text = "Рекомендованные отмечены. Нажмите «Применить»."; };
        b3.Click += delegate { status.Text = "Чищу..."; Application.DoEvents(); Run("del /q /f /s \"%TEMP%\\*\" & del /q /f /s \"C:\\Windows\\Temp\\*\" & del /q /f /s \"C:\\Windows\\Prefetch\\*\"", false); status.Text = "Временные файлы очищены."; };
    }

    void Relayout() {
        list.AutoScrollPosition = new Point(0, 0);
        int y = 2, shown = 0;
        for (int i = 0; i < cards.Count; i++) {
            bool vis = tws[i].Cat == activeTab;
            cards[i].Visible = vis;
            if (vis) { cards[i].Location = new Point(0, y); y += 90; shown++; }
        }
        list.AutoScrollMinSize = new Size(0, y + 2);
        countLabel.Text = "ПОКАЗАНО " + shown + " ИЗ " + tws.Count + " ПАРАМЕТРОВ";
        list.Invalidate(true);
    }

    void Apply(int i, bool on) {
        Cursor = Cursors.WaitCursor; status.Text = (on ? "Применяю: " : "Откатываю: ") + tws[i].Name; Application.DoEvents();
        Run(on ? tws[i].On : tws[i].Off, false);
        List<string> l = new List<string>(); for (int k = 0; k < tws.Count; k++) if (togs[k].Checked) l.Add(tws[k].Name);
        File.WriteAllLines(stateFile, l.ToArray());
        Cursor = Cursors.Default; status.Text = (on ? "Включено: " : "Выключено: ") + tws[i].Name + " — для части твиков нужна перезагрузка.";
    }

    static bool IsAdmin() {
#if PREVIEW
        return true;
#else
        return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
#endif
    }
    void AdminErr() { MessageBox.Show(this, "Ошибка: нужны права администратора.\nЗапустите LabOpti от имени администратора (правой кнопкой по ярлыку → «Запуск от имени администратора»).", "LabOpti", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    void ApplyAll() {
        if (!IsAdmin()) { AdminErr(); return; }
        int n = 0;
        for (int i = 0; i < tws.Count; i++) {
            bool was = applied.Contains(tws[i].Name);
            if (togs[i].Checked != was) { Apply(i, togs[i].Checked); if (togs[i].Checked) applied.Add(tws[i].Name); else applied.Remove(tws[i].Name); n++; }
        }
        if (n == 0) { status.Text = "Нет изменений для применения."; MessageBox.Show(this, "Нет изменений для применения.", "LabOpti", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        status.Text = "Применено твиков: " + n + ". Нужна перезагрузка.";
        MessageBox.Show(this, "Применено твиков: " + n + ".\nДля вступления изменений в силу нужно перезагрузить ПК.", "LabOpti", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    protected override void OnPaintBackground(PaintEventArgs e) {
        if (Theme.Bg == null) { e.Graphics.Clear(BackColor); return; }
        e.Graphics.DrawImageUnscaled(Theme.Bg, 0, 0);
    }
    protected override void OnResize(EventArgs e) {
        base.OnResize(e);
        if (ClientSize.Width > 0 && ClientSize.Height > 0 && (Theme.Bg == null || Theme.Bg.Size != ClientSize)) { Theme.Build(ClientSize); Invalidate(true); }
    }
    // Тёмный заголовок окна в цветах сайта (Windows 10 20H1+ / 11; на старых тихо игнорируется).
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);
    protected override void OnHandleCreated(EventArgs e) {
        base.OnHandleCreated(e);
        try {
            int dark = 1; DwmSetWindowAttribute(Handle, 20, ref dark, 4);
            int cap = 0x00121415; DwmSetWindowAttribute(Handle, 35, ref cap, 4);
            int border = 0x0038404A; DwmSetWindowAttribute(Handle, 34, ref border, 4);
            int txt = 0x00E9F4FA; DwmSetWindowAttribute(Handle, 36, ref txt, 4);
        } catch { }
    }
    [STAThread] static void Main2() { }
    [STAThread] public static void Start() { Application.EnableVisualStyles(); Application.Run(new MainForm()); }
}

static class Program { [STAThread] static void Main() { MainForm.Start(); } }
