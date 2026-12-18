using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Security.Principal;
using System.Windows.Forms;

class Tw { public string Name, Desc, On, Off; public bool Rec; }

class Toggle : Control {
    public bool Checked;
    public event EventHandler Changed;
    public Toggle() { Size = new Size(68, 36); ResizeRedraw = true; Cursor = Cursors.Hand; DoubleBuffered = true; }
    protected override void OnClick(EventArgs e) { Checked = !Checked; Invalidate(); if (Changed != null) Changed(this, e); base.OnClick(e); }
    public void Set(bool v) { Checked = v; Invalidate(); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor);
        Rectangle r = new Rectangle(0, 2, 66, 32);
        using (GraphicsPath p = Sq(r, 8)) {
            if (Checked) using (LinearGradientBrush b = new LinearGradientBrush(r, Color.FromArgb(205, 150, 255), Color.FromArgb(100, 235, 255), 0f)) g.FillPath(b, p);
            else using (SolidBrush b = new SolidBrush(Color.FromArgb(120, 125, 185))) g.FillPath(b, p);
        }
        int x = Checked ? 38 : 4;
        g.FillRectangle(Brushes.White, x, 6, 24, 24);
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

class Card : Panel {
    public Card() { DoubleBuffered = true; ResizeRedraw = true; BackColor = Color.FromArgb(46, 49, 112); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor);
        Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1); int d = 12;
        using (GraphicsPath p = new GraphicsPath()) {
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure();
            using (SolidBrush b = new SolidBrush(BackColor)) g.FillPath(b, p);
            using (Pen pen = new Pen(Color.FromArgb(70, 120, 130, 255))) g.DrawPath(pen, p);
        }
    }
}

class GBtn : Control {
    public GBtn(string t) { Text = t; Height = 40; Cursor = Cursors.Hand; DoubleBuffered = true; Font = new Font("Segoe UI", 10f, FontStyle.Bold); ForeColor = Color.White; }
    bool hov;
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; Invalidate(); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor);
        Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
        using (GraphicsPath p = new GraphicsPath()) {
            p.AddPath(Toggle.Sq(r, 6), false);
            Color a = hov ? Color.FromArgb(200, 130, 255) : Color.FromArgb(184, 108, 255);
            Color b = hov ? Color.FromArgb(120, 145, 255) : Color.FromArgb(108, 128, 255);
            using (LinearGradientBrush br = new LinearGradientBrush(r, a, b, 0f)) g.FillPath(br, p);
        }
        TextRenderer.DrawText(g, Text, Font, r, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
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
        BackColor = Color.FromArgb(34, 37, 92); ForeColor = Color.FromArgb(244, 244, 255); Font = new Font("Segoe UI", 10f);
        MinimumSize = new Size(760, 560);
        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LabOpti");
        Directory.CreateDirectory(dir); stateFile = Path.Combine(dir, "state.txt");
        Defs();
        HashSet<string> on = applied;
        if (File.Exists(stateFile)) foreach (string l in File.ReadAllLines(stateFile)) on.Add(l);

        Label logo = new Label(); logo.Text = "LabOpti"; logo.Font = new Font("Segoe UI", 26f, FontStyle.Bold); logo.ForeColor = Color.FromArgb(150, 170, 255); logo.AutoSize = true; logo.Location = new Point(28, 14); Controls.Add(logo);
        Label sub = new Label(); sub.Text = "Твикер для игр и Windows · RustLab"; sub.ForeColor = Color.FromArgb(180, 184, 224); sub.AutoSize = true; sub.Location = new Point(32, 62); Controls.Add(sub);

        GBtn b1 = new GBtn("Точка восстановления"); b1.Width = 210; b1.Location = new Point(28, 96); Controls.Add(b1);
        GBtn b2 = new GBtn("Включить рекомендованные"); b2.Width = 240; b2.Location = new Point(250, 96); Controls.Add(b2);
        GBtn b3 = new GBtn("Очистить временные файлы"); b3.Width = 250; b3.Location = new Point(502, 96); Controls.Add(b3);
        GBtn bA = new GBtn("Применить"); bA.Width = 240; bA.Height = 48; bA.Location = new Point(ClientSize.Width - 260, ClientSize.Height - 92); bA.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; Controls.Add(bA);
        bA.Click += delegate { ApplyAll(); };

        list = new Panel(); list.AutoScroll = true; list.Location = new Point(20, 150); list.Size = new Size(ClientSize.Width - 40, ClientSize.Height - 250);
        list.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; list.BackColor = BackColor; Controls.Add(list);
        status = new Label(); status.AutoSize = false; status.Height = 28; status.Dock = DockStyle.Bottom; status.Padding = new Padding(28, 4, 0, 0); status.ForeColor = Color.FromArgb(63, 216, 240); status.Text = "Готово. Изменения применяются сразу при переключении."; Controls.Add(status);

        int y = 4;
        for (int i = 0; i < tws.Count; i++) {
            Tw t = tws[i]; int idx = i;
            Card c = new Card(); c.Location = new Point(0, y); c.Size = new Size(list.Width - 24, 72); c.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Label n = new Label(); n.Text = t.Name + (t.Rec ? "  ★" : ""); n.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold); n.AutoSize = true; n.Location = new Point(18, 10); n.BackColor = c.BackColor; c.Controls.Add(n);
            Label d = new Label(); d.Text = t.Desc; d.ForeColor = Color.FromArgb(205, 209, 240); d.AutoSize = false; d.Size = new Size(c.Width - 110, 34); d.Location = new Point(18, 34); d.BackColor = c.BackColor; d.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; c.Controls.Add(d);
            Toggle tg = new Toggle(); tg.Location = new Point(c.Width - 92, 18); tg.Anchor = AnchorStyles.Top | AnchorStyles.Right; tg.Set(on.Contains(t.Name));
            tg.Changed += delegate { if (!IsAdmin()) { togs[idx].Set(!togs[idx].Checked); AdminErr(); return; } status.Text = "Изменения отмечены, но не применены. Нажмите «Применить»."; };
            c.Controls.Add(tg); togs.Add(tg); list.Controls.Add(c); y += 82;
        }
        b1.Click += delegate { status.Text = "Создаю точку восстановления..."; Application.DoEvents(); Run("Enable-ComputerRestore -Drive 'C:\\'; Checkpoint-Computer -Description 'LabOpti' -RestorePointType MODIFY_SETTINGS", true); status.Text = "Точка восстановления создана (если Windows не ограничила частоту)."; };
        b2.Click += delegate { if (!IsAdmin()) { AdminErr(); return; } for (int i = 0; i < tws.Count; i++) if (tws[i].Rec && !togs[i].Checked) { togs[i].Set(true); } status.Text = "Рекомендованные отмечены. Нажмите «Применить»."; };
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
        Graphics g = e.Graphics; Rectangle r = ClientRectangle; if (r.Width == 0 || r.Height == 0) return;
        g.Clear(BackColor);
    }
    [STAThread] static void Main2() { }
    [STAThread] public static void Start() { Application.EnableVisualStyles(); Application.Run(new MainForm()); }
}

static class Program { [STAThread] static void Main() { MainForm.Start(); } }
