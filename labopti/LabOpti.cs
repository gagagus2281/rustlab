using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Windows.Forms;

class Tw { public string Name, Desc, On, Off; public bool Rec; }

// Жёлто-чёрная тема: общий фон (свечения + полосы + виньетка) кэшируется в Bitmap,
// а "стеклянные" элементы рисуют поверх него полупрозрачные слои.
static class Theme {
    public static readonly Color Y = Color.FromArgb(255, 212, 0);
    public static readonly Color YLight = Color.FromArgb(255, 230, 128);
    public static readonly Color Text = Color.FromArgb(255, 248, 225);
    public static readonly Color Muted = Color.FromArgb(207, 198, 166);
    public static Bitmap Bg;

    public static void Build(Size s) {
        if (s.Width <= 0 || s.Height <= 0) return;
        Bitmap b = new Bitmap(s.Width, s.Height);
        using (Graphics g = Graphics.FromImage(b)) {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(6, 6, 8));
            Glow(g, new RectangleF(-s.Width * .35f, -s.Height * .55f, s.Width * 1.0f, s.Height * 1.1f), Color.FromArgb(70, 255, 200, 0));
            Glow(g, new RectangleF(s.Width * .55f, s.Height * .1f, s.Width * .8f, s.Height * .9f), Color.FromArgb(40, 255, 150, 0));
            Glow(g, new RectangleF(s.Width * .1f, s.Height * .7f, s.Width * .8f, s.Height * .7f), Color.FromArgb(28, 255, 228, 92));
            using (Pen p = new Pen(Color.FromArgb(7, 255, 212, 0), 2f))
                for (int x = -s.Height; x < s.Width; x += 14) g.DrawLine(p, x, 0, x + s.Height, s.Height);
            using (GraphicsPath vp = new GraphicsPath()) {
                RectangleF vr = new RectangleF(-s.Width * .25f, -s.Height * .3f, s.Width * 1.5f, s.Height * 1.6f);
                vp.AddEllipse(vr);
                using (PathGradientBrush vb = new PathGradientBrush(vp)) {
                    ColorBlend cb = new ColorBlend(4);
                    cb.Colors = new Color[] { Color.FromArgb(235, 0, 0, 0), Color.FromArgb(150, 0, 0, 0), Color.FromArgb(0, 0, 0, 0), Color.FromArgb(0, 0, 0, 0) };
                    cb.Positions = new float[] { 0f, .22f, .5f, 1f };
                    vb.InterpolationColors = cb;
                    g.FillRectangle(vb, 0, 0, s.Width, s.Height);
                }
            }
        }
        Bitmap old = Bg; Bg = b; if (old != null) old.Dispose();
    }
    static void Glow(Graphics g, RectangleF r, Color c) {
        using (GraphicsPath p = new GraphicsPath()) {
            p.AddEllipse(r);
            using (PathGradientBrush b = new PathGradientBrush(p)) { b.CenterColor = c; b.SurroundColors = new Color[] { Color.FromArgb(0, c) }; g.FillPath(b, p); }
        }
    }
    // Рисует общий фон окна под контролом c (как будто сквозь него).
    public static void PaintBg(Control c, Graphics g) {
        Form f = c.FindForm();
        if (f == null || Bg == null) { g.Clear(Color.FromArgb(6, 6, 8)); return; }
        Point o = f.PointToClient(c.PointToScreen(Point.Empty));
        g.DrawImageUnscaled(Bg, -o.X, -o.Y);
    }
    // Стеклянная плашка: полупрозрачная заливка, блик сверху, светящаяся рамка.
    public static void Glass(Graphics g, Rectangle r, int radius, Color tint, int fillA, int borderA, bool glow) {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (glow)
            for (int i = 3; i >= 1; i--) {
                Rectangle gr = Rectangle.Inflate(r, i * 2 - 6, i * 2 - 6);
                using (GraphicsPath gp = Toggle.Sq(gr, radius)) using (Pen gpn = new Pen(Color.FromArgb(18 * (4 - i), Y), i * 2)) g.DrawPath(gpn, gp);
            }
        using (GraphicsPath p = Toggle.Sq(r, radius)) {
            using (LinearGradientBrush b = new LinearGradientBrush(r, Color.FromArgb(Math.Min(255, fillA + 14), tint), Color.FromArgb(Math.Max(0, fillA - 10), tint), 70f)) g.FillPath(b, p);
            Rectangle hr = new Rectangle(r.X, r.Y, r.Width, Math.Max(1, r.Height / 2));
            using (LinearGradientBrush hb = new LinearGradientBrush(hr, Color.FromArgb(26, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 90f)) {
                Region old = g.Clip; g.SetClip(p, CombineMode.Intersect); g.FillRectangle(hb, hr); g.Clip = old;
            }
            using (Pen pn = new Pen(Color.FromArgb(borderA, Y))) g.DrawPath(pn, p);
            using (Pen hl = new Pen(Color.FromArgb(55, 255, 255, 255))) g.DrawLine(hl, r.X + radius, r.Y + 1, r.Right - radius, r.Y + 1);
        }
    }
}

class Toggle : Control {
    public bool Checked;
    public event EventHandler Changed;
    public Toggle() {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        BackColor = Color.Transparent; Size = new Size(68, 36); Cursor = Cursors.Hand;
    }
    protected override void OnClick(EventArgs e) { Checked = !Checked; Invalidate(); if (Changed != null) Changed(this, e); base.OnClick(e); }
    public void Set(bool v) { Checked = v; Invalidate(); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle r = new Rectangle(1, 3, 64, 30);
        using (GraphicsPath p = Sq(r, 15)) {
            if (Checked) {
                using (LinearGradientBrush b = new LinearGradientBrush(r, Color.FromArgb(150, 255, 212, 0), Color.FromArgb(60, 255, 170, 0), 0f)) g.FillPath(b, p);
                using (Pen pn = new Pen(Theme.Y, 1.5f)) g.DrawPath(pn, p);
            } else {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(28, 255, 255, 255))) g.FillPath(b, p);
                using (Pen pn = new Pen(Color.FromArgb(70, 255, 255, 255))) g.DrawPath(pn, p);
            }
        }
        int x = Checked ? 39 : 5;
        Rectangle k = new Rectangle(x, 7, 22, 22);
        if (Checked) using (SolidBrush gl = new SolidBrush(Color.FromArgb(70, 255, 230, 120))) g.FillEllipse(gl, Rectangle.Inflate(k, 3, 3));
        using (SolidBrush kb = new SolidBrush(Checked ? Theme.YLight : Color.FromArgb(200, 235, 235, 240))) g.FillEllipse(kb, k);
    }
    public static GraphicsPath Sq(Rectangle r, int d) {
        GraphicsPath p = new GraphicsPath(); int k = d * 2;
        p.AddArc(r.X, r.Y, k, k, 180, 90); p.AddArc(r.Right - k, r.Y, k, k, 270, 90);
        p.AddArc(r.Right - k, r.Bottom - k, k, k, 0, 90); p.AddArc(r.X, r.Bottom - k, k, k, 90, 90); p.CloseFigure(); return p;
    }
    static GraphicsPath Pill(Rectangle r) {
        GraphicsPath p = new GraphicsPath(); int d = r.Height;
        p.AddArc(r.X, r.Y, d, d, 90, 180); p.AddArc(r.Right - d, r.Y, d, d, 270, 180); p.CloseFigure(); return p;
    }
}

// Стеклянная карточка твика; подсвечивается жёлтым, когда твик включён.
class Card : Panel {
    bool lit;
    public bool Lit { get { return lit; } set { if (lit != value) { lit = value; Invalidate(true); } } }
    public Card() { SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true); }
    protected override void OnPaintBackground(PaintEventArgs e) {
        Graphics g = e.Graphics;
        Theme.PaintBg(this, g);
        Rectangle r = new Rectangle(4, 4, Width - 9, Height - 9);
        Theme.Glass(g, r, 12, lit ? Theme.Y : Color.White, lit ? 26 : 14, lit ? 150 : 45, lit);
        if (lit) using (SolidBrush s = new SolidBrush(Theme.Y)) g.FillRectangle(s, r.X + 1, r.Y + 14, 3, r.Height - 28);
    }
    protected override void OnPaint(PaintEventArgs e) { }
}

// Прокручиваемый список: фон окна "просвечивает" сквозь него.
class GPanel : Panel {
    public GPanel() { SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true); }
    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    protected override void OnScroll(ScrollEventArgs se) { base.OnScroll(se); Invalidate(true); }
    protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); Invalidate(true); }
    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] static extern int SetWindowTheme(IntPtr h, string app, string id);
    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); try { SetWindowTheme(Handle, "DarkMode_Explorer", null); } catch { } }
}

// Стеклянная кнопка: прозрачная жёлтая заливка, блик и свечение при наведении.
class GBtn : Control {
    public GBtn(string t) {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent; Text = t; Height = 44; Cursor = Cursors.Hand; Font = new Font("Segoe UI", 10f, FontStyle.Bold); ForeColor = Theme.YLight;
    }
    bool hov, down;
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnPaintBackground(PaintEventArgs e) { Theme.PaintBg(this, e.Graphics); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics;
        Rectangle r = new Rectangle(4, 4, Width - 9, Height - 9);
        Theme.Glass(g, r, 10, Theme.Y, down ? 80 : hov ? 60 : 36, hov ? 230 : 140, hov);
        TextRenderer.DrawText(g, Text, Font, r, hov ? Color.White : ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

class MainForm : Form {
    List<Tw> tws = new List<Tw>(); List<Toggle> togs = new List<Toggle>();
    Label status; string stateFile; HashSet<string> applied = new HashSet<string>(); 

    static string R(string key, string name, string type, string val) { return "reg add \"" + key + "\" /v \"" + name + "\" /t " + type + " /d " + val + " /f"; }
    static string D(string key, string name) { return "reg delete \"" + key + "\" /v \"" + name + "\" /f"; }
    static string J(params string[] c) { return string.Join(" & ", c); }
    void T(string n, string d, bool rec, string on, string off) { Tw t = new Tw(); t.Name = n; t.Desc = d; t.Rec = rec; t.On = on; t.Off = off; tws.Add(t); }

    void Defs() {
        string gfx = @"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers";
        string sp = @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile";
        string gc = @"HKCU\System\GameConfigStore";
        string dc = @"HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection";
        string ms = @"HKCU\Control Panel\Mouse";
        string ds = @"HKCU\Control Panel\Desktop";
        string pf = @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\RustClient.exe\PerfOptions";
        T("Планирование GPU (HAGS)", "Аппаратное ускорение планировщика графики: меньше задержка кадра. Нужна перезагрузка.", true, R(gfx, "HwSchMode", "REG_DWORD", "2"), R(gfx, "HwSchMode", "REG_DWORD", "1"));
        T("MMCSS: приоритет игр", "Отклик системы 0 и приоритет GPU/CPU для игр в профиле мультимедиа.", true,
            J(R(sp, "SystemResponsiveness", "REG_DWORD", "0"), R(sp, "NetworkThrottlingIndex", "REG_DWORD", "4294967295"), R(sp + @"\Tasks\Games", "GPU Priority", "REG_DWORD", "8"), R(sp + @"\Tasks\Games", "Priority", "REG_DWORD", "6"), R(sp + @"\Tasks\Games", "Scheduling Category", "REG_SZ", "High")),
            J(R(sp, "SystemResponsiveness", "REG_DWORD", "20"), R(sp, "NetworkThrottlingIndex", "REG_DWORD", "10"), R(sp + @"\Tasks\Games", "GPU Priority", "REG_DWORD", "2"), R(sp + @"\Tasks\Games", "Priority", "REG_DWORD", "2"), R(sp + @"\Tasks\Games", "Scheduling Category", "REG_SZ", "Medium")));
        T("Приоритет активного окна", "Win32PrioritySeparation = 0x26: больше процессорного времени игре на переднем плане.", true,
            R(@"HKLM\SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", "REG_DWORD", "38"),
            R(@"HKLM\SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", "REG_DWORD", "2"));
        T("Отключить Game DVR / запись", "Выключает фоновую запись Xbox Game Bar, которая отнимает FPS.", true,
            J(R(gc, "GameDVR_Enabled", "REG_DWORD", "0"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", "REG_DWORD", "0"), R(@"HKLM\SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR", "REG_DWORD", "0")),
            J(R(gc, "GameDVR_Enabled", "REG_DWORD", "1"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", "REG_DWORD", "1"), D(@"HKLM\SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR")));
        T("Игровой режим Windows", "Включает Game Mode: меньше фоновой активности во время игры.", true,
            R(@"HKCU\Software\Microsoft\GameBar", "AutoGameModeEnabled", "REG_DWORD", "1"), R(@"HKCU\Software\Microsoft\GameBar", "AutoGameModeEnabled", "REG_DWORD", "0"));
        T("Без оптимизации полного экрана", "Отключает fullscreen optimizations: стабильнее кадры в играх.", true,
            J(R(gc, "GameDVR_FSEBehaviorMode", "REG_DWORD", "2"), R(gc, "GameDVR_DXGIHonorFSEWindowsCompatible", "REG_DWORD", "1")),
            J(R(gc, "GameDVR_FSEBehaviorMode", "REG_DWORD", "0"), R(gc, "GameDVR_DXGIHonorFSEWindowsCompatible", "REG_DWORD", "0")));
        T("Телеметрия выкл.", "Отключает сбор данных и службы DiagTrack / dmwappushservice.", true,
            J(R(dc, "AllowTelemetry", "REG_DWORD", "0"), "sc config DiagTrack start= disabled", "sc stop DiagTrack", "sc config dmwappushservice start= disabled", "sc stop dmwappushservice"),
            J(D(dc, "AllowTelemetry"), "sc config DiagTrack start= auto", "sc start DiagTrack", "sc config dmwappushservice start= demand"));
        T("Схема питания: макс. производительность", "Включает план «Высокая производительность».", true,
            "powercfg /setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c", "powercfg /setactive 381b4222-f694-41f0-9685-ff5bb260df2e");
        T("Rust: высокий приоритет процесса", "RustClient.exe всегда запускается с высоким приоритетом CPU.", true,
            R(pf, "CpuPriorityClass", "REG_DWORD", "3"), "reg delete \"" + pf + "\" /f");
        T("Мышь без ускорения", "Отключает «повышенную точность указателя» — ровный прицел.", true,
            J(R(ms, "MouseSpeed", "REG_SZ", "0"), R(ms, "MouseThreshold1", "REG_SZ", "0"), R(ms, "MouseThreshold2", "REG_SZ", "0")),
            J(R(ms, "MouseSpeed", "REG_SZ", "1"), R(ms, "MouseThreshold1", "REG_SZ", "6"), R(ms, "MouseThreshold2", "REG_SZ", "10")));
        T("Меню без задержки", "Контекстные меню открываются мгновенно.", false, R(ds, "MenuShowDelay", "REG_SZ", "0"), R(ds, "MenuShowDelay", "REG_SZ", "400"));
        T("Без анимации окон", "Отключает анимацию сворачивания/разворачивания окон.", false, R(ds + @"\WindowMetrics", "MinAnimate", "REG_SZ", "0"), R(ds + @"\WindowMetrics", "MinAnimate", "REG_SZ", "1"));
        T("Быстрый запуск программ", "Убирает задержку автозагрузки после входа в систему.", false,
            R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec", "REG_DWORD", "0"), D(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec"));
        T("Отключить гибернацию", "Освобождает место на диске (размером с оперативную память).", false, "powercfg -h off", "powercfg -h on");
        T("Без советов и рекламы Windows", "Отключает рекомендации и рекламу в меню Пуск и на экране блокировки.", false,
            J(R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338388Enabled", "REG_DWORD", "0"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SilentInstalledAppsEnabled", "REG_DWORD", "0"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", "REG_DWORD", "0")),
            J(R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338388Enabled", "REG_DWORD", "1"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SilentInstalledAppsEnabled", "REG_DWORD", "1"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", "REG_DWORD", "1")));
        T("Показывать расширения файлов", "Удобнее и безопаснее: видно .exe, .zip и т.д.", false,
            R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", "REG_DWORD", "0"), R(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", "REG_DWORD", "1"));
    }

    static void Run(string cmd, bool ps) {
        ProcessStartInfo si = ps ? new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command \"" + cmd + "\"") : new ProcessStartInfo("cmd.exe", "/c " + cmd);
        si.CreateNoWindow = true; si.UseShellExecute = false; si.WindowStyle = ProcessWindowStyle.Hidden;
        try { Process p = Process.Start(si); p.WaitForExit(120000); } catch { }
    }

    Panel list;
    public MainForm() {
        Text = "LabOpti"; ClientSize = new Size(1100, 820); StartPosition = FormStartPosition.CenterScreen; DoubleBuffered = true; ResizeRedraw = true;
        BackColor = Color.FromArgb(6, 6, 8); ForeColor = Theme.Text; Font = new Font("Segoe UI", 10f);
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        MinimumSize = new Size(760, 560); Opacity = 0;
        Theme.Build(ClientSize);
        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LabOpti");
        Directory.CreateDirectory(dir); stateFile = Path.Combine(dir, "state.txt");
        Defs();
        HashSet<string> on = applied;
        if (File.Exists(stateFile)) foreach (string l in File.ReadAllLines(stateFile)) on.Add(l);

        Label logo = new Label(); logo.Text = "LabOpti"; logo.Font = new Font("Segoe UI", 26f, FontStyle.Bold); logo.ForeColor = Theme.Y; logo.BackColor = Color.Transparent; logo.AutoSize = true; logo.Location = new Point(28, 10); Controls.Add(logo);
        Label sub = new Label(); sub.Text = "Твикер для игр и Windows · RustLab"; sub.ForeColor = Theme.Muted; sub.BackColor = Color.Transparent; sub.AutoSize = true; sub.Location = new Point(33, 66); Controls.Add(sub);

        GBtn b1 = new GBtn("Точка восстановления"); b1.Width = 214; b1.Location = new Point(24, 98); Controls.Add(b1);
        GBtn b2 = new GBtn("Включить рекомендованные"); b2.Width = 244; b2.Location = new Point(246, 98); Controls.Add(b2);
        GBtn b3 = new GBtn("Очистить временные файлы"); b3.Width = 254; b3.Location = new Point(498, 98); Controls.Add(b3);
        GBtn bA = new GBtn("Применить"); bA.Width = 244; bA.Height = 54; bA.Font = new Font("Segoe UI", 11f, FontStyle.Bold); bA.Location = new Point(ClientSize.Width - 264, ClientSize.Height - 94); bA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; Controls.Add(bA);
        bA.Click += delegate { ApplyAll(); };

        list = new GPanel(); list.AutoScroll = true; list.Location = new Point(20, 154); list.Size = new Size(ClientSize.Width - 40, ClientSize.Height - 254);
        list.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; Controls.Add(list);
        status = new Label(); status.AutoSize = false; status.Height = 30; status.Dock = DockStyle.Bottom; status.Padding = new Padding(28, 5, 0, 0); status.ForeColor = Color.FromArgb(255, 217, 90); status.BackColor = Color.Transparent; status.Text = "Готово. Отметьте нужные твики и нажмите «Применить»."; Controls.Add(status);

        int y = 2;
        for (int i = 0; i < tws.Count; i++) {
            Tw t = tws[i]; int idx = i;
            Card c = new Card(); c.Location = new Point(0, y); c.Size = new Size(list.Width - 24, 80); c.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Label n = new Label(); n.Text = t.Name + (t.Rec ? "  ★" : ""); n.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold); n.ForeColor = Theme.Text; n.BackColor = Color.Transparent; n.AutoSize = true; n.Location = new Point(22, 14); c.Controls.Add(n);
            Label d = new Label(); d.Text = t.Desc; d.ForeColor = Theme.Muted; d.BackColor = Color.Transparent; d.AutoSize = false; d.Size = new Size(c.Width - 120, 34); d.Location = new Point(22, 38); d.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; c.Controls.Add(d);
            Toggle tg = new Toggle(); tg.Location = new Point(c.Width - 96, 22); tg.Anchor = AnchorStyles.Top | AnchorStyles.Right; tg.Set(on.Contains(t.Name)); c.Lit = tg.Checked;
            tg.Changed += delegate { if (!IsAdmin()) { togs[idx].Set(!togs[idx].Checked); AdminErr(); return; } status.Text = "Изменения отмечены, но не применены. Нажмите «Применить»."; };
            tg.Changed += delegate { ((Card)togs[idx].Parent).Lit = togs[idx].Checked; };
            c.Controls.Add(tg); togs.Add(tg); list.Controls.Add(c); y += 84;
        }

        Timer fade = new Timer(); fade.Interval = 15;
        fade.Tick += delegate { Opacity = Math.Min(1.0, Opacity + 0.07); if (Opacity >= 1.0) fade.Stop(); };
        Shown += delegate { fade.Start(); };
        b1.Click += delegate { status.Text = "Создаю точку восстановления..."; Application.DoEvents(); Run("Enable-ComputerRestore -Drive 'C:\\'; Checkpoint-Computer -Description 'LabOpti' -RestorePointType MODIFY_SETTINGS", true); status.Text = "Точка восстановления создана (если Windows не ограничила частоту)."; };
        b2.Click += delegate { if (!IsAdmin()) { AdminErr(); return; } for (int i = 0; i < tws.Count; i++) if (tws[i].Rec && !togs[i].Checked) { togs[i].Set(true); ((Card)togs[i].Parent).Lit = true; } status.Text = "Рекомендованные отмечены. Нажмите «Применить»."; };
        b3.Click += delegate { status.Text = "Чищу..."; Application.DoEvents(); Run("del /q /f /s \"%TEMP%\\*\" & del /q /f /s \"C:\\Windows\\Temp\\*\" & del /q /f /s \"C:\\Windows\\Prefetch\\*\"", false); status.Text = "Временные файлы очищены."; };
    }

    void Apply(int i, bool on) {
        Cursor = Cursors.WaitCursor; status.Text = (on ? "Применяю: " : "Откатываю: ") + tws[i].Name; Application.DoEvents();
        Run(on ? tws[i].On : tws[i].Off, false);
        List<string> l = new List<string>(); for (int k = 0; k < tws.Count; k++) if (togs[k].Checked) l.Add(tws[k].Name);
        File.WriteAllLines(stateFile, l.ToArray());
        Cursor = Cursors.Default; status.Text = (on ? "Включено: " : "Выключено: ") + tws[i].Name + " — для части твиков нужна перезагрузка.";
    }

    static bool IsAdmin() { return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator); }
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
    // Тёмный заголовок окна с жёлтой рамкой (Windows 10 20H1+ / 11; на старых тихо игнорируется).
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int attr, ref int val, int size);
    protected override void OnHandleCreated(EventArgs e) {
        base.OnHandleCreated(e);
        try {
            int on = 1; DwmSetWindowAttribute(Handle, 20, ref on, 4);
            int cap = 0x00080606; DwmSetWindowAttribute(Handle, 35, ref cap, 4);
            int border = 0x0000D4FF; DwmSetWindowAttribute(Handle, 34, ref border, 4);
            int txt = 0x0000D4FF; DwmSetWindowAttribute(Handle, 36, ref txt, 4);
        } catch { }
    }
    [STAThread] static void Main2() { }
    [STAThread] public static void Start() { Application.EnableVisualStyles(); Application.Run(new MainForm()); }
}

static class Program { [STAThread] static void Main() { MainForm.Start(); } }
