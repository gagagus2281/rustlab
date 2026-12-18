using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

class SBtn : Control {
    public SBtn(string t) { Text = t; Height = 44; Cursor = Cursors.Hand; DoubleBuffered = true; Font = new Font("Segoe UI", 11f, FontStyle.Bold); ForeColor = Color.White; }
    protected override void OnPaint(PaintEventArgs e) {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Parent.BackColor);
        Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
        using (GraphicsPath p = new GraphicsPath()) {
            int d = Height; p.AddArc(r.X, r.Y, d, d, 90, 180); p.AddArc(r.Right - d, r.Y, d, d, 270, 180); p.CloseFigure();
            using (LinearGradientBrush br = new LinearGradientBrush(r, Color.FromArgb(184, 108, 255), Color.FromArgb(108, 128, 255), 0f)) g.FillPath(br, p);
        }
        TextRenderer.DrawText(g, Text, Font, r, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

class Setup : Form {
    Label info; SBtn go; CheckBox desk;
    public Setup() {
        Text = "LabOpti — установка"; ClientSize = new Size(520, 340); StartPosition = FormStartPosition.CenterScreen; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false;
        BackColor = Color.FromArgb(14, 14, 44); ForeColor = Color.FromArgb(244, 244, 255); Font = new Font("Segoe UI", 10f);
        Label logo = new Label(); logo.Text = "LabOpti"; logo.Font = new Font("Segoe UI", 28f, FontStyle.Bold); logo.ForeColor = Color.FromArgb(150, 170, 255); logo.AutoSize = true; logo.Location = new Point(30, 20); Controls.Add(logo);
        Label s = new Label(); s.Text = "Твикер для игр и Windows. Установщик скопирует программу в Program Files и создаст ярлыки."; s.ForeColor = Color.FromArgb(180, 184, 224); s.Size = new Size(460, 50); s.Location = new Point(34, 90); Controls.Add(s);
        desk = new CheckBox(); desk.Text = "Создать ярлык на рабочем столе"; desk.Checked = true; desk.AutoSize = true; desk.Location = new Point(36, 150); desk.ForeColor = Color.White; Controls.Add(desk);
        info = new Label(); info.ForeColor = Color.FromArgb(63, 216, 240); info.Size = new Size(460, 40); info.Location = new Point(34, 190); Controls.Add(info);
        go = new SBtn("Установить"); go.Width = 220; go.Location = new Point(34, 250); Controls.Add(go);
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
