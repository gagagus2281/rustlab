using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

class SBtn : Control {
    public SBtn(string t) {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent; Text = t; Height = 48; Cursor = Cursors.Hand; Font = new Font("Segoe UI", 11f, FontStyle.Bold); ForeColor = Color.FromArgb(255, 230, 128);
    }
    bool hov;
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle r = new Rectangle(3, 3, Width - 7, Height - 7);
        Color y = Color.FromArgb(255, 212, 0);
        using (GraphicsPath p = new GraphicsPath()) {
            int d = r.Height; p.AddArc(r.X, r.Y, d, d, 90, 180); p.AddArc(r.Right - d, r.Y, d, d, 270, 180); p.CloseFigure();
            if (hov) using (Pen gl = new Pen(Color.FromArgb(60, y), 5f)) g.DrawPath(gl, p);
            using (LinearGradientBrush br = new LinearGradientBrush(r, Color.FromArgb(hov ? 75 : 50, y), Color.FromArgb(hov ? 30 : 14, y), 70f)) g.FillPath(br, p);
            Rectangle hr = new Rectangle(r.X, r.Y, r.Width, r.Height / 2);
            using (LinearGradientBrush hb = new LinearGradientBrush(hr, Color.FromArgb(40, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 90f)) {
                Region old = g.Clip; g.SetClip(p, CombineMode.Intersect); g.FillRectangle(hb, hr); g.Clip = old;
            }
            using (Pen pn = new Pen(Color.FromArgb(hov ? 240 : 150, y), 1.2f)) g.DrawPath(pn, p);
        }
        TextRenderer.DrawText(g, Text, Font, r, Enabled ? (hov ? Color.White : ForeColor) : Color.Gray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

class Setup : Form {
    Label info; SBtn go; CheckBox desk;
    protected override void OnPaintBackground(PaintEventArgs e) {
        Graphics g = e.Graphics; Rectangle cr = ClientRectangle; if (cr.Width == 0 || cr.Height == 0) return;
        g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Color.FromArgb(6, 6, 8));
        using (GraphicsPath gp = new GraphicsPath()) {
            gp.AddEllipse(-cr.Width * .4f, -cr.Height * .6f, cr.Width * 1.1f, cr.Height * 1.3f);
            using (PathGradientBrush b = new PathGradientBrush(gp)) { b.CenterColor = Color.FromArgb(70, 255, 200, 0); b.SurroundColors = new Color[] { Color.FromArgb(0, 255, 200, 0) }; g.FillPath(b, gp); }
        }
        using (Pen p = new Pen(Color.FromArgb(7, 255, 212, 0), 2f)) for (int x = -cr.Height; x < cr.Width; x += 14) g.DrawLine(p, x, 0, x + cr.Height, cr.Height);
        using (GraphicsPath vp = new GraphicsPath()) {
            vp.AddEllipse(-cr.Width * .25f, -cr.Height * .3f, cr.Width * 1.5f, cr.Height * 1.6f);
            using (PathGradientBrush vb = new PathGradientBrush(vp)) {
                ColorBlend cb = new ColorBlend(4);
                cb.Colors = new Color[] { Color.FromArgb(235, 0, 0, 0), Color.FromArgb(150, 0, 0, 0), Color.FromArgb(0, 0, 0, 0), Color.FromArgb(0, 0, 0, 0) };
                cb.Positions = new float[] { 0f, .22f, .5f, 1f };
                vb.InterpolationColors = cb; g.FillRectangle(vb, cr);
            }
        }
    }
    public Setup() {
        Text = "LabOpti — установка"; ClientSize = new Size(520, 340); StartPosition = FormStartPosition.CenterScreen; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false;
        BackColor = Color.FromArgb(6, 6, 8); ForeColor = Color.FromArgb(255, 248, 225); Font = new Font("Segoe UI", 10f); DoubleBuffered = true;
        Label logo = new Label(); logo.Text = "LabOpti"; logo.Font = new Font("Segoe UI", 28f, FontStyle.Bold); logo.ForeColor = Color.FromArgb(255, 212, 0); logo.BackColor = Color.Transparent; logo.AutoSize = true; logo.Location = new Point(30, 20); Controls.Add(logo);
        Label s = new Label(); s.Text = "Твикер для игр и Windows. Установщик скопирует программу в Program Files и создаст ярлыки."; s.ForeColor = Color.FromArgb(207, 198, 166); s.BackColor = Color.Transparent; s.Size = new Size(460, 50); s.Location = new Point(34, 90); Controls.Add(s);
        desk = new CheckBox(); desk.Text = "Создать ярлык на рабочем столе"; desk.Checked = true; desk.AutoSize = true; desk.Location = new Point(36, 150); desk.ForeColor = Color.FromArgb(255, 248, 225); desk.BackColor = Color.Transparent; Controls.Add(desk);
        info = new Label(); info.ForeColor = Color.FromArgb(255, 217, 90); info.BackColor = Color.Transparent; info.Size = new Size(460, 40); info.Location = new Point(34, 190); Controls.Add(info);
        go = new SBtn("Установить"); go.Width = 224; go.Location = new Point(32, 248); Controls.Add(go);
        go.Click += delegate { Install(); };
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
            info.Text = "Готово! LabOpti установлен.";
            go.Text = "Запустить"; go.Enabled = true;
            done = true; exePath = exe;
        } catch (Exception ex) { info.Text = "Ошибка: " + ex.Message; go.Enabled = true; }
    }
    [STAThread] static void Main() { Application.EnableVisualStyles(); Application.Run(new Setup()); }
}
