using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

class Tw { public string Name, Desc, On, Off, AName, OnLabel, OffLabel; public bool Rec; public int Cat; }
class StartupEntry { public string Name, Command, SourceLabel, FilePath, DisabledPath, RegValueName; public int Kind; public bool IsFolder, Enabled, Desired; }
class UninstallItem { public bool IsService, Pending, Removed; public string Name, Detail, Tag, ProgramCmd, ServiceName; }
class RestorePointInfo { public int Seq; public string Desc, Date; }
class VRow {
    public int Kind; // 0 = section, 1 = toggle, 2 = action
    public string Title, Subtitle, Tag;
    public string BtnText = "Удалить", BtnDoneText = "Вернуть", PendingTag = "БУДЕТ УДАЛЕНО";
    public bool Checked, ToggleOnClick = true, ButtonAccent;
    public float Anim, Intro;
    public int Delay;
    public object Data;
}
class RowEventArgs : EventArgs { public int Index; public RowEventArgs(int i) { Index = i; } }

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

// Мелкие помощники рисования и анимаций.
static class Art {
    public static Color Lerp(Color a, Color b, float t) {
        if (t <= 0f) return a; if (t >= 1f) return b;
        return Color.FromArgb(
            (int)Math.Round(a.A + (b.A - a.A) * t), (int)Math.Round(a.R + (b.R - a.R) * t),
            (int)Math.Round(a.G + (b.G - a.G) * t), (int)Math.Round(a.B + (b.B - a.B) * t));
    }
    public static float EaseOutCubic(float t) {
        if (t <= 0f) return 0f; if (t >= 1f) return 1f;
        float u = 1f - t; return 1f - u * u * u;
    }
    public static float EaseInOut(float t) {
        if (t <= 0f) return 0f; if (t >= 1f) return 1f;
        return t < 0.5f ? 2f * t * t : 1f - (float)Math.Pow(-2f * t + 2f, 2) / 2f;
    }
    // Стрелка «назад / вернуть»: разворот с наконечником.
    public static void UndoArrow(Graphics g, RectangleF r, Color c) {
        using (Pen p = new Pen(c, Math.Max(1.5f, r.Width * 0.115f))) {
            p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
            PointF[] line = new PointF[] {
                new PointF(r.X + r.Width * 0.86f, r.Y + r.Height * 0.80f),
                new PointF(r.X + r.Width * 0.86f, r.Y + r.Height * 0.56f),
                new PointF(r.X + r.Width * 0.62f, r.Y + r.Height * 0.30f),
                new PointF(r.X + r.Width * 0.26f, r.Y + r.Height * 0.30f)
            };
            g.DrawLines(p, line);
            g.DrawLines(p, new PointF[] {
                new PointF(r.X + r.Width * 0.44f, r.Y + r.Height * 0.12f),
                new PointF(r.X + r.Width * 0.24f, r.Y + r.Height * 0.30f),
                new PointF(r.X + r.Width * 0.44f, r.Y + r.Height * 0.48f)
            });
        }
    }
    // Круговая стрелка «обновить».
    public static void RefreshArrow(Graphics g, RectangleF r, Color c) {
        using (Pen p = new Pen(c, Math.Max(1.5f, r.Width * 0.115f))) {
            p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
            RectangleF a = new RectangleF(r.X + r.Width * 0.14f, r.Y + r.Height * 0.14f, r.Width * 0.72f, r.Height * 0.72f);
            g.DrawArc(p, a, -55f, 300f);
            g.DrawLines(p, new PointF[] {
                new PointF(r.X + r.Width * 0.50f, r.Y + r.Height * 0.04f),
                new PointF(r.X + r.Width * 0.80f, r.Y + r.Height * 0.17f),
                new PointF(r.X + r.Width * 0.56f, r.Y + r.Height * 0.43f)
            });
        }
    }
    public static void Plus(Graphics g, RectangleF r, Color c) {
        using (Pen p = new Pen(c, Math.Max(1.5f, r.Width * 0.12f))) {
            p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
            g.DrawLine(p, r.X + r.Width * 0.5f, r.Y + r.Height * 0.18f, r.X + r.Width * 0.5f, r.Y + r.Height * 0.82f);
            g.DrawLine(p, r.X + r.Width * 0.18f, r.Y + r.Height * 0.5f, r.X + r.Width * 0.82f, r.Y + r.Height * 0.5f);
        }
    }
    // Переключатель-пилюля; t = 0 выкл, 1 вкл (плавно анимируется).
    public static void PillToggle(Graphics g, RectangleF r, float t, bool hov) {
        float k = Math.Max(0f, Math.Min(1f, t));
        using (GraphicsPath p = Palette.Round(r, r.Height / 2f)) {
            using (SolidBrush b = new SolidBrush(Color.FromArgb(255, 36, 31, 27))) g.FillPath(b, p);
            if (k > 0.005f) {
                using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2),
                    Color.FromArgb((int)(255 * k), 255, 176, 134), Color.FromArgb((int)(255 * k), 255, 128, 89), 15f)) g.FillPath(b, p);
            }
            Color bc = Lerp(Color.FromArgb(hov ? 175 : 130, hov ? 200 : 90, hov ? 160 : 75, hov ? 130 : 64), Color.FromArgb(190, 255, 176, 145), k);
            using (Pen pn = new Pen(bc, 1.25f)) g.DrawPath(pn, p);
        }
        float ks = r.Height - 8f;
        float e = EaseInOut(k);
        float kx = r.X + 4f + (r.Width - 8f - ks) * e;
        RectangleF knob = new RectangleF(kx, r.Y + 4f, ks, ks);
        if (k > 0.05f) using (SolidBrush gl = new SolidBrush(Color.FromArgb((int)(55 * k), 0, 0, 0))) g.FillEllipse(gl, new RectangleF(knob.X + 1, knob.Y + 2, ks, ks));
        Color kc = Lerp(Color.FromArgb(170, 132, 121, 110), Palette.Ink, Math.Min(1f, k * 1.4f));
        using (SolidBrush kb = new SolidBrush(kc)) g.FillEllipse(kb, knob);
    }
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);
    // Тёмный заголовок окна в цветах сайта (Windows 10 20H1+ / 11; на старых тихо игнорируется).
    public static void DarkTitle(IntPtr h) {
        try {
            int dark = 1; DwmSetWindowAttribute(h, 20, ref dark, 4);
            int cap = 0x00121415; DwmSetWindowAttribute(h, 35, ref cap, 4);
            int border = 0x0038404A; DwmSetWindowAttribute(h, 34, ref border, 4);
            int txt = 0x00E9F4FA; DwmSetWindowAttribute(h, 36, ref txt, 4);
        } catch { }
    }
    public static void OpenUrl(string url) {
        try { ProcessStartInfo si = new ProcessStartInfo(url); si.UseShellExecute = true; Process.Start(si); } catch { }
    }
}

static class Theme {
    public static Bitmap Bg;
    public static Bitmap BuildBitmap(Size s) {
        if (s.Width <= 0 || s.Height <= 0) return new Bitmap(1, 1);
        Bitmap b = new Bitmap(s.Width, s.Height);
        using (Graphics g = Graphics.FromImage(b)) {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Palette.Bg);
            Glow(g, new RectangleF(s.Width * .36f, -s.Height * .55f, s.Width * .95f, s.Height * 1.15f), Color.FromArgb(74, 97, 66, 49));
            Glow(g, new RectangleF(-s.Width * .42f, s.Height * .28f, s.Width * 1.05f, s.Height * 1.05f), Color.FromArgb(38, 85, 64, 49));
            Glow(g, new RectangleF(s.Width * .55f, s.Height * .62f, s.Width * .7f, s.Height * .7f), Color.FromArgb(20, 181, 87, 50));
        }
        return b;
    }
    public static void Build(Size s) {
        if (s.Width <= 0 || s.Height <= 0) return;
        Bitmap old = Bg; Bg = BuildBitmap(s); if (old != null) old.Dispose();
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
    // Если у формы в Tag лежит собственный фон (окно настроек) — используем его.
    public static void PaintBg(Control c, Graphics g) {
        Form f = c.FindForm();
        if (f == null) { g.Clear(Palette.Bg); return; }
        Bitmap bg = f.Tag as Bitmap; if (bg == null) bg = Bg;
        if (bg == null) { g.Clear(Palette.Bg); return; }
        Point o = f.PointToClient(c.PointToScreen(Point.Empty));
        g.DrawImageUnscaled(bg, -o.X, -o.Y);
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

// Заголовок «LabOpti»: Lab — цвет текста, Opti — оранжевый акцент.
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

// Переключатель-пилюля в стиле сайта с анимацией ползунка.
class Toggle : Control {
    public bool Checked;
    float pos; bool hov; Timer tm; DateTime last;
    public event EventHandler Changed;
    public Toggle() {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        BackColor = Color.Transparent; Size = new Size(62, 34); Cursor = Cursors.Hand;
        tm = new Timer(); tm.Interval = 15; last = DateTime.UtcNow;
        tm.Tick += delegate {
            if (!IsHandleCreated) { tm.Stop(); return; }
            float dt = (float)(DateTime.UtcNow - last).TotalMilliseconds; last = DateTime.UtcNow; if (dt <= 0) dt = 15; if (dt > 60) dt = 60;
            float target = Checked ? 1f : 0f; float d = target - pos; float step = dt / 140f;
            if (Math.Abs(d) <= step) { pos = target; tm.Stop(); } else pos += Math.Sign(d) * step;
            Invalidate();
        };
    }
    public void Set(bool v) { Set(v, true); }
    public void Set(bool v, bool animate) {
        Checked = v;
        if (!animate || !IsHandleCreated || !Visible) { pos = v ? 1f : 0f; if (tm != null) tm.Stop(); }
        else { last = DateTime.UtcNow; if (!tm.Enabled) tm.Start(); }
        Invalidate();
    }
    protected override void OnClick(EventArgs e) {
        Checked = !Checked; last = DateTime.UtcNow; if (!tm.Enabled) tm.Start();
        if (Changed != null) Changed(this, e);
        base.OnClick(e);
    }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        Art.PillToggle(g, new RectangleF(3, 5, Width - 6, Height - 10), pos, hov);
    }
}

// Кнопка в стиле сайта: Primary — оранжевая градиентная с бликом и пульсацией, Secondary — стеклянная.
class SiteButton : Control {
    public bool Primary;
    public int IconKind; // 0 нет, 1 стрелка «вернуть», 2 обновить, 3 плюс
    bool pulse, hov, down; float hovT, downT, phase; Timer tm;
    public bool Pulse { get { return pulse; } set { if (pulse != value) { pulse = value; Kick(); } } }
    public SiteButton(string t, bool primary) {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent; Text = t; Primary = primary; Height = 46; Cursor = Cursors.Hand;
        Font = new Font(Palette.BodyFamily, primary ? 10.5f : 9.75f, FontStyle.Bold, GraphicsUnit.Point);
        tm = new Timer(); tm.Interval = 25;
        tm.Tick += delegate {
            if (!IsHandleCreated) { tm.Stop(); return; }
            bool active = false;
            float th = hov ? 1f : 0f, td = down ? 1f : 0f;
            if (Math.Abs(th - hovT) > 0.02f) { hovT += (th - hovT) * 0.28f; active = true; } else hovT = th;
            if (Math.Abs(td - downT) > 0.02f) { downT += (td - downT) * 0.35f; active = true; } else downT = td;
            if (pulse && Enabled) { phase += 0.0105f; if (phase >= 1f) phase -= 1f; active = true; }
            if (active) Invalidate(); else tm.Stop();
        };
    }
    void Kick() { if (IsHandleCreated && Visible) { if (!tm.Enabled) tm.Start(); Invalidate(); } }
    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); if (pulse) Kick(); }
    protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); if (Visible && pulse) Kick(); }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Kick(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; down = false; Kick(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left && Enabled) { down = true; Kick(); } base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { down = false; Kick(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        float press = Art.EaseInOut(downT);
        RectangleF r = new RectangleF(2, 2 + press * 1.2f, Width - 5, Height - 5);
        float hv = Art.EaseInOut(hovT);
        if (Primary && Enabled && pulse) {
            float amp = 0.5f + 0.5f * (float)Math.Sin(phase * Math.PI * 2.0);
            for (int k = 0; k < 2; k++) {
                RectangleF gr = RectangleF.Inflate(r, 2.2f + k * 2.2f, 2.2f + k * 2.2f);
                using (GraphicsPath gp = Palette.Round(gr, 15 + k)) using (Pen gl = new Pen(Color.FromArgb((int)((k == 0 ? 62 : 30) * (0.35f + 0.65f * amp)), Palette.Rust), 2.4f - k * 0.6f)) g.DrawPath(gl, gp);
            }
        }
        using (GraphicsPath p = Palette.Round(r, 13)) {
            if (!Enabled) {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(255, 30, 26, 23))) g.FillPath(b, p);
                using (Pen pn = new Pen(Color.FromArgb(90, Palette.Line), 1f)) g.DrawPath(pn, p);
            } else if (Primary) {
                Color c1 = Art.Lerp(Art.Lerp(Color.FromArgb(255, 176, 134), Color.FromArgb(255, 190, 150), hv), Color.FromArgb(255, 148, 102), press);
                Color c2 = Art.Lerp(Art.Lerp(Color.FromArgb(255, 128, 89), Color.FromArgb(255, 140, 100), hv), Color.FromArgb(255, 106, 60), press);
                using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2), c1, c2, 12f)) g.FillPath(b, p);
                if (pulse) {
                    GraphicsState st = g.Save(); g.SetClip(p, CombineMode.Intersect);
                    float bx = r.X - 80 + (r.Width + 160) * phase;
                    using (SolidBrush sb = new SolidBrush(Color.FromArgb(34, 255, 250, 238))) {
                        g.FillPolygon(sb, new PointF[] {
                            new PointF(bx, r.Y - 6), new PointF(bx + 24, r.Y - 6),
                            new PointF(bx + 4, r.Bottom + 6), new PointF(bx - 20, r.Bottom + 6)
                        });
                    }
                    g.Restore(st);
                }
                using (Pen pn = new Pen(Color.FromArgb(255, 166, 124), 1.1f)) g.DrawPath(pn, p);
                using (Pen top = new Pen(Color.FromArgb(60, 255, 238, 216), 1f)) { GraphicsState st = g.Save(); g.SetClip(p, CombineMode.Intersect); g.DrawLine(top, r.X + 12, r.Y + 1.4f, r.Right - 12, r.Y + 1.4f); g.Restore(st); }
            } else {
                using (SolidBrush b = new SolidBrush(Color.FromArgb((int)(20 + 20 * hv), 249, 215, 190))) g.FillPath(b, p);
                Color bc = Art.Lerp(Color.FromArgb(80, 221, 184, 155), Palette.RustLight, hv);
                using (Pen pn = new Pen(bc, 1.1f)) g.DrawPath(pn, p);
            }
        }
        Color tc = !Enabled ? Palette.Dim : Primary ? Palette.RustInk : Art.Lerp(Color.FromArgb(238, 228, 216), Palette.Ink, hv);
        Size ts = TextRenderer.MeasureText(g, Text, Font, new Size(4000, 200), TextFormatFlags.NoPadding);
        int iconW = 18, gap = 8;
        if (IconKind != 0) {
            int total = iconW + gap + ts.Width;
            int sx = (int)Math.Round(r.X + (r.Width - total) / 2f);
            RectangleF ir = new RectangleF(sx, r.Y + (r.Height - iconW) / 2f, iconW, iconW);
            if (IconKind == 1) Art.UndoArrow(g, ir, tc);
            else if (IconKind == 2) Art.RefreshArrow(g, ir, tc);
            else Art.Plus(g, ir, tc);
            Rectangle tr2 = new Rectangle(sx + iconW + gap, (int)r.Y, ts.Width + 4, (int)r.Height);
            TextRenderer.DrawText(g, Text, Font, tr2, tc, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        } else {
            TextRenderer.DrawText(g, Text, Font, Rectangle.Round(r), tc, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}

// Сегментированные вкладки с плавно переезжающей подсветкой.
class Tabs : Control {
    public int Selected; public string[] Labels = new string[0]; public event EventHandler Changed;
    int hover = -1; float animPos, fromPos, animT = 1f; bool animating; Timer tm; DateTime last;
    public Tabs() {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent; Height = 44; Cursor = Cursors.Hand; Font = new Font(Palette.BodyFamily, 9.75f, FontStyle.Bold, GraphicsUnit.Point);
        tm = new Timer(); tm.Interval = 15;
        tm.Tick += delegate {
            if (!IsHandleCreated) { tm.Stop(); return; }
            float dt = (float)(DateTime.UtcNow - last).TotalMilliseconds; last = DateTime.UtcNow; if (dt <= 0) dt = 15; if (dt > 60) dt = 60;
            animT += dt / 170f; if (animT >= 1f) { animT = 1f; animPos = Selected; animating = false; tm.Stop(); }
            else animPos = fromPos + (Selected - fromPos) * Art.EaseOutCubic(animT);
            Invalidate();
        };
    }
    public void Snap() { animPos = Selected; fromPos = Selected; animT = 1f; animating = false; if (tm != null) tm.Stop(); Invalidate(); }
    RectangleF RectAt(float pos) {
        int n = Labels.Length; if (n == 0) return RectangleF.Empty;
        float inner = Width - 8f; float w = (inner - (n - 1) * 4f) / n;
        return new RectangleF(4f + pos * (w + 4f), 5f, w, Height - 11f);
    }
    int Hit(int x) {
        if (Labels.Length == 0) return -1;
        for (int i = 0; i < Labels.Length; i++) { RectangleF r = RectAt(i); if (x >= r.X - 2 && x <= r.Right + 2) return i; }
        return -1;
    }
    protected override void OnMouseMove(MouseEventArgs e) { int h = Hit(e.X); if (h != hover) { hover = h; Invalidate(); } base.OnMouseMove(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = -1; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) {
        int h = Hit(e.X);
        if (h >= 0 && h != Selected) {
            fromPos = animPos; Selected = h; animT = 0f; animating = true; last = DateTime.UtcNow; if (!tm.Enabled) tm.Start();
            Invalidate(); if (Changed != null) Changed(this, EventArgs.Empty);
        }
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
        for (int i = 0; i < Labels.Length; i++) {
            if (i == hover && i != Selected) {
                RectangleF hr = RectAt(i);
                using (GraphicsPath hp = Palette.Round(hr, 9)) using (SolidBrush hb = new SolidBrush(Color.FromArgb(22, 255, 188, 144))) g.FillPath(hb, hp);
            }
        }
        float pos = animating ? animPos : (float)Selected;
        RectangleF sel = RectAt(pos);
        using (GraphicsPath p = Palette.Round(sel, 9)) {
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(sel.X - 1, sel.Y - 1, sel.Width + 2, sel.Height + 2), Color.FromArgb(107, 168, 88, 60), Color.FromArgb(100, 174, 82, 55), 35f)) g.FillPath(b, p);
            using (Pen pn = new Pen(Color.FromArgb(170, 223, 148, 107), 1.1f)) g.DrawPath(pn, p);
        }
        for (int i = 0; i < Labels.Length; i++) {
            float wgt = Math.Max(0f, 1f - Math.Abs(pos - i)); if (wgt > 1f) wgt = 1f;
            Color tc = Art.Lerp(Palette.Muted, Color.FromArgb(255, 228, 209), wgt);
            TextRenderer.DrawText(g, Labels[i], Font, Rectangle.Round(RectAt(i)), tc, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}

// Стеклянная карточка твика: тёплая рамка, при включении плавно загорается оранжевым.
class Card : Panel {
    bool lit, rec, hov; float litT, hovT; Timer tm; DateTime last;
    public bool Rec { get { return rec; } set { if (rec != value) { rec = value; Invalidate(); } } }
    public bool Lit {
        get { return lit; }
        set {
            lit = value;
            if (!IsHandleCreated || !Visible) { litT = value ? 1f : 0f; if (tm != null) tm.Stop(); }
            else { last = DateTime.UtcNow; if (!tm.Enabled) tm.Start(); }
            Invalidate();
        }
    }
    public void SetLit(bool v, bool animate) {
        lit = v;
        if (!animate || !IsHandleCreated || !Visible) { litT = v ? 1f : 0f; if (tm != null) tm.Stop(); }
        else { last = DateTime.UtcNow; if (!tm.Enabled) tm.Start(); }
        Invalidate();
    }
    public Card() {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        tm = new Timer(); tm.Interval = 15; last = DateTime.UtcNow;
        tm.Tick += delegate {
            if (!Visible) { tm.Stop(); return; }
            float dt = (float)(DateTime.UtcNow - last).TotalMilliseconds; last = DateTime.UtcNow; if (dt <= 0) dt = 15; if (dt > 60) dt = 60;
            bool active = false;
            float tl = lit ? 1f : 0f, dl = tl - litT; float sl = dt / 190f;
            if (Math.Abs(dl) <= sl) litT = tl; else { litT += Math.Sign(dl) * sl; active = true; }
            if (litT != tl) active = true;
            float th = hov ? 1f : 0f, dh = th - hovT; float sh = dt / 160f;
            if (Math.Abs(dh) <= sh) hovT = th; else { hovT += Math.Sign(dh) * sh; active = true; }
            if (hovT != th) active = true;
            if (active) Invalidate(); else tm.Stop();
        };
    }
    protected override void OnMouseEnter(EventArgs e) { hov = true; last = DateTime.UtcNow; if (!tm.Enabled) tm.Start(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; last = DateTime.UtcNow; if (!tm.Enabled) tm.Start(); base.OnMouseLeave(e); }
    protected override void OnPaintBackground(PaintEventArgs e) {
        Graphics g = e.Graphics;
        Theme.PaintBg(this, g);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        RectangleF r = new RectangleF(2, 2, Width - 5, Height - 5);
        float t = Art.EaseInOut(Math.Max(0f, Math.Min(1f, litT)));
        float hv = Art.EaseInOut(Math.Max(0f, Math.Min(1f, hovT)));
        using (GraphicsPath p = Palette.Round(r, 15)) {
            Color topC = Art.Lerp(Color.FromArgb(255, 32, 28, 24), Color.FromArgb(255, 50, 35, 27), t);
            Color botC = Art.Lerp(Color.FromArgb(255, 25, 22, 19), Color.FromArgb(255, 36, 28, 23), t);
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2), topC, botC, 90f)) g.FillPath(b, p);
            if (t < 0.97f) {
                int sa = (int)(16 * (1f - t));
                using (LinearGradientBrush sheen = new LinearGradientBrush(new RectangleF(r.X, r.Y, r.Width, Math.Max(1, r.Height / 2)), Color.FromArgb(sa, 255, 230, 205), Color.FromArgb(0, 255, 230, 205), 90f)) {
                    GraphicsState st = g.Save(); g.SetClip(p, CombineMode.Intersect); g.FillRectangle(sheen, r.X, r.Y, r.Width, r.Height / 2); g.Restore(st);
                }
            }
            Color bc = Art.Lerp(Color.FromArgb(105, 105, 86, 72), Color.FromArgb(215, Palette.Rust), t);
            bc = Art.Lerp(bc, Color.FromArgb(190, 255, 176, 145), hv * 0.4f);
            using (Pen pn = new Pen(bc, 1f + 0.55f * t + 0.25f * hv)) g.DrawPath(pn, p);
        }
        if (t > 0.01f) {
            RectangleF gr = RectangleF.Inflate(r, 1.5f, 1.5f);
            using (GraphicsPath gp = Palette.Round(gr, 16)) using (Pen gl = new Pen(Color.FromArgb((int)(42 * t), Palette.Rust), 3f)) g.DrawPath(gl, gp);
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
            Rectangle tr = Rectangle.Round(br); tr.Y += 1;
            TextRenderer.DrawText(g, s, f, tr, Palette.RustSoft, Color.Transparent, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}

// Прокручиваемый список твиков: фон окна «просвечивает» сквозь него.
class GPanel : Panel {
    public GPanel() { SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true); }
    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    protected override void OnScroll(ScrollEventArgs se) { base.OnScroll(se); Invalidate(true); }
    protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); Invalidate(true); }
    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string id);
    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); try { SetWindowTheme(Handle, "DarkMode_Explorer", null); } catch { } }
}

// Виртуальный список: сам рисует строки (секции, тумблеры, кнопки), поддерживает плавную прокрутку,
// анимацию появления, переключателей и превращения «Удалить» ↔ «Вернуть».
class VirtualList : Control {
    public const int RKSection = 0, RKToggle = 1, RKAction = 2;
    public List<VRow> Rows = new List<VRow>();
    int[] tops = new int[0]; int[] heights = new int[0];
    public int RowHeight = 84, RowGap = 8, SectionH = 36;
    public string EmptyTitle = "Пусто", EmptyText = "";
    public event EventHandler<RowEventArgs> ToggleClicked, ActionClicked;
    float scroll, scrollTarget; int contentH;
    int hoverRow = -1, hoverBtn = 0;
    Timer tm; DateTime last = DateTime.UtcNow; DateTime introStart = DateTime.MinValue; bool introActive;
    bool dragging; float dragOffset;
    Font fTitle = new Font(Palette.TitleFamily, 12.5f, FontStyle.Bold, GraphicsUnit.Point);
    Font fSub = new Font(Palette.BodyFamily, 9.5f, FontStyle.Regular, GraphicsUnit.Point);
    Font fBadge = new Font(Palette.MonoFamily, 7.2f, FontStyle.Bold, GraphicsUnit.Point);
    Font fSection = new Font(Palette.MonoFamily, 8.25f, FontStyle.Bold, GraphicsUnit.Point);
    Font fBtn = new Font(Palette.BodyFamily, 9.5f, FontStyle.Bold, GraphicsUnit.Point);
    Font fEmptyTitle = new Font(Palette.TitleFamily, 13.5f, FontStyle.Bold, GraphicsUnit.Point);
    Font fEmptySub = new Font(Palette.BodyFamily, 9.5f, FontStyle.Regular, GraphicsUnit.Point);
    StringFormat sfBtn;

    public VirtualList() {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        BackColor = Palette.Bg; TabStop = false;
        sfBtn = new StringFormat(); sfBtn.Alignment = StringAlignment.Near; sfBtn.LineAlignment = StringAlignment.Center; sfBtn.FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip;
        tm = new Timer(); tm.Interval = 15;
        tm.Tick += delegate { OnTick(); };
    }
    int CardW { get { return Math.Max(80, Width - 18); } }
    int MaxScroll { get { return Math.Max(0, contentH - Height + 2); } }
    void Recompute() {
        int n = Rows.Count; tops = new int[n]; heights = new int[n]; int y = 2;
        for (int i = 0; i < n; i++) {
            if (Rows[i].Kind == RKSection) { heights[i] = SectionH; tops[i] = y; y += SectionH; }
            else { heights[i] = RowHeight; tops[i] = y; y += RowHeight + RowGap; }
        }
        contentH = y + 2;
        int ms = MaxScroll; if (scroll > ms) scroll = ms; if (scrollTarget > ms) scrollTarget = ms;
    }
    void Kick() { if (IsHandleCreated) { last = DateTime.UtcNow; if (!tm.Enabled) tm.Start(); } }
    public void SetRows(List<VRow> rows, bool animateIntro) {
        Rows = rows ?? new List<VRow>();
        hoverRow = -1; hoverBtn = 0; scroll = 0; scrollTarget = 0; dragging = false; Cursor = Cursors.Default;
        Recompute();
        bool runIntro = animateIntro && IsHandleCreated && Visible;
        int vi = 0;
        for (int i = 0; i < Rows.Count; i++) {
            VRow r = Rows[i]; r.Intro = runIntro ? 0f : 1f;
            r.Delay = r.Kind == RKSection ? 0 : Math.Min(vi++, 12) * 18;
        }
        introActive = runIntro; introStart = DateTime.UtcNow;
        if (runIntro) Kick();
        Invalidate();
    }
    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); }
    protected override void OnResize(EventArgs e) { base.OnResize(e); if (tm == null) return; Recompute(); Invalidate(); }
    public void KickAnim() { Kick(); }
    void OnTick() {
        if (!IsHandleCreated) { tm.Stop(); return; }
        float dt = (float)(DateTime.UtcNow - last).TotalMilliseconds; last = DateTime.UtcNow; if (dt <= 0) dt = 15; if (dt > 60) dt = 60;
        bool need = false, anim = false;
        float step = dt / 165f;
        for (int i = 0; i < Rows.Count; i++) {
            VRow r = Rows[i]; if (r.Kind == RKSection) continue;
            float target = r.Checked ? 1f : 0f;
            if (r.Anim != target) {
                float d = target - r.Anim;
                if (Math.Abs(d) <= step) r.Anim = target; else r.Anim += Math.Sign(d) * Math.Max(step, 0.03f);
                need = true;
                if (r.Anim != target) anim = true;
            }
        }
        if (introActive) {
            double el = (DateTime.UtcNow - introStart).TotalMilliseconds; bool all = true;
            for (int i = 0; i < Rows.Count; i++) {
                VRow r = Rows[i]; double t = (el - r.Delay) / 230.0;
                float ni = t <= 0 ? 0f : t >= 1 ? 1f : Art.EaseOutCubic((float)t);
                if (ni != r.Intro) { r.Intro = ni; need = true; }
                if (ni < 1f) all = false;
            }
            if (all) introActive = false; else anim = true;
        }
        float ds = scrollTarget - scroll;
        if (Math.Abs(ds) > 0.25f) { scroll += ds * Math.Min(1f, dt / 16f * 0.22f); need = true; anim = true; }
        else if (scroll != scrollTarget) { scroll = scrollTarget; need = true; }
        if (!anim && !dragging) tm.Stop();
        if (need) Invalidate();
    }
    void DrawBadge(Graphics g, string text, float rightX, float top, bool warn, float xOff) {
        if (string.IsNullOrEmpty(text)) return;
        Size sz = TextRenderer.MeasureText(g, text, fBadge, new Size(700, 40), TextFormatFlags.NoPadding);
        RectangleF br = new RectangleF(rightX + xOff - (sz.Width + 16), top, sz.Width + 16, 22);
        using (GraphicsPath p = Palette.Round(br, 11f)) {
            Color fill = warn ? Color.FromArgb(72, 255, 128, 89) : Color.FromArgb(58, 219, 135, 84);
            Color border = warn ? Color.FromArgb(160, 255, 128, 89) : Color.FromArgb(112, 219, 135, 84);
            using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, p);
            using (Pen pn = new Pen(border, 1f)) g.DrawPath(pn, p);
        }
        Rectangle tr = Rectangle.Round(br); tr.Y += 1;
        TextRenderer.DrawText(g, text, fBadge, tr, warn ? Color.FromArgb(255, 228, 210) : Palette.RustSoft, Color.Transparent, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
    }
    float BadgeW(Graphics g, string text) { if (string.IsNullOrEmpty(text)) return 0f; return TextRenderer.MeasureText(g, text, fBadge, new Size(700, 40), TextFormatFlags.NoPadding).Width + 16; }

    void DrawSection(Graphics g, VRow row, float top, float xOff) {
        Size sz = TextRenderer.MeasureText(g, row.Title, fSection, new Size(2000, 40), TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, row.Title, fSection, new Point((int)(10 + xOff), (int)(top + 9)), Palette.RustLight, Color.Transparent, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        float lx = 10 + xOff + sz.Width + 12; float ly = top + 9 + sz.Height / 2f; float rx = 2 + CardW + xOff;
        if (rx > lx + 4) using (Pen p = new Pen(Color.FromArgb(120, Palette.Line), 1f)) g.DrawLine(p, lx, ly, rx, ly);
    }

    void DrawToggle(Graphics g, VRow row, int idx, float top, float xOff) {
        float cw = CardW; float k = Art.EaseInOut(Math.Max(0f, Math.Min(1f, row.Anim)));
        RectangleF r = new RectangleF(2 + xOff, top, cw, RowHeight);
        bool hov = hoverRow == idx;
        using (GraphicsPath p = Palette.Round(r, 15)) {
            Color topC = Art.Lerp(Color.FromArgb(32, 28, 24), Color.FromArgb(50, 35, 27), k);
            Color botC = Art.Lerp(Color.FromArgb(25, 22, 19), Color.FromArgb(36, 28, 23), k);
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2), topC, botC, 90f)) g.FillPath(b, p);
            if (k < 0.97f) {
                int sa = (int)(16 * (1f - k));
                using (LinearGradientBrush sheen = new LinearGradientBrush(new RectangleF(r.X, r.Y, r.Width, r.Height / 2f), Color.FromArgb(sa, 255, 230, 205), Color.FromArgb(0, 255, 230, 205), 90f)) {
                    GraphicsState st = g.Save(); g.SetClip(p, CombineMode.Intersect); g.FillRectangle(sheen, r.X, r.Y, r.Width, r.Height / 2f); g.Restore(st);
                }
            }
            Color bc = Art.Lerp(Color.FromArgb(105, 105, 86, 72), Color.FromArgb(215, Palette.Rust), k);
            if (hov) bc = Art.Lerp(bc, Color.FromArgb(190, 255, 176, 145), 0.35f);
            using (Pen pn = new Pen(bc, 1f + 0.55f * k + (hov ? 0.2f : 0f))) g.DrawPath(pn, p);
        }
        if (k > 0.01f) { RectangleF gr = RectangleF.Inflate(r, 1.5f, 1.5f); using (GraphicsPath gp = Palette.Round(gr, 16)) using (Pen gl = new Pen(Color.FromArgb((int)(42 * k), Palette.Rust), 3f)) g.DrawPath(gl, gp); }
        float tx = r.Right - 18 - 56; float ty = top + (RowHeight - 24) / 2f;
        float bRight = tx - 14; float bw = BadgeW(g, row.Tag);
        DrawBadge(g, row.Tag, bRight, top + 15, false, xOff);
        float rightLimit = bw > 0 ? bRight - bw - 10 : tx - 16;
        int titleW = (int)Math.Max(40f, rightLimit - (r.X + 24));
        int subW = (int)Math.Max(40f, rightLimit - (r.X + 24));
        TextRenderer.DrawText(g, row.Title, fTitle, new Rectangle((int)(r.X + 24), (int)(top + 11), titleW, 26), Palette.Ink, Color.Transparent, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, row.Subtitle ?? "", fSub, new Rectangle((int)(r.X + 24), (int)(top + 43), subW, 24), Palette.Muted, Color.Transparent, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        Art.PillToggle(g, new RectangleF(tx, ty, 56, 24), row.Anim, hov && hoverBtn == 1);
    }

    void DrawActionArt(Graphics g, VRow row, RectangleF br, float k, bool hov) {
        float e = row.ButtonAccent ? 1f : Art.EaseInOut(Math.Max(0f, Math.Min(1f, k)));
        Color textColor;
        using (GraphicsPath p = Palette.Round(br, 11)) {
            if (row.ButtonAccent) {
                Color c1 = hov ? Color.FromArgb(255, 190, 150) : Color.FromArgb(255, 176, 134);
                Color c2 = hov ? Color.FromArgb(255, 140, 100) : Color.FromArgb(255, 128, 89);
                using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(br.X - 1, br.Y - 1, br.Width + 2, br.Height + 2), c1, c2, 15f)) g.FillPath(b, p);
                using (Pen pn = new Pen(Color.FromArgb(255, 166, 124), 1.1f)) g.DrawPath(pn, p);
                textColor = Palette.RustInk;
            } else {
                float hv = hov ? 1f : 0f;
                Color topC = Art.Lerp(Color.FromArgb((int)(24 + 20 * hv), 249, 215, 190), Color.FromArgb((int)(74 + 26 * hv), 255, 128, 89), e);
                Color botC = Art.Lerp(Color.FromArgb((int)(16 + 12 * hv), 249, 215, 190), Color.FromArgb((int)(58 + 24 * hv), 232, 104, 68), e);
                using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(br.X - 1, br.Y - 1, br.Width + 2, br.Height + 2), topC, botC, 90f)) g.FillPath(b, p);
                Color border = Art.Lerp(hov ? Palette.RustLight : Color.FromArgb(135, 221, 184, 155), Color.FromArgb(220, 255, 176, 145), e);
                using (Pen pn = new Pen(border, 1.1f + 0.35f * e)) g.DrawPath(pn, p);
                textColor = Art.Lerp(hov ? Palette.Ink : Color.FromArgb(238, 228, 216), Color.FromArgb(255, 238, 224), e);
                if (e > 0.02f) {
                    RectangleF gr = RectangleF.Inflate(br, 1.5f, 1.5f);
                    using (GraphicsPath gp = Palette.Round(gr, 12)) using (Pen gl = new Pen(Color.FromArgb((int)(36 * e), Palette.Rust), 2.6f)) g.DrawPath(gl, gp);
                }
            }
        }
        float iconW = 16f, gap = 7f;
        if (row.ButtonAccent) {
            float tw = g.MeasureString(row.BtnText, fBtn, 1000, sfBtn).Width;
            float total = iconW + gap + tw; float sx = br.X + (br.Width - total) / 2f;
            Art.UndoArrow(g, new RectangleF(sx, br.Y + (br.Height - iconW) / 2f, iconW, iconW), textColor);
            using (SolidBrush sb = new SolidBrush(textColor)) g.DrawString(row.BtnText, fBtn, sb, new RectangleF(sx + iconW + gap, br.Y - 1f, tw + 8, br.Height), sfBtn);
        } else {
            float twDone = g.MeasureString(row.BtnDoneText, fBtn, 1000, sfBtn).Width;
            float twDel = g.MeasureString(row.BtnText, fBtn, 1000, sfBtn).Width;
            int aDone = (int)Math.Round(255 * e); int aDel = 255 - aDone;
            if (aDone > 2) {
                float total = iconW + gap + twDone; float sx = br.X + (br.Width - total) / 2f;
                Art.UndoArrow(g, new RectangleF(sx, br.Y + (br.Height - iconW) / 2f, iconW, iconW), Color.FromArgb(aDone, textColor));
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(aDone, textColor))) g.DrawString(row.BtnDoneText, fBtn, sb, new RectangleF(sx + iconW + gap, br.Y - 1f, twDone + 8, br.Height), sfBtn);
            }
            if (aDel > 2) {
                float sx = br.X + (br.Width - twDel) / 2f;
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(aDel, textColor))) g.DrawString(row.BtnText, fBtn, sb, new RectangleF(sx, br.Y - 1f, twDel + 8, br.Height), sfBtn);
            }
        }
    }

    void DrawAction(Graphics g, VRow row, int idx, float top, float xOff) {
        float cw = CardW; float k = Art.EaseInOut(Math.Max(0f, Math.Min(1f, row.Anim)));
        bool pending = row.ToggleOnClick && row.Checked;
        float kt = row.ToggleOnClick ? k : 0f;
        RectangleF r = new RectangleF(2 + xOff, top, cw, RowHeight);
        bool hov = hoverRow == idx;
        using (GraphicsPath p = Palette.Round(r, 15)) {
            Color topC = Art.Lerp(Color.FromArgb(32, 28, 24), Color.FromArgb(49, 31, 26), kt);
            Color botC = Art.Lerp(Color.FromArgb(25, 22, 19), Color.FromArgb(36, 25, 21), kt);
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2), topC, botC, 90f)) g.FillPath(b, p);
            if (kt < 0.97f) {
                int sa = (int)(16 * (1f - kt));
                using (LinearGradientBrush sheen = new LinearGradientBrush(new RectangleF(r.X, r.Y, r.Width, r.Height / 2f), Color.FromArgb(sa, 255, 230, 205), Color.FromArgb(0, 255, 230, 205), 90f)) {
                    GraphicsState st = g.Save(); g.SetClip(p, CombineMode.Intersect); g.FillRectangle(sheen, r.X, r.Y, r.Width, r.Height / 2f); g.Restore(st);
                }
            }
            Color bc = Art.Lerp(Color.FromArgb(105, 105, 86, 72), Color.FromArgb(195, Palette.Rust), kt);
            if (hov) bc = Art.Lerp(bc, Color.FromArgb(180, 255, 176, 145), 0.28f);
            using (Pen pn = new Pen(bc, 1f + 0.5f * kt + (hov ? 0.18f : 0f))) g.DrawPath(pn, p);
        }
        if (kt > 0.01f) { RectangleF gr = RectangleF.Inflate(r, 1.5f, 1.5f); using (GraphicsPath gp = Palette.Round(gr, 16)) using (Pen gl = new Pen(Color.FromArgb((int)(36 * kt), Palette.Rust), 3f)) g.DrawPath(gl, gp); }
        RectangleF br = new RectangleF(r.Right - 18 - 132, top + 22, 132, 40);
        string badge = pending ? row.PendingTag : row.Tag;
        float bw = BadgeW(g, badge);
        float bRight = br.X - 14;
        DrawBadge(g, badge, bRight, top + 15, pending, xOff);
        float rightLimit = bw > 0 ? bRight - bw - 10 : br.X - 18;
        int titleW = (int)Math.Max(40f, rightLimit - (r.X + 24));
        TextRenderer.DrawText(g, row.Title, fTitle, new Rectangle((int)(r.X + 24), (int)(top + 11), titleW, 26), Palette.Ink, Color.Transparent, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, row.Subtitle ?? "", fSub, new Rectangle((int)(r.X + 24), (int)(top + 43), titleW, 24), Palette.Muted, Color.Transparent, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        DrawActionArt(g, row, br, row.ToggleOnClick ? row.Anim : 0f, hov && hoverBtn == 1);
    }

    void DrawEmpty(Graphics g) {
        int cy = Math.Max(20, Height / 2 - 30);
        TextRenderer.DrawText(g, EmptyTitle, fEmptyTitle, new Rectangle(20, cy, Width - 40, 30), Palette.Ink, Color.Transparent, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        if (!string.IsNullOrEmpty(EmptyText)) {
            using (Font f = new Font(Palette.BodyFamily, 9.5f, FontStyle.Regular, GraphicsUnit.Point)) {
                TextRenderer.DrawText(g, EmptyText, f, new Rectangle(Math.Max(24, Width / 2 - 320), cy + 36, Math.Min(Width - 48, 640), 48), Palette.Muted, Color.Transparent, TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            }
        }
    }
    float ThumbH() { float th = Height - 12f; if (contentH <= 0) return th; return Math.Max(38f, th * Math.Min(1f, (float)Height / contentH)); }
    void DrawScrollbar(Graphics g) {
        int ms = MaxScroll; if (ms <= 0) return;
        float x = Width - 9f; float ty = 6f; float th = Height - 12f; float thumbH = ThumbH();
        float pos = Math.Max(0f, Math.Min(1f, scroll / ms)) * (th - thumbH);
        using (GraphicsPath tp = Palette.Round(new RectangleF(x + 1, ty, 4, th), 2)) using (SolidBrush tb = new SolidBrush(Color.FromArgb(26, 255, 235, 220))) g.FillPath(tb, tp);
        using (GraphicsPath p = Palette.Round(new RectangleF(x, ty + pos, 6, thumbH), 3)) using (SolidBrush b = new SolidBrush(dragging ? Color.FromArgb(200, Palette.RustLight) : Color.FromArgb(135, 172, 154, 138))) g.FillPath(b, p);
    }
    protected override void OnPaintBackground(PaintEventArgs e) { }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics;
        Theme.PaintBg(this, g);
        if (Rows.Count == 0) { DrawEmpty(g); return; }
        g.SmoothingMode = SmoothingMode.AntiAlias;
        for (int i = 0; i < Rows.Count; i++) {
            float top = tops[i] - scroll; int h = heights[i];
            if (top > Height + 30 || top + h < -30) continue;
            VRow row = Rows[i];
            float xOff = introActive ? (1f - row.Intro) * 26f : 0f;
            float yOff = introActive && row.Kind == RKSection ? (1f - row.Intro) * 10f : 0f;
            if (row.Kind == RKSection) DrawSection(g, row, top + yOff, xOff);
            else if (row.Kind == RKToggle) DrawToggle(g, row, i, top, xOff);
            else DrawAction(g, row, i, top, xOff);
        }
        DrawScrollbar(g);
    }
    int RowAt(int y) {
        float cy = y + scroll;
        for (int i = 0; i < Rows.Count; i++) if (cy >= tops[i] && cy < tops[i] + heights[i]) return i;
        return -1;
    }
    RectangleF ToggleHit(int i) { float top = tops[i] - scroll; return new RectangleF(2 + CardW - 18 - 56 - 16, top + 10, 56 + 32, RowHeight - 20); }
    RectangleF ButtonHit(int i) { float top = tops[i] - scroll; return new RectangleF(2 + CardW - 18 - 132, top + 20, 132, 44); }
    void UpdateDrag(int y) {
        float ty = 6f, th = Height - 12f, thumbH = ThumbH(); float maxPos = th - thumbH; if (maxPos <= 0) return;
        float pos = y - dragOffset - ty; if (pos < 0) pos = 0; if (pos > maxPos) pos = maxPos;
        scroll = scrollTarget = (pos / maxPos) * MaxScroll; Invalidate();
    }
    protected override void OnMouseDown(MouseEventArgs e) {
        base.OnMouseDown(e); Focus();
        if (e.Button != MouseButtons.Left) return;
        if (MaxScroll > 0 && e.X >= Width - 16) {
            dragging = true; float ty = 6f, th = Height - 12f, thumbH = ThumbH();
            float tpos = Math.Max(0f, Math.Min(1f, scroll / MaxScroll)) * (th - thumbH);
            if (e.Y >= ty + tpos && e.Y <= ty + tpos + thumbH) dragOffset = e.Y - (ty + tpos); else { dragOffset = thumbH / 2f; UpdateDrag(e.Y); }
            Kick(); return;
        }
        int idx = RowAt(e.Y); if (idx < 0) return;
        VRow row = Rows[idx];
        if (row.Kind == RKToggle) {
            row.Checked = !row.Checked; Kick(); Invalidate();
            if (ToggleClicked != null) ToggleClicked(this, new RowEventArgs(idx));
        } else if (row.Kind == RKAction) {
            if (ButtonHit(idx).Contains(e.X, e.Y)) {
                if (row.ToggleOnClick) { row.Checked = !row.Checked; Kick(); Invalidate(); }
                if (ActionClicked != null) ActionClicked(this, new RowEventArgs(idx));
            }
        }
    }
    protected override void OnMouseMove(MouseEventArgs e) {
        base.OnMouseMove(e);
        if (dragging) { UpdateDrag(e.Y); return; }
        int idx = RowAt(e.Y); int hb = 0; Cursor cur = Cursors.Default;
        if (idx >= 0 && (Rows[idx].Kind == RKToggle || Rows[idx].Kind == RKAction)) {
            cur = Cursors.Hand;
            if (Rows[idx].Kind == RKToggle) hb = ToggleHit(idx).Contains(e.X, e.Y) ? 1 : 0;
            else hb = ButtonHit(idx).Contains(e.X, e.Y) ? 1 : 0;
        }
        if (idx != hoverRow || hb != hoverBtn || Cursor != cur) { hoverRow = idx; hoverBtn = hb; Cursor = cur; Invalidate(); }
    }
    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); if (FindForm() != null && FindForm().ContainsFocus) Focus(); }
    protected override void OnMouseLeave(EventArgs e) {
        base.OnMouseLeave(e);
        if (dragging) return;
        if (hoverRow != -1 || hoverBtn != 0) { hoverRow = -1; hoverBtn = 0; Cursor = Cursors.Default; Invalidate(); }
    }
    protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); if (dragging) { dragging = false; Kick(); Invalidate(); } }
    protected override void OnMouseWheel(MouseEventArgs e) {
        base.OnMouseWheel(e);
        int ms = MaxScroll; if (ms <= 0) return;
        scrollTarget -= (e.Delta / 120f) * 2.2f * (RowHeight + RowGap);
        if (scrollTarget < 0) scrollTarget = 0; if (scrollTarget > ms) scrollTarget = ms;
        Kick();
    }
}

// Всплывающее уведомление внизу окна (например, про запуск от имени администратора).
class Toast : Control {
    string msg = ""; float anim; int state; DateTime holdUntil; Timer tm; int baseY;
    public Toast() {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Palette.Bg; Visible = false; Font = new Font(Palette.BodyFamily, 10.5f, FontStyle.Bold, GraphicsUnit.Point);
        tm = new Timer(); tm.Interval = 15;
        tm.Tick += delegate {
            if (!IsHandleCreated) { tm.Stop(); return; }
            if (state == 1) {
                anim += 15f / 150f;
                if (anim >= 1f) { anim = 1f; state = 2; holdUntil = DateTime.UtcNow.AddMilliseconds(2900); }
            } else if (state == 2) {
                if (DateTime.UtcNow >= holdUntil) state = 3;
            } else if (state == 3) {
                anim -= 15f / 140f;
                if (anim <= 0f) { anim = 0f; state = 0; tm.Stop(); Visible = false; return; }
            }
            float e = Art.EaseOutCubic(Math.Max(0f, Math.Min(1f, anim)));
            Location = new Point(Left, baseY + (int)Math.Round((1f - e) * 16f));
            Invalidate();
        };
    }
    void UpdateRegion() {
        using (GraphicsPath p = Palette.Round(new RectangleF(0, 0, Width, Height), Height / 2f - 1f)) {
            Region old = Region; Region = new Region(p); if (old != null) old.Dispose();
        }
    }
    public void ShowMessage(string text, int centerX, int bottomY) {
        msg = text;
        Size sz = TextRenderer.MeasureText(msg, Font, new Size(4000, 100), TextFormatFlags.NoPadding);
        int w = Math.Max(280, sz.Width + 86); int h = 52;
        Size = new Size(w, h); baseY = bottomY - h;
        Location = new Point(centerX - w / 2, baseY + 16);
        UpdateRegion();
        state = 1; anim = 0f; Visible = true; BringToFront();
        if (!tm.Enabled) tm.Start();
        Invalidate();
    }
    public void Reposition(int centerX, int bottomY) {
        if (!Visible || state == 0) return;
        baseY = bottomY - Height;
        float e = Art.EaseOutCubic(Math.Max(0f, Math.Min(1f, anim)));
        Location = new Point(centerX - Width / 2, baseY + (int)Math.Round((1f - e) * 16f));
    }
    protected override void OnPaintBackground(PaintEventArgs e) { }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics;
        Theme.PaintBg(this, g);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float a = Art.EaseOutCubic(Math.Max(0f, Math.Min(1f, anim)));
        RectangleF r = new RectangleF(1, 1, Width - 3, Height - 3);
        using (GraphicsPath p = Palette.Round(r, r.Height / 2f)) {
            using (SolidBrush b = new SolidBrush(Color.FromArgb((int)(244 * a), 34, 25, 21))) g.FillPath(b, p);
            using (Pen pn = new Pen(Color.FromArgb((int)(215 * a), Palette.Rust), 1.4f)) g.DrawPath(pn, p);
        }
        float ix = 18f, iy = (Height - 22f) / 2f;
        using (SolidBrush b = new SolidBrush(Color.FromArgb((int)(255 * a), Palette.Rust))) g.FillEllipse(b, ix, iy, 22, 22);
        using (Font fi = new Font(Palette.BodyFamily, 11f, FontStyle.Bold, GraphicsUnit.Point)) {
            using (StringFormat sf = new StringFormat()) {
                sf.Alignment = StringAlignment.Center; sf.LineAlignment = StringAlignment.Center;
                using (SolidBrush tb = new SolidBrush(Color.FromArgb((int)(255 * a), Palette.RustInk))) g.DrawString("!", fi, tb, new RectangleF(ix, iy - 1f, 22, 22), sf);
            }
        }
        Color tc = Art.Lerp(Color.FromArgb(34, 25, 21), Palette.RustSoft, a);
        TextRenderer.DrawText(g, msg, Font, new Rectangle(50, 0, Width - 66, Height), tc, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}

// Кнопка «Меню» с тремя полосками: при открытии полоски плавно превращаются в крестик.
class MenuButton : Control {
    bool open, hov, down; float openT, hovT; Timer tm;
    public bool Open { get { return open; } set { if (open != value) { open = value; Kick(); Invalidate(); } } }
    public MenuButton() {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent; Size = new Size(122, 44); Cursor = Cursors.Hand;
        Font = new Font(Palette.BodyFamily, 10f, FontStyle.Bold, GraphicsUnit.Point);
        tm = new Timer(); tm.Interval = 25;
        tm.Tick += delegate {
            if (!IsHandleCreated) { tm.Stop(); return; }
            bool active = false;
            float to = open ? 1f : 0f; if (Math.Abs(to - openT) > 0.015f) { openT += (to - openT) * 0.25f; active = true; } else openT = to;
            float th = hov ? 1f : 0f; if (Math.Abs(th - hovT) > 0.02f) { hovT += (th - hovT) * 0.28f; active = true; } else hovT = th;
            if (active) Invalidate(); else tm.Stop();
        };
    }
    void Kick() { if (IsHandleCreated && Visible) { if (!tm.Enabled) tm.Start(); Invalidate(); } }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Kick(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; down = false; Kick(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { down = true; Invalidate(); } base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        float hv = Art.EaseInOut(Math.Max(0f, Math.Min(1f, hovT)));
        float eo = Art.EaseInOut(Math.Max(0f, Math.Min(1f, openT)));
        RectangleF r = new RectangleF(2, 2 + (down ? 1f : 0f), Width - 5, Height - 5);
        using (GraphicsPath p = Palette.Round(r, 13)) {
            using (SolidBrush b = new SolidBrush(Color.FromArgb((int)(22 + 24 * hv + 26 * eo), 249, 215, 190))) g.FillPath(b, p);
            Color bc = Art.Lerp(Color.FromArgb(80, 221, 184, 155), Palette.RustLight, Math.Max(hv, eo));
            using (Pen pn = new Pen(bc, 1.1f)) g.DrawPath(pn, p);
        }
        Color ic = Art.Lerp(Color.FromArgb(238, 228, 216), Palette.RustLight, Math.Max(hv, eo));
        float cx = 27f, cy = r.Y + r.Height / 2f; float x1 = cx - 9f, x2 = cx + 9f;
        using (Pen p = new Pen(ic, 1.9f)) {
            p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
            PointF t1 = new PointF(x1 + (cx - 6f - x1) * eo, cy - 5.5f + (cy - 6f - (cy - 5.5f)) * eo);
            PointF t2 = new PointF(x2 + (cx + 6f - x2) * eo, cy - 5.5f + (cy + 6f - (cy - 5.5f)) * eo);
            g.DrawLine(p, t1, t2);
            PointF b1 = new PointF(x1 + (cx - 6f - x1) * eo, cy + 5.5f + (cy + 6f - (cy + 5.5f)) * eo);
            PointF b2 = new PointF(x2 + (cx + 6f - x2) * eo, cy + 5.5f + (cy - 6f - (cy + 5.5f)) * eo);
            g.DrawLine(p, b1, b2);
            if (eo < 0.98f) {
                int ma = (int)(255 * (1f - eo));
                using (Pen mp = new Pen(Color.FromArgb(ma, ic), 1.9f)) {
                    float mx1 = x1 + 2f * eo, mx2 = x2 - 2f * eo;
                    mp.StartCap = LineCap.Round; mp.EndCap = LineCap.Round;
                    g.DrawLine(mp, mx1, cy, mx2, cy);
                }
            }
        }
        Color tc = Art.Lerp(Color.FromArgb(238, 228, 216), Palette.Ink, Math.Max(hv, eo));
        TextRenderer.DrawText(g, "Меню", Font, new Rectangle(46, (int)r.Y, 50, (int)r.Height), tc, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        float chx = Width - 22f, chy = cy;
        GraphicsState st = g.Save(); g.TranslateTransform(chx, chy); g.RotateTransform(180f * eo);
        using (Pen cp = new Pen(Art.Lerp(Palette.Muted, Palette.RustLight, Math.Max(hv, eo)), 1.6f)) {
            cp.StartCap = LineCap.Round; cp.EndCap = LineCap.Round; cp.LineJoin = LineJoin.Round;
            g.DrawLines(cp, new PointF[] { new PointF(-4f, -2f), new PointF(0f, 2f), new PointF(4f, -2f) });
        }
        g.Restore(st);
    }
}

class PopupItem {
    public string Label; public int Action; public bool SeparatorBefore, External;
    public PopupItem(string label, int action, bool sep, bool ext) { Label = label; Action = action; SeparatorBefore = sep; External = ext; }
}

// Выпадающее меню в стиле сайта: тёмное стекло, оранжевая подсветка, плавное появление.
class PopupMenu : Control {
    public List<PopupItem> Items = new List<PopupItem>();
    public event Action<int> ItemClicked;
    Rectangle[] rects = new Rectangle[0];
    int hover = -1; float anim; int state; Timer tm; const int W = 256, ItemH = 44, SepH = 9, PadY = 7;
    public bool IsOpen { get { return state != 0; } }
    public bool IsClosing { get { return state == 3; } }
    public PopupMenu() {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Palette.Bg; Visible = false;
        tm = new Timer(); tm.Interval = 15;
        tm.Tick += delegate {
            float dt = 15f;
            if (state == 1) { anim += dt / 140f; if (anim >= 1f) { anim = 1f; state = 2; tm.Stop(); } } else if (state == 3) { anim -= dt / 120f; if (anim <= 0f) { anim = 0f; state = 0; tm.Stop(); Visible = false; } }
            Invalidate();
        };
    }
    void UpdateRegion() {
        using (GraphicsPath p = Palette.Round(new RectangleF(0, 0, Width, Height), 14f)) { Region old = Region; Region = new Region(p); if (old != null) old.Dispose(); }
    }
    public void SetItems(List<PopupItem> items) {
        Items = items; rects = new Rectangle[items.Count]; int y = PadY;
        for (int i = 0; i < items.Count; i++) {
            if (items[i].SeparatorBefore && i > 0) y += SepH;
            rects[i] = new Rectangle(8, y, W - 16, ItemH); y += ItemH;
        }
        Size = new Size(W, y + PadY); UpdateRegion(); Invalidate();
    }
    public void ShowAt(Point topLeft) {
        Location = topLeft; state = 1; anim = 0f; hover = -1; Visible = true; BringToFront(); UpdateRegion();
        if (!tm.Enabled) tm.Start(); Invalidate();
    }
    public void CloseMenu() { if (state == 0 || state == 3) return; state = 3; if (!tm.Enabled) tm.Start(); }
    int ItemAt(int x, int y) {
        if (y < 0) return -1; int cy = y - (int)Math.Round((1f - Art.EaseOutCubic(Math.Max(0f, Math.Min(1f, anim)))) * 8f);
        for (int i = 0; i < rects.Length; i++) if (rects[i].Contains(x, cy)) return i;
        return -1;
    }
    protected override void OnMouseMove(MouseEventArgs e) {
        base.OnMouseMove(e);
        int h = state == 3 ? -1 : ItemAt(e.X, e.Y);
        if (h != hover) { hover = h; Cursor = h >= 0 ? Cursors.Hand : Cursors.Default; Invalidate(); }
    }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); if (hover != -1) { hover = -1; Cursor = Cursors.Default; Invalidate(); } }
    protected override void OnMouseDown(MouseEventArgs e) {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left || state == 3) return;
        int idx = ItemAt(e.X, e.Y);
        if (idx >= 0 && ItemClicked != null) ItemClicked(Items[idx].Action);
    }
    protected override void OnPaintBackground(PaintEventArgs e) { }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        Color bgTop = Color.FromArgb(34, 29, 25), bgBot = Color.FromArgb(21, 17, 14);
        using (LinearGradientBrush bg = new LinearGradientBrush(new Rectangle(0, 0, Width, Height), bgTop, bgBot, 90f)) g.FillRectangle(bg, 0, 0, Width, Height);
        float a = Art.EaseOutCubic(Math.Max(0f, Math.Min(1f, anim)));
        GraphicsState st = g.Save(); g.TranslateTransform(0, (1f - a) * 8f);
        Color sepC = Art.Lerp(bgTop, Color.FromArgb(120, Palette.Line), a);
        for (int i = 0; i < Items.Count; i++) {
            PopupItem it = Items[i]; Rectangle r = rects[i];
            if (it.SeparatorBefore && i > 0) { int sy = r.Y - SepH / 2 - 1; using (Pen sp = new Pen(sepC, 1f)) g.DrawLine(sp, 18, sy, Width - 18, sy); }
            bool hov = i == hover && state != 3;
            if (hov) {
                RectangleF hr = new RectangleF(r.X, r.Y + 2, r.Width, r.Height - 4);
                using (GraphicsPath p = Palette.Round(hr, 10)) {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb((int)(36 * a), Palette.Rust))) g.FillPath(b, p);
                    using (Pen pn = new Pen(Color.FromArgb((int)(120 * a), Palette.Rust), 1f)) g.DrawPath(pn, p);
                    using (SolidBrush dot = new SolidBrush(Color.FromArgb((int)(255 * a), Palette.Rust))) g.FillEllipse(dot, hr.X + 9, hr.Y + hr.Height / 2 - 2.5f, 5, 5);
                }
            }
            Color tc = Art.Lerp(bgTop, hov ? Palette.Ink : Color.FromArgb(238, 228, 216), a);
            TextRenderer.DrawText(g, it.Label, Font, new Rectangle(r.X + (hov ? 22 : 14), r.Y, r.Width - 46, r.Height), tc, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            if (it.External) {
                Color ac = Art.Lerp(bgTop, hov ? Palette.RustLight : Palette.Muted, a);
                float ex = r.Right - 26, ey = r.Y + r.Height / 2f - 7f;
                using (Pen ap = new Pen(ac, 1.5f)) {
                    ap.StartCap = LineCap.Round; ap.EndCap = LineCap.Round; ap.LineJoin = LineJoin.Round;
                    g.DrawLine(ap, ex, ey + 8f, ex + 8f, ey);
                    g.DrawLines(ap, new PointF[] { new PointF(ex + 1f, ey), new PointF(ex + 8f, ey), new PointF(ex + 8f, ey + 7f) });
                }
            }
        }
        g.Restore(st);
        using (GraphicsPath bp = Palette.Round(new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), 14f)) using (Pen pn = new Pen(Color.FromArgb((int)(170 * a), 133, 106, 86), 1.1f)) g.DrawPath(pn, bp);
    }
}

// Закрывает меню при клике мимо него (но не мимо кнопки «Меню» — её обрабатывает сама кнопка).
class OutsideClickFilter : IMessageFilter {
    public Func<Point, bool> ShouldClose;
    public bool PreFilterMessage(ref Message m) {
        if (m.Msg == 0x0201 || m.Msg == 0x0204 || m.Msg == 0x0207) {
            try { if (ShouldClose != null) ShouldClose(Cursor.Position); } catch { }
        }
        return false;
    }
}

// Экран применения изменений: показывает, что применяется (каждый твик, автозагрузка, удаление),
// а в конце — «Требуется перезагрузка» с кнопкой «Перезагрузить».
class ApplyRow {
    public string Name, Value;
    public int Kind; // 0 — без тумблера, 1 — с мини-тумблером
    public int State; // 0 — выполняется, 1 — готово, 2 — ошибка
    public bool FromPill, PillTo;
    public float Intro, DoneT, PillT;
}
class ApplyOverlay : Control {
    public event EventHandler RebootClicked, ClosedByUser;
    List<ApplyRow> rows = new List<ApplyRow>();
    int total = 1, state, failCount; bool canReboot, rebooting;
    float openT, endT, scroll, scrollTarget;
    int hoverBtn, downBtn; Timer tm; DateTime last = DateTime.UtcNow, shownAt = DateTime.UtcNow;
    Font fKick, fTitle, fCount, fRowName, fRowVal, fHint, fReboot, fSub, fBtn, fBtnSmall;
    public ApplyOverlay() {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        BackColor = Palette.Bg; TabStop = false; Visible = false;
        fKick = new Font(Palette.MonoFamily, 8.5f, FontStyle.Bold, GraphicsUnit.Point);
        fTitle = new Font(Palette.TitleFamily, 22f, FontStyle.Bold, GraphicsUnit.Point);
        fCount = new Font(Palette.MonoFamily, 10f, FontStyle.Bold, GraphicsUnit.Point);
        fRowName = new Font(Palette.TitleFamily, 11.5f, FontStyle.Bold, GraphicsUnit.Point);
        fRowVal = new Font(Palette.BodyFamily, 10.5f, FontStyle.Bold, GraphicsUnit.Point);
        fHint = new Font(Palette.MonoFamily, 7.75f, FontStyle.Regular, GraphicsUnit.Point);
        fReboot = new Font(Palette.TitleFamily, 15.5f, FontStyle.Bold, GraphicsUnit.Point);
        fSub = new Font(Palette.BodyFamily, 9.25f, FontStyle.Regular, GraphicsUnit.Point);
        fBtn = new Font(Palette.BodyFamily, 10.5f, FontStyle.Bold, GraphicsUnit.Point);
        fBtnSmall = new Font(Palette.BodyFamily, 10f, FontStyle.Bold, GraphicsUnit.Point);
        tm = new Timer(); tm.Interval = 15; tm.Tick += delegate { OnTick(); };
    }
    public bool IsRunning { get { return state == 1; } }
    public void Begin(int totalSteps) {
        rows.Clear(); total = Math.Max(1, totalSteps); state = 1; failCount = 0; canReboot = false; rebooting = false;
        openT = 0f; endT = 0f; scroll = 0f; scrollTarget = 0f; hoverBtn = 0; downBtn = 0; shownAt = DateTime.UtcNow;
        Visible = true; BringToFront(); if (IsHandleCreated) { Focus(); } if (!tm.Enabled) tm.Start(); Invalidate();
    }
    public int AddRow(string name, string value, int kind, bool fromPill, bool toPill) {
        ApplyRow r = new ApplyRow(); r.Name = name; r.Value = value; r.Kind = kind; r.State = 0;
        r.FromPill = fromPill; r.PillTo = toPill; r.PillT = fromPill ? 1f : 0f; r.Intro = 0f; r.DoneT = 0f;
        rows.Add(r); scrollTarget = MaxScroll(); Invalidate(); return rows.Count - 1;
    }
    public void CompleteRow(int idx, bool ok, string value) {
        if (idx < 0 || idx >= rows.Count) return;
        ApplyRow r = rows[idx]; r.State = ok ? 1 : 2; if (value != null) r.Value = value;
        if (!ok) r.PillTo = r.FromPill;
        r.DoneT = 0f; Invalidate();
    }
    public void Finish(bool hasChanges, int failures) { state = 2; canReboot = hasChanges; failCount = failures; endT = 0f; hoverBtn = 0; downBtn = 0; Invalidate(); }
    public void MarkRebooting() { rebooting = true; hoverBtn = 0; downBtn = 0; Invalidate(); }
    public void CloseOverlay() { state = 0; rebooting = false; Visible = false; hoverBtn = 0; downBtn = 0; if (tm != null) tm.Stop(); }
    Rectangle CardRect() { int w = Math.Min(760, Math.Max(520, Width - 80)); int h = Math.Min(570, Math.Max(500, Height - 60)); return new Rectangle((Width - w) / 2, (Height - h) / 2, w, h); }
    RectangleF ListRect() { Rectangle c = CardRect(); return new RectangleF(c.X + 24, c.Y + 112, c.Width - 48, 276); }
    float MaxScroll() { float content = rows.Count * 52f + 4f; float ms = content - ListRect().Height; return ms > 0f ? ms : 0f; }
    Rectangle RebootRect() { Rectangle c = CardRect(); int closeW = 118, rebootW = 190, gap = 12; int closeX = c.Right - 32 - closeW; return new Rectangle(closeX - gap - rebootW, c.Y + 452, rebootW, 46); }
    Rectangle CloseRect() { Rectangle c = CardRect(); return new Rectangle(c.Right - 32 - 118, c.Y + 452, 118, 46); }
    int HitButton(int x, int y) {
        if (state != 2 || rebooting) return 0;
        if (CloseRect().Contains(x, y)) return 2;
        if (canReboot && RebootRect().Contains(x, y)) return 1;
        return 0;
    }
    void OnTick() {
        if (!IsHandleCreated || !Visible) { tm.Stop(); return; }
        float dt = (float)(DateTime.UtcNow - last).TotalMilliseconds; last = DateTime.UtcNow; if (dt <= 0) dt = 15f; if (dt > 80) dt = 80f;
        if (openT < 1f) { openT += dt / 220f; if (openT > 1f) openT = 1f; }
        if (state >= 2 && endT < 1f) { endT += dt / 240f; if (endT > 1f) endT = 1f; }
        for (int i = 0; i < rows.Count; i++) {
            ApplyRow r = rows[i];
            if (r.Intro < 1f) { r.Intro += dt / 240f; if (r.Intro > 1f) r.Intro = 1f; }
            if (r.State != 0 && r.DoneT < 1f) { r.DoneT += dt / 260f; if (r.DoneT > 1f) r.DoneT = 1f; }
            float target = (r.State == 1) ? (r.PillTo ? 1f : 0f) : (r.FromPill ? 1f : 0f);
            if (r.Kind == 1) { float d = target - r.PillT; if (Math.Abs(d) < 0.004f) r.PillT = target; else r.PillT += d * Math.Min(1f, dt / 1000f * 8.5f); }
        }
        float ds = scrollTarget - scroll;
        if (Math.Abs(ds) > 0.3f) scroll += ds * Math.Min(1f, dt / 1000f * 13f); else scroll = scrollTarget;
        Invalidate();
    }
    void UpdateCursor(Point p) {
        int h = HitButton(p.X, p.Y);
        if (h != hoverBtn) { hoverBtn = h; Cursor = h != 0 ? Cursors.Hand : Cursors.Default; Invalidate(); }
    }
    protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); UpdateCursor(e.Location); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); if (hoverBtn != 0) { hoverBtn = 0; Cursor = Cursors.Default; Invalidate(); } }
    protected override void OnMouseDown(MouseEventArgs e) {
        base.OnMouseDown(e); if (e.Button != MouseButtons.Left) return;
        Focus(); downBtn = HitButton(e.X, e.Y); Invalidate();
    }
    protected override void OnMouseUp(MouseEventArgs e) {
        base.OnMouseUp(e); if (e.Button != MouseButtons.Left) return;
        int was = downBtn; downBtn = 0;
        if (was != 0 && HitButton(e.X, e.Y) == was) {
            if (was == 2) { CloseOverlay(); if (ClosedByUser != null) ClosedByUser(this, EventArgs.Empty); }
            else if (was == 1) { if (RebootClicked != null) RebootClicked(this, EventArgs.Empty); }
        }
        Invalidate();
    }
    protected override void OnMouseWheel(MouseEventArgs e) {
        base.OnMouseWheel(e);
        float ms = MaxScroll(); if (ms <= 0f) return;
        scrollTarget -= (e.Delta / 120f) * 2.2f * 52f;
        if (scrollTarget < 0f) scrollTarget = 0f; if (scrollTarget > ms) scrollTarget = ms;
    }
    protected override void OnKeyDown(KeyEventArgs e) {
        if (e.KeyCode == Keys.Escape && state == 2 && !rebooting) { CloseOverlay(); if (ClosedByUser != null) ClosedByUser(this, EventArgs.Empty); e.Handled = true; }
        base.OnKeyDown(e);
    }
    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    void DrawSpinner(Graphics g, RectangleF r, Color c, float thick) {
        float start = (float)((DateTime.UtcNow - shownAt).TotalMilliseconds * 0.42 % 360.0);
        using (Pen p = new Pen(c, thick)) { p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; g.DrawArc(p, r.X, r.Y, r.Width, r.Height, start, 250f); }
    }
    void DrawRowIcon(Graphics g, ApplyRow r, RectangleF ir) {
        float pop = Art.EaseOutCubic(Math.Min(1f, r.DoneT));
        if (r.State == 0) {
            using (SolidBrush b = new SolidBrush(Color.FromArgb(32, 255, 150, 110))) g.FillEllipse(b, ir);
            using (Pen p = new Pen(Color.FromArgb(90, 255, 176, 145), 1.2f)) g.DrawEllipse(p, ir);
            DrawSpinner(g, RectangleF.Inflate(ir, -5f, -5f), Palette.RustLight, 2.1f);
        } else if (r.State == 1) {
            float s = 0.86f + 0.14f * pop;
            RectangleF cr = new RectangleF(ir.X + ir.Width * (1f - s) / 2f, ir.Y + ir.Height * (1f - s) / 2f, ir.Width * s, ir.Height * s);
            using (SolidBrush b = new SolidBrush(Color.FromArgb(54, 255, 128, 89))) g.FillEllipse(b, cr);
            using (Pen p = new Pen(Color.FromArgb(190, 255, 150, 112), 1.25f)) g.DrawEllipse(p, cr);
            using (Pen c = new Pen(Palette.RustLight, 2.2f)) {
                c.StartCap = LineCap.Round; c.EndCap = LineCap.Round; c.LineJoin = LineJoin.Round;
                g.DrawLines(c, new PointF[] {
                    new PointF(cr.X + cr.Width * 0.27f, cr.Y + cr.Height * 0.52f),
                    new PointF(cr.X + cr.Width * 0.44f, cr.Y + cr.Height * 0.69f),
                    new PointF(cr.X + cr.Width * 0.75f, cr.Y + cr.Height * 0.34f) });
            }
        } else {
            using (SolidBrush b = new SolidBrush(Color.FromArgb(48, 255, 96, 76))) g.FillEllipse(b, ir);
            using (Pen p = new Pen(Color.FromArgb(200, 255, 120, 98), 1.25f)) g.DrawEllipse(p, ir);
            using (Pen x = new Pen(Color.FromArgb(255, 190, 168), 2.1f)) {
                x.StartCap = LineCap.Round; x.EndCap = LineCap.Round;
                float a = 7.2f, b2 = ir.Width - 7.2f, y1 = ir.Y + 7.2f, y2 = ir.Bottom - 7.2f;
                g.DrawLine(x, ir.X + a, y1, ir.Right - 7.2f, y2); g.DrawLine(x, ir.Right - a, y1, ir.X + 7.2f, y2);
            }
        }
    }
    void DrawRows(Graphics g, RectangleF lr) {
        if (rows.Count == 0) {
            TextRenderer.DrawText(g, "Подготовка…", fSub, Rectangle.Round(lr), Palette.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            return;
        }
        using (GraphicsPath clip = Palette.Round(lr, 14)) {
            GraphicsState st = g.Save(); g.SetClip(clip, CombineMode.Intersect);
            float rowW = lr.Width - 10f;
            for (int i = 0; i < rows.Count; i++) {
                ApplyRow r = rows[i];
                float intro = Art.EaseOutCubic(Math.Min(1f, r.Intro));
                float top = lr.Y + 2f + i * 52f - scroll;
                if (top + 52f < lr.Y - 8f || top > lr.Bottom + 8f) continue;
                int xoff = (int)Math.Round((1f - intro) * 16f);
                RectangleF rr = new RectangleF(lr.X + xoff, top, rowW, 48f);
                using (GraphicsPath p = Palette.Round(rr, 12)) {
                    if (r.State == 0) {
                        using (SolidBrush b = new SolidBrush(Color.FromArgb((int)(28 * intro), 255, 128, 89))) g.FillPath(b, p);
                        using (Pen pn = new Pen(Color.FromArgb((int)(95 * intro), 255, 150, 112), 1f)) g.DrawPath(pn, p);
                    } else if (r.State == 2) {
                        using (SolidBrush b = new SolidBrush(Color.FromArgb((int)(26 * intro), 255, 96, 76))) g.FillPath(b, p);
                        using (Pen pn = new Pen(Color.FromArgb((int)(80 * intro), 255, 120, 98), 1f)) g.DrawPath(pn, p);
                    } else {
                        using (SolidBrush b = new SolidBrush(Color.FromArgb((int)(18 * intro), 250, 230, 210))) g.FillPath(b, p);
                        using (Pen pn = new Pen(Color.FromArgb((int)(38 * intro), 130, 108, 90), 1f)) g.DrawPath(pn, p);
                    }
                }
                RectangleF ir = new RectangleF(rr.X + 14f, rr.Y + (48f - 24f) / 2f, 24f, 24f);
                DrawRowIcon(g, r, ir);
                int tx = (int)(rr.X + 50f); int ty = (int)rr.Y; int th = 48;
                float rightLimit = rr.Right - 16f;
                if (r.Kind == 1) {
                    RectangleF pill = new RectangleF(rr.Right - 16f - 46f, rr.Y + (48f - 20f) / 2f, 46f, 20f);
                    Art.PillToggle(g, pill, r.PillT, false); rightLimit = pill.X - 12f;
                }
                string nm = r.Name + ":";
                int nw = TextRenderer.MeasureText(g, nm, fRowName, new Size(2000, 40), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width;
                TextRenderer.DrawText(g, nm, fRowName, new Rectangle(tx, ty, nw + 2, th), Palette.Ink, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                int vx = tx + nw + 7; int vw = (int)Math.Max(20f, rightLimit - vx);
                Color vc = r.State == 2 ? Color.FromArgb(255, 168, 148) : (r.State == 0 ? Palette.RustSoft : Palette.RustLight);
                if (vc.A < 255) vc = Color.FromArgb(255, vc);
                TextRenderer.DrawText(g, r.Value, fRowVal, new Rectangle(vx, ty, vw, th), vc, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
            g.Restore(st);
        }
        float ms = MaxScroll();
        if (ms > 0f) {
            float trackH = lr.Height - 8f, thumbH = Math.Max(34f, trackH * lr.Height / (rows.Count * 52f + 4f));
            float pos = Math.Max(0f, Math.Min(1f, scroll / ms)) * (trackH - thumbH);
            using (GraphicsPath tp = Palette.Round(new RectangleF(lr.Right - 4f, lr.Y + 4f, 3f, trackH), 1.5f)) using (SolidBrush tb = new SolidBrush(Color.FromArgb(26, 255, 235, 220))) g.FillPath(tb, tp);
            using (GraphicsPath th = Palette.Round(new RectangleF(lr.Right - 5f, lr.Y + 4f + pos, 5f, thumbH), 2.5f)) using (SolidBrush b = new SolidBrush(Color.FromArgb(150, 172, 154, 138))) g.FillPath(b, th);
        }
    }
    void DrawButton(Graphics g, Rectangle r, string text, bool primary, Font font) {
        bool hov = hoverBtn == (primary ? 1 : 2), down = downBtn == (primary ? 1 : 2);
        float dy = down ? 1f : 0f;
        RectangleF rr = new RectangleF(r.X, r.Y + dy, r.Width, r.Height);
        using (GraphicsPath p = Palette.Round(rr, 12)) {
            if (primary) {
                Color c1 = hov ? Color.FromArgb(255, 191, 152) : Color.FromArgb(255, 176, 134);
                Color c2 = hov ? Color.FromArgb(255, 143, 102) : Color.FromArgb(255, 128, 89);
                using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(rr.X - 1, rr.Y - 1, rr.Width + 2, rr.Height + 2), c1, c2, 15f)) g.FillPath(b, p);
                if (!down) using (Pen pn = new Pen(Color.FromArgb(180, 255, 200, 170), 1f)) g.DrawPath(pn, p);
                Rectangle tr2 = Rectangle.Round(rr); tr2.Y -= 1;
                TextRenderer.DrawText(g, text, font, tr2, Palette.RustInk, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            } else {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(hov ? 46 : 22, 249, 215, 190))) g.FillPath(b, p);
                using (Pen pn = new Pen(hov ? Palette.RustLight : Color.FromArgb(125, 221, 184, 155), 1.1f)) g.DrawPath(pn, p);
                Rectangle tr2 = Rectangle.Round(rr); tr2.Y -= 1;
                TextRenderer.DrawText(g, text, font, tr2, hov ? Palette.Ink : Color.FromArgb(238, 228, 216), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
        }
    }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        float open = Art.EaseOutCubic(Math.Max(0f, Math.Min(1f, openT)));
        using (SolidBrush veil = new SolidBrush(Color.FromArgb((int)(178 * open), 10, 9, 8))) g.FillRectangle(veil, 0, 0, Width, Height);
        int yOff = (int)Math.Round((1f - open) * 20f);
        GraphicsState st = g.Save(); g.TranslateTransform(0, yOff);
        Rectangle card = CardRect();
        for (int i = 3; i >= 1; i--) {
            RectangleF sh = new RectangleF(card.X - i * 4, card.Y - i * 3 + 8, card.Width + i * 8, card.Height + i * 6);
            using (GraphicsPath sp = Palette.Round(sh, 18 + i * 4)) using (SolidBrush sb = new SolidBrush(Color.FromArgb(26, 0, 0, 0))) g.FillPath(sb, sp);
        }
        using (GraphicsPath cp = Palette.Round(card, 18)) {
            using (LinearGradientBrush bg = new LinearGradientBrush(new Rectangle(card.X, card.Y - 1, card.Width, card.Height + 2), Color.FromArgb(38, 32, 27), Color.FromArgb(20, 17, 14), 90f)) g.FillPath(bg, cp);
            using (LinearGradientBrush sheen = new LinearGradientBrush(new Rectangle(card.X, card.Y, card.Width, 150), Color.FromArgb(20, 255, 230, 205), Color.FromArgb(0, 255, 230, 205), 90f)) {
                GraphicsState ss = g.Save(); g.SetClip(cp, CombineMode.Intersect); g.FillRectangle(sheen, card.X, card.Y, card.Width, 150); g.Restore(ss);
            }
            if (state == 2 && rebooting) using (Pen glow = new Pen(Color.FromArgb(50, Palette.Rust), 4f)) g.DrawPath(glow, cp);
            using (Pen pn = new Pen(Color.FromArgb(200, 255, 140, 102), 1.2f)) g.DrawPath(pn, cp);
        }
        int px = card.X + 32, pr = card.Right - 32, pw = card.Width - 64;
        TextRenderer.DrawText(g, "RUSTLAB / ПРИМЕНЕНИЕ ИЗМЕНЕНИЙ", fKick, new Point(px, card.Y + 26), Palette.RustLight, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        string title = state == 2 ? ((state == 2 && failCount == 0) ? "Изменения применены" : "Применение завершено") : "Применение изменений";
        if (state == 1) title = "Применение изменений";
        TextRenderer.DrawText(g, title, fTitle, new Rectangle(px, card.Y + 42, pw - 90, 36), Palette.Ink, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        int done = 0; for (int i = 0; i < rows.Count; i++) if (rows[i].State != 0) done++;
        string cnt = done + " / " + total;
        TextRenderer.DrawText(g, cnt, fCount, new Rectangle(pr - 130, card.Y + 42, 130, 36), Palette.Muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        RectangleF track = new RectangleF(px, card.Y + 88, pw, 6);
        using (GraphicsPath tp = Palette.Round(track, 3)) using (SolidBrush tb = new SolidBrush(Color.FromArgb(60, 255, 225, 200))) g.FillPath(tb, tp);
        float prog = total > 0 ? (float)done / total : 0f; if (prog < 0f) prog = 0f; if (prog > 1f) prog = 1f;
        if (prog > 0.005f) {
            RectangleF fill = new RectangleF(px, card.Y + 88, Math.Max(6f, pw * prog), 6);
            using (GraphicsPath fp = Palette.Round(fill, 3)) using (LinearGradientBrush fb = new LinearGradientBrush(new RectangleF(px - 1, fill.Y - 1, pw, 8), Palette.RustLight, Palette.Rust, 0f)) g.FillPath(fb, fp);
        }
        DrawRows(g, ListRect());
        using (Pen dp = new Pen(Color.FromArgb(74, 64, 56), 1f)) g.DrawLine(dp, px, card.Y + 404, pr, card.Y + 404);
        float cy = card.Y + 474f;
        if (state == 1) {
            DrawSpinner(g, new RectangleF(px, cy - 11f, 22f, 22f), Palette.Rust, 2.4f);
            TextRenderer.DrawText(g, "Применяю изменения…", fRowVal, new Rectangle(px + 34, (int)cy - 15, pw - 220, 30), Palette.Ink, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(g, "НЕ ЗАКРЫВАЙТЕ ОКНО", fHint, new Rectangle(pr - 200, (int)cy - 12, 200, 24), Palette.Dim, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        } else if (rebooting) {
            DrawSpinner(g, new RectangleF(px, cy - 18f, 26f, 26f), Palette.Rust, 2.6f);
            TextRenderer.DrawText(g, "Перезагрузка…", fReboot, new Rectangle(px + 40, (int)cy - 24, pw - 60, 30), Palette.Ink, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(g, "Компьютер перезагружается. Не выключайте питание.", fSub, new Rectangle(px + 40, (int)cy + 4, pw - 60, 24), Palette.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        } else {
            float end = Art.EaseOutCubic(Math.Max(0f, Math.Min(1f, endT)));
            Rectangle rb = RebootRect(), cb = CloseRect();
            GraphicsState fs = g.Save(); g.TranslateTransform(0, (1f - end) * 10f);
            int by = card.Y + 452;
            string head = canReboot ? "Требуется перезагрузка" : (failCount > 0 ? "Изменения не применены" : "Готово");
            Color hc = canReboot ? Palette.RustSoft : Palette.Ink;
            TextRenderer.DrawText(g, head, fReboot, new Rectangle(px, card.Y + 432, pw, 30), hc, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            string sub;
            if (canReboot) sub = "Чтобы изменения вступили в силу, перезагрузите компьютер.";
            else sub = "Все выбранные действия завершились с ошибкой.";
            if (failCount > 0 && canReboot) sub += " Не выполнено: " + failCount + ".";
            int subW = pw - (canReboot ? 340 : 140) - 10;
            TextRenderer.DrawText(g, sub, fSub, new Rectangle(px, card.Y + 464, Math.Max(120, subW), 48), Palette.Muted, TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            if (canReboot) DrawButton(g, rb, "Перезагрузить", true, fBtn);
            DrawButton(g, cb, canReboot ? "Позже" : "Закрыть", false, canReboot ? fBtnSmall : fBtn);
            g.Restore(fs);
        }
        g.Restore(st);
    }
}

class MainForm : Form {
    const int CatWin = 0, CatGame = 1, CatStart = 2, CatDel = 3;
    const string AdminMsg = "Перезайдите в программу от имени администратора";
    const int ListTop = 166, ListSide = 26, BottomH = 86;
    List<Tw> tws = new List<Tw>(); List<Toggle> togs = new List<Toggle>(); List<Card> cards = new List<Card>();
    Label status, countLabel; Tabs tabs; string stateFile; HashSet<string> applied = new HashSet<string>(); int activeTab = 0;
    SiteButton bApply, bRec, bClean; MenuButton menuBtn; PopupMenu popup; Toast toast; OutsideClickFilter filter; ApplyOverlay overlay; string lastSummary = "";
    GPanel list; VirtualList startupList, uninstallList;
    List<StartupEntry> startup = new List<StartupEntry>(); List<UninstallItem> uninst = new List<UninstallItem>();
    bool startupLoaded, uninstLoaded;
    Timer tabAnim; DateTime tabAnimStart; bool tabAnimating; const int TabAnimDur = 210;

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
        T(CatWin, "Быстрый запуск программ", "Убирает задержку автозагрузки после входа в систему.", false,
            R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec", "REG_DWORD", "0"), D(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec"));
        T(CatWin, "Отключить гибернацию", "Освобождает место на диске (размером с оперативную память).", false, "powercfg -h off", "powercfg -h on");
        T(CatWin, "Без советов и рекламы Windows", "Отключает рекомендации и рекламу в меню Пуск и на экране блокировки.", false,
            J(R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338388Enabled", "REG_DWORD", "0"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SilentInstalledAppsEnabled", "REG_DWORD", "0"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", "REG_DWORD", "0")),
            J(R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338388Enabled", "REG_DWORD", "1"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SilentInstalledAppsEnabled", "REG_DWORD", "1"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", "REG_DWORD", "1")));
        T(CatWin, "Показывать расширения файлов", "Удобнее и безопаснее: видно .exe, .zip и т.д.", false,
            R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", "REG_DWORD", "0"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", "REG_DWORD", "1"));
    }

    void NameLabels() {
        for (int i = 0; i < tws.Count; i++) {
            Tw t = tws[i]; t.AName = t.Name; t.OnLabel = "Включено"; t.OffLabel = "Выключено";
            switch (t.Name) {
                case "Планирование GPU (HAGS)": t.AName = "HAGS"; t.OnLabel = "Включено"; t.OffLabel = "Выключено"; break;
                case "MMCSS: приоритет игр": t.AName = "MMCSS"; t.OnLabel = "Игровой приоритет"; t.OffLabel = "Выключено"; break;
                case "Приоритет активного окна": t.AName = "Приоритет активного окна"; t.OnLabel = "Выше у игры"; t.OffLabel = "Стандартный"; break;
                case "Отключить Game DVR / запись": t.AName = "Game DVR"; t.OnLabel = "Отключено"; t.OffLabel = "Включено"; break;
                case "Игровой режим Windows": t.AName = "Игровой режим"; t.OnLabel = "Включено"; t.OffLabel = "Выключено"; break;
                case "Без оптимизации полного экрана": t.AName = "Оптимизация полного экрана"; t.OnLabel = "Отключена"; t.OffLabel = "Включена"; break;
                case "Телеметрия выкл.": t.AName = "Телеметрия"; t.OnLabel = "Отключена"; t.OffLabel = "Включена"; break;
                case "Схема питания: макс. производительность": t.AName = "План питания"; t.OnLabel = "Высокий"; t.OffLabel = "Сбалансированный"; break;
                case "Rust: высокий приоритет процесса": t.AName = "Rust"; t.OnLabel = "Высокий приоритет"; t.OffLabel = "Обычный приоритет"; break;
                case "Мышь без ускорения": t.AName = "Ускорение мыши"; t.OnLabel = "Отключено"; t.OffLabel = "Включено"; break;
                case "Меню без задержки": t.AName = "Задержка меню"; t.OnLabel = "Без задержки"; t.OffLabel = "Стандартная"; break;
                case "Без анимации окон": t.AName = "Анимация окон"; t.OnLabel = "Отключена"; t.OffLabel = "Включена"; break;
                case "Быстрый запуск программ": t.AName = "Задержка автозагрузки"; t.OnLabel = "Отключена"; t.OffLabel = "Стандартная"; break;
                case "Отключить гибернацию": t.AName = "Гибернация"; t.OnLabel = "Отключена"; t.OffLabel = "Включена"; break;
                case "Без советов и рекламы Windows": t.AName = "Реклама Windows"; t.OnLabel = "Отключена"; t.OffLabel = "Включена"; break;
                case "Показывать расширения файлов": t.AName = "Расширения файлов"; t.OnLabel = "Показаны"; t.OffLabel = "Скрыты"; break;
            }
        }
    }

    static void Pump(int ms) { DateTime end = DateTime.UtcNow.AddMilliseconds(ms); while (DateTime.UtcNow < end) { Application.DoEvents(); System.Threading.Thread.Sleep(10); } }
    static bool Run(string cmd, bool ps) {
        ProcessStartInfo si = ps ? new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command \"" + cmd + "\"") : new ProcessStartInfo("cmd.exe", "/c " + cmd);
        si.CreateNoWindow = true; si.UseShellExecute = false; si.WindowStyle = ProcessWindowStyle.Hidden;
        try {
            Process p = Process.Start(si); DateTime end = DateTime.UtcNow.AddMilliseconds(120000);
            while (!p.WaitForExit(25)) { Application.DoEvents(); if (DateTime.UtcNow > end) { try { p.Kill(); } catch { } return false; } }
            return p.ExitCode == 0;
        } catch { return false; }
    }

    public MainForm() {
        Text = "LabOpti"; ClientSize = new Size(1100, 840); MinimumSize = new Size(980, 660); StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true; ResizeRedraw = true; KeyPreview = true;
        BackColor = Palette.Bg; ForeColor = Palette.Ink; Font = new Font(Palette.BodyFamily, 9.75f, FontStyle.Regular, GraphicsUnit.Point);
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        Opacity = 0;
        Theme.Build(ClientSize);
#if PREVIEW
        stateFile = Path.Combine(Path.GetTempPath(), "labopti-preview-state.txt");
        int initTab = 0; int.TryParse(Environment.GetEnvironmentVariable("LABOPTI_PREVIEW_TAB") ?? "0", out initTab);
        if (initTab >= 0 && initTab <= 3) activeTab = initTab;
#else
        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LabOpti");
        Directory.CreateDirectory(dir); stateFile = Path.Combine(dir, "state.txt");
#endif
        Defs(); NameLabels();
        if (File.Exists(stateFile)) foreach (string l in File.ReadAllLines(stateFile)) if (l.Length > 0) applied.Add(l);

        BrandIcon icon = new BrandIcon(); icon.Location = new Point(30, 18); Controls.Add(icon);
        BrandTitle logo = new BrandTitle(); logo.Location = new Point(90, 12); Controls.Add(logo);
        Kicker kick = new Kicker("RUSTLAB / УТИЛИТА ДЛЯ WINDOWS"); kick.Location = new Point(92, 54); kick.Width = 420; Controls.Add(kick);
        menuBtn = new MenuButton(); menuBtn.Size = new Size(122, 44); menuBtn.Location = new Point(ClientSize.Width - 30 - menuBtn.Width, 20); menuBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right; Controls.Add(menuBtn);
        menuBtn.Click += delegate { if (popup.IsOpen) CloseMenu(); else OpenMenu(); };

        tabs = new Tabs(); tabs.Labels = new string[] { "Windows", "Игры", "Автозагрузка", "Удаление" }; tabs.Location = new Point(30, 92); tabs.Size = new Size(500, 44); Controls.Add(tabs);
        tabs.Changed += delegate { activeTab = tabs.Selected; Relayout(true); };

        bClean = new SiteButton("Очистить временные файлы", false); bClean.Size = new Size(228, 44); bClean.Location = new Point(ClientSize.Width - 30 - bClean.Width, 92); bClean.Anchor = AnchorStyles.Top | AnchorStyles.Right; Controls.Add(bClean);
        bRec = new SiteButton("Рекомендованные", false); bRec.Size = new Size(168, 44); bRec.Location = new Point(bClean.Left - 12 - bRec.Width, 92); bRec.Anchor = AnchorStyles.Top | AnchorStyles.Right; Controls.Add(bRec);
        bRec.Click += delegate {
            if (!IsAdmin()) { ShowAdminNotice(); return; }
            int n = 0;
            for (int i = 0; i < tws.Count; i++) if (tws[i].Rec && !togs[i].Checked) { togs[i].Set(true, true); cards[i].SetLit(true, true); n++; }
            SetStatus(n > 0 ? "Рекомендованные отмечены. Нажмите «Применить»." : "Все рекомендованные параметры уже включены.");
            UpdateApplyButton();
        };
        bClean.Click += delegate {
            if (!IsAdmin()) { ShowAdminNotice(); return; }
            SetStatus("Чищу временные файлы..."); Application.DoEvents();
            Run("del /q /f /s \"%TEMP%\\*\" & del /q /f /s \"C:\\Windows\\Temp\\*\" & del /q /f /s \"C:\\Windows\\Prefetch\\*\"", false);
            SetStatus("Временные файлы очищены.");
        };

        countLabel = new Label(); countLabel.AutoSize = false; countLabel.Size = new Size(700, 18); countLabel.Location = new Point(32, 144);
        countLabel.BackColor = Color.Transparent; countLabel.ForeColor = Palette.Dim; countLabel.Font = new Font(Palette.MonoFamily, 8.25f, FontStyle.Bold, GraphicsUnit.Point);
        countLabel.TextAlign = ContentAlignment.MiddleLeft; Controls.Add(countLabel);

        list = new GPanel(); list.AutoScroll = true; Controls.Add(list);
        startupList = new VirtualList(); startupList.Visible = false; Controls.Add(startupList);
        uninstallList = new VirtualList(); uninstallList.Visible = false; Controls.Add(uninstallList);
        startupList.ToggleClicked += StartupToggled;
        uninstallList.ActionClicked += UninstallActionClicked;
        list.Resize += delegate { UpdateCardWidths(); };
        LayoutListsBase();

        status = new Label(); status.AutoSize = false; status.BackColor = Color.Transparent; status.ForeColor = Palette.Muted;
        status.Font = new Font(Palette.MonoFamily, 8.5f, FontStyle.Regular, GraphicsUnit.Point); status.TextAlign = ContentAlignment.MiddleLeft; status.AutoEllipsis = true;
        status.Location = new Point(32, ClientSize.Height - 66); status.Size = new Size(ClientSize.Width - 32 - 30 - 264 - 18, 40);
        status.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; Controls.Add(status);
        status.Text = "Готово. Выберите параметры и нажмите «Применить».";

        bApply = new SiteButton("Применить", true); bApply.Size = new Size(264, 60); bApply.Font = new Font(Palette.BodyFamily, 12.5f, FontStyle.Bold, GraphicsUnit.Point);
        bApply.Location = new Point(ClientSize.Width - 30 - bApply.Width, ClientSize.Height - 76); bApply.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; Controls.Add(bApply);
        bApply.Click += delegate { ApplyAll(); };

        toast = new Toast(); Controls.Add(toast);
        popup = new PopupMenu(); popup.Font = new Font(Palette.BodyFamily, 10f, FontStyle.Bold, GraphicsUnit.Point); popup.SetItems(BuildMenuItems()); popup.ItemClicked += OnMenuItem; Controls.Add(popup);
        filter = new OutsideClickFilter(); filter.ShouldClose = delegate(Point p) {
            if (popup.IsOpen) { Rectangle pr = popup.RectangleToScreen(popup.ClientRectangle); Rectangle br = menuBtn.RectangleToScreen(menuBtn.ClientRectangle); if (!pr.Contains(p) && !br.Contains(p)) CloseMenu(); }
            return false;
        };

        int y = 2;
        for (int i = 0; i < tws.Count; i++) {
            Tw t = tws[i]; int idx = i;
            Card c = new Card(); c.Rec = t.Rec; c.Location = new Point(0, y); c.Size = new Size(Math.Max(300, list.ClientSize.Width - 28), 84);
            Label n = new Label(); n.Text = t.Name; n.Font = new Font(Palette.TitleFamily, 12.5f, FontStyle.Bold, GraphicsUnit.Point); n.ForeColor = Palette.Ink; n.BackColor = Color.Transparent; n.AutoSize = true; n.Location = new Point(24, 14); c.Controls.Add(n);
            Label d = new Label(); d.Text = t.Desc; d.ForeColor = Palette.Muted; d.BackColor = Color.Transparent; d.AutoSize = false; d.Font = new Font(Palette.BodyFamily, 9.5f, FontStyle.Regular, GraphicsUnit.Point); d.Size = new Size(c.Width - 160, 32); d.Location = new Point(24, 42); d.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; c.Controls.Add(d);
            Toggle tg = new Toggle(); tg.Location = new Point(c.Width - 98, 25); tg.Anchor = AnchorStyles.Top | AnchorStyles.Right; tg.Set(applied.Contains(t.Name), false);
            c.SetLit(tg.Checked, false);
            tg.Changed += TweakToggled;
            c.Controls.Add(tg); togs.Add(tg); cards.Add(c); list.Controls.Add(c); y += 90;
        }
        overlay = new ApplyOverlay(); overlay.Dock = DockStyle.Fill; Controls.Add(overlay);
        overlay.RebootClicked += delegate {
            overlay.MarkRebooting(); Application.DoEvents();
            RebootPc();
        };
        FormClosing += delegate(object s, FormClosingEventArgs e) { if (overlay != null && overlay.IsRunning) e.Cancel = true; };
        tabs.Selected = activeTab; tabs.Snap();
        Relayout(false);
        UpdateApplyButton();

        tabAnim = new Timer(); tabAnim.Interval = 15; tabAnim.Tick += delegate { OnTabAnimTick(); };
        Timer fade = new Timer(); fade.Interval = 15;
        fade.Tick += delegate { Opacity = Math.Min(1.0, Opacity + 0.07); if (Opacity >= 1.0) fade.Stop(); };
        Shown += delegate {
            fade.Start();
#if PREVIEW
            string pvMenu = Environment.GetEnvironmentVariable("LABOPTI_PREVIEW_MENU");
            if (pvMenu == "1") { Timer t = new Timer(); t.Interval = 800; t.Tick += delegate { t.Stop(); t.Dispose(); OpenMenu(); }; t.Start(); }
            string pvSet = Environment.GetEnvironmentVariable("LABOPTI_PREVIEW_SETTINGS");
            if (pvSet == "1") { Timer t = new Timer(); t.Interval = 750; t.Tick += delegate { t.Stop(); t.Dispose(); OpenSettings(); }; t.Start(); }
            string pvAbout = Environment.GetEnvironmentVariable("LABOPTI_PREVIEW_ABOUT");
            if (pvAbout == "1") { Timer t = new Timer(); t.Interval = 750; t.Tick += delegate { t.Stop(); t.Dispose(); OpenAbout(); }; t.Start(); }
            string pvToast = Environment.GetEnvironmentVariable("LABOPTI_PREVIEW_TOAST");
            if (pvToast == "1") { Timer t = new Timer(); t.Interval = 900; t.Tick += delegate { t.Stop(); t.Dispose(); ShowAdminNotice(); }; t.Start(); }
            string pvApply = Environment.GetEnvironmentVariable("LABOPTI_PREVIEW_APPLY");
            if (pvApply == "1") {
                Environment.SetEnvironmentVariable("LABOPTI_PREVIEW_FAKE_APPLY", "1");
                Timer t = new Timer(); t.Interval = 1100;
                t.Tick += delegate {
                    t.Stop(); t.Dispose();
                    applied.Add(tws[1].Name); togs[1].Set(false, false); cards[1].SetLit(false, false);
                    togs[6].Set(true, true); cards[6].Lit = true;
                    togs[7].Set(true, true); cards[7].Lit = true;
                    togs[10].Set(true, true); cards[10].Lit = true;
                    if (!startupLoaded) { LoadStartup(); startupLoaded = true; BuildStartupRows(false); }
                    foreach (StartupEntry se in startup) if (se.Name == "SecurityHealth") se.Desired = true;
                    foreach (VRow r in startupList.Rows) { StartupEntry se = r.Data as StartupEntry; if (se != null) { r.Checked = se.Desired; r.Anim = se.Desired ? 1f : 0f; } }
                    startupList.Invalidate();
                    UpdateCountLabel(); UpdateApplyButton(); ApplyAll();
                };
                t.Start();
            }
#endif
        };
    }

    Control ActiveList() { return activeTab == CatStart ? (Control)startupList : activeTab == CatDel ? (Control)uninstallList : list; }

    void LayoutListsBase() {
        if (list == null || startupList == null || uninstallList == null) return;
        int h = Math.Max(120, ClientSize.Height - ListTop - BottomH);
        Rectangle b = new Rectangle(ListSide, ListTop, Math.Max(220, ClientSize.Width - ListSide * 2), h);
        list.Bounds = b; startupList.Bounds = b; uninstallList.Bounds = b;
        UpdateCardWidths();
    }
    void UpdateCardWidths() {
        if (list == null || cards == null) return;
        int w = Math.Max(300, list.ClientSize.Width - 28);
        for (int i = 0; i < cards.Count; i++) if (cards[i].Width != w) cards[i].Width = w;
    }
    void OnTabAnimTick() {
        float t = (float)(DateTime.UtcNow - tabAnimStart).TotalMilliseconds / TabAnimDur;
        if (t >= 1f) { t = 1f; tabAnimating = false; tabAnim.Stop(); LayoutListsBase(); return; }
        int off = (int)Math.Round((1f - Art.EaseOutCubic(t)) * 16f);
        int baseH = Math.Max(120, ClientSize.Height - ListTop - BottomH);
        Rectangle b = new Rectangle(ListSide, ListTop + off, Math.Max(220, ClientSize.Width - ListSide * 2), Math.Max(80, baseH - off));
        Control vis = ActiveList(); if (vis != null) vis.Bounds = b;
    }
    void AnimateTabIn() {
        if (!IsHandleCreated || !Visible) { LayoutListsBase(); return; }
        tabAnimating = true; tabAnimStart = DateTime.UtcNow; if (!tabAnim.Enabled) tabAnim.Start();
        OnTabAnimTick();
    }

    void SetStatus(string s) { if (status == null) return; status.ForeColor = Palette.Muted; status.Text = s; }
    void ShowAdminNotice() {
        SetStatus(AdminMsg); status.ForeColor = Palette.RustLight;
        toast.ShowMessage(AdminMsg, ClientSize.Width / 2, ClientSize.Height - BottomH - 10);
    }
    void TweakToggled(object sender, EventArgs e) {
        Toggle tg = (Toggle)sender; int idx = togs.IndexOf(tg); if (idx < 0) return;
        if (!IsAdmin()) { tg.Set(!tg.Checked); ShowAdminNotice(); return; }
        cards[idx].Lit = tg.Checked;
        bool was = applied.Contains(tws[idx].Name);
        string nn = tws[idx].Name; while (nn.EndsWith(".")) nn = nn.Substring(0, nn.Length - 1);
        if (tg.Checked != was) SetStatus((tg.Checked ? "Будет включено при применении: " : "Будет отключено при применении: ") + nn + ".");
        else SetStatus("Изменение отменено: " + nn + ".");
        UpdateApplyButton();
    }

    static bool IsAdmin() {
#if PREVIEW
        if (Environment.GetEnvironmentVariable("LABOPTI_PREVIEW_NONADMIN") == "1") return false;
        return true;
#else
        return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
#endif
    }

    void Relayout(bool animate) {
        list.Visible = false; startupList.Visible = false; uninstallList.Visible = false;
        if (activeTab == CatWin || activeTab == CatGame) {
            list.Visible = true; list.AutoScrollPosition = new Point(0, 0);
            int y = 2;
            for (int i = 0; i < cards.Count; i++) {
                bool vis = tws[i].Cat == activeTab; cards[i].Visible = vis;
                if (vis) { cards[i].Location = new Point(0, y); y += 90; }
            }
            list.AutoScrollMinSize = new Size(0, y + 2);
            UpdateCardWidths();
        } else if (activeTab == CatStart) {
            startupList.Visible = true;
            if (!startupLoaded) { LoadStartup(); startupLoaded = true; BuildStartupRows(true); }
        } else {
            uninstallList.Visible = true;
            if (!uninstLoaded) { LoadUninstall(); uninstLoaded = true; BuildUninstallRows(true); }
        }
        if (!animate) { tabAnimating = false; if (tabAnim != null) tabAnim.Stop(); LayoutListsBase(); }
        UpdateCountLabel(); UpdateApplyButton();
        if (animate) AnimateTabIn();
    }

    int CountPendingTweaks() { int n = 0; for (int i = 0; i < tws.Count; i++) if (togs[i].Checked != applied.Contains(tws[i].Name)) n++; return n; }
    int CountPendingStartup() { if (!startupLoaded) return 0; int n = 0; foreach (StartupEntry e in startup) if (e.Desired != e.Enabled) n++; return n; }
    int CountPendingDeletes() { int n = 0; foreach (UninstallItem it in uninst) if (it.Pending && !it.Removed) n++; return n; }
    void UpdateApplyButton() {
        if (bApply == null) return;
        int n = CountPendingTweaks() + CountPendingStartup() + CountPendingDeletes();
        string t = n > 0 ? "Применить · " + n : "Применить";
        if (bApply.Text != t) bApply.Text = t;
        bApply.Pulse = n > 0;
    }
    void UpdateCountLabel() {
        if (countLabel == null) return;
        if (activeTab == CatWin || activeTab == CatGame) {
            int shown = 0; for (int i = 0; i < tws.Count; i++) if (tws[i].Cat == activeTab) shown++;
            countLabel.Text = "ПОКАЗАНО " + shown + " ИЗ " + tws.Count + " ПАРАМЕТРОВ";
        } else if (activeTab == CatStart) {
            int on = 0; foreach (StartupEntry e in startup) if (e.Desired) on++;
            countLabel.Text = startup.Count == 0 ? "АВТОЗАГРУЗКА · ПРОГРАММ НЕ НАЙДЕНО" : ("АВТОЗАГРУЗКА · ВКЛЮЧЕНО " + on + " ИЗ " + startup.Count);
        } else {
            int pc = 0, sc = 0, pend = 0;
            foreach (UninstallItem it in uninst) if (!it.Removed) { if (it.IsService) sc++; else pc++; if (it.Pending) pend++; }
            countLabel.Text = "ПРОГРАММ: " + pc + " · СЛУЖБ: " + sc + (pend > 0 ? " · К УДАЛЕНИЮ: " + pend : "");
        }
    }

    // ---------- Автозагрузка ----------
    static string PrettyStartupName(string fileName) {
        string ext = Path.GetExtension(fileName);
        if (ext.Equals(".lnk", StringComparison.OrdinalIgnoreCase) || ext.Equals(".url", StringComparison.OrdinalIgnoreCase)) return Path.GetFileNameWithoutExtension(fileName);
        return fileName;
    }
    void AddRunKey(RegistryKey root, string runPath, string approvedPath, int kind, string label) {
        try {
            using (RegistryKey k = root.OpenSubKey(runPath)) {
                if (k == null) return;
                string[] names = k.GetValueNames();
                using (RegistryKey ak = root.OpenSubKey(approvedPath)) {
                    foreach (string vn in names) {
                        if (string.IsNullOrEmpty(vn)) continue;
                        object v = k.GetValue(vn); string cmd = v as string; if (cmd == null) cmd = Convert.ToString(v);
                        bool en = true;
                        if (ak != null) { byte[] d = ak.GetValue(vn) as byte[]; if (d != null && d.Length > 0) en = (d[0] & 1) == 0; }
                        StartupEntry e = new StartupEntry(); e.Kind = kind; e.Name = vn; e.Command = cmd ?? ""; e.SourceLabel = label; e.RegValueName = vn; e.Enabled = en; e.Desired = en;
                        startup.Add(e);
                    }
                }
            }
        } catch { }
    }
    void AddStartupFolder(string dir, int kind, string label) {
        try {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            foreach (string f in Directory.GetFiles(dir)) {
                string fn = Path.GetFileName(f);
                if (fn.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase)) continue;
                if (fn.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase)) {
                    string orig = f.Substring(0, f.Length - ".disabled".Length);
                    string origName = Path.GetFileName(orig);
                    StartupEntry e = new StartupEntry(); e.IsFolder = true; e.Kind = kind; e.Name = PrettyStartupName(origName); e.Command = orig; e.SourceLabel = label;
                    e.FilePath = orig; e.DisabledPath = f; e.Enabled = false; e.Desired = false; startup.Add(e);
                } else {
                    StartupEntry e = new StartupEntry(); e.IsFolder = true; e.Kind = kind; e.Name = PrettyStartupName(fn); e.Command = f; e.SourceLabel = label;
                    e.FilePath = f; e.DisabledPath = f + ".disabled"; e.Enabled = true; e.Desired = true; startup.Add(e);
                }
            }
        } catch { }
    }
    void LoadStartup() {
        startup.Clear();
        AddRunKey(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Run", @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run", 0, "ПОЛЬЗОВАТЕЛЬ");
        AddRunKey(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run", 1, "СИСТЕМА");
        AddRunKey(Registry.LocalMachine, @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Run", @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run32", 2, "СИСТЕМА x86");
        AddStartupFolder(Environment.GetFolderPath(Environment.SpecialFolder.Startup), 3, "ПАПКА");
        AddStartupFolder(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup), 4, "ПАПКА");
        startup.Sort(delegate(StartupEntry a, StartupEntry b) {
            int c = string.Compare(a.SourceLabel, b.SourceLabel, StringComparison.CurrentCultureIgnoreCase);
            if (c != 0) return c;
            return string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase);
        });
    }
    void BuildStartupRows(bool animate) {
        List<VRow> rows = new List<VRow>();
        if (startup.Count > 0) {
            VRow sec = new VRow(); sec.Kind = VirtualList.RKSection; sec.Title = "АВТОЗАГРУЗКА · " + startup.Count; rows.Add(sec);
            for (int i = 0; i < startup.Count; i++) {
                StartupEntry e = startup[i];
                VRow r = new VRow(); r.Kind = VirtualList.RKToggle; r.Checked = e.Desired; r.Anim = e.Desired ? 1f : 0f; r.Title = e.Name;
                r.Subtitle = (e.IsFolder ? "Папка автозагрузки" : "Реестр") + " · " + e.SourceLabel + " · " + e.Command;
                r.Tag = e.IsFolder ? "ПАПКА" : e.SourceLabel; r.Data = e; rows.Add(r);
            }
        }
        startupList.EmptyTitle = "Автозагрузка пуста";
        startupList.EmptyText = "В ключах автозагрузки и папках «Автозагрузка» ничего не найдено.";
        startupList.SetRows(rows, animate);
    }
    void StartupToggled(object sender, RowEventArgs e) {
        if (e.Index < 0 || e.Index >= startupList.Rows.Count) return;
        VRow row = startupList.Rows[e.Index]; StartupEntry se = row.Data as StartupEntry; if (se == null) return;
        if (!IsAdmin()) { row.Checked = !row.Checked; startupList.KickAnim(); ShowAdminNotice(); return; }
        se.Desired = row.Checked;
        if (se.Desired != se.Enabled) SetStatus((se.Desired ? "Будет включено при применении: " : "Будет отключено при применении: ") + se.Name + ".");
        else SetStatus("Изменение отменено: " + se.Name + ".");
        UpdateCountLabel(); UpdateApplyButton();
    }
    bool ApplyStartupChange(StartupEntry e) {
        try {
            if (e.IsFolder) {
                if (e.Desired) { if (File.Exists(e.DisabledPath)) File.Move(e.DisabledPath, e.FilePath); }
                else { if (File.Exists(e.FilePath)) File.Move(e.FilePath, e.DisabledPath); }
                return true;
            }
            RegistryKey root; string approvedPath;
            if (e.Kind == 0) { root = Registry.CurrentUser; approvedPath = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run"; }
            else if (e.Kind == 1) { root = Registry.LocalMachine; approvedPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run"; }
            else { root = Registry.LocalMachine; approvedPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run32"; }
            using (RegistryKey ak = root.CreateSubKey(approvedPath)) {
                if (ak == null) return false;
                if (e.Desired) {
                    ak.SetValue(e.RegValueName, new byte[] { 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, RegistryValueKind.Binary);
                } else {
                    byte[] b = new byte[12]; b[0] = 3;
                    byte[] ft = BitConverter.GetBytes(DateTime.UtcNow.ToFileTimeUtc()); Array.Copy(ft, 0, b, 4, 8);
                    ak.SetValue(e.RegValueName, b, RegistryValueKind.Binary);
                }
            }
            return true;
        } catch { return false; }
    }
    void SaveState() {
        try {
            List<string> l = new List<string>(); for (int k = 0; k < tws.Count; k++) if (togs[k].Checked) l.Add(tws[k].Name);
            File.WriteAllLines(stateFile, l.ToArray());
        } catch { }
    }

    // ---------- Программы и службы ----------
    void AddPrograms(RegistryHive hive, RegistryView view) {
        try {
            using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, view))
            using (RegistryKey un = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall")) {
                if (un == null) return;
                foreach (string sub in un.GetSubKeyNames()) {
                    try {
                        using (RegistryKey k = un.OpenSubKey(sub)) {
                            if (k == null) continue;
                            string name = k.GetValue("DisplayName") as string; if (string.IsNullOrEmpty(name)) continue; name = name.Trim();
                            object scv = k.GetValue("SystemComponent"); if (scv is int && (int)scv == 1) continue;
                            if (k.GetValue("ParentKeyName") != null) continue;
                            string rel = k.GetValue("ReleaseType") as string;
                            if (!string.IsNullOrEmpty(rel) && (rel.IndexOf("Update", StringComparison.OrdinalIgnoreCase) >= 0 || rel.IndexOf("Hotfix", StringComparison.OrdinalIgnoreCase) >= 0)) continue;
                            string unstr = k.GetValue("UninstallString") as string; string qstr = k.GetValue("QuietUninstallString") as string;
                            if (string.IsNullOrEmpty(unstr) && string.IsNullOrEmpty(qstr)) continue;
                            string u0 = unstr ?? qstr; string q0 = qstr ?? "";
                            bool msi = sub.StartsWith("{") && sub.EndsWith("}") && (u0.IndexOf("msiexec", StringComparison.OrdinalIgnoreCase) >= 0 || q0.IndexOf("msiexec", StringComparison.OrdinalIgnoreCase) >= 0);
                            string cmd = msi ? ("msiexec.exe /x \"" + sub + "\" /qn /norestart") : (!string.IsNullOrEmpty(qstr) ? qstr : unstr);
                            UninstallItem it = new UninstallItem(); it.IsService = false; it.Tag = "ПРОГРАММА"; it.Name = name; it.ProgramCmd = cmd;
                            string pub = k.GetValue("Publisher") as string; string ver = k.GetValue("DisplayVersion") as string;
                            string detail = "Программа"; if (!string.IsNullOrEmpty(pub)) detail += " · " + pub.Trim(); if (!string.IsNullOrEmpty(ver)) detail += " · " + ver.Trim();
                            it.Detail = detail; uninst.Add(it);
                        }
                    } catch { }
                }
            }
        } catch { }
    }
    void LoadUninstall() {
        uninst.Clear();
        AddPrograms(RegistryHive.LocalMachine, RegistryView.Registry64);
        AddPrograms(RegistryHive.LocalMachine, RegistryView.Registry32);
        AddPrograms(RegistryHive.CurrentUser, RegistryView.Registry64);
        try {
            ServiceController[] svcs = ServiceController.GetServices();
            using (RegistryKey sk = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services")) {
                foreach (ServiceController sc in svcs) {
                    try {
                        UninstallItem it = new UninstallItem(); it.IsService = true; it.Tag = "СЛУЖБА"; it.ServiceName = sc.ServiceName;
                        string dn = ""; try { dn = sc.DisplayName; } catch { }
                        if (string.IsNullOrEmpty(dn)) dn = sc.ServiceName;
                        it.Name = dn;
                        string st; try {
                            st = sc.Status == ServiceControllerStatus.Running ? "запущена" : sc.Status == ServiceControllerStatus.Stopped ? "остановлена" : sc.Status == ServiceControllerStatus.StartPending ? "запускается" : sc.Status == ServiceControllerStatus.StopPending ? "останавливается" : sc.Status == ServiceControllerStatus.Paused ? "приостановлена" : "—";
                        } catch { st = "—"; }
                        int start = 3;
                        try { if (sk != null) using (RegistryKey k = sk.OpenSubKey(sc.ServiceName)) { if (k != null) { object o = k.GetValue("Start"); if (o is int) start = (int)o; } } } catch { }
                        string ss = start == 2 ? "автозапуск" : start == 3 ? "вручную" : start == 4 ? "отключена" : "—";
                        it.Detail = "Служба · " + st + " · " + ss + " · " + sc.ServiceName;
                        uninst.Add(it);
                    } catch { } finally { try { sc.Dispose(); } catch { } }
                }
            }
        } catch { }
        uninst.Sort(delegate(UninstallItem a, UninstallItem b) {
            if (a.IsService != b.IsService) return a.IsService ? 1 : -1;
            return string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase);
        });
    }
    VRow MakeUninstallRow(UninstallItem it) {
        VRow r = new VRow(); r.Kind = VirtualList.RKAction; r.Title = it.Name; r.Subtitle = it.Detail; r.Tag = it.Tag; r.Checked = it.Pending; r.Anim = it.Pending ? 1f : 0f; r.ToggleOnClick = true; r.Data = it; r.PendingTag = "БУДЕТ УДАЛЕНО";
        return r;
    }
    void BuildUninstallRows(bool animate) {
        int pc = 0, sc = 0;
        foreach (UninstallItem it in uninst) if (!it.Removed) { if (it.IsService) sc++; else pc++; }
        List<VRow> rows = new List<VRow>();
        if (pc > 0) {
            VRow sec = new VRow(); sec.Kind = VirtualList.RKSection; sec.Title = "ПРОГРАММЫ · " + pc; rows.Add(sec);
            foreach (UninstallItem it in uninst) if (!it.IsService && !it.Removed) rows.Add(MakeUninstallRow(it));
        }
        if (sc > 0) {
            VRow sec = new VRow(); sec.Kind = VirtualList.RKSection; sec.Title = "СЛУЖБЫ · " + sc; rows.Add(sec);
            foreach (UninstallItem it in uninst) if (it.IsService && !it.Removed) rows.Add(MakeUninstallRow(it));
        }
        uninstallList.EmptyTitle = "Список пуст";
        uninstallList.EmptyText = "Установленные программы и службы не найдены.";
        uninstallList.SetRows(rows, animate);
    }
    void UninstallActionClicked(object sender, RowEventArgs e) {
        if (e.Index < 0 || e.Index >= uninstallList.Rows.Count) return;
        VRow row = uninstallList.Rows[e.Index]; UninstallItem it = row.Data as UninstallItem; if (it == null) return;
        if (!IsAdmin()) { row.Checked = !row.Checked; uninstallList.KickAnim(); ShowAdminNotice(); return; }
        it.Pending = row.Checked;
        SetStatus(it.Pending ? ("Отмечено к удалению: " + it.Name + ". Нажмите «Применить».") : ("Удаление отменено: " + it.Name + "."));
        UpdateCountLabel(); UpdateApplyButton();
    }
    int RunCmdWait(string args, int timeoutMs) {
        try {
            ProcessStartInfo si = new ProcessStartInfo("cmd.exe", args); si.CreateNoWindow = true; si.UseShellExecute = false; si.WindowStyle = ProcessWindowStyle.Hidden;
            Process p = Process.Start(si); DateTime end = DateTime.UtcNow.AddMilliseconds(timeoutMs);
            while (!p.WaitForExit(25)) { Application.DoEvents(); if (DateTime.UtcNow > end) { try { p.Kill(); } catch { } return -1; } }
            return p.ExitCode;
        } catch { return -1; }
    }
    bool RunProgramUninstall(UninstallItem it) {
        try {
            string cmd = it.ProgramCmd ?? "";
            if (cmd.IndexOf("://", StringComparison.Ordinal) >= 0 && cmd.IndexOf("msiexec", StringComparison.OrdinalIgnoreCase) < 0) {
                ProcessStartInfo si = new ProcessStartInfo(cmd); si.UseShellExecute = true; Process.Start(si); return true;
            }
            ProcessStartInfo pi = new ProcessStartInfo("cmd.exe", "/c " + cmd);
            pi.CreateNoWindow = true; pi.UseShellExecute = false; pi.WindowStyle = ProcessWindowStyle.Hidden;
            Process.Start(pi); return true;
        } catch { return false; }
    }

    void ApplyAll() {
        if (!IsAdmin()) { ShowAdminNotice(); return; }
        if (overlay != null && overlay.Visible) return;
        int twPend = CountPendingTweaks(), stPend = CountPendingStartup(), delPend = CountPendingDeletes();
        if (twPend + stPend + delPend == 0) {
            SetStatus("Нет изменений для применения.");
            toast.ShowMessage("Нет изменений для применения.", ClientSize.Width / 2, ClientSize.Height - BottomH - 10);
            return;
        }
        if (delPend > 0) {
            DialogResult dr = MessageBox.Show(this, "Удалить отмеченные программы и службы: " + delPend + "?\nЭто действие нельзя отменить.", "LabOpti", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (dr != DialogResult.Yes) return;
        }
        bool fake = false;
#if PREVIEW
        fake = Environment.GetEnvironmentVariable("LABOPTI_PREVIEW_FAKE_APPLY") == "1";
#endif
        CloseMenu(); Cursor = Cursors.Default;
        int total = twPend + stPend + delPend;
        overlay.Begin(total);
        Pump(140);
        int twDone = 0, twFail = 0, stDone = 0, stFail = 0, delDone = 0, delFail = 0;
        for (int i = 0; i < tws.Count; i++) {
            Tw t = tws[i];
            bool was = applied.Contains(t.Name), cur = togs[i].Checked;
            if (cur == was) continue;
            string val = cur ? t.OnLabel : t.OffLabel;
            int row = overlay.AddRow(t.AName, val, 1, was, cur);
            Pump(180);
            SetStatus((cur ? "Применяю: " : "Откатываю: ") + t.Name);
            bool ok;
            if (fake) { Pump(220); ok = true; } else ok = Run(cur ? t.On : t.Off, false);
            if (ok) {
                if (cur) applied.Add(t.Name); else applied.Remove(t.Name);
                twDone++; overlay.CompleteRow(row, true, val);
            } else {
                twFail++; overlay.CompleteRow(row, false, "Не удалось");
                togs[i].Set(was, true); cards[i].SetLit(was, true);
            }
            Pump(ok ? 200 : 320);
        }
        if (twDone > 0 || twFail > 0) SaveState();
        if (startupLoaded) {
            foreach (StartupEntry e in startup) {
                if (e.Desired == e.Enabled) continue;
                bool from = e.Enabled, to = e.Desired;
                string val = to ? "Включено" : "Выключено";
                int row = overlay.AddRow("Автозагрузка · " + e.Name, val, 1, from, to);
                Pump(180);
                SetStatus("Автозагрузка: " + e.Name);
                bool ok;
                if (fake) { Pump(220); ok = true; } else ok = ApplyStartupChange(e);
                if (ok) { e.Enabled = e.Desired; stDone++; overlay.CompleteRow(row, true, val); }
                else { e.Desired = e.Enabled; stFail++; overlay.CompleteRow(row, false, "Не удалось"); }
                Pump(ok ? 200 : 300);
            }
            foreach (VRow r in startupList.Rows) { StartupEntry e = r.Data as StartupEntry; if (e != null) { r.Checked = e.Desired; r.Anim = e.Desired ? 1f : 0f; } }
            startupList.Invalidate();
        }
        bool uninstChanged = false;
        foreach (UninstallItem it in uninst) {
            if (!it.Pending || it.Removed) continue;
            int row = overlay.AddRow("Удаление · " + it.Name, "Удаляется…", 0, false, false);
            Pump(160);
            SetStatus("Удаляю: " + it.Name);
            bool ok;
            if (fake) { Pump(260); ok = true; }
            else if (it.IsService) ok = RunCmdWait("/c sc stop \"" + it.ServiceName + "\" >nul 2>&1 & sc delete \"" + it.ServiceName + "\"", 9000) == 0;
            else ok = RunProgramUninstall(it);
            it.Pending = false; uninstChanged = true;
            if (ok) { it.Removed = true; delDone++; overlay.CompleteRow(row, true, "Удалено"); }
            else { delFail++; overlay.CompleteRow(row, false, "Не удалось удалить"); }
            Pump(ok ? 220 : 320);
        }
        if (uninstChanged) BuildUninstallRows(uninstLoaded && uninstallList.Visible);
        Cursor = Cursors.Default;
        UpdateCountLabel(); UpdateApplyButton();
        List<string> parts = new List<string>();
        if (twDone > 0) parts.Add("твиков: " + twDone);
        if (stDone > 0) parts.Add("автозагрузка: " + stDone);
        if (delDone > 0) parts.Add("удаление: " + delDone);
        if (twFail > 0) parts.Add("не удалось (твики): " + twFail);
        if (stFail > 0) parts.Add("не удалось (автозагрузка): " + stFail);
        if (delFail > 0) parts.Add("не удалось удалить: " + delFail);
        lastSummary = parts.Count > 0 ? string.Join(", ", parts.ToArray()) : "Изменений нет.";
        SetStatus("Готово. " + lastSummary + ".");
        overlay.Finish(twDone + stDone + delDone > 0, twFail + stFail + delFail);
        Pump(80);
    }

    void RebootPc() {
#if PREVIEW
        SetStatus("Перезагрузка ПК (предпросмотр).");
        Application.DoEvents();
        return;
#else
        SetStatus("Перезагрузка ПК...");
        try {
            ProcessStartInfo si = new ProcessStartInfo("shutdown.exe", "/r /t 0 /f");
            si.CreateNoWindow = true; si.UseShellExecute = false; si.WindowStyle = ProcessWindowStyle.Hidden;
            Process.Start(si);
        } catch { }
#endif
    }

    // ---------- Меню ----------
    List<PopupItem> BuildMenuItems() {
        List<PopupItem> l = new List<PopupItem>();
        l.Add(new PopupItem("Настройки", 1, false, false));
        l.Add(new PopupItem("Мой Discord-сервер", 2, true, true));
        l.Add(new PopupItem("Сайт RustLab", 3, false, true));
        l.Add(new PopupItem("О программе", 4, true, false));
        l.Add(new PopupItem("Выход", 5, true, false));
        return l;
    }
    void OpenMenu() {
        if (popup.IsOpen && !popup.IsClosing) return;
        popup.ShowAt(new Point(menuBtn.Right - popup.Width, menuBtn.Bottom + 8));
        menuBtn.Open = true;
        Application.AddMessageFilter(filter);
    }
    void CloseMenu() {
        if (popup.IsOpen) popup.CloseMenu();
        menuBtn.Open = false;
        Application.RemoveMessageFilter(filter);
    }
    void OnMenuItem(int action) {
        CloseMenu();
        if (action == 1) { Timer t = new Timer(); t.Interval = 170; t.Tick += delegate { t.Stop(); t.Dispose(); OpenSettings(); }; t.Start(); }
        else if (action == 2) Art.OpenUrl("https://discord.com/invite/qjAJckRta");
        else if (action == 3) Art.OpenUrl("https://gagagus2281.github.io/rustlab/");
        else if (action == 4) { Timer t = new Timer(); t.Interval = 170; t.Tick += delegate { t.Stop(); t.Dispose(); OpenAbout(); }; t.Start(); }
        else if (action == 5) Close();
    }
    void OpenSettings() {
        using (SettingsForm sf = new SettingsForm()) sf.ShowDialog(this);
    }
    void OpenAbout() {
        using (AboutForm af = new AboutForm()) af.ShowDialog(this);
    }
    protected override void OnDeactivate(EventArgs e) { if (popup != null && popup.IsOpen) CloseMenu(); base.OnDeactivate(e); }
    protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Escape && popup != null && popup.IsOpen) { CloseMenu(); e.Handled = true; } base.OnKeyDown(e); }
    protected override void Dispose(bool disposing) {
        if (disposing && filter != null) { try { Application.RemoveMessageFilter(filter); } catch { } }
        base.Dispose(disposing);
    }

    protected override void OnPaintBackground(PaintEventArgs e) { if (Theme.Bg == null) { e.Graphics.Clear(BackColor); return; } e.Graphics.DrawImageUnscaled(Theme.Bg, 0, 0); }
    protected override void OnResize(EventArgs e) {
        base.OnResize(e);
        if (ClientSize.Width > 0 && ClientSize.Height > 0 && (Theme.Bg == null || Theme.Bg.Size != ClientSize)) { Theme.Build(ClientSize); Invalidate(true); }
        if (list != null && startupList != null) {
            if (tabAnimating) { tabAnimating = false; if (tabAnim != null) tabAnim.Stop(); }
            LayoutListsBase();
        }
        if (toast != null && toast.Visible) toast.Reposition(ClientSize.Width / 2, ClientSize.Height - BottomH - 10);
    }
    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Art.DarkTitle(Handle); }
    [STAThread] public static void Start() { Application.EnableVisualStyles(); Application.Run(new MainForm()); }
}

static class Program { [STAThread] static void Main() { MainForm.Start(); } }

// Страница «О программе»: отдельное окно в стиле приложения со всей информацией о LabOpti.
class AboutForm : Form {
    GPanel scroll; AboutContent content; SiteButton btnClose; SiteButton[] footerBtns; Label foot; Font footerFont; Timer fade, scrollTimer = null;

    public AboutForm() {
        Text = "LabOpti — о программе";
        ClientSize = new Size(820, 700);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true; MinimizeBox = false; ShowInTaskbar = false;
        MinimumSize = new Size(620, 460);
        BackColor = Palette.Bg; ForeColor = Palette.Ink;
        Font = new Font(Palette.BodyFamily, 9.75f, FontStyle.Regular, GraphicsUnit.Point);
        DoubleBuffered = true; ResizeRedraw = true; KeyPreview = true; Opacity = 0;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        RebuildBg();

        BrandIcon icon = new BrandIcon(); icon.Location = new Point(28, 16); icon.Size = new Size(42, 42); Controls.Add(icon);
        Label title = new Label(); title.Text = "О программе"; title.Font = new Font(Palette.TitleFamily, 21f, FontStyle.Bold, GraphicsUnit.Point); title.ForeColor = Palette.Ink; title.BackColor = Color.Transparent; title.AutoSize = true; title.Location = new Point(84, 12); Controls.Add(title);
        Kicker kick = new Kicker("RUSTLAB / LABOPTI 1.0"); kick.Location = new Point(86, 50); kick.Width = TextRenderer.MeasureText(kick.Text, kick.Font, new Size(4000, 200), TextFormatFlags.NoPadding).Width + 22; Controls.Add(kick);
        btnClose = new SiteButton("Закрыть", false); btnClose.Size = new Size(124, 40); btnClose.Font = new Font(Palette.BodyFamily, 9.5f, FontStyle.Bold, GraphicsUnit.Point); btnClose.Location = new Point(ClientSize.Width - 28 - btnClose.Width, 22); btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right; Controls.Add(btnClose);
        btnClose.Click += delegate { Close(); };

        scroll = new GPanel(); scroll.Location = new Point(24, 88); scroll.Size = new Size(ClientSize.Width - 48, ClientSize.Height - 88 - 68); scroll.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; scroll.AutoScroll = true; scroll.BackColor = Palette.Bg; scroll.TabStop = false; Controls.Add(scroll);
        content = new AboutContent(); content.Location = new Point(0, 0); scroll.Controls.Add(content);
        scroll.ClientSizeChanged += delegate { LayoutContent(); };
        scroll.MouseWheel += delegate(object s, MouseEventArgs e) { ScrollBy(-e.Delta); MarkHandled(e); };
        content.MouseWheel += delegate(object s, MouseEventArgs e) { ScrollBy(-e.Delta); MarkHandled(e); };

        footerFont = new Font(Palette.BodyFamily, 9f, FontStyle.Bold, GraphicsUnit.Point);
        string[] footerTexts = new string[] { "Сайт RustLab", "Лицензия (EULA)", "Конфиденциальность", "Discord" };
        footerBtns = new SiteButton[footerTexts.Length];
        for (int i = 0; i < footerTexts.Length; i++) {
            SiteButton b = new SiteButton(footerTexts[i], false);
            b.Font = footerFont; b.Size = new Size(10, 40); b.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(b); footerBtns[i] = b;
        }
        footerBtns[0].Click += delegate { Art.OpenUrl("https://gagagus2281.github.io/rustlab/"); };
        footerBtns[1].Click += delegate { Art.OpenUrl("https://gagagus2281.github.io/rustlab/eula.html"); };
        footerBtns[2].Click += delegate { Art.OpenUrl("https://gagagus2281.github.io/rustlab/privacy.html"); };
        footerBtns[3].Click += delegate { Art.OpenUrl("https://discord.com/invite/qjAJckRta"); };
        foot = new Label(); foot.Text = "LABOPTI 1.0"; foot.Font = new Font(Palette.MonoFamily, 7.5f, FontStyle.Regular, GraphicsUnit.Point); foot.ForeColor = Palette.Dim; foot.BackColor = Color.Transparent; foot.AutoSize = false; foot.Size = new Size(110, 20); foot.TextAlign = ContentAlignment.MiddleRight; foot.Location = new Point(ClientSize.Width - 28 - foot.Width, ClientSize.Height - 46); foot.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; Controls.Add(foot);
        LayoutFooter();

        fade = new Timer(); fade.Interval = 15;
        fade.Tick += delegate { Opacity = Math.Min(1.0, Opacity + 0.12); if (Opacity >= 1.0) fade.Stop(); };
        Shown += delegate {
            fade.Start(); LayoutContent();
#if PREVIEW
            string pvScroll = Environment.GetEnvironmentVariable("LABOPTI_PREVIEW_ABOUT_SCROLL");
            if (pvScroll == "bottom") {
                scrollTimer = new Timer(); scrollTimer.Interval = 700;
                scrollTimer.Tick += delegate { scrollTimer.Stop(); scrollTimer.Dispose(); ScrollTo(int.MaxValue / 2); };
                scrollTimer.Start();
            }
#endif
        };
    }

    void LayoutFooter() {
        if (footerBtns == null) return;
        bool compact = ClientSize.Width < 700;
        int pad = compact ? 24 : 38, gap = compact ? 6 : 8, x = compact ? 22 : 26, y = ClientSize.Height - 56;
        for (int i = 0; i < footerBtns.Length; i++) {
            SiteButton b = footerBtns[i];
            int w = TextRenderer.MeasureText(b.Text, footerFont, new Size(4000, 200), TextFormatFlags.NoPadding).Width + pad;
            b.Size = new Size(w, 40); b.Location = new Point(x, y); x += w + gap;
        }
        if (foot != null) foot.Location = new Point(ClientSize.Width - 28 - foot.Width, y + 10);
    }
    static void MarkHandled(MouseEventArgs e) { HandledMouseEventArgs h = e as HandledMouseEventArgs; if (h != null) h.Handled = true; }
    void LayoutContent() {
        if (scroll == null || content == null) return;
        int w = scroll.ClientSize.Width; if (w < 200) return;
        content.Relayout(w);
        scroll.AutoScrollMinSize = new Size(0, content.TotalHeight);
    }
    void RebuildBg() {
        Bitmap old = Tag as Bitmap; Bitmap nb = Theme.BuildBitmap(ClientSize); Tag = nb; if (old != null) old.Dispose();
    }
    protected override void OnLoad(EventArgs e) {
        base.OnLoad(e);
        Rectangle wa = Screen.FromControl(Owner != null ? (Control)Owner : this).WorkingArea;
        int cw = Math.Max(600, Math.Min(820, wa.Width - 60));
        int ch = Math.Max(420, Math.Min(700, wa.Height - 90));
        ClientSize = new Size(cw, ch);
    }
    protected override void OnResize(EventArgs e) {
        base.OnResize(e);
        if (ClientSize.Width > 0 && ClientSize.Height > 0) {
            Bitmap cur = Tag as Bitmap;
            if (cur == null || cur.Size != ClientSize) { RebuildBg(); Invalidate(true); }
        }
        if (foot != null) foot.Visible = ClientSize.Width >= 760;
        LayoutFooter();
        if (scroll != null) LayoutContent();
    }
    protected override void OnPaintBackground(PaintEventArgs e) {
        Bitmap b = Tag as Bitmap;
        if (b == null) { e.Graphics.Clear(BackColor); return; }
        e.Graphics.DrawImageUnscaled(b, 0, 0);
    }
    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Art.DarkTitle(Handle); }
    void ScrollTo(int y) {
        if (scroll == null) return;
        int max = Math.Max(0, scroll.AutoScrollMinSize.Height - scroll.ClientSize.Height);
        if (y < 0) y = 0; if (y > max) y = max;
        scroll.AutoScrollPosition = new Point(0, y);
    }
    void ScrollBy(int dy) { if (scroll != null) ScrollTo(-scroll.AutoScrollPosition.Y + dy); }
    protected override void OnMouseWheel(MouseEventArgs e) { ScrollBy(-e.Delta); base.OnMouseWheel(e); }
    protected override void OnKeyDown(KeyEventArgs e) {
        int page = Math.Max(80, (scroll == null ? 400 : scroll.ClientSize.Height) - 70);
        if (e.KeyCode == Keys.Escape) { Close(); e.Handled = true; return; }
        if (e.KeyCode == Keys.PageDown) { ScrollBy(page); e.Handled = true; return; }
        if (e.KeyCode == Keys.PageUp) { ScrollBy(-page); e.Handled = true; return; }
        if (e.KeyCode == Keys.Down) { ScrollBy(56); e.Handled = true; return; }
        if (e.KeyCode == Keys.Up) { ScrollBy(-56); e.Handled = true; return; }
        if (e.KeyCode == Keys.Home) { ScrollTo(0); e.Handled = true; return; }
        if (e.KeyCode == Keys.End) { ScrollTo(int.MaxValue / 2); e.Handled = true; return; }
        base.OnKeyDown(e);
    }
    protected override void Dispose(bool disposing) {
        if (disposing) {
            if (fade != null) { try { fade.Stop(); fade.Dispose(); } catch { } }
            if (scrollTimer != null) { try { scrollTimer.Stop(); scrollTimer.Dispose(); } catch { } }
            if (footerFont != null) { try { footerFont.Dispose(); } catch { } }
            Bitmap b = Tag as Bitmap; Tag = null; if (b != null) { try { b.Dispose(); } catch { } }
        }
        base.Dispose(disposing);
    }
}

// Содержимое страницы «О программе»: прокручиваемая колонка карточек, нарисованная в стиле LabOpti.
class AboutContent : Control {
    class TextOp { public Rectangle R; public string Text; public Font Font; public Color Color; public TextFormatFlags Flags; }
    class ShapeOp { public int Kind; public RectangleF R; public Color Fill, Border; public float Radius, BorderW; }
    class CardOp { public RectangleF R; public int Style; public List<ShapeOp> Shapes = new List<ShapeOp>(); public List<TextOp> Texts = new List<TextOp>(); }

    const TextFormatFlags FSingle = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
    const TextFormatFlags FWrap = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;

    List<CardOp> cards = new List<CardOp>();
    int totalH;
    Font fHero, fCardTitle, fHead, fBody, fLead, fSmall, fMono, fChip, fNum, fKV;

    public int TotalHeight { get { return totalH; } }

    public AboutContent() {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        fHero = new Font(Palette.TitleFamily, 21f, FontStyle.Bold, GraphicsUnit.Point);
        fCardTitle = new Font(Palette.TitleFamily, 14.5f, FontStyle.Bold, GraphicsUnit.Point);
        fHead = new Font(Palette.BodyFamily, 10.5f, FontStyle.Bold, GraphicsUnit.Point);
        fBody = new Font(Palette.BodyFamily, 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        fLead = new Font(Palette.BodyFamily, 10.25f, FontStyle.Regular, GraphicsUnit.Point);
        fSmall = new Font(Palette.BodyFamily, 8.25f, FontStyle.Regular, GraphicsUnit.Point);
        fMono = new Font(Palette.MonoFamily, 8.25f, FontStyle.Bold, GraphicsUnit.Point);
        fChip = new Font(Palette.BodyFamily, 8.25f, FontStyle.Bold, GraphicsUnit.Point);
        fNum = new Font(Palette.MonoFamily, 8.25f, FontStyle.Bold, GraphicsUnit.Point);
        fKV = new Font(Palette.BodyFamily, 9.5f, FontStyle.Bold, GraphicsUnit.Point);
    }

    protected override void Dispose(bool disposing) {
        if (disposing) {
            Font[] fs = new Font[] { fHero, fCardTitle, fHead, fBody, fLead, fSmall, fMono, fChip, fNum, fKV };
            foreach (Font f in fs) if (f != null) { try { f.Dispose(); } catch { } }
        }
        base.Dispose(disposing);
    }

    public void Relayout(int width) {
        cards.Clear();
        if (width < 360) width = 360;
        int y = 4;
        y = BuildHero(y, width);
        y = BuildCapabilities(y, width);
        y = BuildSteps(y, width);
        y = BuildControls(y, width);
        y = BuildSystem(y, width);
        y = BuildLegal(y, width);
        y = BuildDeveloper(y, width);
        totalH = y + 6;
        Size = new Size(width, totalH);
        Invalidate();
    }

    CardOp NewCard(int y, int width, int style) {
        CardOp c = new CardOp(); c.Style = style;
        c.R = new RectangleF(6, y, width - 12, 10);
        cards.Add(c);
        return c;
    }
    void FitCard(CardOp c, int bottom) { c.R = new RectangleF(c.R.X, c.R.Y, c.R.Width, Math.Max(40f, bottom - c.R.Y)); }
    static ShapeOp Ellipse(float x, float y, float s, Color fill) { ShapeOp o = new ShapeOp(); o.Kind = 1; o.R = new RectangleF(x, y, s, s); o.Fill = fill; return o; }
    static ShapeOp Line(float x, float y, float w, Color fill) { ShapeOp o = new ShapeOp(); o.Kind = 2; o.R = new RectangleF(x, y, w, 1f); o.Fill = fill; return o; }

    void AddCentered(CardOp c, int x, int y, int w, int h, string text, Font f, Color color) {
        TextOp t = new TextOp(); t.R = new Rectangle(x, y, w, h); t.Text = text; t.Font = f; t.Color = color;
        t.Flags = FSingle | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
        c.Texts.Add(t);
    }
    int AddSingle(CardOp c, int x, int y, int w, string text, Font f, Color color, TextFormatFlags align) {
        Size sz = TextRenderer.MeasureText(text, f, new Size(4000, 400), FSingle);
        TextOp t = new TextOp(); t.R = new Rectangle(x, y, w, sz.Height + 2); t.Text = text; t.Font = f; t.Color = color;
        t.Flags = FSingle | align | TextFormatFlags.EndEllipsis;
        c.Texts.Add(t);
        return sz.Height;
    }
    int AddWrap(CardOp c, int x, int y, int w, string text, Font f, Color color) {
        if (w < 40) w = 40;
        Size sz = TextRenderer.MeasureText(text, f, new Size(w, 10000), FWrap);
        TextOp t = new TextOp(); t.R = new Rectangle(x, y, w, sz.Height + 2); t.Text = text; t.Font = f; t.Color = color; t.Flags = FWrap;
        c.Texts.Add(t);
        return sz.Height;
    }
    int AddChips(CardOp c, int x, int y, int maxW, string[] items) {
        int px = x, py = y, chipH = 27, gap = 7, bottom = y;
        for (int i = 0; i < items.Length; i++) {
            Size sz = TextRenderer.MeasureText(items[i], fChip, new Size(4000, 200), FSingle);
            int wChip = sz.Width + 24;
            if (px > x && px + wChip > x + maxW) { px = x; py += chipH + gap; }
            ShapeOp o = new ShapeOp(); o.Kind = 0; o.R = new RectangleF(px, py, wChip, chipH); o.Radius = chipH / 2f; o.Fill = Color.FromArgb(30, 255, 142, 96); o.Border = Color.FromArgb(95, 255, 164, 124); o.BorderW = 1f;
            c.Shapes.Add(o);
            AddCentered(c, px, py, wChip, chipH, items[i], fChip, Palette.RustSoft);
            bottom = py + chipH;
            px += wChip + gap;
        }
        return bottom;
    }
    int AddSectionHead(CardOp c, int cx, int cy, int cw, string kicker, string title, string lead) {
        c.Shapes.Add(Ellipse(cx, cy + 7, 6, Palette.Rust));
        int kh = AddSingle(c, cx + 15, cy, cw - 15, kicker, fMono, Palette.RustLight, 0);
        cy += kh + 8;
        int th = AddSingle(c, cx, cy, cw, title, fCardTitle, Palette.Ink, 0);
        cy += th + 6;
        if (lead != null && lead.Length > 0) cy += AddWrap(c, cx, cy, cw, lead, fBody, Palette.Muted) + 16;
        else cy += 6;
        return cy;
    }
    int AddFeature(CardOp c, int cx, int cy, int cw, string num, string head, string desc, bool divider) {
        int badge = 28, bh = 22;
        ShapeOp b = new ShapeOp(); b.Kind = 0; b.R = new RectangleF(cx, cy, badge, bh); b.Radius = 11f; b.Fill = Color.FromArgb(28, 255, 142, 96); b.Border = Color.FromArgb(78, 255, 150, 105); b.BorderW = 1f;
        c.Shapes.Add(b);
        AddCentered(c, cx, cy, badge, bh, num, fNum, Palette.RustSoft);
        int tx = cx + badge + 12, tw = cw - badge - 12;
        Size hs = TextRenderer.MeasureText(head, fHead, new Size(4000, 200), FSingle);
        int hy = cy + (bh - hs.Height) / 2;
        AddSingle(c, tx, hy, tw, head, fHead, Palette.Ink, 0);
        int dy = cy + bh + 5;
        int dh = AddWrap(c, tx, dy, tw, desc, fBody, Palette.Muted);
        int bottom = dy + dh;
        if (divider) {
            c.Shapes.Add(Line(tx, bottom + 8, tw, Color.FromArgb(24, 255, 230, 205)));
            return bottom + 17;
        }
        return bottom;
    }
    int AddKV(CardOp c, int cx, int cy, int cw, string left, string right, bool divider) {
        int lw = Math.Min(176, cw / 3), gap = 14;
        int rx = cx + lw + gap, rw = cw - lw - gap;
        int lh = AddWrap(c, cx, cy + 1, lw, left, fKV, Palette.RustSoft);
        int rh = AddWrap(c, rx, cy, rw, right, fBody, Palette.Muted);
        int bottom = cy + Math.Max(lh + 1, rh);
        if (divider) {
            c.Shapes.Add(Line(cx, bottom + 8, cw, Color.FromArgb(22, 255, 230, 205)));
            return bottom + 17;
        }
        return bottom;
    }
    int AddBullet(CardOp c, int cx, int cy, int cw, string text) {
        c.Shapes.Add(Ellipse(cx + 3, cy + 7, 4, Palette.Rust));
        int h = AddWrap(c, cx + 18, cy, cw - 18, text, fBody, Palette.Muted);
        return cy + h + 9;
    }

    int BuildHero(int y, int width) {
        CardOp c = NewCard(y, width, 1);
        int cx = 30, cw = width - 60, cy = y + 22;
        c.Shapes.Add(Ellipse(cx, cy + 7, 6, Palette.Rust));
        int kh = AddSingle(c, cx + 15, cy, cw - 15, "LABOPTI 1.0 · УТИЛИТА ДЛЯ WINDOWS", fMono, Palette.RustLight, 0);
        cy += kh + 8;
        int th = AddSingle(c, cx, cy, cw, "Твикер для Windows и Rust", fHero, Palette.Ink, 0);
        cy += th + 4;
        cy += AddWrap(c, cx, cy, cw, "Бесплатная утилита от RustLab: настраивает Windows и игру Rust, управляет автозагрузкой, удаляет программы и службы, создаёт точки восстановления и очищает временные файлы.", fLead, Palette.Muted) + 16;
        cy = AddChips(c, cx, cy, cw, new string[] { "Windows 10 / 11", "Права администратора", ".NET Framework 4.x", "16 параметров", "Работает локально" }) + 14;
        c.Shapes.Add(Line(cx, cy, cw, Color.FromArgb(24, 255, 230, 205)));
        cy += 10;
        int nh = AddSingle(c, cx, cy, cw, "Неофициальный проект RustLab · Не связан с Facepunch Studios", fSmall, Palette.Dim, 0);
        cy += nh + 22;
        FitCard(c, cy);
        return (int)c.R.Bottom + 12;
    }

    int BuildCapabilities(int y, int width) {
        CardOp c = NewCard(y, width, 0);
        int cx = 30, cw = width - 60, cy = y + 22;
        cy = AddSectionHead(c, cx, cy, cw, "01 / ВОЗМОЖНОСТИ", "Что умеет LabOpti", "Четыре вкладки и настройки — всё в одном окне. Твики применяются только по нажатию «Применить».");
        string[][] rows = new string[][] {
            new string[] { "01", "Настройки Windows · 8 параметров", "Телеметрия и службы DiagTrack, план питания «Высокая производительность», задержка меню, анимация окон, задержка автозагрузки, гибернация, реклама и советы Windows, показ расширений файлов." },
            new string[] { "02", "Настройки игр · 8 параметров", "Планирование GPU (HAGS), MMCSS, приоритет активного окна, Game DVR, игровой режим Windows, оптимизация полного экрана, высокий приоритет RustClient.exe, мышь без ускорения." },
            new string[] { "03", "Автозагрузка", "Программы из реестра (HKCU и HKLM, включая 32-битные ветки) и папок автозагрузки Windows. Записи реестра отключаются через StartupApproved, ярлыки переименовываются в *.disabled — изменения можно вернуть." },
            new string[] { "04", "Удаление программ и служб", "Список установленных приложений и служб Windows. Отметьте ненужное и нажмите «Применить»: программы запустят свой деинсталлятор, службы будут остановлены и удалены. Действие необратимо." },
            new string[] { "05", "Точки восстановления", "Меню → «Настройки»: создание контрольной точки перед изменениями и откат Windows к выбранной точке. При восстановлении ПК перезагрузится. Нужна включённая защита системы — иначе точка не создастся." },
            new string[] { "06", "Очистка временных файлов", "Кнопка «Очистить временные файлы» удаляет содержимое %TEMP%, C:\\Windows\\Temp и C:\\Windows\\Prefetch." }
        };
        for (int i = 0; i < rows.Length; i++) cy = AddFeature(c, cx, cy, cw, rows[i][0], rows[i][1], rows[i][2], i < rows.Length - 1);
        FitCard(c, cy + 22);
        return (int)c.R.Bottom + 12;
    }

    int BuildSteps(int y, int width) {
        CardOp c = NewCard(y, width, 0);
        int cx = 30, cw = width - 60, cy = y + 22;
        cy = AddSectionHead(c, cx, cy, cw, "02 / КАК ПОЛЬЗОВАТЬСЯ", "Пошаговая инструкция", "Порядок действий от запуска до применения изменений.");
        string[][] rows = new string[][] {
            new string[] { "1", "Запустите от имени администратора", "Без прав администратора LabOpti покажет уведомление и не станет менять систему." },
            new string[] { "2", "Выберите нужную вкладку", "«Windows» и «Игры» — твики, «Автозагрузка» — программы при старте, «Удаление» — приложения и службы." },
            new string[] { "3", "Отметьте параметры", "Включите нужные переключатели вручную или нажмите «Рекомендованные», чтобы отметить набор по умолчанию." },
            new string[] { "4", "Нажмите «Применить»", "Кнопка показывает число ожидающих изменений. Часть параметров вступает в силу сразу, часть — после перезагрузки Windows или перезапуска Rust." },
            new string[] { "5", "Отмените лишнее", "Выключите переключатель и снова нажмите «Применить». Удалённые программы и службы восстановить нельзя." },
            new string[] { "6", "Создайте точку восстановления", "Меню в правом верхнем углу → «Настройки». Там же можно откатить Windows к сохранённой точке." }
        };
        for (int i = 0; i < rows.Length; i++) cy = AddFeature(c, cx, cy, cw, rows[i][0], rows[i][1], rows[i][2], i < rows.Length - 1);
        FitCard(c, cy + 22);
        return (int)c.R.Bottom + 12;
    }

    int BuildControls(int y, int width) {
        CardOp c = NewCard(y, width, 0);
        int cx = 30, cw = width - 60, cy = y + 22;
        cy = AddSectionHead(c, cx, cy, cw, "03 / УПРАВЛЕНИЕ", "Меню, клавиши и подсказки", "Все команды собраны в кнопке меню в правом верхнем углу окна.");
        string[][] rows = new string[][] {
            new string[] { "Меню", "«Настройки» — точки восстановления Windows. «Мой Discord-сервер» — сообщество RustLab. «Сайт RustLab» — сайт и браузерные инструменты. «О программе» — эта страница. «Выход» — закрыть LabOpti." },
            new string[] { "Esc", "Закрывает открытое меню, окно настроек и страницу «О программе»." },
            new string[] { "Колесо мыши", "Прокручивает списки параметров, автозагрузки, программ и эту страницу." },
            new string[] { "Клавиатура", "На странице «О программе»: ↑ ↓ — построчно, Page Up / Page Down — по экрану, Home / End — в начало и конец." },
            new string[] { "Кнопка «Применить»", "Число в надписи «Применить · N» показывает, сколько изменений ещё не применено. Пока N больше нуля, кнопка пульсирует." },
            new string[] { "Строка состояния", "Внизу окна показывает последнее действие и подсказки. Важные сообщения появляются всплывающей плашкой." },
            new string[] { "Права администратора", "Если их нет, LabOpti покажет уведомление и не станет менять систему." }
        };
        for (int i = 0; i < rows.Length; i++) cy = AddKV(c, cx, cy, cw, rows[i][0], rows[i][1], i < rows.Length - 1);
        FitCard(c, cy + 22);
        return (int)c.R.Bottom + 12;
    }

    int BuildSystem(int y, int width) {
        CardOp c = NewCard(y, width, 0);
        int cx = 30, cw = width - 60, cy = y + 22;
        cy = AddSectionHead(c, cx, cy, cw, "04 / СИСТЕМА", "Требования, установка и данные", "LabOpti — один исполняемый файл, который не требует других программ.");
        string[][] rows = new string[][] {
            new string[] { "Операционная система", "Windows 10 или Windows 11 (64-бит)." },
            new string[] { "Права", "Администратор Windows — для применения изменений. Без прав программа открывается, но только для просмотра." },
            new string[] { "Платформа", ".NET Framework 4.x — встроен в Windows 10 и 11." },
            new string[] { "Установка", "LabOpti-Setup.exe копирует программу в C:\\Program Files\\LabOpti, создаёт ярлык в меню «Пуск» и (по желанию) на рабочем столе, добавляет запись в «Удаление программ». Установщику нужны права администратора и принятие EULA." },
            new string[] { "Удаление", "Через «Параметры → Приложения» или панель «Удаление программ». Установщик удалит файлы, ярлыки и запись о программе." },
            new string[] { "Ваши данные", "Список применённых твиков хранится в %AppData%\\LabOpti\\state.txt. Аккаунт не нужен, телеметрия не собирается, сетевые запросы программа не выполняет." },
            new string[] { "Размер", "LabOpti.exe — около 138 КБ, установщик — около 156 КБ." }
        };
        for (int i = 0; i < rows.Length; i++) cy = AddKV(c, cx, cy, cw, rows[i][0], rows[i][1], i < rows.Length - 1);
        FitCard(c, cy + 22);
        return (int)c.R.Bottom + 12;
    }

    int BuildLegal(int y, int width) {
        CardOp c = NewCard(y, width, 2);
        int cx = 30, cw = width - 60, cy = y + 22;
        cy = AddSectionHead(c, cx, cy, cw, "05 / ЛИЦЕНЗИЯ И ПРЕДУПРЕЖДЕНИЯ", "Правовая информация", "LabOpti распространяется бесплатно по лицензионному соглашению (EULA). Устанавливая или запуская программу, вы принимаете его условия и политику конфиденциальности.");
        string[] bullets = new string[] {
            "Программа предоставляется «как есть», без гарантий отсутствия сбоев, совместимости с конкретным оборудованием и ПО.",
            "LabOpti изменяет реестр, службы Windows и системные параметры. Ответственность за последствия несёт пользователь — создавайте точку восстановления перед первым запуском.",
            "Автор не отвечает за потерю данных или прибыли, сбои системы, снижение производительности и невозможность запуска других приложений.",
            "Программа предназначена для личного некоммерческого использования. Запрещены продажа и перепродажа, изменение и декомпиляция — кроме случаев, прямо разрешённых законом.",
            "Rust — товарный знак Facepunch Studios. Windows — товарный знак Microsoft Corporation. RustLab — неофициальный проект, не связанный с Facepunch Studios и Microsoft.",
            "Полные тексты лицензионного соглашения и политики конфиденциальности опубликованы на сайте RustLab — кнопки «Лицензия (EULA)» и «Конфиденциальность» внизу окна."
        };
        for (int i = 0; i < bullets.Length; i++) cy = AddBullet(c, cx, cy, cw, bullets[i]);
        FitCard(c, cy + 13);
        return (int)c.R.Bottom + 12;
    }

    int BuildDeveloper(int y, int width) {
        CardOp c = NewCard(y, width, 1);
        int cx = 30, cw = width - 60, cy = y + 22;
        cy = AddSectionHead(c, cx, cy, cw, "06 / РАЗРАБОТЧИК", "RustLab", "LabOpti — часть проекта RustLab: утилиты для Windows и Rust, браузерные инструменты и сообщество игроков.");
        string[][] rows = new string[][] {
            new string[] { "Проект", "RustLab — неофициальный сайт и набор инструментов для игроков в Rust: LabOpti и браузерные инструменты." },
            new string[] { "Сайт", "rustlab.com · страница проекта: https://gagagus2281.github.io/rustlab/" },
            new string[] { "Email", "rustlab.com@mail.ru" },
            new string[] { "Discord", "https://discord.com/invite/qjAJckRta" },
            new string[] { "Версия", "LabOpti 1.0 — первый публичный выпуск. © 2026 RustLab." }
        };
        for (int i = 0; i < rows.Length; i++) cy = AddKV(c, cx, cy, cw, rows[i][0], rows[i][1], i < rows.Length - 1);
        FitCard(c, cy + 22);
        return (int)c.R.Bottom + 12;
    }

    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle clip = e.ClipRectangle;
        for (int i = 0; i < cards.Count; i++) {
            CardOp c = cards[i];
            if (c.R.Bottom < clip.Top - 2 || c.R.Top > clip.Bottom + 2) continue;
            DrawCard(g, c);
        }
    }
    void DrawShape(Graphics g, ShapeOp s) {
        if (s.Kind == 1) { using (SolidBrush b = new SolidBrush(s.Fill)) g.FillEllipse(b, s.R); return; }
        if (s.Kind == 2) { using (SolidBrush b = new SolidBrush(s.Fill)) g.FillRectangle(b, s.R); return; }
        using (GraphicsPath p = Palette.Round(s.R, s.Radius)) {
            using (SolidBrush b = new SolidBrush(s.Fill)) g.FillPath(b, p);
            if (s.Border.A > 0) using (Pen pn = new Pen(s.Border, s.BorderW > 0 ? s.BorderW : 1f)) g.DrawPath(pn, p);
        }
    }
    void DrawCard(Graphics g, CardOp c) {
        RectangleF r = c.R;
        Color top, bot, border;
        if (c.Style == 1) { top = Color.FromArgb(255, 44, 33, 26); bot = Color.FromArgb(255, 28, 23, 20); border = Color.FromArgb(150, 164, 103, 72); }
        else if (c.Style == 2) { top = Color.FromArgb(255, 37, 30, 25); bot = Color.FromArgb(255, 26, 22, 19); border = Color.FromArgb(135, 150, 98, 68); }
        else { top = Color.FromArgb(255, 32, 28, 24); bot = Color.FromArgb(255, 24, 21, 18); border = Color.FromArgb(105, 105, 86, 72); }
        using (GraphicsPath p = Palette.Round(r, 15)) {
            using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X, r.Y - 1, r.Width, r.Height + 2), top, bot, 90f)) g.FillPath(b, p);
            using (LinearGradientBrush sheen = new LinearGradientBrush(new RectangleF(r.X, r.Y, r.Width, Math.Max(1f, r.Height / 2f)), Color.FromArgb(16, 255, 230, 205), Color.FromArgb(0, 255, 230, 205), 90f)) {
                GraphicsState st = g.Save(); g.SetClip(p, CombineMode.Intersect); g.FillRectangle(sheen, r.X, r.Y, r.Width, r.Height / 2f + 1); g.Restore(st);
            }
            using (Pen pn = new Pen(border, 1.1f)) g.DrawPath(pn, p);
        }
        for (int i = 0; i < c.Shapes.Count; i++) DrawShape(g, c.Shapes[i]);
        for (int i = 0; i < c.Texts.Count; i++) {
            TextOp t = c.Texts[i];
            TextRenderer.DrawText(g, t.Text, t.Font, t.R, t.Color, t.Flags);
        }
    }
}

// Окно настроек: создание точки восстановления и список точек с кнопкой «Восстановить».
class SettingsForm : Form {
    const string AdminMsg = "Перезайдите в программу от имени администратора";
    SiteButton bCreate, bRefresh; Label rpStatus; VirtualList rpList; Toast toast;
    List<RestorePointInfo> points = new List<RestorePointInfo>();

    public SettingsForm() {
        Text = "LabOpti — настройки"; ClientSize = new Size(760, 580); StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false; KeyPreview = true;
        BackColor = Palette.Bg; ForeColor = Palette.Ink; Font = new Font(Palette.BodyFamily, 9.75f, FontStyle.Regular, GraphicsUnit.Point);
        DoubleBuffered = true; ResizeRedraw = true; Opacity = 0;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        RebuildBg();

        BrandIcon icon = new BrandIcon(); icon.Location = new Point(28, 16); icon.Size = new Size(42, 42); Controls.Add(icon);
        Label title = new Label(); title.Text = "Настройки"; title.Font = new Font(Palette.TitleFamily, 21f, FontStyle.Bold, GraphicsUnit.Point); title.ForeColor = Palette.Ink; title.BackColor = Color.Transparent; title.AutoSize = true; title.Location = new Point(84, 12); Controls.Add(title);
        Kicker kick = new Kicker("RUSTLAB / НАСТРОЙКИ"); kick.Location = new Point(86, 50); kick.Width = 400; Controls.Add(kick);
        SiteButton topClose = new SiteButton("Закрыть", false); topClose.Size = new Size(124, 40); topClose.Font = new Font(Palette.BodyFamily, 9.5f, FontStyle.Bold, GraphicsUnit.Point); topClose.Location = new Point(ClientSize.Width - 28 - topClose.Width, 22); topClose.Anchor = AnchorStyles.Top | AnchorStyles.Right; Controls.Add(topClose);
        topClose.Click += delegate { Close(); };

        Label sec = new Label(); sec.Text = "ТОЧКА ВОССТАНОВЛЕНИЯ"; sec.Font = new Font(Palette.MonoFamily, 8.5f, FontStyle.Bold, GraphicsUnit.Point); sec.ForeColor = Palette.RustLight; sec.BackColor = Color.Transparent; sec.AutoSize = true; sec.Location = new Point(32, 92); Controls.Add(sec);
        Label desc = new Label(); desc.Text = "Создайте точку перед изменениями или откатите Windows к сохранённой точке. При восстановлении ПК перезагрузится."; desc.Font = new Font(Palette.BodyFamily, 9.5f, FontStyle.Regular, GraphicsUnit.Point); desc.ForeColor = Palette.Muted; desc.BackColor = Color.Transparent; desc.AutoSize = false; desc.Size = new Size(696, 38); desc.Location = new Point(32, 118); Controls.Add(desc);

        bCreate = new SiteButton("Создать точку восстановления", true); bCreate.IconKind = 3; bCreate.Size = new Size(304, 44); bCreate.Location = new Point(32, 158); Controls.Add(bCreate);
        bRefresh = new SiteButton("Обновить список", false); bRefresh.IconKind = 2; bRefresh.Size = new Size(208, 44); bRefresh.Location = new Point(348, 158); Controls.Add(bRefresh);
        rpStatus = new Label(); rpStatus.AutoSize = false; rpStatus.BackColor = Color.Transparent; rpStatus.ForeColor = Palette.Muted; rpStatus.Font = new Font(Palette.MonoFamily, 8.25f, FontStyle.Bold, GraphicsUnit.Point); rpStatus.TextAlign = ContentAlignment.MiddleRight; rpStatus.AutoEllipsis = true; rpStatus.Location = new Point(566, 158); rpStatus.Size = new Size(170, 44); rpStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right; Controls.Add(rpStatus);

        rpList = new VirtualList(); rpList.Location = new Point(24, 216); rpList.Size = new Size(712, 308); rpList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; Controls.Add(rpList);
        rpList.ActionClicked += delegate(object s, RowEventArgs e) { RestoreClicked(e.Index); };

        Label foot = new Label(); foot.Text = "WINDOWS 10 / 11 · SYSTEM RESTORE"; foot.Font = new Font(Palette.MonoFamily, 7.5f, FontStyle.Regular, GraphicsUnit.Point); foot.ForeColor = Palette.Dim; foot.BackColor = Color.Transparent; foot.AutoSize = true; foot.Location = new Point(32, ClientSize.Height - 28); foot.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; Controls.Add(foot);
        toast = new Toast(); Controls.Add(toast);

        bCreate.Click += delegate { CreatePoint(); };
        bRefresh.Click += delegate { LoadPoints(); };
        Timer loadTimer = new Timer(); loadTimer.Interval = 180;
        loadTimer.Tick += delegate { loadTimer.Stop(); loadTimer.Dispose(); LoadPoints(); };
        Shown += delegate {
            Timer ft = new Timer(); ft.Interval = 15;
            ft.Tick += delegate { Opacity = Math.Min(1.0, Opacity + 0.12); if (Opacity >= 1.0) ft.Stop(); };
            ft.Start(); loadTimer.Start();
        };
    }

    void RebuildBg() {
        Bitmap old = Tag as Bitmap; Bitmap nb = Theme.BuildBitmap(ClientSize); Tag = nb; if (old != null) old.Dispose();
    }
    protected override void OnResize(EventArgs e) {
        base.OnResize(e);
        if (ClientSize.Width > 0 && ClientSize.Height > 0) {
            Bitmap cur = Tag as Bitmap;
            if (cur == null || cur.Size != ClientSize) { RebuildBg(); Invalidate(true); }
        }
        if (toast != null && toast.Visible) toast.Reposition(ClientSize.Width / 2, ClientSize.Height - 22);
    }
    protected override void OnPaintBackground(PaintEventArgs e) {
        Bitmap b = Tag as Bitmap;
        if (b == null) { e.Graphics.Clear(BackColor); return; }
        e.Graphics.DrawImageUnscaled(b, 0, 0);
    }
    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Art.DarkTitle(Handle); }
    protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Escape) { Close(); e.Handled = true; } base.OnKeyDown(e); }
    protected override void Dispose(bool disposing) {
        if (disposing) { Bitmap b = Tag as Bitmap; Tag = null; if (b != null) { try { b.Dispose(); } catch { } } }
        base.Dispose(disposing);
    }
    static bool IsAdmin() {
#if PREVIEW
        if (Environment.GetEnvironmentVariable("LABOPTI_PREVIEW_NONADMIN") == "1") return false;
        return true;
#else
        return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
#endif
    }
    void ShowNotice(string msg) {
        rpStatus.ForeColor = Palette.RustLight; rpStatus.Text = msg;
        toast.ShowMessage(msg, ClientSize.Width / 2, ClientSize.Height - 22);
    }
    static List<string> RunPs(string script, int timeoutMs, out string err) {
        err = ""; List<string> output = new List<string>();
        try {
            string full = "[Console]::OutputEncoding=[Text.Encoding]::UTF8\n" + script;
            string enc = Convert.ToBase64String(Encoding.Unicode.GetBytes(full));
            ProcessStartInfo si = new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -EncodedCommand " + enc);
            si.CreateNoWindow = true; si.UseShellExecute = false; si.RedirectStandardOutput = true; si.RedirectStandardError = true;
            si.StandardOutputEncoding = Encoding.UTF8; si.StandardErrorEncoding = Encoding.UTF8;
            Process p = Process.Start(si);
            Task<string> so = p.StandardOutput.ReadToEndAsync(); Task<string> se = p.StandardError.ReadToEndAsync();
            if (!p.WaitForExit(timeoutMs)) { try { p.Kill(); } catch { } err = "timeout"; return output; }
            string s = so.Result ?? ""; string e = se.Result ?? "";
            foreach (string ln in s.Replace("\r", "").Split('\n')) if (ln.Trim().Length > 0) output.Add(ln.Trim());
            if (e.Trim().Length > 0) err = e.Trim();
        } catch (Exception ex) { err = ex.Message; }
        return output;
    }
    static string FormatRpDate(string raw) {
        string s = (raw ?? "").Trim();
        if (s.Length >= 14) {
            bool digits = true; for (int i = 0; i < 14; i++) if (!char.IsDigit(s[i])) { digits = false; break; }
            if (digits) {
                try {
                    DateTime dt = new DateTime(int.Parse(s.Substring(0, 4)), int.Parse(s.Substring(4, 2)), int.Parse(s.Substring(6, 2)), int.Parse(s.Substring(8, 2)), int.Parse(s.Substring(10, 2)), int.Parse(s.Substring(12, 2)));
                    return dt.ToString("dd.MM.yyyy HH:mm");
                } catch { }
            }
        }
        DateTime dt2;
        if (DateTime.TryParse(s, out dt2)) return dt2.ToString("dd.MM.yyyy HH:mm");
        return s.Length > 0 ? s : "—";
    }
    void LoadPoints() {
        rpStatus.ForeColor = Palette.Muted; rpStatus.Text = "Загружаю...";
        bCreate.Enabled = false; bRefresh.Enabled = false; Application.DoEvents();
        string script =
            "$ErrorActionPreference='Stop'\n" +
            "try {\n" +
            "  $pts = $null\n" +
            "  try { $pts = Get-CimInstance -Namespace root/default -ClassName SystemRestore -ErrorAction Stop } catch { }\n" +
            "  if ($pts -eq $null) { try { $pts = Get-WmiObject -Namespace root/default -Class SystemRestore -ErrorAction Stop } catch { } }\n" +
            "  if ($pts -ne $null) {\n" +
            "    foreach ($p in @($pts)) {\n" +
            "      $raw = ''\n" +
            "      if ($p.CreationTime -is [datetime]) { $raw = $p.CreationTime.ToString('yyyyMMddHHmmss') } else { $raw = [string]$p.CreationTime }\n" +
            "      $desc = ([string]$p.Description -replace '[\\r\\n|]+', ' ')\n" +
            "      Write-Output ('RP|' + $p.SequenceNumber + '|' + $raw + '|' + $desc)\n" +
            "    }\n" +
            "  } else { Write-Output 'EMPTY' }\n" +
            "} catch { Write-Output ('ERR|' + $_.Exception.Message) }\n";
        string err; List<string> lines = RunPs(script, 45000, out err);
        points.Clear();
        foreach (string ln in lines) {
            if (!ln.StartsWith("RP|")) continue;
            string[] p = ln.Split(new char[] { '|' }, 4); if (p.Length < 4) continue;
            int seq; if (!int.TryParse(p[1], out seq)) continue;
            RestorePointInfo rp = new RestorePointInfo(); rp.Seq = seq; rp.Date = FormatRpDate(p[2]);
            string d = p[3].Trim(); rp.Desc = d.Length > 0 ? d : "Точка восстановления"; points.Add(rp);
        }
        points.Sort(delegate(RestorePointInfo a, RestorePointInfo b) { return b.Seq.CompareTo(a.Seq); });
#if PREVIEW
        if (points.Count == 0 && Environment.GetEnvironmentVariable("LABOPTI_PREVIEW_SAMPLES") == "1") {
            RestorePointInfo p1 = new RestorePointInfo(); p1.Seq = 42; p1.Date = "19.12.2026 12:40"; p1.Desc = "LabOpti"; points.Add(p1);
            RestorePointInfo p2 = new RestorePointInfo(); p2.Seq = 41; p2.Date = "18.12.2026 21:15"; p2.Desc = "Установка драйвера видеокарты"; points.Add(p2);
            RestorePointInfo p3 = new RestorePointInfo(); p3.Seq = 40; p3.Date = "15.12.2026 09:02"; p3.Desc = "Автоматическая точка восстановления"; points.Add(p3);
        }
#endif
        bCreate.Enabled = true; bRefresh.Enabled = true;
        rpList.EmptyTitle = "Точек восстановления нет";
        rpList.EmptyText = "Создайте точку кнопкой выше — она появится в списке. Если защита системы отключена, Windows может не хранить точки.";
        BuildPointRows(true);
        rpStatus.ForeColor = Palette.Muted; rpStatus.Text = "ТОЧЕК: " + points.Count;
    }
    void BuildPointRows(bool animate) {
        List<VRow> rows = new List<VRow>();
        if (points.Count > 0) {
            VRow sec = new VRow(); sec.Kind = VirtualList.RKSection; sec.Title = "ТОЧКИ ВОССТАНОВЛЕНИЯ · " + points.Count; rows.Add(sec);
            foreach (RestorePointInfo p in points) {
                VRow r = new VRow(); r.Kind = VirtualList.RKAction; r.Title = p.Desc; r.Subtitle = "Точка №" + p.Seq + " · " + p.Date; r.Tag = "№" + p.Seq;
                r.BtnText = "Восстановить"; r.ToggleOnClick = false; r.ButtonAccent = true; r.Data = p; rows.Add(r);
            }
        }
        rpList.SetRows(rows, animate);
    }
    void CreatePoint() {
        if (!IsAdmin()) { ShowNotice(AdminMsg); return; }
        bCreate.Enabled = false; bRefresh.Enabled = false;
        rpStatus.ForeColor = Palette.RustLight; rpStatus.Text = "Создаю точку..."; Application.DoEvents();
        string script =
            "$ErrorActionPreference='Stop'\n" +
            "try {\n" +
            "  Enable-ComputerRestore -Drive 'C:\\'\n" +
            "  Checkpoint-Computer -Description 'LabOpti' -RestorePointType MODIFY_SETTINGS -ErrorAction Stop\n" +
            "  Write-Output 'OK'\n" +
            "} catch { Write-Output ('ERR|' + $_.Exception.Message) }\n";
        string err; List<string> lines = RunPs(script, 180000, out err);
        bool ok = false; string emsg = "";
        foreach (string ln in lines) { if (ln == "OK") ok = true; else if (ln.StartsWith("ERR|")) emsg = ln.Substring(4); }
        if (!ok && emsg.Length == 0) emsg = err;
        try { System.Threading.Thread.Sleep(500); } catch { }
        bCreate.Enabled = true; bRefresh.Enabled = true;
        LoadPoints();
        if (ok) { rpStatus.ForeColor = Palette.RustLight; rpStatus.Text = "ТОЧЕК: " + points.Count + " · СОЗДАНА"; }
        else {
            rpStatus.ForeColor = Palette.RustSoft; rpStatus.Text = "НЕ УДАЛОСЬ СОЗДАТЬ";
            string m1 = (emsg ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
            if (m1.Length > 150) m1 = m1.Substring(0, 150) + "…";
            if (points.Count == 0) {
                rpList.EmptyTitle = "Точка не создана";
                rpList.EmptyText = (m1.Length > 0 ? ("Windows: " + m1 + "\n") : "") + "Проверьте, что включена «Защита системы» для диска C: и служба VSS не отключена.";
                rpList.Invalidate();
            } else ShowNotice("Не удалось создать точку восстановления");
        }
    }
    void RestoreClicked(int idx) {
        if (idx < 0 || idx >= rpList.Rows.Count) return;
        RestorePointInfo rp = rpList.Rows[idx].Data as RestorePointInfo; if (rp == null) return;
        if (!IsAdmin()) { ShowNotice(AdminMsg); return; }
        string q = "Восстановить Windows к точке №" + rp.Seq + " от " + rp.Date + "?\n«" + rp.Desc + "»\n\nПК сразу перезагрузится. Несохранённые данные будут потеряны.";
        if (MessageBox.Show(this, q, "Восстановление системы", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        rpStatus.ForeColor = Palette.RustLight; rpStatus.Text = "Запускаю..."; Application.DoEvents();
        try {
            string ps = "$ErrorActionPreference='Stop'; Restore-Computer -RestorePoint " + rp.Seq + " -Confirm:$false";
            string enc = Convert.ToBase64String(Encoding.Unicode.GetBytes(ps));
            ProcessStartInfo si = new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -EncodedCommand " + enc);
            si.CreateNoWindow = true; si.UseShellExecute = false; si.WindowStyle = ProcessWindowStyle.Hidden;
            Process.Start(si);
            rpStatus.ForeColor = Palette.RustLight; rpStatus.Text = "ВОССТАНОВЛЕНИЕ ЗАПУЩЕНО";
            ShowNotice("Восстановление запущено. ПК перезагрузится.");
        } catch (Exception ex) { rpStatus.ForeColor = Palette.RustSoft; rpStatus.Text = "ОШИБКА ЗАПУСКА"; ShowNotice("Ошибка: " + ex.Message); }
    }
}

