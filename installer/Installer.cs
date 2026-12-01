using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace AirLink
{
    internal static class Program
    {
        public const string AppVersion = "1.0";
        public const string AppExeName = "AirLink ADB.exe";

        public static string AppTitle
        {
            get { return L.T("AirLink ADB · 无线 ADB 助手"); }
        }

        public static string UninstallExeName
        {
            get { return L.T("卸载 AirLink ADB") + ".exe"; }
        }
        public const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\AirLinkADB";

        public static bool UninstallMode = false;

        public static string ReadmeFileNameFor(Lang lang)
        {
            switch (lang)
            {
                case Lang.English: return "README.English.txt";
                case Lang.French: return "README.French.txt";
                case Lang.Italian: return "README.Italian.txt";
                case Lang.German: return "README.German.txt";
                case Lang.Spanish: return "README.Spanish.txt";
                case Lang.TraditionalChinese: return "README.TraditionalChinese.txt";
                default: return "使用说明.txt";
            }
        }

        private static Lang ReadPreferredLanguage()
        {
            try
            {
                string cfg = Path.Combine(
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AirLinkADB"),
                    "config.ini");
                if (File.Exists(cfg))
                {
                    string[] lines = File.ReadAllLines(cfg);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string line = (lines[i] ?? "").Trim();
                        int eq = line.IndexOf('=');
                        if (eq <= 0) continue;
                        if (line.Substring(0, eq).Trim() == "lang")
                            return L.Parse(line.Substring(eq + 1).Trim());
                    }
                }
            }
            catch (Exception)
            {
            }
            return L.FromSystem();
        }

        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            L.SetLang(ReadPreferredLanguage());
            for (int i = 0; i < args.Length; i++)
            {
                string a = (args[i] ?? "").ToLowerInvariant();
                if (a == "--uninstall" || a == "/uninstall" || a == "-uninstall") UninstallMode = true;
            }
            string self = Path.GetFileName(Application.ExecutablePath).ToLowerInvariant();
            string[] markers = new string[]
            {
                "uninstall", "卸载", "解除安裝", "désinstall", "desinstall",
                "disinstall", "deinstall", "desinstal"
            };
            for (int i = 0; i < markers.Length; i++)
            {
                if (self.Contains(markers[i])) UninstallMode = true;
            }
            Application.Run(new SetupForm());
        }
    }

    internal class SetupForm : Form
    {

        private static readonly string[][] Payload = new string[][]
        {
            new string[] { "res.app", Program.AppExeName },
            new string[] { "res.adb", @"adb\adb.exe" },
            new string[] { "res.winapi", @"adb\AdbWinApi.dll" },
            new string[] { "res.winusb", @"adb\AdbWinUsbApi.dll" },
            new string[] { "res.readme", "使用说明.txt" },
            new string[] { "res.r2", "README.English.txt" },
            new string[] { "res.r3", "README.French.txt" },
            new string[] { "res.r4", "README.Italian.txt" },
            new string[] { "res.r5", "README.German.txt" },
            new string[] { "res.r6", "README.Spanish.txt" },
            new string[] { "res.r7", "README.TraditionalChinese.txt" },
            new string[] { "res.p1", "预览.png" },
            new string[] { "res.p2", "屏幕控制预览.png" },
            new string[] { "res.p3", "命令行上传预览.png" },
            new string[] { "res.p4", "安装应用预览.png" },
            new string[] { "res.p5", "应用市场预览.png" },
            new string[] { "res.p6", "文件管理预览.png" },
            new string[] { "res.p7", "清理无用文件预览.png" }
        };

        private readonly bool _uninstall;
        private InputBox _pathBox;
        private CheckRow _desktopRow;
        private CheckRow _menuRow;
        private CheckRow _runRow;
        private CheckRow _configRow;
        private Label _statusLabel;
        private Bar _bar;
        private FlatButton _primaryBtn;
        private FlatButton _closeBtn;
        private Label _pathLabel;
        private Label _hintLabel;
        private FlatButton _browseBtn;
        private bool _busy;
        private bool _done;
        private bool _selfDeleteOnClose;
        private bool _dragging;
        private Point _dragStart;
        private LangButton _langBtn;

        public SetupForm()
        {
            _uninstall = Program.UninstallMode;
            Text = _uninstall ? L.T("卸载 AirLink ADB") : L.T("安装 AirLink ADB");
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(640, 470);
            BackColor = Theme.Bg;
            DoubleBuffered = true;
            Font = Theme.FontBody;
            KeyPreview = true;
            BuildUi();
            KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape && !_busy) Close();
            };
            MouseDown += FormMouseDown;
            MouseMove += FormMouseMove;
            MouseUp += delegate { _dragging = false; };
            Paint += FormPaint;
            _langBtn = new LangButton();
            _langBtn.SetBounds(ClientSize.Width - 172, 16, 120, 28);
            _langBtn.Click += delegate { ShowLangPicker(); };
            Controls.Add(_langBtn);
            _langBtn.BringToFront();
        }

        private void ShowLangPicker()
        {
            using (LangPickerForm picker = new LangPickerForm(L.Current))
            {
                Point origin = PointToScreen(new Point(_langBtn.Left, _langBtn.Bottom + 2));
                Rectangle area = Screen.FromControl(this).WorkingArea;
                int x = Math.Min(origin.X, area.Right - picker.Width - 8);
                int y = origin.Y;
                if (y + picker.Height > area.Bottom) y = PointToScreen(new Point(0, _langBtn.Top)).Y - picker.Height - 2;
                picker.Location = new Point(Math.Max(area.Left + 8, x), Math.Max(area.Top + 8, y));
                picker.ShowDialog(this);
                if (picker.DialogResult == DialogResult.OK) ApplyLanguage(picker.SelectedLang);
            }
        }

        private void ApplyLanguage(Lang lang)
        {
            if (lang == L.Current) return;
            if (_busy || _done)
            {
                L.SetLang(lang);
                Invalidate(true);
                return;
            }
            string path = _pathBox != null ? _pathBox.Inner.Text : "";
            bool desktop = _desktopRow == null || _desktopRow.Checked;
            bool menu = _menuRow == null || _menuRow.Checked;
            bool run = _runRow == null || _runRow.Checked;
            bool configDelete = _configRow != null && _configRow.Checked;

            L.SetLang(lang);
            SuspendLayout();
            for (int i = Controls.Count - 1; i >= 0; i--)
            {
                Control child = Controls[i];
                Controls.RemoveAt(i);
                child.Dispose();
            }
            _desktopRow = null; _menuRow = null; _runRow = null; _configRow = null;
            _statusLabel = null; _bar = null; _primaryBtn = null; _closeBtn = null;
            _pathLabel = null; _hintLabel = null; _browseBtn = null; _pathBox = null;
            BuildUi();
            ResumeLayout(true);

            if (_pathBox != null && path.Length > 0) _pathBox.Inner.Text = path;
            if (_desktopRow != null) _desktopRow.Checked = desktop;
            if (_menuRow != null) _menuRow.Checked = menu;
            if (_runRow != null) _runRow.Checked = run;
            if (_configRow != null) _configRow.Checked = configDelete;

            _langBtn = new LangButton();
            _langBtn.SetBounds(ClientSize.Width - 172, 16, 120, 28);
            _langBtn.Click += delegate { ShowLangPicker(); };
            Controls.Add(_langBtn);
            _langBtn.BringToFront();
            Text = _uninstall ? L.T("卸载 AirLink ADB") : L.T("安装 AirLink ADB");
            Invalidate(true);
        }

        private string DefaultDir
        {
            get
            {
                string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                return Path.Combine(Path.Combine(local, "Programs"), "AirLink ADB");
            }
        }

        private string InstalledDir
        {
            get
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(Program.UninstallKey))
                {
                    if (key != null)
                    {
                        string loc = key.GetValue("InstallLocation") as string;
                        if (!string.IsNullOrEmpty(loc)) return loc;
                    }
                }
                return DefaultDir;
            }
        }

        private void BuildUi()
        {
            CardPanel info = new CardPanel();
            info.Accent = true;
            info.SetBounds(20, 64, 600, 168);
            Controls.Add(info);

            _pathLabel = MakeLabel(_uninstall ? L.T("安装位置（将整个文件夹删除）") : L.T("安装位置"),
                Theme.FontSmall, Theme.TextMuted, 22, 16, 300, 18);
            info.Controls.Add(_pathLabel);

            _pathBox = new InputBox();
            _pathBox.SetBounds(22, 40, 430, 42);
            _pathBox.Placeholder = DefaultDir;
            _pathBox.Inner.Text = _uninstall ? InstalledDir : DefaultDir;
            _pathBox.Inner.ReadOnly = _uninstall;
            info.Controls.Add(_pathBox);

            _browseBtn = new FlatButton();
            _browseBtn.Kind = ButtonKind.Secondary;
            _browseBtn.Text = L.T("浏览…");
            _browseBtn.Font = Theme.FontSmall;
            _browseBtn.SetBounds(464, 44, 112, 34);
            _browseBtn.Click += delegate { BrowseFolder(); };
            _browseBtn.Visible = !_uninstall;
            info.Controls.Add(_browseBtn);

            _hintLabel = MakeLabel(_uninstall
                    ? L.T("卸载会删除程序文件与快捷方式，设备上的数据不受影响。")
                    : L.T("安装到当前用户目录，不需要管理员权限；装完可以直接拷到 U 盘带走。"),
                Theme.FontTiny, Theme.TextFaint, 22, 92, 556, 18);
            _hintLabel.AutoEllipsis = true;
            info.Controls.Add(_hintLabel);

            Label sizeLabel = MakeLabel(_uninstall
                    ? L.T("会同时移除开始菜单和桌面上的快捷方式。")
                    : L.T("包含内置 adb 29.0.5（约 3.4 MB），无需另外安装 ADB 或 .NET 运行时（Win10/11 自带 .NET 4.8）。"),
                Theme.FontTiny, Theme.TextFaint, 22, 112, 556, 18);
            sizeLabel.AutoEllipsis = true;
            info.Controls.Add(sizeLabel);

            Label reqLabel = MakeLabel(_uninstall
                    ? L.T("如果程序正在运行，会先自动关闭它。")
                    : L.T("系统要求：Windows 7 SP1 及以上（64 位），需要开启「USB 调试」的 Android 设备。"),
                Theme.FontTiny, Theme.TextFaint, 22, 132, 556, 18);
            reqLabel.AutoEllipsis = true;
            info.Controls.Add(reqLabel);

            CardPanel options = new CardPanel();
            options.SetBounds(20, 248, 600, 118);
            Controls.Add(options);

            if (_uninstall)
            {
                _configRow = new CheckRow();
                _configRow.SetBounds(20, 16, 556, 34);
                _configRow.Text = L.T("同时删除配置与日志（%APPDATA%\\AirLinkADB）");
                _configRow.Checked = false;
                options.Controls.Add(_configRow);

                Label note = MakeLabel(L.T("设备列表、上次连接的 IP、界面设置都保存在这个文件夹里。"),
                    Theme.FontTiny, Theme.TextFaint, 44, 52, 532, 18);
                note.AutoEllipsis = true;
                options.Controls.Add(note);

                Label note2 = MakeLabel(L.T("不勾选的话，下次重装还能接着用原来的设置。"),
                    Theme.FontTiny, Theme.TextFaint, 44, 74, 532, 18);
                note2.AutoEllipsis = true;
                options.Controls.Add(note2);
            }
            else
            {
                _desktopRow = new CheckRow();
                _desktopRow.SetBounds(20, 12, 260, 30);
                _desktopRow.Text = L.T("创建桌面快捷方式");
                _desktopRow.Checked = true;
                options.Controls.Add(_desktopRow);

                _menuRow = new CheckRow();
                _menuRow.SetBounds(300, 12, 280, 30);
                _menuRow.Text = L.T("创建开始菜单快捷方式");
                _menuRow.Checked = true;
                options.Controls.Add(_menuRow);

                _runRow = new CheckRow();
                _runRow.SetBounds(20, 48, 300, 30);
                _runRow.Text = L.T("安装完成后立即运行");
                _runRow.Checked = true;
                options.Controls.Add(_runRow);

                Label note = MakeLabel(L.T("卸载程序会一起装进安装目录，随时可以从「应用和功能」里移除。"),
                    Theme.FontTiny, Theme.TextFaint, 20, 86, 556, 18);
                note.AutoEllipsis = true;
                options.Controls.Add(note);
            }

            _statusLabel = MakeLabel("", Theme.FontSmall, Theme.TextMuted, 20, 376, 600, 20);
            _statusLabel.AutoEllipsis = true;
            Controls.Add(_statusLabel);

            _bar = new Bar();
            _bar.SetBounds(20, 400, 600, 6);
            Controls.Add(_bar);

            _primaryBtn = new FlatButton();
            _primaryBtn.Kind = _uninstall ? ButtonKind.Danger : ButtonKind.Primary;
            _primaryBtn.Text = _uninstall ? L.T("开始卸载") : L.T("开始安装");
            _primaryBtn.SetBounds(516, 420, 104, 40);
            _primaryBtn.Click += delegate { OnPrimary(); };
            Controls.Add(_primaryBtn);

            _closeBtn = new FlatButton();
            _closeBtn.Kind = ButtonKind.Ghost;
            _closeBtn.Text = L.T("取消");
            _closeBtn.SetBounds(400, 420, 104, 40);
            _closeBtn.Click += delegate { if (!_busy) Close(); };
            Controls.Add(_closeBtn);

            Label foot = MakeLabel("AirLink ADB v" + Program.AppVersion + L.T(" · 安装包"), Theme.FontTiny, Theme.TextFaint, 20, 432, 300, 18);
            Controls.Add(foot);
        }

        private static Label MakeLabel(string text, Font font, Color color, int x, int y, int w, int h)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = font;
            label.ForeColor = color;
            label.BackColor = Color.Transparent;
            label.AutoSize = false;
            label.SetBounds(x, y, w, h);
            label.TextAlign = ContentAlignment.MiddleLeft;
            return label;
        }

        private void FormPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush brush = new LinearGradientBrush(new Rectangle(0, 0, Width, 56),
                       Color.FromArgb(17, 23, 35), Color.FromArgb(13, 18, 28), 90F))
            {
                g.FillRectangle(brush, 0, 0, Width, 56);
            }
            using (Pen pen = new Pen(Theme.BorderSoft, 1F))
            {
                g.DrawLine(pen, 0, 56, Width, 56);
                g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            }

            RectangleF mark = new RectangleF(20, 16, 24, 24);
            using (GraphicsPath path = Theme.RoundedRect(mark, 7F))
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(mark, Theme.Accent, Theme.Accent2, 45F))
                {
                    g.FillPath(brush, path);
                }
            }
            using (Pen pen = new Pen(Color.FromArgb(240, 255, 255, 255), 1.8F))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawLine(pen, 26F, 28F, 31F, 33F);
                g.DrawLine(pen, 31F, 33F, 38F, 23F);
            }

            TextRenderer.DrawText(g, _uninstall ? L.T("卸载 AirLink ADB") : L.T("AirLink ADB 安装向导"),
                Theme.FontH3, new Rectangle(54, 10, 400, 22), Theme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, _uninstall ? L.T("移除程序文件、快捷方式与注册信息") : L.T("把无线 ADB 助手装到这台电脑"),
                Theme.FontTiny, new Rectangle(54, 30, 420, 16), Theme.TextFaint,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            Rectangle closeRect = new Rectangle(Width - 44, 14, 28, 28);
            bool hot = closeRect.Contains(PointToClient(Cursor.Position));
            if (hot)
            {
                using (GraphicsPath path = Theme.RoundedRect(new RectangleF(closeRect.X, closeRect.Y, closeRect.Width, closeRect.Height), 8F))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(40, 52, 72)))
                {
                    g.FillPath(brush, path);
                }
            }
            using (Pen pen = new Pen(hot ? Theme.Text : Theme.TextMuted, 1.6F))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawLine(pen, closeRect.X + 10, closeRect.Y + 10, closeRect.Right - 10, closeRect.Bottom - 10);
                g.DrawLine(pen, closeRect.Right - 10, closeRect.Y + 10, closeRect.X + 10, closeRect.Bottom - 10);
            }
        }

        private void FormMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            if (e.Y < 56 && e.X < Width - 52)
            {
                _dragging = true;
                _dragStart = new Point(e.X, e.Y);
            }
        }

        private void FormMouseMove(object sender, MouseEventArgs e)
        {
            if (e.Y < 56 && e.X > Width - 52) Cursor = Cursors.Hand;
            else if (e.Y < 56) Cursor = Cursors.SizeAll;
            else Cursor = Cursors.Default;

            if (!_dragging) return;
            Point screen = PointToScreen(e.Location);
            Location = new Point(screen.X - _dragStart.X, screen.Y - _dragStart.Y);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button == MouseButtons.Left && e.Y < 56 && e.X > Width - 52 && !_busy) Close();
        }

        private void BrowseFolder()
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = L.T("选择安装位置");
                dialog.ShowNewFolderButton = true;
                string current = _pathBox.Inner.Text.Trim();
                if (current.Length > 0) dialog.SelectedPath = current;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    _pathBox.Inner.Text = Path.Combine(dialog.SelectedPath, "AirLink ADB");
                }
            }
        }

        private void OnPrimary()
        {
            if (_busy) return;
            if (_done)
            {
                Close();
                return;
            }
            if (_uninstall) StartUninstall();
            else StartInstall();
        }

        private void SetBusy(bool busy, string status)
        {
            _busy = busy;
            _primaryBtn.Enabled = !busy;
            _closeBtn.Enabled = !busy;
            _browseBtn.Enabled = !busy;
            _pathBox.Inner.ReadOnly = busy || _uninstall;
            if (_desktopRow != null) _desktopRow.Enabled = !busy;
            if (_menuRow != null) _menuRow.Enabled = !busy;
            if (_runRow != null) _runRow.Enabled = !busy;
            if (_configRow != null) _configRow.Enabled = !busy;
            if (status != null) _statusLabel.Text = status;
        }

        private void StartInstall()
        {
            string dir = _pathBox.Inner.Text.Trim();
            if (dir.Length == 0)
            {
                _statusLabel.ForeColor = Theme.Red;
                _statusLabel.Text = L.T("请先填写安装位置。");
                return;
            }
            try
            {
                dir = Path.GetFullPath(dir);
            }
            catch (Exception)
            {
                _statusLabel.ForeColor = Theme.Red;
                _statusLabel.Text = L.T("安装位置不是有效的路径。");
                return;
            }
            string root = Path.GetPathRoot(dir);
            if (root != null && (root.Equals(dir, StringComparison.OrdinalIgnoreCase)))
            {
                _statusLabel.ForeColor = Theme.Red;
                _statusLabel.Text = L.T("不能直接装到磁盘根目录，请选一个文件夹。");
                return;
            }

            bool desktop = _desktopRow.Checked;
            bool menu = _menuRow.Checked;
            bool run = _runRow.Checked;

            SetBusy(true, L.T("正在准备…"));
            _bar.Value = 0;
            _statusLabel.ForeColor = Theme.TextMuted;

            ThreadPool.QueueUserWorkItem(delegate
            {
                string error = "";
                try
                {
                    CloseRunningApp();
                    CloseProcessesUnder(dir);
                    Directory.CreateDirectory(dir);
                    int total = Payload.Length;
                    for (int i = 0; i < total; i++)
                    {
                        string resName = Payload[i][0];
                        string relative = Payload[i][1];
                        string target = Path.Combine(dir, relative);
                        string folder = Path.GetDirectoryName(target);
                        if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
                        Extract(resName, target);
                        int value = (int)Math.Round((i + 1) * 70.0 / total);
                        Post(delegate
                        {
                            _bar.Value = value;
                            _statusLabel.Text = L.T("正在释放文件… ") + (i + 1) + " / " + total;
                        });
                    }

                    string appExe = Path.Combine(dir, Program.AppExeName);
                    string readme = Path.Combine(dir, Program.ReadmeFileNameFor(L.Current));
                    if (!File.Exists(readme)) readme = Path.Combine(dir, "使用说明.txt");

                    Post(delegate { _statusLabel.Text = L.T("正在写入卸载程序…"); });
                    string uninstaller = Path.Combine(dir, Program.UninstallExeName);
                    File.Copy(Application.ExecutablePath, uninstaller, true);
                    Post(delegate { _bar.Value = 78; });

                    if (desktop)
                    {
                        Post(delegate { _statusLabel.Text = L.T("正在创建桌面快捷方式…"); });
                        CreateShortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                            "AirLink ADB.lnk"), appExe, dir, Program.AppTitle);
                        Post(delegate { _bar.Value = 84; });
                    }
                    if (menu)
                    {
                        Post(delegate { _statusLabel.Text = L.T("正在创建开始菜单快捷方式…"); });
                        string menuDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "AirLink ADB");
                        Directory.CreateDirectory(menuDir);
                        // Drop shortcuts left by a previous install in another language.
                        string[] stale = Directory.GetFiles(menuDir, "*.lnk");
                        for (int s = 0; s < stale.Length; s++)
                        {
                            try { File.Delete(stale[s]); } catch (Exception) { }
                        }
                        CreateShortcut(Path.Combine(menuDir, "AirLink ADB.lnk"), appExe, dir, Program.AppTitle);
                        if (File.Exists(readme))
                        {
                            CreateDocumentShortcut(Path.Combine(menuDir, L.T("AirLink ADB 使用说明") + ".lnk"), readme, dir, L.T("AirLink ADB 使用说明"));
                        }
                        Post(delegate { _bar.Value = 90; });
                    }

                    Post(delegate { _statusLabel.Text = L.T("正在登记卸载信息…"); });
                    WriteUninstallEntry(dir, appExe, uninstaller);
                    Post(delegate { _bar.Value = 100; });

                    Post(delegate
                    {
                        _statusLabel.ForeColor = Theme.Green;
                        _statusLabel.Text = L.T("安装完成 · ") + dir;
                        _done = true;
                        _primaryBtn.Text = L.T("完成");
                        SetBusy(false, null);
                        _closeBtn.Text = L.T("关闭");
                        if (run)
                        {
                            try
                            {
                                Process.Start(new ProcessStartInfo(appExe) { WorkingDirectory = dir });
                            }
                            catch (Exception)
                            {
                            }
                        }
                    });
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    Post(delegate
                    {
                        _statusLabel.ForeColor = Theme.Red;
                        _statusLabel.Text = L.T("安装失败：") + error;
                        _bar.Value = 0;
                        SetBusy(false, null);
                    });
                }
            });
        }

        private void StartUninstall()
        {
            string dir = _pathBox.Inner.Text.Trim();
            if (dir.Length == 0)
            {
                _statusLabel.ForeColor = Theme.Red;
                _statusLabel.Text = L.T("找不到安装位置，请在注册表里确认或手动删除文件夹。");
                return;
            }
            string appExe = Path.Combine(dir, Program.AppExeName);
            string folderName = Path.GetFileName(dir.TrimEnd('\\'));
            if (!File.Exists(appExe) && !string.Equals(folderName, "AirLink ADB", StringComparison.OrdinalIgnoreCase))
            {
                _statusLabel.ForeColor = Theme.Red;
                _statusLabel.Text = L.T("这个文件夹看起来不是 AirLink 的安装目录，为安全起见不删除。");
                return;
            }
            bool dropConfig = _configRow.Checked;
            SetBusy(true, L.T("正在卸载…"));
            _bar.Value = 0;
            _statusLabel.ForeColor = Theme.TextMuted;

            ThreadPool.QueueUserWorkItem(delegate
            {
                string error = "";
                try
                {
                    CloseRunningApp();
                    CloseProcessesUnder(dir);
                    Post(delegate { _statusLabel.Text = L.T("正在删除快捷方式…"); });
                    SafeDelete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                        "AirLink ADB.lnk"));
                    SafeDeleteDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "AirLink ADB"));
                    Post(delegate { _bar.Value = 30; });

                    Post(delegate { _statusLabel.Text = L.T("正在清理注册信息…"); });
                    try
                    {
                        Registry.CurrentUser.DeleteSubKeyTree(Program.UninstallKey, false);
                    }
                    catch (Exception)
                    {
                    }
                    Post(delegate { _bar.Value = 45; });

                    if (dropConfig)
                    {
                        Post(delegate { _statusLabel.Text = L.T("正在删除配置与日志…"); });
                        SafeDeleteDirectory(Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AirLinkADB"));
                    }

                    Post(delegate { _statusLabel.Text = L.T("正在删除程序文件…"); });
                    int failed = 0;
                    string self = Application.ExecutablePath;
                    if (Directory.Exists(dir))
                    {
                        string[] files = Directory.GetFiles(dir, "*", SearchOption.AllDirectories);
                        for (int i = 0; i < files.Length; i++)
                        {
                            if (string.Equals(files[i], self, StringComparison.OrdinalIgnoreCase)) continue;
                            try { File.SetAttributes(files[i], FileAttributes.Normal); File.Delete(files[i]); }
                            catch (Exception) { failed++; }
                        }
                        string[] dirs = Directory.GetDirectories(dir, "*", SearchOption.AllDirectories);
                        Array.Sort(dirs);
                        Array.Reverse(dirs);
                        for (int i = 0; i < dirs.Length; i++)
                        {
                            try { Directory.Delete(dirs[i], false); }
                            catch (Exception) { failed++; }
                        }
                        try { Directory.Delete(dir, false); }
                        catch (Exception) { failed++; }
                    }
                    Post(delegate { _bar.Value = 100; });

                    Post(delegate
                    {
                        int remaining = 0;
                        try
                        {
                            if (Directory.Exists(dir))
                            {
                                string[] left = Directory.GetFiles(dir, "*", SearchOption.AllDirectories);
                                for (int i = 0; i < left.Length; i++)
                                {
                                    if (!string.Equals(left[i], Application.ExecutablePath, StringComparison.OrdinalIgnoreCase)) remaining++;
                                }
                            }
                        }
                        catch (Exception)
                        {
                        }
                        _statusLabel.ForeColor = remaining == 0 ? Theme.Green : Theme.Amber;
                        _statusLabel.Text = remaining == 0
                            ? L.T("卸载完成，可以关闭这个窗口了。")
                            : L.T("卸载完成，但有 ") + remaining + L.T(" 个文件被占用没删掉，重启后再手动删一下即可。");
                        _done = true;
                        _primaryBtn.Text = L.T("完成");
                        SetBusy(false, null);
                        _closeBtn.Text = L.T("关闭");
                        _selfDeleteOnClose = true;
                    });
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    Post(delegate
                    {
                        _statusLabel.ForeColor = Theme.Red;
                        _statusLabel.Text = L.T("卸载失败：") + error;
                        SetBusy(false, null);
                    });
                }
            });
        }

        private void Post(MethodInvoker action)
        {
            if (IsDisposed) return;
            try
            {
                if (InvokeRequired) BeginInvoke(action);
                else action();
            }
            catch (Exception)
            {
            }
        }

        private static void Extract(string resourceName, string target)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            using (Stream stream = asm.GetManifestResourceStream(resourceName))
            {
                if (stream == null) throw new InvalidOperationException(L.T("安装包缺少文件：") + resourceName);
                using (FileStream file = new FileStream(target, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    byte[] buffer = new byte[81920];
                    int read;
                    while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        file.Write(buffer, 0, read);
                    }
                }
            }
        }

        private static void CloseRunningApp()
        {
            string[] names = new string[] { "AirLink ADB", "AirLinkADB" };
            for (int i = 0; i < names.Length; i++)
            {
                Process[] list = Process.GetProcessesByName(names[i]);
                for (int j = 0; j < list.Length; j++)
                {
                    try
                    {
                        list[j].CloseMainWindow();
                        if (!list[j].WaitForExit(4000)) list[j].Kill();
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            Thread.Sleep(300);
        }

        // 杀掉安装目录里正在运行的程序（AirLink ADB.exe 和它拉起来的 adb.exe），
        // 否则升级或卸载时这些文件会被占用删不掉。
        private static void CloseProcessesUnder(string dir)
        {
            if (string.IsNullOrEmpty(dir)) return;
            string prefix = dir.TrimEnd('\\') + "\\";
            int selfId;
            string selfPath;
            try
            {
                selfId = Process.GetCurrentProcess().Id;
                selfPath = Application.ExecutablePath;
            }
            catch (Exception)
            {
                selfId = -1;
                selfPath = "";
            }
            Process[] all;
            try
            {
                all = Process.GetProcesses();
            }
            catch (Exception)
            {
                return;
            }
            for (int i = 0; i < all.Length; i++)
            {
                Process p = all[i];
                try
                {
                    if (p.Id == selfId) continue;
                    string path = p.MainModule.FileName;
                    if (string.IsNullOrEmpty(path)) continue;
                    if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;
                    if (string.Equals(path, selfPath, StringComparison.OrdinalIgnoreCase)) continue;
                    p.Kill();
                    p.WaitForExit(3000);
                }
                catch (Exception)
                {
                }
            }
            Thread.Sleep(400);
        }

        private static void CreateShortcut(string lnkPath, string target, string workDir, string description)
        {
            CreateShortcut(lnkPath, target, workDir, description, null, target + ",0");
        }

        private static void CreateShortcut(string lnkPath, string target, string workDir, string description,
            string arguments, string iconLocation)
        {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) throw new InvalidOperationException(L.T("系统缺少 WScript.Shell，无法创建快捷方式。"));
            object shell = Activator.CreateInstance(shellType);
            object shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell,
                new object[] { lnkPath });
            Type shortcutType = shortcut.GetType();
            shortcutType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { target });
            shortcutType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { workDir });
            shortcutType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { description });
            if (!string.IsNullOrEmpty(arguments))
            {
                shortcutType.InvokeMember("Arguments", BindingFlags.SetProperty, null, shortcut, new object[] { arguments });
            }
            shortcutType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { iconLocation });
            shortcutType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
        }

        // WScript.Shell rejects a TargetPath whose file name contains accented characters
        // (e.g. README.Spanish.txt), so fall back to opening it through Explorer.
        private static void CreateDocumentShortcut(string lnkPath, string document, string workDir, string description)
        {
            try
            {
                CreateShortcut(lnkPath, document, workDir, description);
                return;
            }
            catch (Exception)
            {
            }
            string explorer = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe");
            CreateShortcut(lnkPath, explorer, workDir, description, "\"" + document + "\"", explorer + ",0");
        }

        private static void WriteUninstallEntry(string dir, string appExe, string uninstaller)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(Program.UninstallKey))
            {
                if (key == null) return;
                key.SetValue("DisplayName", Program.AppTitle);
                key.SetValue("DisplayVersion", Program.AppVersion);
                key.SetValue("Publisher", "AirLink");
                key.SetValue("InstallLocation", dir);
                key.SetValue("DisplayIcon", appExe);
                key.SetValue("UninstallString", "\"" + uninstaller + "\" --uninstall");
                key.SetValue("QuietUninstallString", "\"" + uninstaller + "\" --uninstall");
                key.SetValue("NoModify", 1, RegistryValueKind.DWord);
                key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                long size = 0;
                try
                {
                    string[] files = Directory.GetFiles(dir, "*", SearchOption.AllDirectories);
                    for (int i = 0; i < files.Length; i++)
                    {
                        try { size += new FileInfo(files[i]).Length; } catch (Exception) { }
                    }
                }
                catch (Exception)
                {
                }
                key.SetValue("EstimatedSize", (int)Math.Max(1, size / 1024), RegistryValueKind.DWord);
            }
        }

        private static void SafeDelete(string path)
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch (Exception)
            {
            }
        }

        private static void SafeDeleteDirectory(string path)
        {
            try
            {
                if (Directory.Exists(path)) Directory.Delete(path, true);
            }
            catch (Exception)
            {
            }
        }

        private static void ScheduleSelfDelete()
        {
            try
            {
                string self = Application.ExecutablePath;
                string dir = Path.GetDirectoryName(self);
                string args = "/c ping 127.0.0.1 -n 3 >nul & del /f /q \"" + self + "\"";
                args += " & if not exist \"" + self + "\" rmdir \"" + dir + "\" 2>nul";
                ProcessStartInfo info = new ProcessStartInfo("cmd.exe", args);
                info.CreateNoWindow = true;
                info.UseShellExecute = false;
                info.WindowStyle = ProcessWindowStyle.Hidden;
                Process.Start(info);
            }
            catch (Exception)
            {
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_selfDeleteOnClose) ScheduleSelfDelete();
            base.OnFormClosed(e);
        }
    }

    internal class CheckRow : Control
    {
        private bool _checked;
        private bool _hover;

        public CheckRow()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = Theme.FontBody;
            ForeColor = Theme.Text;
            TabStop = true;
            Height = 30;
        }

        public bool Checked
        {
            get { return _checked; }
            set { _checked = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnClick(EventArgs e)
        {
            if (Enabled)
            {
                _checked = !_checked;
                Invalidate();
            }
            base.OnClick(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                _checked = !_checked;
                Invalidate();
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF box = new RectangleF(2, (Height - 16) / 2F, 16, 16);
            using (GraphicsPath path = Theme.RoundedRect(box, 4F))
            {
                Color fill = !Enabled ? Color.FromArgb(21, 28, 41)
                    : (_checked ? Theme.Accent : (_hover ? Color.FromArgb(26, 35, 50) : Color.FromArgb(18, 25, 38)));
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, path);
                }
                using (Pen pen = new Pen(_checked && Enabled ? Theme.Accent : Theme.InputBorder, 1F))
                {
                    g.DrawPath(pen, path);
                }
            }
            if (_checked)
            {
                using (Pen pen = new Pen(Enabled ? Color.FromArgb(14, 20, 32) : Theme.TextFaint, 1.9F))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, box.X + 4F, box.Y + 8.2F, box.X + 7F, box.Y + 11.2F);
                    g.DrawLine(pen, box.X + 7F, box.Y + 11.2F, box.X + 12.2F, box.Y + 4.8F);
                }
            }
            Color text = !Enabled ? Theme.TextFaint : (_hover ? Theme.Text : Color.FromArgb(206, 216, 232));
            TextRenderer.DrawText(g, Text, Font,
                new Rectangle(26, 0, Math.Max(10, Width - 28), Height), text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    internal class Bar : Control
    {
        private int _value;
        private int _max = 100;

        public Bar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 6;
        }

        public int Value
        {
            get { return _value; }
            set
            {
                int v = value < 0 ? 0 : (value > _max ? _max : value);
                if (v == _value) return;
                _value = v;
                Invalidate();
            }
        }

        public int Maximum
        {
            get { return _max; }
            set { _max = Math.Max(1, value); Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF track = new RectangleF(0, 0, Width, Height);
            using (GraphicsPath path = Theme.RoundedRect(track, Height / 2F))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(24, 32, 46)))
            {
                g.FillPath(brush, path);
            }
            float ratio = _max <= 0 ? 0F : (float)_value / _max;
            if (ratio <= 0F) return;
            RectangleF fill = new RectangleF(0, 0, Math.Max(Height, Width * ratio), Height);
            using (GraphicsPath path = Theme.RoundedRect(fill, Height / 2F))
            using (LinearGradientBrush brush = new LinearGradientBrush(fill, Theme.Accent, Theme.Accent2, 0F))
            {
                g.FillPath(brush, path);
            }
        }
    }
}
