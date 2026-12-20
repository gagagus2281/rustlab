using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

// Палитра и фон в стиле сайта RustLab.
static class SPalette {
    public static readonly Color Bg = Color.FromArgb(21, 20, 18);
    public static readonly Color Ink = Color.FromArgb(250, 244, 233);
    public static readonly Color Muted = Color.FromArgb(199, 189, 178);
    public static readonly Color Dim = Color.FromArgb(172, 161, 151);
    public static readonly Color Line = Color.FromArgb(74, 64, 56);
    public static readonly Color Rust = Color.FromArgb(255, 128, 89);
    public static readonly Color RustLight = Color.FromArgb(255, 176, 145);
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

static class STheme {
    public static Bitmap Bg;
    public static void Build(Size s) {
        if (s.Width <= 0 || s.Height <= 0) return;
        Bitmap b = new Bitmap(s.Width, s.Height);
        using (Graphics g = Graphics.FromImage(b)) {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(SPalette.Bg);
            Glow(g, new RectangleF(s.Width * .36f, -s.Height * .55f, s.Width * .95f, s.Height * 1.15f), Color.FromArgb(74, 97, 66, 49));
            Glow(g, new RectangleF(-s.Width * .42f, s.Height * .28f, s.Width * 1.05f, s.Height * 1.05f), Color.FromArgb(38, 85, 64, 49));
            Glow(g, new RectangleF(s.Width * .55f, s.Height * .62f, s.Width * .7f, s.Height * .7f), Color.FromArgb(22, 181, 87, 50));
        }
        Bitmap old = Bg; Bg = b; if (old != null) old.Dispose();
    }
    static void Glow(Graphics g, RectangleF r, Color c) {
        using (GraphicsPath p = new GraphicsPath()) {
            p.AddEllipse(r);
            using (PathGradientBrush b = new PathGradientBrush(p)) { b.CenterColor = c; b.SurroundColors = new Color[] { Color.FromArgb(0, c) }; g.FillPath(b, p); }
        }
    }
    public static void PaintBg(Control c, Graphics g) {
        Form f = c.FindForm();
        if (f == null || Bg == null) { g.Clear(SPalette.Bg); return; }
        Point o = f.PointToClient(c.PointToScreen(Point.Empty));
        g.DrawImageUnscaled(Bg, -o.X, -o.Y);
    }
}

class SIcon : Control {
    public SIcon() {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent; Size = new Size(46, 46);
    }
    protected override void OnPaintBackground(PaintEventArgs e) { STheme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Min(Width, Height); float k = s / 64f; float ox = (Width - s) / 2f, oy = (Height - s) / 2f;
        using (GraphicsPath bg = SPalette.Round(new RectangleF(ox + 2 * k, oy + 2 * k, 60 * k, 60 * k), 12 * k)) {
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

class SName : Control {
    public SName() {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        BackColor = Color.Transparent; Size = new Size(210, 40); Font = new Font(SPalette.TitleFamily, 22f, FontStyle.Bold, GraphicsUnit.Point);
    }
    protected override void OnPaintBackground(PaintEventArgs e) { STheme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics;
        Size a = TextRenderer.MeasureText(g, "Lab", Font, new Size(2000, 100), TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, "Lab", Font, new Point(0, 2), SPalette.Ink, Color.Transparent, TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, "Opti", Font, new Point(a.Width, 2), SPalette.Rust, Color.Transparent, TextFormatFlags.NoPadding);
    }
}

class SKicker : Control {
    public SKicker(string text) {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        BackColor = Color.Transparent; Text = text; Font = new Font(SPalette.MonoFamily, 8.25f, FontStyle.Bold, GraphicsUnit.Point); Height = 20;
    }
    protected override void OnPaintBackground(PaintEventArgs e) { STheme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        using (SolidBrush b = new SolidBrush(SPalette.Rust)) g.FillEllipse(b, 1, (Height - 6) / 2f, 6, 6);
        TextRenderer.DrawText(g, Text, Font, new Point(15, (Height - 15) / 2), SPalette.RustLight, Color.Transparent, TextFormatFlags.NoPadding);
    }
}

// Кнопка в стиле сайта: оранжевая градиентная (Primary) или полупрозрачная с тёплой рамкой.
class SBtn : Control {
    public bool Primary;
    bool hov, down;
    public SBtn(string t) {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent; Text = t; Height = 46; Cursor = Cursors.Hand;
        Font = new Font(SPalette.BodyFamily, 10.5f, FontStyle.Bold, GraphicsUnit.Point);
    }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { down = true; Invalidate(); } base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnPaintBackground(PaintEventArgs e) { STheme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        RectangleF r = new RectangleF(2, 2, Width - 5, Height - 5);
        using (GraphicsPath p = SPalette.Round(r, 13)) {
            if (!Enabled) {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(255, 30, 26, 23))) g.FillPath(b, p);
                using (Pen pn = new Pen(Color.FromArgb(90, SPalette.Line), 1f)) g.DrawPath(pn, p);
            } else if (Primary) {
                Color c1 = down ? Color.FromArgb(255, 154, 108) : hov ? Color.FromArgb(255, 172, 131) : Color.FromArgb(255, 176, 134);
                Color c2 = down ? Color.FromArgb(255, 112, 66) : Color.FromArgb(255, 128, 89);
                using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2), c1, c2, 12f)) g.FillPath(b, p);
                using (Pen pn = new Pen(Color.FromArgb(255, 158, 117), 1.1f)) g.DrawPath(pn, p);
            } else {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(hov ? 38 : 20, 249, 215, 190))) g.FillPath(b, p);
                using (Pen pn = new Pen(hov ? SPalette.RustLight : Color.FromArgb(80, 221, 184, 155), 1.1f)) g.DrawPath(pn, p);
            }
        }
        Color tc = !Enabled ? SPalette.Dim : Primary ? SPalette.RustInk : (hov ? SPalette.Ink : Color.FromArgb(238, 228, 216));
        TextRenderer.DrawText(g, Text, Font, Rectangle.Round(r), tc, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

// Флажок в стиле сайта: тёмный квадрат со скруглением, при выборе — оранжевый с тёмной галочкой.
class SCheck : Control {
    public bool Checked;
    bool hov;
    public SCheck(string t) {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        BackColor = Color.Transparent; Text = t; Height = 28; Cursor = Cursors.Hand; Font = new Font(SPalette.BodyFamily, 9.5f, FontStyle.Regular, GraphicsUnit.Point);
    }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnClick(EventArgs e) { Checked = !Checked; Invalidate(); base.OnClick(e); }
    protected override void OnPaintBackground(PaintEventArgs e) { STheme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        RectangleF box = new RectangleF(3, (Height - 22) / 2f, 22, 22);
        using (GraphicsPath p = SPalette.Round(box, 6.5f)) {
            if (Checked) {
                using (LinearGradientBrush b = new LinearGradientBrush(new RectangleF(box.X - 1, box.Y - 1, box.Width + 2, box.Height + 2), Color.FromArgb(255, 176, 134), Color.FromArgb(255, 128, 89), 20f)) g.FillPath(b, p);
                using (Pen pn = new Pen(Color.FromArgb(255, 158, 117), 1f)) g.DrawPath(pn, p);
                using (Pen ck = new Pen(SPalette.RustInk, 2.4f)) { ck.StartCap = LineCap.Round; ck.EndCap = LineCap.Round; ck.LineJoin = LineJoin.Round; g.DrawLines(ck, new PointF[] { new PointF(box.X + 6f, box.Y + 11.3f), new PointF(box.X + 9.8f, box.Y + 15f), new PointF(box.X + 16.4f, box.Y + 7.6f) }); }
            } else {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(255, 36, 31, 27))) g.FillPath(b, p);
                using (Pen pn = new Pen(hov ? SPalette.RustLight : Color.FromArgb(140, 90, 75, 64), 1.2f)) g.DrawPath(pn, p);
            }
        }
        TextRenderer.DrawText(g, Text, Font, new Rectangle(34, 0, Width - 34, Height), SPalette.Ink, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

class Setup : Form {
    Label info; SBtn go; SCheck desk; SCheck eula;
    protected override void OnPaintBackground(PaintEventArgs e) {
        if (STheme.Bg != null && STheme.Bg.Size == ClientSize) e.Graphics.DrawImageUnscaled(STheme.Bg, 0, 0);
        else { e.Graphics.Clear(SPalette.Bg); }
    }
    protected override void OnResize(EventArgs e) { base.OnResize(e); if (ClientSize.Width > 0 && ClientSize.Height > 0 && (STheme.Bg == null || STheme.Bg.Size != ClientSize)) { STheme.Build(ClientSize); Invalidate(true); } }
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
    public Setup() {
        Text = "LabOpti — установка"; ClientSize = new Size(560, 384); StartPosition = FormStartPosition.CenterScreen; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false;
        BackColor = SPalette.Bg; ForeColor = SPalette.Ink; Font = new Font(SPalette.BodyFamily, 9.75f, FontStyle.Regular, GraphicsUnit.Point); DoubleBuffered = true;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        STheme.Build(ClientSize);
        SIcon icon = new SIcon(); icon.Location = new Point(32, 24); Controls.Add(icon);
        SName name = new SName(); name.Location = new Point(90, 16); Controls.Add(name);
        SKicker kick = new SKicker("RUSTLAB / УСТАНОВКА ДЛЯ WINDOWS"); kick.Location = new Point(92, 58); kick.Width = 420; Controls.Add(kick);
        Label s = new Label(); s.Text = "Твикер для игр и Windows. Установщик скопирует программу в Program Files и создаст ярлыки."; s.ForeColor = SPalette.Muted; s.BackColor = Color.Transparent; s.AutoSize = false; s.Size = new Size(492, 48); s.Location = new Point(34, 104); Controls.Add(s);
        desk = new SCheck("Создать ярлык на рабочем столе"); desk.Checked = true; desk.Size = new Size(340, 28); desk.Location = new Point(34, 164); Controls.Add(desk);
        eula = new SCheck("Я прочитал и принимаю лицензионное соглашение (EULA)"); eula.Checked = false; eula.Size = new Size(492, 28); eula.Location = new Point(34, 196); Controls.Add(eula);
        eula.Click += delegate { go.Enabled = eula.Checked; };
        info = new Label(); info.ForeColor = SPalette.Muted; info.BackColor = Color.Transparent; info.Font = new Font(SPalette.MonoFamily, 8.5f, FontStyle.Regular, GraphicsUnit.Point); info.AutoSize = false; info.Size = new Size(492, 44); info.Location = new Point(34, 232); Controls.Add(info);
        go = new SBtn("Установить"); go.Primary = true; go.Width = 210; go.Height = 48; go.Location = new Point(32, 282); go.Enabled = false; Controls.Add(go);
        go.Click += delegate { Install(); };
        Label note = new Label(); note.Text = "WINDOWS 10 / 11 · УСТАНОВЩИК БЕЗ ЦИФРОВОЙ ПОДПИСИ"; note.ForeColor = SPalette.Dim; note.BackColor = Color.Transparent; note.Font = new Font(SPalette.MonoFamily, 7.5f, FontStyle.Regular, GraphicsUnit.Point); note.AutoSize = false; note.Size = new Size(492, 20); note.Location = new Point(34, 346); Controls.Add(note);
    }
    static void Sh(string cmd) {
        ProcessStartInfo si = new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command \"" + cmd + "\"");
        si.CreateNoWindow = true; si.UseShellExecute = false;
        try { Process p = Process.Start(si); p.WaitForExit(30000); } catch { }
    }
    static string Lnk(string path, string target, string dir) {
        return "$s=(New-Object -ComObject WScript.Shell).CreateShortcut('" + path + "');$s.TargetPath='" + target + "';$s.WorkingDirectory='" + dir + "';$s.Save();";
    }
    bool done; string exePath;
    void Install() {
        if (done) { try { Process.Start(exePath); } catch { } Close(); return; }
        if (!eula.Checked) { info.ForeColor = SPalette.RustLight; info.Text = "Сначала примите лицензионное соглашение."; return; }
        try {
            go.Enabled = false; info.Text = "Копирую файлы..."; Application.DoEvents();
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "LabOpti");
            Directory.CreateDirectory(dir);
            string exe = Path.Combine(dir, "LabOpti.exe");
            using (Stream rs = Assembly.GetExecutingAssembly().GetManifestResourceStream("LabOpti.exe"))
            using (FileStream fs = File.Create(exe)) { rs.CopyTo(fs); }
            string un = Path.Combine(dir, "uninstall.cmd");
            string sm = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms), "LabOpti.lnk");
            string dk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory), "LabOpti.lnk");
            File.WriteAllText(un, "@echo off\r\ntaskkill /f /im LabOpti.exe >nul 2>&1\r\ndel \"" + sm + "\" >nul 2>&1\r\ndel \"" + dk + "\" >nul 2>&1\r\nreg delete \"HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\LabOpti\" /f >nul 2>&1\r\nstart \"\" /b cmd /c \"timeout /t 2 >nul & rd /s /q \\\"" + dir + "\\\"\"\r\n");
            string ps = Lnk(sm, exe, dir);
            if (desk.Checked) ps += Lnk(dk, exe, dir);
            Sh(ps);
            using (RegistryKey k = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\LabOpti")) {
                k.SetValue("DisplayName", "LabOpti"); k.SetValue("DisplayVersion", "1.0"); k.SetValue("Publisher", "RustLab");
                k.SetValue("InstallLocation", dir); k.SetValue("DisplayIcon", exe); k.SetValue("UninstallString", "\"" + un + "\"");
                k.SetValue("NoModify", 1, RegistryValueKind.DWord);
            }
            info.ForeColor = SPalette.RustLight;
            info.Text = "Готово! LabOpti установлен.";
            go.Text = "Запустить"; go.Enabled = true;
            done = true; exePath = exe;
        } catch (Exception ex) { info.Text = "Ошибка: " + ex.Message; go.Enabled = true; }
    }
    [STAThread] static void Main() { Application.EnableVisualStyles(); Application.Run(new Setup()); }
}
