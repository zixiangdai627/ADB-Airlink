using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace AirLink
{
    internal class BridgeOutcome
    {
        public bool PageOpened;
        public bool Copied;
        public bool AutoTap;
        public string Detail = "";
    }

    internal class InstalledApp
    {
        public string Package = "";
        public string Name = "";
        public bool System;
    }

    internal class StoreOutcome
    {
        public StoreApp App;
        public bool Installed;
        public string Message = "";
        public string Version = "";
        public string Package = "";
        public string LocalPath = "";
        public string InstallOutput = "";
    }

    internal class FileListingOutcome
    {
        public string Path = "/";
        public List<RemoteEntry> Entries = new List<RemoteEntry>();
        public string Raw = "";
        public string Error = "";
        public bool Ok;
        public List<string> Volumes = new List<string>();
        public string Space = "";
    }

    internal class DownloadOutcome
    {
        public int Done;
        public string Error = "";
        public string TargetDir = "";
    }

    internal class AppActionOutcome
    {
        public string Label = "";
        public string Raw = "";
        public string Error = "";
        public string TargetPath = "";
        public long FreedBytes;
        public bool Ok;
    }

    internal class JunkScanOutcome
    {
        public List<JunkEntry> Entries = new List<JunkEntry>();
        public string Raw = "";
        public string Detail = "";
        public int Removed;
    }

    internal class MainForm : Form
    {
        private const int FormW = 1120;
        private const int FormH = 720;
        private const int TitleH = 54;
        private const int SideW = 224;
        private const int ContentW = FormW - SideW;
        private const int PageW = ContentW - 56;

        private readonly AdbClient adb;
        private readonly string configDir;
        private readonly string configFile;
        private readonly string logFile;

        private Panel titleBar;
        private Panel sidebar;
        private Panel content;
        private Panel headerPanel;
        private Panel pageHost;
        private Panel footer;
        private StatusPill headerPill;
        private Label headerTitle;
        private Label headerSub;
        private Label statusText;
        private Label statusDot;
        private Label adbPortLabel;

        private NavItem navConnect;
        private NavItem navTransfer;
        private NavItem navDevice;
        private NavItem navTools;
        private NavItem navApps;
        private NavItem navStore;
        private NavItem navFiles;
        private NavItem navClean;
        private Label sideStatusLabel;
        private Label sideModelLabel;
        private Label sideSerialLabel;

        private Panel pageConnect;
        private Panel pageTransfer;
        private Panel pageDevice;
        private Panel pageTools;
        private Panel pageApps;
        private Panel pageStore;
        private Panel pageFiles;
        private Panel pageClean;

        private InputBox ipBox;
        private InputBox portBox;
        private FlatButton connectBtn;
        private FlatButton disconnectBtn;
        private FlatButton usbBtn;
        private StatusPill connPill;
        private Label quickHint;
        private Label devModelLabel;
        private Label devMetaLabel;
        private Label devMetricsLabel;
        private FlatButton refreshDevBtn;

        private RichTextBox editor;
        private CardPanel editorShell;
        private Label placeholderLabel;
        private Label charLabel;
        private FlatButton pasteBtn;
        private FlatButton clearBtn;
        private FlatButton sendBtn;
        private ActionTile shareTile;
        private ActionTile saveTile;
        private ActionTile openTile;
        private ToggleSwitch autoTapToggle;
        private Label autoTapHint;

        private Label deviceModelLabel;
        private Label deviceMetaLabel;
        private Label deviceSerialLabel;
        private Label deviceIpLabel;
        private Label deviceConnLabel;
        private Label systemValue;
        private Label systemSub;
        private Label resolutionValue;
        private Label resolutionSub;
        private Label batteryValue;
        private Label batterySub;
        private Label storageValue;
        private Label storageSub;
        private FlatButton refreshInfoBtn;
        private FlatButton screenshotBtn;
        private FlatButton screenViewBtn;
        private FlatButton copyInfoBtn;
        private FlatButton disconnectDeviceBtn;

        private InputBox commandBox;
        private RichTextBox outputBox;
        private FlatButton runBtn;
        private FlatButton clearOutputBtn;
        private FlatButton copyOutputBtn;
        private Label selectedFileLabel;
        private FlatButton chooseFileBtn;
        private InputBox remotePathBox;
        private FlatButton uploadBtn;
        private Label uploadStatusLabel;
        private string selectedFilePath = "";

        private Label selectedApkLabel;
        private FlatButton chooseApkBtn;
        private FlatButton installApkBtn;
        private Label apkStatusLabel;
        private string selectedApkPath = "";
        private InputBox appFilterBox;
        private ToggleSwitch systemAppsToggle;
        private FlatButton refreshAppsBtn;
        private ListView appList;
        private Label appCountLabel;
        private FlatButton openAppBtn;
        private FlatButton uninstallAppBtn;
        private FlatButton clearCacheBtn;
        private FlatButton clearDataBtn;
        private FlatButton forceStopBtn;
        private FlatButton exportApkBtn;
        private Label appsStatusLabel;
        private readonly List<InstalledApp> installedApps = new List<InstalledApp>();

        private ListView storeList;
        private FlatButton storeInstallBtn;
        private FlatButton storeHomeBtn;
        private Label storeStatusLabel;
        private Label storeTipLabel;
        private readonly List<StoreApp> storeApps = AppStore.Catalog();

        private ListView fileList;
        private InputBox filePathBox;
        private Label fileStatusLabel;
        private Label fileCountLabel;
        private FlatButton fileUpBtn;
        private FlatButton fileRefreshBtn;
        private FlatButton fileOpenBtn;
        private FlatButton fileDownloadBtn;
        private FlatButton fileUploadBtn;
        private FlatButton fileNewFolderBtn;
        private FlatButton fileRenameBtn;
        private FlatButton fileDeleteBtn;
        private FlatButton fileCopyPathBtn;
        private string currentRemotePath = "/sdcard";
        private string lastDownloadDir = "";
        private SegmentSwitch volumeSwitch;
        private Label volumeInfoLabel;
        private readonly List<string> remoteVolumes = new List<string>();
        private bool volumesScanned;

        private ListView cleanList;
        private Label cleanCountLabel;
        private Label cleanTotalLabel;
        private Label cleanStatusLabel;
        private FlatButton cleanScanBtn;
        private FlatButton cleanAllBtn;
        private FlatButton cleanNoneBtn;
        private FlatButton cleanSafeBtn;
        private FlatButton cleanRunBtn;
        private FlatButton cleanOpenBtn;
        private readonly List<JunkEntry> junkEntries = new List<JunkEntry>();
        private bool junkScanned;
        private readonly List<RemoteEntry> remoteEntries = new List<RemoteEntry>();

        private string currentSerial = "";
        private DeviceInfo currentInfo;
        private bool taskBusy;
        private bool closing;

        private TextBridgeServer bridgeServer;
        private int bridgePort;
        private string bridgeSerial = "";
        private System.Windows.Forms.Timer bridgeTimer;
        private ScreenViewForm screenView;

        private string cfgLastIp = "";
        private int cfgLastPort = 5555;
        private bool cfgAutoTap = true;
        private Lang cfgLang = Lang.Chinese;
        private LangButton langBtn;
        private int currentPageIndex;
        private string cfgLastSerial = "";

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        public MainForm()
        {
            adb = new AdbClient(AdbClient.DefaultAdbPath());
            configDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "AirLinkADB");
            configFile = Path.Combine(configDir, "config.ini");
            logFile = Path.Combine(configDir, "airlink.log");
            LoadConfig();
            L.SetLang(cfgLang);

            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(FormW, FormH);
            MinimumSize = new Size(FormW, FormH);
            MaximumSize = new Size(FormW, FormH);
            BackColor = Theme.Bg;
            Font = Theme.FontBody;
            Text = "AirLink ADB";
            KeyPreview = true;
            DoubleBuffered = true;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            BuildUi();
            WireEvents();
            ApplyConfig();
            UpdateActionAvailability();

            Shown += delegate { DetectOnStartup(); };
            FormClosing += OnFormClosing;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                int preference = 2;
                DwmSetWindowAttribute(Handle, 33, ref preference, sizeof(int));
            }
            catch { }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen p = new Pen(Color.FromArgb(42, 52, 72), 1F))
            {
                e.Graphics.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
            }
        }

        private void BuildUi()
        {
            BuildTitleBar();
            BuildSidebar();
            BuildContent();
        }

        private void ShowLangPicker()
        {
            using (LangPickerForm picker = new LangPickerForm(L.Current))
            {
                Point screen = PointToScreen(new Point(FormW - 92 - 128, TitleH - 6));
                Rectangle area = Screen.FromControl(this).WorkingArea;
                int x = screen.X;
                int y = screen.Y;
                if (x + picker.Width > area.Right) x = area.Right - picker.Width - 8;
                if (y + picker.Height > area.Bottom) y = area.Bottom - picker.Height - 8;
                picker.Location = new Point(Math.Max(area.Left + 8, x), Math.Max(area.Top + 8, y));
                picker.ShowDialog(this);
                if (picker.DialogResult == DialogResult.OK)
                {
                    ApplyLanguage(picker.SelectedLang);
                }
            }
        }

        private void ApplyLanguage(Lang lang)
        {
            if (lang == cfgLang) return;

            string editorText = editor != null ? editor.Text : "";
            string outputText = outputBox != null ? outputBox.Text : "";
            string serial = currentSerial;
            DeviceInfo info = currentInfo;
            int page = currentPageIndex;

            CloseScreenView();
            if (bridgeTimer != null) bridgeTimer.Stop();

            cfgLang = lang;
            L.SetLang(lang);
            SaveConfig();

            SuspendLayout();
            for (int i = Controls.Count - 1; i >= 0; i--)
            {
                Control child = Controls[i];
                Controls.RemoveAt(i);
                child.Dispose();
            }
            BuildUi();
            WireEvents();
            ResumeLayout(true);

            ApplyConfig();
            if (editorText.Length > 0) editor.Text = editorText;
            if (outputText.Length > 0) outputBox.Text = outputText;
            if (!string.IsNullOrEmpty(serial) && info != null) SetConnected(serial, info);
            ShowPage(page);
            UpdateActionAvailability();
            Invalidate(true);
            SetStatus(L.T("界面语言已切换为 ") + L.Name(lang), StatusKind.Online);
        }

        private void BuildTitleBar()
        {
            titleBar = new Panel();
            titleBar.SetBounds(0, 0, FormW, TitleH);
            titleBar.BackColor = Theme.Title;
            titleBar.Cursor = Cursors.SizeAll;
            titleBar.Paint += PaintTitleBar;
            titleBar.MouseDown += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero);
                }
            };
            Controls.Add(titleBar);

            WindowButton min = new WindowButton();
            min.SetBounds(FormW - 92, 0, 46, TitleH);
            min.Click += delegate { WindowState = FormWindowState.Minimized; };
            titleBar.Controls.Add(min);

            langBtn = new LangButton();
            langBtn.SetBounds(FormW - 92 - 128, 13, 120, 28);
            langBtn.Click += delegate { ShowLangPicker(); };
            titleBar.Controls.Add(langBtn);

            WindowButton close = new WindowButton();
            close.IsClose = true;
            close.SetBounds(FormW - 46, 0, 46, TitleH);
            close.Click += delegate { Close(); };
            titleBar.Controls.Add(close);
        }

        private void PaintTitleBar(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, titleBar.Width, titleBar.Height),
                       Color.FromArgb(13, 18, 29), Color.FromArgb(10, 14, 22), 0F))
            {
                g.FillRectangle(b, titleBar.ClientRectangle);
            }
            using (Pen p = new Pen(Theme.BorderSoft, 1F))
            {
                g.DrawLine(p, 0, titleBar.Height - 1, titleBar.Width, titleBar.Height - 1);
            }

            Rectangle logo = new Rectangle(20, 9, 36, 36);
            using (GraphicsPath path = Theme.RoundedRect(logo, 10F))
            using (LinearGradientBrush b = new LinearGradientBrush(logo, Theme.Accent, Theme.Accent2, 45F))
            {
                g.FillPath(b, path);
            }
            Icons.Wifi(g, new RectangleF(logo.X + 8, logo.Y + 8, logo.Width - 16, logo.Height - 16), Color.White, 1.9F);

            Theme.DrawText(g, "AirLink ADB", Theme.FontBrand, Theme.Text, new Rectangle(66, 8, 220, 24));
            Theme.DrawText(g, L.T("无线调试 · 文本桥"), Theme.FontTiny, Theme.TextMuted, new Rectangle(67, 29, 220, 18));
            Theme.DrawText(g, "DESKTOP", Theme.UiFont(7F, FontStyle.Bold), Color.FromArgb(82, 100, 128), new Rectangle(188, 13, 70, 18));
        }

        private void BuildSidebar()
        {
            sidebar = new Panel();
            sidebar.SetBounds(0, TitleH, SideW, FormH - TitleH);
            sidebar.BackColor = Theme.Sidebar;
            sidebar.Paint += PaintSidebar;
            Controls.Add(sidebar);

            navConnect = MakeNav(L.T("连接设备"), NavKind.Wifi, 48);
            navTransfer = MakeNav(L.T("文字传输"), NavKind.Text, 104);
            navDevice = MakeNav(L.T("设备信息"), NavKind.Device, 160);
            navTools = MakeNav(L.T("命令行 / 上传"), NavKind.Terminal, 216);
            navApps = MakeNav(L.T("安装应用"), NavKind.Apps, 272);
            navStore = MakeNav(L.T("应用市场"), NavKind.Store, 328);
            navFiles = MakeNav(L.T("文件管理"), NavKind.Files, 384);
            navClean = MakeNav(L.T("清理无用文件"), NavKind.Clean, 440);
            navConnect.Click += delegate { ShowPage(0); };
            navTransfer.Click += delegate { ShowPage(1); };
            navDevice.Click += delegate { ShowPage(2); };
            navTools.Click += delegate { ShowPage(3); };
            navApps.Click += delegate { ShowPage(4); };
            navStore.Click += delegate { ShowPage(5); };
            navFiles.Click += delegate { ShowPage(6); };
            navClean.Click += delegate { ShowPage(7); };
            sidebar.Controls.Add(navConnect);
            sidebar.Controls.Add(navTransfer);
            sidebar.Controls.Add(navDevice);
            sidebar.Controls.Add(navTools);
            sidebar.Controls.Add(navApps);
            sidebar.Controls.Add(navStore);
            sidebar.Controls.Add(navFiles);
            sidebar.Controls.Add(navClean);

            CardPanel sideCard = new CardPanel();
            sideCard.SetBounds(16, sidebar.Height - 120, 192, 100);
            sideCard.Radius = 12;
            sidebar.Controls.Add(sideCard);

            Label dot = MakeLabel("●", Theme.UiFont(8F, FontStyle.Regular), Theme.TextFaint, 13, 12, 14, 20);
            dot.Name = "sideDot";
            sideCard.Controls.Add(dot);
            sideStatusLabel = MakeLabel(L.T("未连接"), Theme.FontH3, Theme.TextMuted, 28, 10, 150, 22);
            sideModelLabel = MakeLabel(L.T("等待设备"), Theme.FontSmall, Theme.TextMuted, 14, 36, 164, 20);
            sideSerialLabel = MakeLabel(L.T("ADB 端口 ") + AdbClient.ServerPort, Theme.FontTiny, Theme.TextFaint, 14, 58, 164, 18);
            sideCard.Controls.Add(sideStatusLabel);
            sideCard.Controls.Add(sideModelLabel);
            sideCard.Controls.Add(sideSerialLabel);

            Label version = MakeLabel("AirLink ADB · v1.0", Theme.FontTiny, Theme.TextFaint, 18, sidebar.Height - 26, 190, 18);
            sidebar.Controls.Add(version);
        }

        private NavItem MakeNav(string text, NavKind kind, int y)
        {
            NavItem n = new NavItem();
            n.Text = text;
            n.Kind = kind;
            n.SetBounds(16, y, 192, 48);
            return n;
        }

        private void PaintSidebar(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, sidebar.Width, sidebar.Height),
                       Color.FromArgb(14, 19, 30), Color.FromArgb(10, 15, 24), 90F))
            {
                g.FillRectangle(b, sidebar.ClientRectangle);
            }
            using (Pen p = new Pen(Theme.BorderSoft, 1F))
            {
                g.DrawLine(p, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
            }
            Theme.DrawText(g, L.T("工作区"), Theme.UiFont(7.5F, FontStyle.Bold), Color.FromArgb(91, 106, 130), new Rectangle(18, 18, 180, 20));
        }

        private void BuildContent()
        {
            content = new Panel();
            content.SetBounds(SideW, TitleH, ContentW, FormH - TitleH);
            content.BackColor = Theme.Bg;
            content.Paint += PaintContent;
            Controls.Add(content);

            headerPanel = new Panel();
            headerPanel.SetBounds(0, 0, ContentW, 80);
            headerPanel.BackColor = Theme.Bg;
            headerPanel.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(Theme.BorderSoft, 1F))
                {
                    e.Graphics.DrawLine(p, 28, headerPanel.Height - 1, headerPanel.Width - 28, headerPanel.Height - 1);
                }
            };
            content.Controls.Add(headerPanel);

            headerTitle = MakeLabel(L.T("连接设备"), Theme.FontH1, Theme.Text, 28, 10, 600, 34);
            headerSub = MakeLabel(L.T("通过 Wi-Fi 或 USB 引导，把 Android 设备接入工作台"), Theme.FontSmall, Theme.TextMuted, 28, 46, 660, 22);
            headerPanel.Controls.Add(headerTitle);
            headerPanel.Controls.Add(headerSub);

            headerPill = new StatusPill();
            headerPill.SetState(L.T("未连接"), StatusKind.Idle);
            headerPill.SetBounds(ContentW - 28 - headerPill.Width, 27, headerPill.Width, 26);
            headerPanel.Controls.Add(headerPill);

            pageHost = new Panel();
            pageHost.SetBounds(0, 80, ContentW, 550);
            pageHost.BackColor = Theme.Bg;
            pageHost.Padding = new Padding(28, 0, 28, 0);
            content.Controls.Add(pageHost);

            pageConnect = MakePage();
            pageTransfer = MakePage();
            pageDevice = MakePage();
            pageTools = MakePage();
            pageApps = MakePage();
            pageStore = MakePage();
            pageFiles = MakePage();
            pageClean = MakePage();
            BuildConnectPage();
            BuildTransferPage();
            BuildDevicePage();
            BuildToolsPage();
            BuildAppsPage();
            BuildStorePage();
            BuildFilesPage();
            BuildCleanPage();
            pageHost.Controls.Add(pageConnect);
            pageHost.Controls.Add(pageTransfer);
            pageHost.Controls.Add(pageDevice);
            pageHost.Controls.Add(pageTools);
            pageHost.Controls.Add(pageApps);
            pageHost.Controls.Add(pageStore);
            pageHost.Controls.Add(pageFiles);
            pageHost.Controls.Add(pageClean);

            footer = new Panel();
            footer.SetBounds(0, 630, ContentW, 36);
            footer.BackColor = Theme.Bg;
            footer.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(Theme.BorderSoft, 1F))
                {
                    e.Graphics.DrawLine(p, 28, 0, footer.Width - 28, 0);
                }
            };
            content.Controls.Add(footer);

            statusDot = MakeLabel("●", Theme.UiFont(8F, FontStyle.Regular), Theme.TextFaint, 28, 3, 14, 28);
            statusText = MakeLabel(L.T("就绪 · 等待连接设备"), Theme.FontSmall, Theme.TextMuted, 42, 0, 600, 36);
            statusText.AutoEllipsis = true;
            adbPortLabel = MakeLabel(L.T("本地 ADB · ") + AdbClient.ServerPort, Theme.FontTiny, Theme.TextFaint, ContentW - 178, 0, 150, 36);
            adbPortLabel.TextAlign = ContentAlignment.MiddleRight;
            footer.Controls.Add(statusDot);
            footer.Controls.Add(statusText);
            footer.Controls.Add(adbPortLabel);

            int startPage = 0;
            string startPageText = Environment.GetEnvironmentVariable("AIRLINK_START_PAGE");
            if (!string.IsNullOrEmpty(startPageText)) int.TryParse(startPageText, out startPage);
            if (startPage < 0 || startPage > 7) startPage = 0;
            ShowPage(startPage);
        }

        private void PaintContent(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, content.Width, content.Height),
                       Theme.Bg, Theme.BgDeep, 90F))
            {
                g.FillRectangle(b, content.ClientRectangle);
            }
        }

        private Panel MakePage()
        {
            Panel p = new Panel();
            p.Dock = DockStyle.Fill;
            p.BackColor = Theme.Bg;
            p.Margin = new Padding(0);
            p.Visible = false;
            return p;
        }

        private CardPanel AddCard(Panel parent, int x, int y, int w, int h, bool accent)
        {
            CardPanel c = new CardPanel();
            c.SetBounds(x, y, w, h);
            c.Accent = accent;
            parent.Controls.Add(c);
            return c;
        }

        private Label MakeLabel(string text, Font font, Color color, int x, int y, int w, int h)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = font;
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            l.AutoSize = false;
            l.SetBounds(x, y, w, h);
            l.TextAlign = ContentAlignment.MiddleLeft;
            l.UseCompatibleTextRendering = false;
            l.AutoEllipsis = false;
            return l;
        }

        private FlatButton MakeButton(string text, ButtonKind kind, int x, int y, int w, int h)
        {
            FlatButton b = new FlatButton();
            b.Text = text;
            b.Kind = kind;
            b.SetBounds(x, y, w, h);
            return b;
        }

        private void BuildConnectPage()
        {
            CardPanel quick = AddCard(pageConnect, 0, 0, PageW, 224, true);
            quick.Controls.Add(MakeLabel(L.T("无线连接"), Theme.FontH2, Theme.Text, 26, 18, 300, 28));
            quick.Controls.Add(MakeLabel(L.T("输入设备地址，局域网内直接建立 ADB 会话"), Theme.FontSmall, Theme.TextMuted, 26, 48, 520, 20));

            quick.Controls.Add(MakeLabel(L.T("设备 IP"), Theme.FontTiny, Theme.TextMuted, 26, 82, 120, 18));
            quick.Controls.Add(MakeLabel(L.T("端口"), Theme.FontTiny, Theme.TextMuted, 352, 82, 80, 18));

            ipBox = new InputBox();
            ipBox.Placeholder = "192.168.1.100";
            ipBox.SetBounds(26, 104, 310, 44);
            quick.Controls.Add(ipBox);

            portBox = new InputBox();
            portBox.Placeholder = "5555";
            portBox.NumericOnly = true;
            portBox.MaxLength = 5;
            portBox.SetBounds(352, 104, 92, 44);
            quick.Controls.Add(portBox);

            connectBtn = MakeButton(L.T("连接"), ButtonKind.Primary, 458, 104, 128, 44);
            disconnectBtn = MakeButton(L.T("断开"), ButtonKind.Secondary, 596, 104, 98, 44);
            quick.Controls.Add(connectBtn);
            quick.Controls.Add(disconnectBtn);

            connPill = new StatusPill();
            connPill.SetState(L.T("未连接"), StatusKind.Idle);
            connPill.SetBounds(708, 113, connPill.Width, 26);
            quick.Controls.Add(connPill);

            Panel divider = new Panel();
            divider.BackColor = Theme.BorderSoft;
            divider.SetBounds(26, 166, PageW - 52, 1);
            quick.Controls.Add(divider);

            quickHint = MakeLabel(L.T("连接后即可发送文本、截屏和查看设备信息"), Theme.FontSmall, Theme.TextMuted, 26, 184, 570, 26);
            quick.Controls.Add(quickHint);

            usbBtn = MakeButton(L.T("USB 一键开启无线"), ButtonKind.Secondary, PageW - 26 - 194, 180, 194, 36);
            quick.Controls.Add(usbBtn);

            CardPanel dev = AddCard(pageConnect, 0, 240, PageW, 158, false);
            dev.Controls.Add(MakeLabel(L.T("当前设备"), Theme.FontH3, Theme.Text, 26, 18, 200, 24));
            refreshDevBtn = MakeButton(L.T("刷新"), ButtonKind.Ghost, PageW - 26 - 74, 12, 74, 30);
            dev.Controls.Add(refreshDevBtn);
            devModelLabel = MakeLabel(L.T("尚未连接设备"), Theme.FontH2, Theme.TextMuted, 26, 54, 700, 30);
            devMetaLabel = MakeLabel(L.T("连接成功后，这里会显示设备型号、系统与电量。"), Theme.FontSmall, Theme.TextMuted, 26, 86, 760, 20);
            devMetricsLabel = MakeLabel("", Theme.FontSmall, Theme.TextFaint, 26, 112, 760, 24);
            dev.Controls.Add(devModelLabel);
            dev.Controls.Add(devMetaLabel);
            dev.Controls.Add(devMetricsLabel);

            CardPanel tip = AddCard(pageConnect, 0, 414, PageW, 136, false);
            tip.Controls.Add(MakeLabel(L.T("首次连接？"), Theme.FontH3, Theme.Text, 26, 16, 200, 24));
            tip.Controls.Add(MakeLabel(L.T("按这三步走，之后就能无线使用"), Theme.FontSmall, Theme.TextMuted, 26, 40, 500, 18));
            AddStep(tip, 26, 66, "1", L.T("手机开启「开发者选项 → USB 调试」"));
            AddStep(tip, 26, 92, "2", L.T("用数据线连接电脑，手机上点「允许」"));
            AddStep(tip, 26, 114, "3", L.T("点上方「USB 一键开启无线」，拔线即可"));
            tip.Controls.Add(MakeLabel(L.T("提示：电脑和设备需要连接同一个 Wi-Fi。"), Theme.FontTiny, Theme.TextFaint, 420, 66, 394, 60));
        }

        private void AddStep(CardPanel card, int x, int y, string number, string text)
        {
            Label n = MakeLabel(number, Theme.UiFont(8.5F, FontStyle.Bold), Theme.Accent, x, y, 18, 20);
            n.TextAlign = ContentAlignment.MiddleCenter;
            card.Controls.Add(n);
            card.Controls.Add(MakeLabel(text, Theme.FontSmall, Theme.TextMuted, x + 23, y, 365, 20));
        }

        private void BuildTransferPage()
        {
            CardPanel card = AddCard(pageTransfer, 0, 0, PageW, 342, true);
            card.Controls.Add(MakeLabel(L.T("文本内容"), Theme.FontH2, Theme.Text, 26, 18, 220, 28));
            card.Controls.Add(MakeLabel(L.T("支持中文、emoji 与长文本，发送时不会经过第三方服务器"), Theme.FontSmall, Theme.TextMuted, 26, 48, 560, 20));

            pasteBtn = MakeButton(L.T("粘贴"), ButtonKind.Ghost, PageW - 26 - 184, 12, 94, 30);
            clearBtn = MakeButton(L.T("清空"), ButtonKind.Ghost, PageW - 26 - 80, 12, 80, 30);
            card.Controls.Add(pasteBtn);
            card.Controls.Add(clearBtn);
            charLabel = MakeLabel(L.T("0 字符 · 1 行"), Theme.FontTiny, Theme.TextFaint, PageW - 26 - 190, 48, 190, 20);
            charLabel.TextAlign = ContentAlignment.MiddleRight;
            card.Controls.Add(charLabel);

            editorShell = new CardPanel();
            editorShell.Flat = true;
            editorShell.Radius = 11;
            editorShell.SetBounds(26, 70, PageW - 52, 194);
            card.Controls.Add(editorShell);

            editor = new RichTextBox();
            editor.BorderStyle = BorderStyle.None;
            editor.BackColor = Theme.Input;
            editor.ForeColor = Theme.Text;
            editor.Font = Theme.UiFont(11F, FontStyle.Regular);
            editor.ScrollBars = RichTextBoxScrollBars.Vertical;
            editor.WordWrap = true;
            editor.DetectUrls = false;
            editor.AcceptsTab = true;
            editor.HideSelection = false;
            editor.SetBounds(12, 12, editorShell.Width - 24, editorShell.Height - 24);
            editor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            editorShell.Controls.Add(editor);

            placeholderLabel = MakeLabel(L.T("在这里粘贴或输入要发送到设备的文本…"), Theme.FontBody, Theme.TextFaint, 14, 12, editorShell.Width - 30, 24);
            placeholderLabel.BackColor = Theme.Input;
            placeholderLabel.Cursor = Cursors.IBeam;
            editorShell.Controls.Add(placeholderLabel);
            placeholderLabel.BringToFront();

            Label hint = MakeLabel(L.T("Ctrl + Enter 快速发送"), Theme.FontTiny, Theme.TextFaint, 26, 288, 400, 18);
            card.Controls.Add(hint);
            sendBtn = MakeButton(L.T("复制到设备剪贴板"), ButtonKind.Primary, PageW - 26 - 230, 276, 230, 44);
            card.Controls.Add(sendBtn);

            CardPanel more = AddCard(pageTransfer, 0, 358, PageW, 194, false);
            more.Controls.Add(MakeLabel(L.T("更多发送方式"), Theme.FontH3, Theme.Text, 26, 16, 220, 24));
            more.Controls.Add(MakeLabel(L.T("在不打开剪贴板页面的情况下也可以发送"), Theme.FontSmall, Theme.TextMuted, 26, 40, 500, 18));

            int tileW = 252;
            int gap = 16;
            shareTile = MakeTile(L.T("分享到应用"), L.T("调用 Android 系统分享面板"), TileIcon.Share, 26, 64);
            saveTile = MakeTile(L.T("保存为文件"), L.T("保存到 Download/AirLink"), TileIcon.File, 26 + tileW + gap, 64);
            openTile = MakeTile(L.T("仅打开网页"), L.T("在设备浏览器里手动复制"), TileIcon.Globe, 26 + (tileW + gap) * 2, 64);
            more.Controls.Add(shareTile);
            more.Controls.Add(saveTile);
            more.Controls.Add(openTile);

            autoTapToggle = new ToggleSwitch();
            autoTapToggle.Checked = true;
            autoTapToggle.SetBounds(26, 160, 46, 26);
            more.Controls.Add(autoTapToggle);
            more.Controls.Add(MakeLabel(L.T("自动点击设备上的「复制」按钮"), Theme.FontSmall, Theme.Text, 82, 154, 460, 20));
            autoTapHint = MakeLabel(L.T("如果浏览器未能自动复制，请在设备上手动点一下按钮。"), Theme.FontTiny, Theme.TextFaint, 82, 174, 600, 18);
            more.Controls.Add(autoTapHint);
        }

        private ActionTile MakeTile(string title, string desc, TileIcon icon, int x, int y)
        {
            ActionTile t = new ActionTile();
            t.Text = title;
            t.Description = desc;
            t.Icon = icon;
            t.SetBounds(x, y, 252, 88);
            return t;
        }

        private void BuildDevicePage()
        {
            CardPanel overview = AddCard(pageDevice, 0, 0, PageW, 340, true);
            overview.Controls.Add(MakeLabel(L.T("设备详情"), Theme.FontH2, Theme.Text, 26, 18, 220, 28));
            overview.Controls.Add(MakeLabel(L.T("连接状态、系统版本与硬件信息"), Theme.FontSmall, Theme.TextMuted, 26, 48, 500, 20));
            refreshInfoBtn = MakeButton(L.T("刷新"), ButtonKind.Ghost, PageW - 26 - 74, 12, 74, 30);
            overview.Controls.Add(refreshInfoBtn);

            deviceModelLabel = MakeLabel(L.T("未连接"), Theme.FontH1, Theme.TextMuted, 26, 88, 340, 42);
            deviceMetaLabel = MakeLabel(L.T("连接设备后显示详细信息"), Theme.FontSmall, Theme.TextMuted, 26, 134, 340, 22);
            deviceSerialLabel = MakeLabel(L.T("序列号  —"), Theme.FontSmall, Theme.TextFaint, 26, 176, 340, 22);
            deviceIpLabel = MakeLabel("IP  —", Theme.FontSmall, Theme.TextFaint, 26, 202, 340, 22);
            deviceConnLabel = MakeLabel(L.T("传输  —"), Theme.FontSmall, Theme.TextFaint, 26, 228, 340, 22);
            overview.Controls.Add(deviceModelLabel);
            overview.Controls.Add(deviceMetaLabel);
            overview.Controls.Add(deviceSerialLabel);
            overview.Controls.Add(deviceIpLabel);
            overview.Controls.Add(deviceConnLabel);

            AddMetric(overview, 390, 54, L.T("系统版本"), out systemValue, out systemSub);
            AddMetric(overview, 594, 54, L.T("屏幕分辨率"), out resolutionValue, out resolutionSub);
            AddMetric(overview, 390, 168, L.T("电池电量"), out batteryValue, out batterySub);
            AddMetric(overview, 594, 168, L.T("存储空间"), out storageValue, out storageSub);
            overview.Controls.Add(MakeLabel(L.T("数据每刷新一次通过 ADB 读取，不采集任何隐私内容。"), Theme.FontTiny, Theme.TextFaint, 390, 286, 394, 20));

            CardPanel actions = AddCard(pageDevice, 0, 356, PageW, 196, false);
            actions.Controls.Add(MakeLabel(L.T("设备操作"), Theme.FontH3, Theme.Text, 26, 16, 200, 24));
            actions.Controls.Add(MakeLabel(L.T("常用动作都在本机执行，屏幕控制可直接点击设备画面"), Theme.FontSmall, Theme.TextMuted, 26, 40, 620, 18));
            FlatButton refresh2 = MakeButton(L.T("刷新信息"), ButtonKind.Secondary, 26, 72, 140, 40);
            screenshotBtn = MakeButton(L.T("截屏到桌面"), ButtonKind.Secondary, 178, 72, 150, 40);
            screenViewBtn = MakeButton(L.T("屏幕控制"), ButtonKind.Primary, 340, 72, 130, 40);
            copyInfoBtn = MakeButton(L.T("复制设备信息"), ButtonKind.Secondary, 482, 72, 150, 40);
            disconnectDeviceBtn = MakeButton(L.T("断开连接"), ButtonKind.Ghost, 644, 72, 120, 40);
            actions.Controls.Add(refresh2);
            actions.Controls.Add(screenshotBtn);
            actions.Controls.Add(screenViewBtn);
            actions.Controls.Add(copyInfoBtn);
            actions.Controls.Add(disconnectDeviceBtn);
            actions.Controls.Add(MakeLabel(L.T("提示：部分智能电视或盒子没有系统浏览器，仍可使用分享与保存文件。"), Theme.FontTiny, Theme.TextFaint, 26, 130, 700, 20));
            refresh2.Click += delegate { RefreshDevice(); };
        }

        private void AddMetric(CardPanel parent, int x, int y, string title, out Label value, out Label sub)
        {
            CardPanel c = new CardPanel();
            c.Flat = true;
            c.Radius = 11;
            c.SetBounds(x, y, 190, 100);
            parent.Controls.Add(c);
            c.Controls.Add(MakeLabel(title, Theme.FontTiny, Theme.TextMuted, 14, 10, 160, 18));
            value = MakeLabel("—", Theme.FontNumberSmall, Theme.Text, 14, 32, 160, 32);
            sub = MakeLabel("", Theme.FontTiny, Theme.TextFaint, 14, 66, 162, 18);
            c.Controls.Add(value);
            c.Controls.Add(sub);
        }

        private void BuildToolsPage()
        {
            CardPanel terminal = AddCard(pageTools, 0, 0, PageW, 300, true);
            terminal.Controls.Add(MakeLabel(L.T("ADB 命令行"), Theme.FontH2, Theme.Text, 26, 18, 300, 28));
            terminal.Controls.Add(MakeLabel(L.T("命令直接在设备的 shell 中执行，无需输入 adb shell 前缀"), Theme.FontSmall, Theme.TextMuted, 26, 48, 620, 20));

            copyOutputBtn = MakeButton(L.T("复制输出"), ButtonKind.Ghost, PageW - 26 - 74 - 86, 12, 82, 30);
            clearOutputBtn = MakeButton(L.T("清空"), ButtonKind.Ghost, PageW - 26 - 74, 12, 74, 30);
            terminal.Controls.Add(copyOutputBtn);
            terminal.Controls.Add(clearOutputBtn);

            commandBox = new InputBox();
            commandBox.Placeholder = L.T("例如：pm list packages | grep tencent");
            commandBox.SetBounds(26, 78, PageW - 52 - 112, 44);
            terminal.Controls.Add(commandBox);

            runBtn = MakeButton(L.T("运行"), ButtonKind.Primary, PageW - 26 - 100, 78, 100, 44);
            terminal.Controls.Add(runBtn);

            terminal.Controls.Add(MakeLabel(L.T("输出"), Theme.FontTiny, Theme.TextMuted, 26, 126, 120, 18));

            CardPanel outputShell = new CardPanel();
            outputShell.Flat = true;
            outputShell.Radius = 10;
            outputShell.BackColor = Theme.Input;
            outputShell.Padding = new Padding(10, 8, 10, 8);
            outputShell.SetBounds(26, 146, PageW - 52, 134);
            terminal.Controls.Add(outputShell);

            outputBox = new RichTextBox();
            outputBox.Dock = DockStyle.Fill;
            outputBox.BorderStyle = BorderStyle.None;
            outputBox.BackColor = Theme.Input;
            outputBox.ForeColor = Theme.Text;
            outputBox.Font = Theme.FontMono;
            outputBox.ReadOnly = true;
            outputBox.WordWrap = false;
            outputBox.DetectUrls = false;
            outputBox.ScrollBars = RichTextBoxScrollBars.Both;
            outputShell.Controls.Add(outputBox);

            CardPanel upload = AddCard(pageTools, 0, 316, PageW, 234, false);
            upload.Controls.Add(MakeLabel(L.T("上传文件"), Theme.FontH3, Theme.Text, 26, 16, 200, 24));
            upload.Controls.Add(MakeLabel(L.T("把电脑文件推到设备，默认保存到 Download/AirLink"), Theme.FontSmall, Theme.TextMuted, 26, 42, 620, 18));

            selectedFileLabel = MakeLabel(L.T("尚未选择文件"), Theme.FontSmall, Theme.TextMuted, 26, 76, 600, 24);
            selectedFileLabel.AutoEllipsis = true;
            upload.Controls.Add(selectedFileLabel);

            chooseFileBtn = MakeButton(L.T("选择文件"), ButtonKind.Secondary, PageW - 26 - 120, 72, 120, 36);
            upload.Controls.Add(chooseFileBtn);

            upload.Controls.Add(MakeLabel(L.T("设备路径"), Theme.FontTiny, Theme.TextMuted, 26, 120, 100, 18));

            remotePathBox = new InputBox();
            remotePathBox.Placeholder = L.T("/sdcard/Download/AirLink/文件名");
            remotePathBox.Text = "/sdcard/Download/AirLink/";
            remotePathBox.SetBounds(26, 140, PageW - 52 - 160, 42);
            upload.Controls.Add(remotePathBox);

            uploadBtn = MakeButton(L.T("上传到设备"), ButtonKind.Primary, PageW - 26 - 148, 140, 148, 42);
            upload.Controls.Add(uploadBtn);

            uploadStatusLabel = MakeLabel(L.T("等待选择文件"), Theme.FontSmall, Theme.TextMuted, 26, 194, PageW - 52, 20);
            uploadStatusLabel.AutoEllipsis = true;
            upload.Controls.Add(uploadStatusLabel);

            upload.Controls.Add(MakeLabel(L.T("支持任意文件类型；大文件上传可能需要几分钟。"), Theme.FontTiny, Theme.TextFaint, 26, 214, 760, 18));

            runBtn.Click += delegate { RunCommand(); };
            commandBox.Inner.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; RunCommand(); }
            };
            clearOutputBtn.Click += delegate { if (outputBox != null) outputBox.Clear(); };
            copyOutputBtn.Click += delegate { CopyCommandOutput(); };
            chooseFileBtn.Click += delegate { ChooseUploadFile(); };
            uploadBtn.Click += delegate { UploadSelectedFile(); };
            remotePathBox.TextChanged += delegate { UpdateActionAvailability(); };
        }

        private void BuildAppsPage()
        {
            CardPanel install = AddCard(pageApps, 0, 0, PageW, 190, true);
            install.Controls.Add(MakeLabel(L.T("安装 APK"), Theme.FontH2, Theme.Text, 26, 18, 260, 28));
            install.Controls.Add(MakeLabel(L.T("选择电脑上的 APK，通过 ADB 安装到当前连接的设备"), Theme.FontSmall, Theme.TextMuted, 26, 48, 620, 20));

            selectedApkLabel = MakeLabel(L.T("尚未选择 APK 文件"), Theme.FontSmall, Theme.TextMuted, 26, 78, PageW - 52 - 150, 24);
            selectedApkLabel.AutoEllipsis = true;
            install.Controls.Add(selectedApkLabel);

            chooseApkBtn = MakeButton(L.T("选择 APK"), ButtonKind.Secondary, PageW - 26 - 120, 74, 120, 36);
            install.Controls.Add(chooseApkBtn);

            installApkBtn = MakeButton(L.T("安装到设备"), ButtonKind.Primary, PageW - 26 - 148, 118, 148, 40);
            install.Controls.Add(installApkBtn);

            apkStatusLabel = MakeLabel(L.T("等待选择 APK 文件"), Theme.FontSmall, Theme.TextMuted, 26, 116, PageW - 52 - 170, 36);
            apkStatusLabel.AutoEllipsis = true;
            install.Controls.Add(apkStatusLabel);

            install.Controls.Add(MakeLabel(L.T("支持 .apk 文件；替换安装会保留应用数据，首次安装未知来源应用时请在设备上允许。"), Theme.FontTiny, Theme.TextFaint, 26, 160, PageW - 52, 18));

            CardPanel apps = AddCard(pageApps, 0, 206, PageW, 344, false);
            apps.Controls.Add(MakeLabel(L.T("设备应用"), Theme.FontH3, Theme.Text, 26, 16, 220, 24));
            apps.Controls.Add(MakeLabel(L.T("列出设备上已安装的应用，按名称显示，可直接打开或卸载"), Theme.FontSmall, Theme.TextMuted, 26, 42, 560, 18));

            refreshAppsBtn = MakeButton(L.T("刷新列表"), ButtonKind.Ghost, PageW - 26 - 86, 12, 86, 30);
            apps.Controls.Add(refreshAppsBtn);

            Label sysLabel = MakeLabel(L.T("含系统应用"), Theme.FontTiny, Theme.TextMuted, PageW - 26 - 46 - 110, 46, 104, 26);
            sysLabel.TextAlign = ContentAlignment.MiddleRight;
            apps.Controls.Add(sysLabel);

            systemAppsToggle = new ToggleSwitch();
            systemAppsToggle.SetBounds(PageW - 26 - 46, 46, 46, 26);
            apps.Controls.Add(systemAppsToggle);

            appFilterBox = new InputBox();
            appFilterBox.Placeholder = L.T("筛选应用名或包名，例如 MT / kodi");
            appFilterBox.SetBounds(26, 74, 250, 38);
            apps.Controls.Add(appFilterBox);

            appCountLabel = MakeLabel(L.T("尚未读取"), Theme.FontSmall, Theme.TextMuted, 292, 74, 300, 38);
            apps.Controls.Add(appCountLabel);

            appList = new ListView();
            appList.SetBounds(26, 120, PageW - 52, 140);
            appList.BackColor = Theme.Input;
            appList.ForeColor = Theme.Text;
            appList.BorderStyle = BorderStyle.None;
            appList.View = View.Details;
            appList.FullRowSelect = true;
            appList.HideSelection = false;
            appList.MultiSelect = false;
            appList.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            appList.GridLines = false;
            appList.OwnerDraw = true;
            appList.Font = Theme.FontMono;
            appList.Columns.Add(L.T("应用"), 300, HorizontalAlignment.Left);
            appList.Columns.Add(L.T("包名"), 330, HorizontalAlignment.Left);
            appList.Columns.Add(L.T("类型"), 100, HorizontalAlignment.Left);
            appList.DrawColumnHeader += DrawAppListHeader;
            appList.DrawItem += DrawAppListRow;
            appList.DrawSubItem += DrawAppListSubItem;
            appList.DoubleClick += delegate { OpenSelectedApp(); };
            apps.Controls.Add(appList);

            openAppBtn = MakeButton(L.T("打开选中"), ButtonKind.Secondary, 26, 268, 104, 34);
            clearCacheBtn = MakeButton(L.T("清缓存"), ButtonKind.Ghost, 138, 268, 104, 34);
            clearDataBtn = MakeButton(L.T("清数据"), ButtonKind.Ghost, 250, 268, 104, 34);
            forceStopBtn = MakeButton(L.T("强制停止"), ButtonKind.Ghost, 362, 268, 104, 34);
            exportApkBtn = MakeButton(L.T("导出 APK"), ButtonKind.Ghost, 474, 268, 104, 34);
            uninstallAppBtn = MakeButton(L.T("卸载选中"), ButtonKind.Danger, 586, 268, 104, 34);
            apps.Controls.Add(openAppBtn);
            apps.Controls.Add(clearCacheBtn);
            apps.Controls.Add(clearDataBtn);
            apps.Controls.Add(forceStopBtn);
            apps.Controls.Add(exportApkBtn);
            apps.Controls.Add(uninstallAppBtn);

            appsStatusLabel = MakeLabel(L.T("连接设备后刷新，或直接切换本页自动读取。"), Theme.FontTiny, Theme.TextFaint, 26, 306, PageW - 52, 20);
            appsStatusLabel.AutoEllipsis = true;
            apps.Controls.Add(appsStatusLabel);

            chooseApkBtn.Click += delegate { ChooseApkFile(); };
            installApkBtn.Click += delegate { InstallSelectedApk(); };
            refreshAppsBtn.Click += delegate { RefreshApps(""); };
            systemAppsToggle.CheckedChanged += delegate { RefreshApps(""); };
            appFilterBox.TextChanged += delegate { ApplyAppFilter(); };
            openAppBtn.Click += delegate { OpenSelectedApp(); };
            uninstallAppBtn.Click += delegate { UninstallSelectedApp(); };
            clearCacheBtn.Click += delegate { ClearSelectedAppCache(); };
            clearDataBtn.Click += delegate { ClearSelectedAppData(); };
            forceStopBtn.Click += delegate { ForceStopSelectedApp(); };
            exportApkBtn.Click += delegate { ExportSelectedApk(); };
            appList.SelectedIndexChanged += delegate { UpdateActionAvailability(); };
        }

        private InstalledApp SelectedAppOrNull()
        {
            if (appList == null || appList.SelectedItems.Count == 0) return null;
            return appList.SelectedItems[0].Tag as InstalledApp;
        }

        private void ClearSelectedAppCache()
        {
            if (!EnsureConnected()) return;
            InstalledApp entry = SelectedAppOrNull();
            if (entry == null)
            {
                SetStatus(L.T("先在列表里选中一个应用。"), StatusKind.Error);
                return;
            }
            string serial = currentSerial;
            string package = entry.Package;
            appsStatusLabel.Text = L.T("正在清理 ") + entry.Name + L.T(" 的缓存…");
            appsStatusLabel.ForeColor = Theme.Amber;
            RunTask(L.T("正在清理应用缓存…"), delegate
            {
                AppActionOutcome outcome = new AppActionOutcome();
                outcome.Label = entry.Name;
                AdbResult r = adb.ClearAppCache(serial, package);
                outcome.Raw = (r.All ?? "").Trim();
                Match m = Regex.Match(outcome.Raw, "freed_kb=(\\d+)");
                if (m.Success)
                {
                    long kb;
                    if (long.TryParse(m.Groups[1].Value, out kb)) outcome.FreedBytes = kb * 1024;
                }
                return outcome;
            }, delegate(object result)
            {
                AppActionOutcome outcome = (AppActionOutcome)result;
                string size = RemoteEntry.FormatSize(outcome.FreedBytes);
                appsStatusLabel.ForeColor = Theme.Green;
                appsStatusLabel.Text = outcome.FreedBytes > 0
                    ? L.T("已清理 ") + outcome.Label + L.T(" 的缓存，释放 ") + size
                    : outcome.Label + L.T(" 没有可清理的外部缓存（应用内部缓存需要 root）");
                SetStatus(outcome.FreedBytes > 0
                    ? L.T("已清理 ") + outcome.Label + L.T(" 缓存 · 释放 ") + size
                    : L.T("这个应用没有可清理的外部缓存"), StatusKind.Online);
            });
        }

        private void ClearSelectedAppData()
        {
            if (!EnsureConnected()) return;
            InstalledApp entry = SelectedAppOrNull();
            if (entry == null)
            {
                SetStatus(L.T("先在列表里选中一个应用。"), StatusKind.Error);
                return;
            }
            string message = L.T("将清除「") + entry.Name + L.T("」的全部应用数据（登录状态、设置、缓存都会没），") +
                             L.T("应用会被重置成刚安装的样子，且不可恢复。\n\n确定继续？");
            if (MessageBox.Show(this, message, L.T("清除应用数据"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            string serial = currentSerial;
            string package = entry.Package;
            appsStatusLabel.Text = L.T("正在清除 ") + entry.Name + L.T(" 的数据…");
            appsStatusLabel.ForeColor = Theme.Amber;
            RunTask(L.T("正在清除应用数据…"), delegate
            {
                AppActionOutcome outcome = new AppActionOutcome();
                outcome.Label = entry.Name;
                AdbResult r = adb.ClearAppData(serial, package);
                outcome.Ok = r.Ok && (r.Out ?? "").IndexOf("Success", StringComparison.OrdinalIgnoreCase) >= 0;
                outcome.Raw = (r.All ?? "").Trim();
                return outcome;
            }, delegate(object result)
            {
                AppActionOutcome outcome = (AppActionOutcome)result;
                appsStatusLabel.ForeColor = outcome.Ok ? Theme.Green : Theme.Red;
                appsStatusLabel.Text = outcome.Ok
                    ? L.T("已清除 ") + outcome.Label + L.T(" 的全部数据")
                    : L.T("清除失败 · ") + (outcome.Raw.Length > 0 ? outcome.Raw : L.T("设备拒绝了这次操作（系统应用通常不允许）"));
                SetStatus(outcome.Ok ? L.T("已清除 ") + outcome.Label + L.T(" 的数据") : L.T("清除数据失败"), outcome.Ok ? StatusKind.Online : StatusKind.Error);
            });
        }

        private void ForceStopSelectedApp()
        {
            if (!EnsureConnected()) return;
            InstalledApp entry = SelectedAppOrNull();
            if (entry == null)
            {
                SetStatus(L.T("先在列表里选中一个应用。"), StatusKind.Error);
                return;
            }
            string serial = currentSerial;
            string package = entry.Package;
            RunTask(L.T("正在停止应用…"), delegate
            {
                AppActionOutcome outcome = new AppActionOutcome();
                outcome.Label = entry.Name;
                AdbResult r = adb.ForceStopApp(serial, package);
                outcome.Ok = r.Ok;
                outcome.Raw = (r.All ?? "").Trim();
                return outcome;
            }, delegate(object result)
            {
                AppActionOutcome outcome = (AppActionOutcome)result;
                appsStatusLabel.ForeColor = outcome.Ok ? Theme.Green : Theme.Red;
                appsStatusLabel.Text = outcome.Ok
                    ? L.T("已强制停止 ") + outcome.Label
                    : L.T("停止失败 · ") + (outcome.Raw.Length > 0 ? outcome.Raw : L.T("未知错误"));
                SetStatus(outcome.Ok ? L.T("已强制停止 ") + outcome.Label : L.T("强制停止失败"),
                    outcome.Ok ? StatusKind.Online : StatusKind.Error);
            });
        }

        private void ExportSelectedApk()
        {
            if (!EnsureConnected()) return;
            InstalledApp entry = SelectedAppOrNull();
            if (entry == null)
            {
                SetStatus(L.T("先在列表里选中一个应用。"), StatusKind.Error);
                return;
            }
            string folder = ChooseFolder(L.T("选择导出 APK 的保存位置"));
            if (folder == null) return;
            string serial = currentSerial;
            string package = entry.Package;
            string label = entry.Name;
            appsStatusLabel.Text = L.T("正在读取 ") + label + L.T(" 的安装包路径…");
            appsStatusLabel.ForeColor = Theme.Amber;
            RunTask(L.T("正在导出 APK…"), delegate
            {
                AppActionOutcome outcome = new AppActionOutcome();
                outcome.Label = label;
                string remote = adb.GetApkPath(serial, package);
                if (remote.Length == 0)
                {
                    outcome.Error = L.T("读不到安装包路径（设备可能限制了 /data/app 访问）");
                    return outcome;
                }
                string safeName = Regex.Replace(label, "[\\\\/:*?\"<>|]", "_").Trim();
                if (safeName.Length == 0) safeName = package;
                string target = Path.Combine(folder, safeName + ".apk");
                int n = 1;
                while (File.Exists(target))
                {
                    target = Path.Combine(folder, safeName + " (" + n + ").apk");
                    n++;
                }
                AdbResult r = adb.PullSingle(serial, remote, target);
                outcome.Ok = r.Ok && File.Exists(target);
                outcome.TargetPath = target;
                outcome.Raw = (r.All ?? "").Trim();
                if (!outcome.Ok && outcome.Raw.Length == 0) outcome.Error = L.T("拉取失败，设备拒绝读取该安装包");
                return outcome;
            }, delegate(object result)
            {
                AppActionOutcome outcome = (AppActionOutcome)result;
                if (outcome.Ok)
                {
                    long size = 0;
                    try { size = new FileInfo(outcome.TargetPath).Length; } catch (Exception) { }
                    appsStatusLabel.ForeColor = Theme.Green;
                    appsStatusLabel.Text = L.T("已导出 ") + Path.GetFileName(outcome.TargetPath) + " · " + RemoteEntry.FormatSize(size);
                    SetStatus(L.T("APK 已导出到 ") + outcome.TargetPath, StatusKind.Online);
                    try { Process.Start("explorer.exe", "/select,\"" + outcome.TargetPath + "\""); } catch (Exception) { }
                }
                else
                {
                    appsStatusLabel.ForeColor = Theme.Red;
                    appsStatusLabel.Text = L.T("导出失败 · ") + (outcome.Error.Length > 0 ? outcome.Error : outcome.Raw);
                    SetStatus(L.T("导出 APK 失败：") + (outcome.Error.Length > 0 ? outcome.Error : outcome.Raw), StatusKind.Error);
                }
            });
        }

        private void DrawAppListHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(Theme.CardTop))
            {
                e.Graphics.FillRectangle(b, e.Bounds);
            }
            using (Pen p = new Pen(Theme.BorderSoft, 1F))
            {
                e.Graphics.DrawLine(p, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
            }
            TextRenderer.DrawText(e.Graphics, e.Header.Text, Theme.UiFont(8F, FontStyle.Bold),
                new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height),
                Theme.TextMuted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void DrawAppListRow(object sender, DrawListViewItemEventArgs e)
        {
            e.DrawDefault = false;
            Color bg = e.Item.Selected ? Color.FromArgb(32, 47, 70) : Theme.Input;
            using (SolidBrush b = new SolidBrush(bg))
            {
                e.Graphics.FillRectangle(b, e.Bounds);
            }
        }

        private void DrawAppListSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            Color bg = e.Item.Selected ? Color.FromArgb(32, 47, 70) : Theme.Input;
            using (SolidBrush b = new SolidBrush(bg))
            {
                e.Graphics.FillRectangle(b, e.Bounds);
            }
            Color color = e.ColumnIndex == 1 ? Theme.TextMuted : Theme.Text;
            if (e.Item.Tag is InstalledApp && ((InstalledApp)e.Item.Tag).System) color = Theme.TextMuted;
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, appList.Font,
                new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height),
                color, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void ChooseApkFile()
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = L.T("选择要安装的 APK");
                dlg.Filter = L.T("Android 安装包 (*.apk)|*.apk|所有文件 (*.*)|*.*");
                dlg.CheckFileExists = true;
                dlg.Multiselect = false;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                selectedApkPath = dlg.FileName;
                selectedApkLabel.Text = Path.GetFileName(selectedApkPath) + "  ·  " + FormatSize(new FileInfo(selectedApkPath).Length);
                apkStatusLabel.Text = selectedApkPath;
                apkStatusLabel.ForeColor = Theme.TextMuted;
                UpdateActionAvailability();
            }
        }

        private void InstallSelectedApk()
        {
            if (!EnsureConnected()) return;
            if (selectedApkPath.Length == 0 || !File.Exists(selectedApkPath))
            {
                SetStatus(L.T("请先选择一个 APK 文件。"), StatusKind.Error);
                return;
            }
            if (!selectedApkPath.EndsWith(".apk", StringComparison.OrdinalIgnoreCase))
            {
                SetStatus(L.T("只支持安装 .apk 文件。"), StatusKind.Error);
                return;
            }
            string path = selectedApkPath;
            string name = Path.GetFileName(path);
            string serial = currentSerial;
            apkStatusLabel.Text = L.T("正在安装 ") + name + "…";
            apkStatusLabel.ForeColor = Theme.Amber;
            RunTask(L.T("正在安装 ") + name + "…", delegate
            {
                return adb.InstallApk(serial, path);
            }, delegate(object result)
            {
                AdbResult r = (AdbResult)result;
                string detail = FirstLine((r.All ?? "").Trim());
                if (r.Ok && (r.All ?? "").IndexOf("Success", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    apkStatusLabel.Text = L.T("已安装 · ") + name;
                    apkStatusLabel.ForeColor = Theme.Green;
                    SetStatus(L.T("安装完成 · ") + name, StatusKind.Online);
                    RefreshApps(L.T("安装完成，应用列表已刷新。"));
                }
                else
                {
                    apkStatusLabel.Text = L.T("安装失败：") + (string.IsNullOrEmpty(detail) ? L.T("未知错误") : detail);
                    apkStatusLabel.ForeColor = Theme.Red;
                    SetStatus(L.T("安装失败：") + (string.IsNullOrEmpty(detail) ? L.T("未知错误") : detail), StatusKind.Error);
                }
            });
        }

        private void RefreshApps(string finalMessage)
        {
            if (!EnsureConnected()) return;
            string serial = currentSerial;
            bool includeSystem = systemAppsToggle != null && systemAppsToggle.Checked;
            RunTask(L.T("正在读取设备应用列表…"), delegate
            {
                AdbResult thirdResult = adb.ListPackages(serial, true);
                if (!thirdResult.Ok)
                {
                    throw new Exception(FirstLine((thirdResult.All ?? "").Trim()));
                }
                List<string> third = ParsePackages(thirdResult.Out);
                List<string> all = third;
                if (includeSystem)
                {
                    AdbResult allResult = adb.ListPackages(serial, false);
                    if (!allResult.Ok)
                    {
                        throw new Exception(FirstLine((allResult.All ?? "").Trim()));
                    }
                    all = ParsePackages(allResult.Out);
                }
                HashSet<string> thirdSet = new HashSet<string>(third, StringComparer.OrdinalIgnoreCase);
                List<InstalledApp> result = new List<InstalledApp>();
                for (int i = 0; i < all.Count; i++)
                {
                    InstalledApp app = new InstalledApp();
                    app.Package = all[i];
                    app.Name = AppNames.Get(app.Package);
                    app.System = !thirdSet.Contains(all[i]);
                    result.Add(app);
                }
                result.Sort(delegate(InstalledApp a, InstalledApp b)
                {
                    int byName = string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase);
                    if (byName != 0) return byName;
                    return string.Compare(a.Package, b.Package, StringComparison.OrdinalIgnoreCase);
                });
                return result;
            }, delegate(object result)
            {
                List<InstalledApp> list = result as List<InstalledApp>;
                FillAppList(list ?? new List<InstalledApp>());
                FillStoreList();
                if (!string.IsNullOrEmpty(finalMessage))
                {
                    SetStatus(finalMessage, StatusKind.Online);
                }
                else
                {
                    SetStatus(L.T("已读取 ") + installedApps.Count + L.T(" 个应用。"), StatusKind.Online);
                }
            });
        }

        private static List<string> ParsePackages(string output)
        {
            List<string> list = new List<string>();
            string[] lines = (output ?? "").Replace("\r", "").Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (!line.StartsWith("package:")) continue;
                string pkg = line.Substring(8).Trim();
                if (pkg.Length > 0) list.Add(pkg);
            }
            return list;
        }

        private void FillAppList(List<InstalledApp> apps)
        {
            installedApps.Clear();
            installedApps.AddRange(apps);
            appCountLabel.Text = L.T("共 ") + installedApps.Count + L.T(" 个") + (systemAppsToggle.Checked ? L.T("应用（含系统）") : L.T("第三方应用"));
            appsStatusLabel.Text = installedApps.Count == 0 ? L.T("没有读到应用；刷新试试。") : L.T("点选应用后可打开或卸载；卸载不可恢复。");
            appsStatusLabel.ForeColor = Theme.TextFaint;
            ApplyAppFilter();
        }

        private void ApplyAppFilter()
        {
            if (appList == null) return;
            string filter = appFilterBox == null ? "" : appFilterBox.Text.Trim();
            string selected = appList.SelectedItems.Count > 0 ? Convert.ToString(appList.SelectedItems[0].Tag is InstalledApp ? ((InstalledApp)appList.SelectedItems[0].Tag).Package : "") : "";
            appList.BeginUpdate();
            appList.Items.Clear();
            for (int i = 0; i < installedApps.Count; i++)
            {
                InstalledApp app = installedApps[i];
                if (filter.Length > 0 &&
                    app.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0 &&
                    app.Package.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                ListViewItem item = new ListViewItem(app.Name);
                item.SubItems.Add(app.Package);
                item.SubItems.Add(app.System ? L.T("系统") : L.T("第三方"));
                item.Tag = app;
                appList.Items.Add(item);
                if (selected.Length > 0 && app.Package == selected) item.Selected = true;
            }
            appList.EndUpdate();
            UpdateActionAvailability();
        }

        private void OpenSelectedApp()
        {
            if (!EnsureConnected()) return;
            if (appList == null || appList.SelectedItems.Count == 0)
            {
                SetStatus(L.T("请先在列表里选择一个应用。"), StatusKind.Error);
                return;
            }
            InstalledApp app = appList.SelectedItems[0].Tag as InstalledApp;
            if (app == null) return;
            string serial = currentSerial;
            RunTask(L.T("正在打开 ") + app.Name + "…", delegate
            {
                return adb.LaunchPackage(serial, app.Package);
            }, delegate(object result)
            {
                AdbResult r = (AdbResult)result;
                if (r.Ok) SetStatus(L.T("已打开 · ") + app.Name, StatusKind.Online);
                else SetStatus(L.T("打开失败：") + FirstLine((r.All ?? "").Trim()), StatusKind.Error);
            });
        }

        private void UninstallSelectedApp()
        {
            if (!EnsureConnected()) return;
            if (appList == null || appList.SelectedItems.Count == 0)
            {
                SetStatus(L.T("请先在列表里选择一个应用。"), StatusKind.Error);
                return;
            }
            InstalledApp app = appList.SelectedItems[0].Tag as InstalledApp;
            if (app == null) return;
            if (app.System)
            {
                SetStatus(L.T("系统应用通常不能卸载，请取消“含系统应用”后再选择第三方应用。"), StatusKind.Error);
                return;
            }
            if (MessageBox.Show(this, L.T("确定从设备卸载 ") + app.Name + "？\n" + app.Package + L.T("\n\n应用数据也会被删除，无法撤销。"), L.T("卸载应用"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            string serial = currentSerial;
            RunTask(L.T("正在卸载 ") + app.Name + "…", delegate
            {
                return adb.UninstallPackage(serial, app.Package);
            }, delegate(object result)
            {
                AdbResult r = (AdbResult)result;
                if (r.Ok && (r.All ?? "").IndexOf("Success", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    SetStatus(L.T("已卸载 · ") + app.Name, StatusKind.Online);
                    RefreshApps("");
                }
                else
                {
                    SetStatus(L.T("卸载失败：") + FirstLine((r.All ?? "").Trim()), StatusKind.Error);
                }
            });
        }

        private void BuildStorePage()
        {
            CardPanel store = AddCard(pageStore, 0, 0, PageW, 190, true);
            store.Controls.Add(MakeLabel(L.T("应用市场"), Theme.FontH2, Theme.Text, 26, 18, 260, 28));
            store.Controls.Add(MakeLabel(L.T("选中应用后一键下载官方安装包并安装到设备，全程自动"), Theme.FontSmall, Theme.TextMuted, 26, 48, 640, 20));

            Label tips = MakeLabel(L.T("安装包只从 F-Droid 官方源或项目 GitHub Releases 获取，不经过第三方下载站。"),
                Theme.FontTiny, Theme.TextFaint, 26, 74, PageW - 52, 18);
            store.Controls.Add(tips);

            Label arch = MakeLabel("", Theme.FontTiny, Theme.TextFaint, 26, 96, PageW - 52, 18);
            arch.Name = "storeArchLabel";
            store.Controls.Add(arch);

            storeStatusLabel = MakeLabel(L.T("等待选择应用"), Theme.FontSmall, Theme.TextMuted, 26, 122, PageW - 52 - 330, 36);
            storeStatusLabel.AutoEllipsis = true;
            store.Controls.Add(storeStatusLabel);

            storeInstallBtn = MakeButton(L.T("下载并安装"), ButtonKind.Primary, PageW - 26 - 200, 120, 128, 40);
            storeHomeBtn = MakeButton(L.T("官网"), ButtonKind.Ghost, PageW - 26 - 64, 120, 64, 40);
            store.Controls.Add(storeInstallBtn);
            store.Controls.Add(storeHomeBtn);

            CardPanel listCard = AddCard(pageStore, 0, 206, PageW, 344, false);
            listCard.Controls.Add(MakeLabel(L.T("可安装的应用"), Theme.FontH3, Theme.Text, 26, 16, 240, 24));
            listCard.Controls.Add(MakeLabel(L.T("双击一行等同于「下载并安装」"), Theme.FontSmall, Theme.TextMuted, 26, 42, 520, 18));

            FlatButton refresh = MakeButton(L.T("刷新详情"), ButtonKind.Ghost, PageW - 26 - 86, 12, 86, 30);
            listCard.Controls.Add(refresh);

            storeList = new ListView();
            storeList.SetBounds(26, 74, PageW - 52, 218);
            storeList.BackColor = Theme.Input;
            storeList.ForeColor = Theme.Text;
            storeList.BorderStyle = BorderStyle.None;
            storeList.View = View.Details;
            storeList.FullRowSelect = true;
            storeList.HideSelection = false;
            storeList.MultiSelect = false;
            storeList.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            storeList.OwnerDraw = true;
            storeList.Font = Theme.UiFont(9F, FontStyle.Regular);
            storeList.Columns.Add(L.T("应用"), 190, HorizontalAlignment.Left);
            storeList.Columns.Add(L.T("说明"), 330, HorizontalAlignment.Left);
            storeList.Columns.Add(L.T("来源"), 130, HorizontalAlignment.Left);
            storeList.Columns.Add(L.T("状态"), 76, HorizontalAlignment.Left);
            storeList.DrawColumnHeader += DrawAppListHeader;
            storeList.DrawItem += DrawStoreRow;
            storeList.DrawSubItem += DrawStoreSubItem;
            storeList.DoubleClick += delegate { InstallFromStore(); };
            storeList.SelectedIndexChanged += delegate { UpdateActionAvailability(); };
            listCard.Controls.Add(storeList);

            storeTipLabel = MakeLabel(L.T("提示：部分应用首次启动需要遥控器操作；安装完成后会自动尝试打开。"),
                Theme.FontTiny, Theme.TextFaint, 26, 302, PageW - 52, 32);
            storeTipLabel.AutoEllipsis = true;
            listCard.Controls.Add(storeTipLabel);

            FillStoreList();
            refresh.Click += delegate { FillStoreList(); };
            storeInstallBtn.Click += delegate { InstallFromStore(); };
            storeHomeBtn.Click += delegate { OpenStoreHome(); };
        }

        private void DrawStoreRow(object sender, DrawListViewItemEventArgs e)
        {
            e.DrawDefault = false;
            Color bg = e.Item.Selected ? Color.FromArgb(32, 47, 70) : Theme.Input;
            using (SolidBrush b = new SolidBrush(bg))
            {
                e.Graphics.FillRectangle(b, e.Bounds);
            }
        }

        private void DrawStoreSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            Color bg = e.Item.Selected ? Color.FromArgb(32, 47, 70) : Theme.Input;
            using (SolidBrush b = new SolidBrush(bg))
            {
                e.Graphics.FillRectangle(b, e.Bounds);
            }
            Color color = e.ColumnIndex == 0 ? Theme.Text : Theme.TextMuted;
            if (e.ColumnIndex == 3)
            {
                string status = e.SubItem.Text;
                color = status == "已安装" ? Theme.Green : Theme.TextFaint;
            }
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, e.ColumnIndex == 0 ? storeList.Font : storeList.Font,
                new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height),
                color, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void FillStoreList()
        {
            if (storeList == null) return;
            string selected = storeList.SelectedItems.Count > 0 ? Convert.ToString(((StoreApp)storeList.SelectedItems[0].Tag).Name) : "";
            HashSet<string> installed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < installedApps.Count; i++) installed.Add(installedApps[i].Package);

            storeList.BeginUpdate();
            storeList.Items.Clear();
            for (int i = 0; i < storeApps.Count; i++)
            {
                StoreApp app = storeApps[i];
                ListViewItem item = new ListViewItem(app.Name);
                item.SubItems.Add(app.Description);
                item.SubItems.Add(app.SourceLabel);
                item.SubItems.Add(app.Package.Length > 0 && installed.Contains(app.Package) ? L.T("已安装") : L.T("未安装"));
                item.Tag = app;
                storeList.Items.Add(item);
                if (selected.Length > 0 && app.Name == selected) item.Selected = true;
            }
            storeList.EndUpdate();

            Label arch = FindByName(pageStore, "storeArchLabel") as Label;
            if (arch != null)
            {
                string abi = currentInfo != null ? currentInfo.Abi : "";
                arch.Text = abi.Length > 0
                    ? L.T("设备架构：") + abi + L.T("  ·  会自动挑选匹配的安装包")
                    : L.T("设备架构未知时会选择通用安装包");
            }
            UpdateActionAvailability();
        }

        private static Control FindByName(Control root, string name)
        {
            if (root == null) return null;
            if (root.Name == name) return root;
            for (int i = 0; i < root.Controls.Count; i++)
            {
                Control found = FindByName(root.Controls[i], name);
                if (found != null) return found;
            }
            return null;
        }

        private StoreApp SelectedStoreApp()
        {
            if (storeList == null || storeList.SelectedItems.Count == 0) return null;
            return storeList.SelectedItems[0].Tag as StoreApp;
        }

        private void OpenStoreHome()
        {
            StoreApp app = SelectedStoreApp();
            if (app == null)
            {
                SetStatus(L.T("请先在列表里选择一个应用。"), StatusKind.Error);
                return;
            }
            string url = app.Source == StoreSource.Github
                ? "https://github.com/" + app.Repo + "/releases/latest"
                : "https://f-droid.org/packages/" + app.Package + "/";
            try
            {
                Process.Start(url);
                SetStatus(L.T("已在浏览器打开 ") + app.Name + L.T(" 的官方页面。"), StatusKind.Idle);
            }
            catch (Exception ex)
            {
                SetStatus(L.T("打开浏览器失败：") + ex.Message, StatusKind.Error);
            }
        }

        private void InstallFromStore()
        {
            if (!EnsureConnected()) return;
            StoreApp app = SelectedStoreApp();
            if (app == null)
            {
                SetStatus(L.T("请先在列表里选择一个应用。"), StatusKind.Error);
                return;
            }

            string serial = currentSerial;
            string abi = currentInfo != null ? currentInfo.Abi : "";
            storeStatusLabel.Text = L.T("正在解析 ") + app.Name + L.T(" 的官方下载地址…");
            storeStatusLabel.ForeColor = Theme.Amber;

            RunTask(L.T("正在获取 ") + app.Name + L.T(" 的安装包…"), delegate
            {
                StoreOutcome outcome = new StoreOutcome();
                outcome.App = app;

                string version = "";
                string error = "";
                string url = AppStore.Resolve(app, abi, out version, out error);
                if (string.IsNullOrEmpty(url))
                {
                    outcome.Message = string.IsNullOrEmpty(error) ? L.T("没有找到可下载的安装包") : error;
                    return outcome;
                }

                string fileName = AppStore.FileNameFromUrl(url);
                string local = AppStore.CachePath(app, fileName);
                outcome.LocalPath = local;
                outcome.Version = version;

                if (!File.Exists(local) || new FileInfo(local).Length < 4096)
                {
                    Post(delegate
                    {
                        storeStatusLabel.Text = L.T("正在下载 ") + app.Name + (version.Length > 0 ? " " + version : "") + "…";
                        storeStatusLabel.ForeColor = Theme.Amber;
                    });
                    bool ok = AppStore.Download(url, local, delegate(int percent)
                    {
                        Post(delegate
                        {
                            storeStatusLabel.Text = L.T("正在下载 ") + app.Name + " · " + percent + "%";
                            storeStatusLabel.ForeColor = Theme.Amber;
                        });
                    }, out error);
                    if (!ok)
                    {
                        outcome.Message = string.IsNullOrEmpty(error) ? L.T("下载失败") : error;
                        return outcome;
                    }
                }

                Post(delegate
                {
                    storeStatusLabel.Text = L.T("正在安装 ") + app.Name + "…";
                    storeStatusLabel.ForeColor = Theme.Amber;
                });

                HashSet<string> before = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                AdbResult listBefore = adb.ListPackages(serial, true);
                List<string> beforeList = ParsePackages(listBefore.Out);
                for (int i = 0; i < beforeList.Count; i++) before.Add(beforeList[i]);

                AdbResult install = adb.InstallApk(serial, local);
                outcome.InstallOutput = (install.All ?? "").Trim();
                outcome.Installed = install.Ok &&
                    outcome.InstallOutput.IndexOf("Success", StringComparison.OrdinalIgnoreCase) >= 0;
                if (!outcome.Installed)
                {
                    if (outcome.InstallOutput.IndexOf("INSTALL_FAILED_VERSION_DOWNGRADE", StringComparison.OrdinalIgnoreCase) >= 0)
                        outcome.Message = L.T("设备上已装更高版本，未覆盖安装");
                    else if (outcome.InstallOutput.IndexOf("INSTALL_FAILED_UPDATE_INCOMPATIBLE", StringComparison.OrdinalIgnoreCase) >= 0)
                        outcome.Message = L.T("签名不一致，需要先卸载设备上的旧版本");
                    else
                        outcome.Message = FirstLine(outcome.InstallOutput);
                    return outcome;
                }

                AdbResult listAfter = adb.ListPackages(serial, true);
                List<string> afterList = ParsePackages(listAfter.Out);
                for (int i = 0; i < afterList.Count; i++)
                {
                    if (!before.Contains(afterList[i]))
                    {
                        outcome.Package = afterList[i];
                        break;
                    }
                }
                if (outcome.Package.Length == 0 && app.Package.Length > 0) outcome.Package = app.Package;
                return outcome;
            }, delegate(object result)
            {
                StoreOutcome outcome = (StoreOutcome)result;
                if (!outcome.Installed)
                {
                    storeStatusLabel.Text = L.T("未安装 · ") + (string.IsNullOrEmpty(outcome.Message) ? L.T("未知原因") : outcome.Message);
                    storeStatusLabel.ForeColor = Theme.Red;
                    SetStatus(L.T("安装失败 · ") + outcome.App.Name + "：" + outcome.Message, StatusKind.Error);
                    return;
                }
                storeStatusLabel.Text = L.T("已安装 · ") + outcome.App.Name + (outcome.Version.Length > 0 ? " " + outcome.Version : "");
                storeStatusLabel.ForeColor = Theme.Green;
                SetStatus(L.T("已安装 · ") + outcome.App.Name, StatusKind.Online);
                if (outcome.Package.Length > 0)
                {
                    outcome.App.Package = outcome.Package;
                    LaunchAfterStore(outcome.Package, outcome.App.Name);
                }
                RefreshApps("");
                FillStoreList();
            });
        }

        private void LaunchAfterStore(string package, string appName)
        {
            string serial = currentSerial;
            ThreadPool.QueueUserWorkItem(delegate
            {
                try { adb.LaunchPackage(serial, package); }
                catch { }
                Post(delegate
                {
                    if (storeTipLabel != null)
                    {
                        storeTipLabel.Text = L.T("已安装 ") + appName + L.T("，并已在设备上打开；如果没反应，用遥控器在主屏找到它。");
                        storeTipLabel.ForeColor = Theme.Green;
                    }
                });
            });
        }

        private void BuildCleanPage()
        {
            CardPanel head = AddCard(pageClean, 0, 0, PageW, 168, true);
            head.Controls.Add(MakeLabel(L.T("清理无用文件"), Theme.FontH2, Theme.Text, 26, 14, 300, 28));
            head.Controls.Add(MakeLabel(L.T("扫描设备上的缓存、缩略图、临时文件和安装包残留，勾选后一键删除"),
                Theme.FontSmall, Theme.TextMuted, 26, 44, 700, 18));

            cleanScanBtn = MakeButton(L.T("开始扫描"), ButtonKind.Primary, 26, 72, 110, 36);
            cleanAllBtn = MakeButton(L.T("全选"), ButtonKind.Ghost, 144, 72, 72, 36);
            cleanNoneBtn = MakeButton(L.T("全不选"), ButtonKind.Ghost, 224, 72, 80, 36);
            cleanSafeBtn = MakeButton(L.T("只选安全项"), ButtonKind.Ghost, 312, 72, 104, 36);
            cleanRunBtn = MakeButton(L.T("清理选中"), ButtonKind.Danger, PageW - 26 - 120, 72, 120, 36);
            head.Controls.Add(cleanScanBtn);
            head.Controls.Add(cleanAllBtn);
            head.Controls.Add(cleanNoneBtn);
            head.Controls.Add(cleanSafeBtn);
            head.Controls.Add(cleanRunBtn);

            cleanCountLabel = MakeLabel(L.T("还没扫描，点「开始扫描」看看设备上有多少垃圾"),
                Theme.FontSmall, Theme.TextMuted, 26, 122, 430, 28);
            cleanCountLabel.AutoEllipsis = true;
            head.Controls.Add(cleanCountLabel);

            cleanTotalLabel = MakeLabel("", Theme.FontSmall, Theme.TextMuted, PageW - 26 - 330, 122, 330, 28);
            cleanTotalLabel.TextAlign = ContentAlignment.MiddleRight;
            head.Controls.Add(cleanTotalLabel);

            CardPanel listCard = AddCard(pageClean, 0, 184, PageW, 366, false);

            cleanList = new ListView();
            cleanList.SetBounds(26, 14, PageW - 52, 270);
            cleanList.BackColor = Theme.Input;
            cleanList.ForeColor = Theme.Text;
            cleanList.BorderStyle = BorderStyle.None;
            cleanList.View = View.Details;
            cleanList.FullRowSelect = true;
            cleanList.HideSelection = false;
            cleanList.MultiSelect = true;
            cleanList.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            cleanList.GridLines = false;
            cleanList.OwnerDraw = true;
            cleanList.Font = Theme.UiFont(9F, FontStyle.Regular);
            cleanList.Columns.Add(L.T("清理"), 56, HorizontalAlignment.Left);
            cleanList.Columns.Add(L.T("名称"), 240, HorizontalAlignment.Left);
            cleanList.Columns.Add(L.T("类型"), 88, HorizontalAlignment.Left);
            cleanList.Columns.Add(L.T("大小"), 88, HorizontalAlignment.Left);
            cleanList.Columns.Add(L.T("位置"), 316, HorizontalAlignment.Left);
            cleanList.DrawColumnHeader += DrawAppListHeader;
            cleanList.DrawItem += DrawCleanRow;
            cleanList.DrawSubItem += DrawCleanSubItem;
            cleanList.MouseDown += CleanListMouseDown;
            cleanList.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Space)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    ToggleSelectedJunk();
                }
            };
            cleanList.SelectedIndexChanged += delegate { UpdateActionAvailability(); };
            listCard.Controls.Add(cleanList);

            cleanStatusLabel = MakeLabel(L.T("缓存和临时文件可以直接删；安装包列表默认不勾选，确认不需要再勾。"),
                Theme.FontTiny, Theme.TextFaint, 26, 292, PageW - 52, 20);
            cleanStatusLabel.AutoEllipsis = true;
            listCard.Controls.Add(cleanStatusLabel);

            cleanOpenBtn = MakeButton(L.T("打开所在目录"), ButtonKind.Secondary, 26, 318, 120, 34);
            listCard.Controls.Add(cleanOpenBtn);

            Label tip = MakeLabel(L.T("删除会直接执行 rm -rf，不进回收站；删除后会自动重新扫描。"),
                Theme.FontTiny, Theme.TextFaint, 158, 318, PageW - 26 - 158, 34);
            tip.AutoEllipsis = true;
            listCard.Controls.Add(tip);

            cleanScanBtn.Click += delegate { ScanJunkFiles(); };
            cleanAllBtn.Click += delegate { SetAllJunkSelected(true); };
            cleanNoneBtn.Click += delegate { SetAllJunkSelected(false); };
            cleanSafeBtn.Click += delegate { SelectSafeJunkOnly(); };
            cleanRunBtn.Click += delegate { CleanSelectedJunk(); };
            cleanOpenBtn.Click += delegate { OpenJunkLocation(); };
        }

        private void DrawCleanRow(object sender, DrawListViewItemEventArgs e)
        {
            e.DrawDefault = false;
            Color bg = e.Item.Selected ? Color.FromArgb(32, 47, 70) : Theme.Input;
            using (SolidBrush b = new SolidBrush(bg))
            {
                e.Graphics.FillRectangle(b, e.Bounds);
            }
        }

        private void DrawCleanSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            Color bg = e.Item.Selected ? Color.FromArgb(32, 47, 70) : Theme.Input;
            using (SolidBrush b = new SolidBrush(bg))
            {
                e.Graphics.FillRectangle(b, e.Bounds);
            }
            JunkEntry entry = e.Item.Tag as JunkEntry;
            if (e.ColumnIndex == 0)
            {
                DrawCheckGlyph(e.Graphics, e.Bounds, entry != null && entry.Selected);
                return;
            }
            Color color = Theme.Text;
            if (e.ColumnIndex == 1) color = Theme.Text;
            else if (e.ColumnIndex == 2) color = entry != null && entry.Safe ? Theme.TextMuted : Theme.Amber;
            else color = Theme.TextMuted;
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, cleanList.Font,
                new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height),
                color, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void DrawCheckGlyph(Graphics g, Rectangle bounds, bool on)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF box = new RectangleF(bounds.X + 20, bounds.Y + (bounds.Height - 16) / 2F, 16, 16);
            using (GraphicsPath path = Theme.RoundedRect(box, 4F))
            {
                using (SolidBrush b = new SolidBrush(on ? Theme.Accent : Color.FromArgb(21, 28, 41)))
                {
                    g.FillPath(b, path);
                }
                using (Pen p = new Pen(on ? Theme.Accent : Color.FromArgb(64, 78, 104), 1F))
                {
                    g.DrawPath(p, path);
                }
            }
            if (on)
            {
                using (Pen p = new Pen(Color.FromArgb(14, 20, 32), 1.9F))
                {
                    p.StartCap = LineCap.Round;
                    p.EndCap = LineCap.Round;
                    g.DrawLine(p, box.X + 4F, box.Y + 8.2F, box.X + 7F, box.Y + 11.2F);
                    g.DrawLine(p, box.X + 7F, box.Y + 11.2F, box.X + 12.2F, box.Y + 4.8F);
                }
            }
        }

        private void CleanListMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ListViewHitTestInfo hit = cleanList.HitTest(e.X, e.Y);
            if (hit.Item == null || hit.SubItem == null) return;
            if (hit.Item.SubItems.IndexOf(hit.SubItem) != 0) return;
            JunkEntry entry = hit.Item.Tag as JunkEntry;
            if (entry == null) return;
            entry.Selected = !entry.Selected;
            hit.Item.Selected = true;
            cleanList.Invalidate();
            UpdateCleanSummary();
            UpdateActionAvailability();
        }

        private void ScanJunkFiles()
        {
            if (!EnsureConnected()) return;
            string serial = currentSerial;
            cleanStatusLabel.Text = L.T("正在扫描缓存、临时文件和残留安装包…");
            cleanStatusLabel.ForeColor = Theme.Amber;
            RunTask(L.T("正在扫描无用文件…"), delegate
            {
                JunkScanOutcome outcome = new JunkScanOutcome();
                AdbResult r = adb.ScanJunk(serial);
                outcome.Raw = r.All ?? "";
                outcome.Entries = JunkListing.Parse(r.All);
                return outcome;
            }, delegate(object result)
            {
                JunkScanOutcome outcome = (JunkScanOutcome)result;
                junkEntries.Clear();
                junkEntries.AddRange(outcome.Entries);
                junkScanned = true;
                FillJunkList();
                cleanStatusLabel.Text = junkEntries.Count == 0
                    ? L.T("没找到可以清理的缓存或临时文件，设备挺干净。")
                    : L.T("缓存和临时文件可以直接删；安装包列表默认不勾选，确认不需要再勾。");
                cleanStatusLabel.ForeColor = junkEntries.Count == 0 ? Theme.Green : Theme.TextFaint;
                SetStatus(junkEntries.Count == 0
                    ? L.T("扫描完成，没有可清理的文件。")
                    : L.T("扫描完成 · 找到 ") + junkEntries.Count + L.T(" 项可清理，共 ") +
                      RemoteEntry.FormatSize(TotalJunkSize()) + L.T("（已默认勾选安全项）"), StatusKind.Online);
                UpdateActionAvailability();
            });
        }

        private void FillJunkList()
        {
            cleanList.BeginUpdate();
            cleanList.Items.Clear();
            for (int i = 0; i < junkEntries.Count; i++)
            {
                JunkEntry entry = junkEntries[i];
                ListViewItem item = new ListViewItem("");
                item.SubItems.Add(entry.Name);
                item.SubItems.Add(entry.Category);
                item.SubItems.Add(entry.SizeText);
                item.SubItems.Add(entry.Location);
                item.Tag = entry;
                cleanList.Items.Add(item);
            }
            cleanList.EndUpdate();
            UpdateCleanSummary();
        }

        private long TotalJunkSize()
        {
            long total = 0;
            for (int i = 0; i < junkEntries.Count; i++) total += junkEntries[i].Size;
            return total;
        }

        private int CountSelectedJunk()
        {
            int count = 0;
            for (int i = 0; i < junkEntries.Count; i++) if (junkEntries[i].Selected) count++;
            return count;
        }

        private long SelectedJunkSize()
        {
            long total = 0;
            for (int i = 0; i < junkEntries.Count; i++) if (junkEntries[i].Selected) total += junkEntries[i].Size;
            return total;
        }

        private void UpdateCleanSummary()
        {
            if (cleanCountLabel == null) return;
            if (junkEntries.Count == 0)
            {
                cleanCountLabel.Text = junkScanned
                    ? L.T("没有可清理的项目")
                    : L.T("还没扫描，点「开始扫描」看看设备上有多少垃圾");
                cleanTotalLabel.Text = "";
                return;
            }
            int selected = CountSelectedJunk();
            cleanCountLabel.Text = L.T("共 ") + junkEntries.Count + L.T(" 项，已勾选 ") + selected + L.T(" 项");
            cleanTotalLabel.Text = L.T("选中 ") + RemoteEntry.FormatSize(SelectedJunkSize()) +
                                   L.T(" · 可清理共 ") + RemoteEntry.FormatSize(TotalJunkSize());
        }

        private void SetAllJunkSelected(bool value)
        {
            for (int i = 0; i < junkEntries.Count; i++) junkEntries[i].Selected = value;
            cleanList.Invalidate();
            UpdateCleanSummary();
            UpdateActionAvailability();
        }

        private void SelectSafeJunkOnly()
        {
            for (int i = 0; i < junkEntries.Count; i++) junkEntries[i].Selected = junkEntries[i].Safe;
            cleanList.Invalidate();
            UpdateCleanSummary();
            UpdateActionAvailability();
        }

        private void ToggleSelectedJunk()
        {
            if (cleanList.SelectedItems.Count == 0) return;
            bool target = false;
            for (int i = 0; i < cleanList.SelectedItems.Count; i++)
            {
                JunkEntry entry = cleanList.SelectedItems[i].Tag as JunkEntry;
                if (entry == null) continue;
                target = !entry.Selected;
                break;
            }
            for (int i = 0; i < cleanList.SelectedItems.Count; i++)
            {
                JunkEntry entry = cleanList.SelectedItems[i].Tag as JunkEntry;
                if (entry != null) entry.Selected = target;
            }
            cleanList.Invalidate();
            UpdateCleanSummary();
            UpdateActionAvailability();
        }

        private void CleanSelectedJunk()
        {
            if (!EnsureConnected()) return;
            List<string> targets = new List<string>();
            for (int i = 0; i < junkEntries.Count; i++)
            {
                if (junkEntries[i].Selected) targets.Add(junkEntries[i].Path);
            }
            if (targets.Count == 0)
            {
                SetStatus(L.T("还没勾选要清理的项目。"), StatusKind.Error);
                return;
            }
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < junkEntries.Count && sb.Length < 600; i++)
            {
                if (junkEntries[i].Selected) sb.AppendLine("· " + junkEntries[i].Path);
            }
            string message = L.T("将从设备删除 ") + targets.Count + L.T(" 项，共 ") +
                             RemoteEntry.FormatSize(SelectedJunkSize()) + "：\n\n" + sb +
                             L.T("\n删除后不可恢复（不进回收站），确定继续？");
            if (MessageBox.Show(this, message, L.T("清理无用文件"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            string serial = currentSerial;
            cleanStatusLabel.Text = L.T("正在清理 ") + targets.Count + L.T(" 项…");
            cleanStatusLabel.ForeColor = Theme.Amber;
            string[] paths = targets.ToArray();
            RunTask(L.T("正在清理…"), delegate
            {
                JunkScanOutcome outcome = new JunkScanOutcome();
                outcome.Removed = paths.Length;
                AdbResult r = adb.RemoveMany(serial, paths);
                outcome.Detail = (r.All ?? "").Trim();
                outcome.Entries = JunkListing.Parse(adb.ScanJunk(serial).All);
                return outcome;
            }, delegate(object result)
            {
                JunkScanOutcome outcome = (JunkScanOutcome)result;
                junkEntries.Clear();
                junkEntries.AddRange(outcome.Entries);
                FillJunkList();
                cleanStatusLabel.Text = L.T("已清理 ") + outcome.Removed + L.T(" 项，剩余可清理 ") +
                    RemoteEntry.FormatSize(TotalJunkSize()) + "。";
                cleanStatusLabel.ForeColor = Theme.Green;
                SetStatus(L.T("清理完成 · 删除 ") + outcome.Removed + L.T(" 项，剩余 ") +
                    RemoteEntry.FormatSize(TotalJunkSize()), StatusKind.Online);
                UpdateActionAvailability();
            });
        }

        private void OpenJunkLocation()
        {
            if (!EnsureConnected()) return;
            JunkEntry entry = null;
            if (cleanList.SelectedItems.Count > 0) entry = cleanList.SelectedItems[0].Tag as JunkEntry;
            if (entry == null)
            {
                for (int i = 0; i < junkEntries.Count; i++)
                {
                    if (junkEntries[i].Selected) { entry = junkEntries[i]; break; }
                }
            }
            if (entry == null)
            {
                SetStatus(L.T("先勾选或选中一项，再打开它所在的目录。"), StatusKind.Error);
                return;
            }
            string folder = entry.Location;
            if (folder.StartsWith("/data/local/tmp"))
            {
                currentRemotePath = "/data/local/tmp";
            }
            else
            {
                currentRemotePath = folder;
            }
            filePathBox.Text = currentRemotePath;
            ShowPage(6);
            LoadRemoteDir(currentRemotePath, "");
        }

        private void BuildFilesPage()
        {
            CardPanel bar = AddCard(pageFiles, 0, 0, PageW, 124, true);
            bar.Controls.Add(MakeLabel(L.T("设备文件"), Theme.FontH2, Theme.Text, 26, 14, 240, 26));
            bar.Controls.Add(MakeLabel(L.T("双击文件夹进入，双击文件即下载到电脑；路径可直接输入后回车"), Theme.FontSmall, Theme.TextMuted, 26, 42, 700, 18));

            filePathBox = new InputBox();
            filePathBox.Placeholder = "/sdcard";
            filePathBox.SetBounds(26, 68, 580, 38);
            filePathBox.Text = "/sdcard";
            bar.Controls.Add(filePathBox);

            fileUpBtn = MakeButton(L.T("上一级"), ButtonKind.Ghost, 616, 68, 96, 38);
            fileRefreshBtn = MakeButton(L.T("刷新"), ButtonKind.Secondary, 720, 68, 94, 38);
            bar.Controls.Add(fileUpBtn);
            bar.Controls.Add(fileRefreshBtn);

            CardPanel listCard = AddCard(pageFiles, 0, 140, PageW, 410, false);
            fileCountLabel = MakeLabel(L.T("尚未读取目录"), Theme.FontSmall, Theme.TextMuted, PageW - 26 - 210, 12, 210, 24);
            fileCountLabel.TextAlign = ContentAlignment.MiddleRight;
            listCard.Controls.Add(fileCountLabel);

            volumeSwitch = new SegmentSwitch();
            volumeSwitch.SetBounds(26, 10, 168, 30);
            volumeSwitch.SetItems(L.T("内部存储"), L.T("U盘"));
            volumeSwitch.SetItemEnabled(1, false);
            listCard.Controls.Add(volumeSwitch);

            volumeInfoLabel = MakeLabel("", Theme.FontTiny, Theme.TextFaint, 430, 13, 180, 24);
            volumeInfoLabel.AutoEllipsis = true;
            listCard.Controls.Add(volumeInfoLabel);

            FlatButton downloadChip = MakeButton(L.T("下载"), ButtonKind.Ghost, 204, 10, 56, 28);
            FlatButton rootChip = MakeButton(L.T("根目录"), ButtonKind.Ghost, 268, 10, 66, 28);
            FlatButton appsChip = MakeButton(L.T("应用数据"), ButtonKind.Ghost, 342, 10, 78, 28);
            listCard.Controls.Add(downloadChip);
            listCard.Controls.Add(rootChip);
            listCard.Controls.Add(appsChip);

            fileList = new ListView();
            fileList.SetBounds(26, 52, PageW - 52, 260);
            fileList.BackColor = Theme.Input;
            fileList.ForeColor = Theme.Text;
            fileList.BorderStyle = BorderStyle.None;
            fileList.View = View.Details;
            fileList.FullRowSelect = true;
            fileList.HideSelection = false;
            fileList.MultiSelect = true;
            fileList.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            fileList.GridLines = false;
            fileList.OwnerDraw = true;
            fileList.Font = Theme.UiFont(9F, FontStyle.Regular);
            fileList.Columns.Add(L.T("名称"), 360, HorizontalAlignment.Left);
            fileList.Columns.Add(L.T("大小"), 110, HorizontalAlignment.Left);
            fileList.Columns.Add(L.T("修改时间"), 160, HorizontalAlignment.Left);
            fileList.Columns.Add(L.T("权限"), 150, HorizontalAlignment.Left);
            fileList.DrawColumnHeader += DrawAppListHeader;
            fileList.DrawItem += DrawAppListRow;
            fileList.DrawSubItem += DrawFileListSubItem;
            fileList.DoubleClick += delegate { OpenSelectedEntry(); };
            fileList.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { e.Handled = true; e.SuppressKeyPress = true; OpenSelectedEntry(); }
                else if (e.KeyCode == Keys.Back) { e.Handled = true; e.SuppressKeyPress = true; NavigateFiles(RemoteListing.Parent(currentRemotePath)); }
                else if (e.KeyCode == Keys.F5) { e.Handled = true; e.SuppressKeyPress = true; LoadRemoteDir(currentRemotePath, ""); }
                else if (e.KeyCode == Keys.Delete) { e.Handled = true; e.SuppressKeyPress = true; DeleteSelectedEntries(); }
            };
            fileList.SelectedIndexChanged += delegate { UpdateActionAvailability(); };
            listCard.Controls.Add(fileList);

            fileStatusLabel = MakeLabel(L.T("/sdcard 就是设备的内部存储；系统目录（如 /data）可能没有访问权限。"), Theme.FontTiny, Theme.TextFaint, 26, 318, PageW - 52, 20);
            fileStatusLabel.AutoEllipsis = true;
            listCard.Controls.Add(fileStatusLabel);

            fileOpenBtn = MakeButton(L.T("打开选中"), ButtonKind.Secondary, 26, 344, 86, 34);
            fileDownloadBtn = MakeButton(L.T("下载到电脑"), ButtonKind.Primary, 120, 344, 108, 34);
            fileUploadBtn = MakeButton(L.T("上传到此"), ButtonKind.Secondary, 236, 344, 92, 34);
            fileNewFolderBtn = MakeButton(L.T("新建文件夹"), ButtonKind.Ghost, 336, 344, 100, 34);
            fileRenameBtn = MakeButton(L.T("重命名"), ButtonKind.Ghost, 444, 344, 76, 34);
            fileDeleteBtn = MakeButton(L.T("删除"), ButtonKind.Danger, 528, 344, 62, 34);
            fileCopyPathBtn = MakeButton(L.T("复制路径"), ButtonKind.Ghost, 598, 344, 82, 34);
            listCard.Controls.Add(fileOpenBtn);
            listCard.Controls.Add(fileDownloadBtn);
            listCard.Controls.Add(fileUploadBtn);
            listCard.Controls.Add(fileNewFolderBtn);
            listCard.Controls.Add(fileRenameBtn);
            listCard.Controls.Add(fileDeleteBtn);
            listCard.Controls.Add(fileCopyPathBtn);

            Label foot = MakeLabel(L.T("快捷键：回车 打开 · Backspace 上级 · F5 刷新 · Del 删除"),
                Theme.FontTiny, Theme.TextFaint, 692, 344, PageW - 26 - 692, 34);
            foot.AutoEllipsis = true;
            listCard.Controls.Add(foot);

            fileUpBtn.Click += delegate { NavigateFiles(RemoteListing.Parent(currentRemotePath)); };
            fileRefreshBtn.Click += delegate { LoadRemoteDir(currentRemotePath, "", true); };
            filePathBox.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { e.Handled = true; NavigateFiles(filePathBox.Text); }
            };
            fileOpenBtn.Click += delegate { OpenSelectedEntry(); };
            fileDownloadBtn.Click += delegate { DownloadSelectedEntries(); };
            fileUploadBtn.Click += delegate { UploadToCurrentDir(); };
            fileNewFolderBtn.Click += delegate { CreateRemoteFolder(); };
            fileRenameBtn.Click += delegate { RenameSelectedEntry(); };
            fileDeleteBtn.Click += delegate { DeleteSelectedEntries(); };
            fileCopyPathBtn.Click += delegate { CopySelectedPath(); };
            volumeSwitch.SelectionChanged += delegate { OnVolumeSegmentChanged(); };
            volumeSwitch.UnavailableClicked += delegate
            {
                SetStatus(L.T("没检测到 U 盘。插好 U 盘或 SD 卡后点「刷新」重新扫描设备存储。"), StatusKind.Error);
            };
            downloadChip.Click += delegate { NavigateFiles("/sdcard/Download"); };
            rootChip.Click += delegate { NavigateFiles("/"); };
            appsChip.Click += delegate { NavigateFiles("/sdcard/Android/data"); };
        }

        private void DrawFileListSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            Color bg = e.Item.Selected ? Color.FromArgb(32, 47, 70) : Theme.Input;
            using (SolidBrush b = new SolidBrush(bg))
            {
                e.Graphics.FillRectangle(b, e.Bounds);
            }
            RemoteEntry entry = e.Item.Tag as RemoteEntry;
            Color color = Theme.TextMuted;
            if (e.ColumnIndex == 0) color = entry != null && entry.IsDir ? Theme.Accent : Theme.Text;
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, fileList.Font,
                new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height),
                color, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void NavigateFiles(string path)
        {
            string target = RemoteListing.Normalize(path);
            LoadRemoteDir(target, "");
        }

        private void OnVolumeSegmentChanged()
        {
            if (!EnsureConnected()) return;
            if (volumeSwitch.SelectedIndex == 1)
            {
                if (remoteVolumes.Count == 0)
                {
                    SetStatus(L.T("没检测到 U 盘。插好后点「刷新」重新扫描。"), StatusKind.Error);
                    volumeSwitch.SelectedIndex = 0;
                    return;
                }
                LoadRemoteDir(remoteVolumes[0], "", true);
            }
            else
            {
                LoadRemoteDir("/sdcard", "", true);
            }
        }

        private void SyncVolumeSegment()
        {
            if (volumeSwitch == null) return;
            int index = 0;
            for (int i = 0; i < remoteVolumes.Count; i++)
            {
                if (RemoteListing.IsUnder(currentRemotePath, remoteVolumes[i]))
                {
                    index = 1;
                    break;
                }
            }
            volumeSwitch.SelectedIndex = index;
        }

        private void LoadRemoteDir(string path, string finalMessage)
        {
            LoadRemoteDir(path, finalMessage, false);
        }

        private void LoadRemoteDir(string path, string finalMessage, bool scanVolumes)
        {
            if (!EnsureConnected()) return;
            string target = RemoteListing.Normalize(path);
            string serial = currentSerial;
            fileStatusLabel.Text = L.T("正在读取 ") + target + " …";
            fileStatusLabel.ForeColor = Theme.Amber;
            RunTask(L.T("正在读取目录…"), delegate
            {
                FileListingOutcome outcome = new FileListingOutcome();
                outcome.Path = target;
                if (scanVolumes)
                {
                    outcome.Volumes = RemoteListing.ParseVolumes(adb.ListVolumes(serial).All);
                    outcome.Space = RemoteListing.ParseSpace(adb.DiskUsage(serial, target).All);
                }
                AdbResult r = adb.ListDir(serial, target);
                outcome.Raw = (r.All ?? "").Trim();
                outcome.Ok = r.Ok;
                outcome.Entries = RemoteListing.Parse(r.All, target);
                if (outcome.Entries.Count == 0 && outcome.Raw.Length > 0)
                {
                    outcome.Error = RemoteListing.FirstError(outcome.Raw);
                }
                return outcome;
            }, delegate(object result)
            {
                FileListingOutcome outcome = (FileListingOutcome)result;
                if (outcome.Volumes != null && (scanVolumes || remoteVolumes.Count == 0))
                {
                    remoteVolumes.Clear();
                    remoteVolumes.AddRange(outcome.Volumes);
                    volumesScanned = true;
                    if (volumeSwitch != null)
                    {
                        volumeSwitch.SetItemEnabled(1, remoteVolumes.Count > 0);
                    }
                }
                if (volumeInfoLabel != null && scanVolumes && !string.IsNullOrEmpty(outcome.Space))
                {
                    volumeInfoLabel.Text = outcome.Space;
                }
                if (!string.IsNullOrEmpty(outcome.Error))
                {
                    fileStatusLabel.Text = L.T("读取失败 · ") + outcome.Error;
                    fileStatusLabel.ForeColor = Theme.Red;
                    SetStatus(L.T("读取目录失败：") + outcome.Error, StatusKind.Error);
                    return;
                }
                currentRemotePath = outcome.Path;
                filePathBox.Text = outcome.Path;
                SyncVolumeSegment();
                FillFileList(outcome.Entries);
                fileStatusLabel.Text = outcome.Entries.Count == 0
                    ? L.T("这个目录是空的。")
                    : L.T("双击文件夹进入，双击文件下载到电脑。");
                fileStatusLabel.ForeColor = Theme.TextFaint;
                SetStatus(string.IsNullOrEmpty(finalMessage)
                    ? L.T("已读取 ") + outcome.Path + " · " + outcome.Entries.Count + L.T(" 项")
                    : finalMessage, StatusKind.Online);
            });
        }

        private void FillFileList(List<RemoteEntry> entries)
        {
            remoteEntries.Clear();
            remoteEntries.AddRange(entries);
            fileList.BeginUpdate();
            fileList.Items.Clear();
            for (int i = 0; i < remoteEntries.Count; i++)
            {
                RemoteEntry entry = remoteEntries[i];
                ListViewItem item = new ListViewItem(entry.Name);
                item.SubItems.Add(entry.SizeText);
                item.SubItems.Add(entry.Modified);
                item.SubItems.Add(entry.Perms);
                item.Tag = entry;
                fileList.Items.Add(item);
            }
            fileList.EndUpdate();

            int dirs = 0;
            for (int i = 0; i < remoteEntries.Count; i++) if (remoteEntries[i].IsDir) dirs++;
            fileCountLabel.Text = remoteEntries.Count == 0
                ? L.T("空目录")
                : remoteEntries.Count + L.T(" 项 · ") + dirs + L.T(" 个文件夹 · ") + (remoteEntries.Count - dirs) + L.T(" 个文件");
            UpdateActionAvailability();
        }

        private RemoteEntry SelectedEntry()
        {
            if (fileList == null || fileList.SelectedItems.Count == 0) return null;
            return fileList.SelectedItems[0].Tag as RemoteEntry;
        }

        private List<RemoteEntry> SelectedEntries()
        {
            List<RemoteEntry> list = new List<RemoteEntry>();
            if (fileList == null) return list;
            for (int i = 0; i < fileList.SelectedItems.Count; i++)
            {
                RemoteEntry entry = fileList.SelectedItems[i].Tag as RemoteEntry;
                if (entry != null) list.Add(entry);
            }
            return list;
        }

        private void OpenSelectedEntry()
        {
            RemoteEntry entry = SelectedEntry();
            if (entry == null)
            {
                SetStatus(L.T("请先在列表里选择一个文件或文件夹。"), StatusKind.Error);
                return;
            }
            if (entry.IsDir) NavigateFiles(entry.FullPath);
            else DownloadSelectedEntries();
        }

        private void DownloadSelectedEntries()
        {
            if (!EnsureConnected()) return;
            List<RemoteEntry> entries = SelectedEntries();
            if (entries.Count == 0)
            {
                SetStatus(L.T("请先在列表里选择要下载的内容。"), StatusKind.Error);
                return;
            }
            string targetDir = ChooseFolder(L.T("选择保存位置"));
            if (targetDir == null) return;

            string serial = currentSerial;
            fileStatusLabel.Text = L.T("正在下载 ") + entries.Count + L.T(" 项…");
            fileStatusLabel.ForeColor = Theme.Amber;
            RunTask(L.T("正在下载…"), delegate
            {
                DownloadOutcome outcome = new DownloadOutcome();
                for (int i = 0; i < entries.Count; i++)
                {
                    AdbResult r = adb.PullFile(serial, entries[i].FullPath, targetDir);
                    if (!r.Ok)
                    {
                        outcome.Error = FirstLine((r.All ?? "").Trim());
                        break;
                    }
                    outcome.Done++;
                }
                outcome.TargetDir = targetDir;
                return outcome;
            }, delegate(object result)
            {
                DownloadOutcome outcome = (DownloadOutcome)result;
                if (!string.IsNullOrEmpty(outcome.Error))
                {
                    fileStatusLabel.Text = L.T("下载失败 · ") + outcome.Error;
                    fileStatusLabel.ForeColor = Theme.Red;
                    SetStatus(L.T("下载失败：") + outcome.Error, StatusKind.Error);
                    return;
                }
                fileStatusLabel.Text = L.T("已下载 ") + outcome.Done + L.T(" 项到 ") + outcome.TargetDir;
                fileStatusLabel.ForeColor = Theme.Green;
                SetStatus(L.T("已下载到 ") + outcome.TargetDir, StatusKind.Online);
                try { Process.Start("explorer.exe", "\"" + outcome.TargetDir + "\""); } catch { }
            });
        }

        private void UploadToCurrentDir()
        {
            if (!EnsureConnected()) return;
            string dir = currentRemotePath;
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = L.T("选择要上传到 ") + dir + L.T(" 的文件");
                dlg.Filter = L.T("所有文件 (*.*)|*.*");
                dlg.Multiselect = true;
                dlg.CheckFileExists = true;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                string[] files = dlg.FileNames;
                string serial = currentSerial;
                fileStatusLabel.Text = L.T("正在上传 ") + files.Length + L.T(" 个文件…");
                fileStatusLabel.ForeColor = Theme.Amber;
                RunTask(L.T("正在上传…"), delegate
                {
                    DownloadOutcome outcome = new DownloadOutcome();
                    outcome.TargetDir = dir;
                    for (int i = 0; i < files.Length; i++)
                    {
                        string remote = RemoteListing.Join(dir, Path.GetFileName(files[i]));
                        AdbResult r = adb.PushFile(serial, files[i], remote);
                        if (!r.Ok)
                        {
                            outcome.Error = Path.GetFileName(files[i]) + "：" + FirstLine((r.All ?? "").Trim());
                            break;
                        }
                        outcome.Done++;
                    }
                    return outcome;
                }, delegate(object result)
                {
                    DownloadOutcome outcome = (DownloadOutcome)result;
                    if (!string.IsNullOrEmpty(outcome.Error))
                    {
                        fileStatusLabel.Text = L.T("上传失败 · ") + outcome.Error;
                        fileStatusLabel.ForeColor = Theme.Red;
                        SetStatus(L.T("上传失败：") + outcome.Error, StatusKind.Error);
                        return;
                    }
                    SetStatus(L.T("已上传 ") + outcome.Done + L.T(" 个文件到 ") + dir, StatusKind.Online);
                    LoadRemoteDir(dir, L.T("已上传 ") + outcome.Done + L.T(" 个文件到 ") + dir);
                });
            }
        }

        private void CreateRemoteFolder()
        {
            if (!EnsureConnected()) return;
            string name = PromptForm.Ask(this, L.T("新建文件夹"), L.T("在 ") + currentRemotePath + L.T(" 下新建文件夹"),
                L.T("新建文件夹"), L.T("名称里不要包含 / 斜杠"));
            if (string.IsNullOrEmpty(name)) return;
            if (name.IndexOf('/') >= 0)
            {
                SetStatus(L.T("文件夹名不能包含 / 。"), StatusKind.Error);
                return;
            }
            string serial = currentSerial;
            string target = RemoteListing.Join(currentRemotePath, name);
            RunTask(L.T("正在创建文件夹…"), delegate
            {
                return adb.MakeDir(serial, target);
            }, delegate(object result)
            {
                AdbResult r = (AdbResult)result;
                if (!r.Ok)
                {
                    SetStatus(L.T("新建文件夹失败：") + FirstLine((r.All ?? "").Trim()), StatusKind.Error);
                    return;
                }
                LoadRemoteDir(currentRemotePath, L.T("已创建文件夹 ") + name);
            });
        }

        private void RenameSelectedEntry()
        {
            if (!EnsureConnected()) return;
            RemoteEntry entry = SelectedEntry();
            if (entry == null)
            {
                SetStatus(L.T("请先在列表里选择要重命名的项目。"), StatusKind.Error);
                return;
            }
            string name = PromptForm.Ask(this, L.T("重命名"), L.T("把 ") + entry.Name + L.T(" 重命名为"),
                entry.Name, L.T("名称里不要包含 / 斜杠"));
            if (string.IsNullOrEmpty(name) || name == entry.Name) return;
            if (name.IndexOf('/') >= 0)
            {
                SetStatus(L.T("名称不能包含 / 。"), StatusKind.Error);
                return;
            }
            string serial = currentSerial;
            string target = RemoteListing.Join(RemoteListing.Parent(entry.FullPath), name);
            RunTask(L.T("正在重命名…"), delegate
            {
                return adb.RenamePath(serial, entry.FullPath, target);
            }, delegate(object result)
            {
                AdbResult r = (AdbResult)result;
                if (!r.Ok)
                {
                    SetStatus(L.T("重命名失败：") + FirstLine((r.All ?? "").Trim()), StatusKind.Error);
                    return;
                }
                LoadRemoteDir(currentRemotePath, L.T("已重命名为 ") + name);
            });
        }

        private void DeleteSelectedEntries()
        {
            if (!EnsureConnected()) return;
            List<RemoteEntry> entries = SelectedEntries();
            if (entries.Count == 0)
            {
                SetStatus(L.T("请先在列表里选择要删除的内容。"), StatusKind.Error);
                return;
            }
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < entries.Count && i < 5; i++) sb.AppendLine("· " + entries[i].Name);
            if (entries.Count > 5) sb.AppendLine(L.T("… 以及另外 ") + (entries.Count - 5) + L.T(" 项"));
            string message = L.T("确定从设备删除以下 ") + entries.Count + L.T(" 项？\n\n") + sb.ToString() + L.T("\n删除后无法恢复。");
            if (MessageBox.Show(this, message, L.T("删除文件"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            string serial = currentSerial;
            RunTask(L.T("正在删除…"), delegate
            {
                DownloadOutcome outcome = new DownloadOutcome();
                for (int i = 0; i < entries.Count; i++)
                {
                    AdbResult r = adb.RemovePath(serial, entries[i].FullPath);
                    if (!r.Ok)
                    {
                        outcome.Error = entries[i].Name + "：" + FirstLine((r.All ?? "").Trim());
                        break;
                    }
                    outcome.Done++;
                }
                return outcome;
            }, delegate(object result)
            {
                DownloadOutcome outcome = (DownloadOutcome)result;
                if (!string.IsNullOrEmpty(outcome.Error))
                {
                    SetStatus(L.T("删除失败：") + outcome.Error, StatusKind.Error);
                    return;
                }
                LoadRemoteDir(currentRemotePath, L.T("已删除 ") + outcome.Done + L.T(" 项"));
            });
        }

        private void CopySelectedPath()
        {
            RemoteEntry entry = SelectedEntry();
            if (entry == null)
            {
                SetStatus(L.T("请先在列表里选择一个项目。"), StatusKind.Error);
                return;
            }
            try
            {
                Clipboard.SetText(entry.FullPath);
                SetStatus(L.T("已复制路径：") + entry.FullPath, StatusKind.Online);
            }
            catch (Exception ex)
            {
                SetStatus(L.T("复制失败：") + ex.Message, StatusKind.Error);
            }
        }

        private string ChooseFolder(string title)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = title;
                dlg.ShowNewFolderButton = true;
                string start = lastDownloadDir;
                if (string.IsNullOrEmpty(start) || !Directory.Exists(start))
                {
                    start = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                }
                if (Directory.Exists(start)) dlg.SelectedPath = start;
                if (dlg.ShowDialog(this) != DialogResult.OK) return null;
                lastDownloadDir = dlg.SelectedPath;
                return dlg.SelectedPath;
            }
        }

        private void RunCommand()
        {
            if (commandBox == null) return;
            if (!EnsureConnected()) return;
            string command = commandBox.Text.Trim();
            if (command.Length == 0)
            {                SetStatus(L.T("请输入要执行的设备命令。"), StatusKind.Error);
                commandBox.SelectAllText();
                return;
            }
            if (command.StartsWith("adb shell ", StringComparison.OrdinalIgnoreCase))
            {
                command = command.Substring(10).Trim();
            }
            else if (command.Equals("adb shell", StringComparison.OrdinalIgnoreCase))
            {
                command = "";
            }
            else if (command.StartsWith("shell ", StringComparison.OrdinalIgnoreCase))
            {
                command = command.Substring(6).Trim();
            }
            else if (command.StartsWith("adb ", StringComparison.OrdinalIgnoreCase))
            {
                SetStatus(L.T("这里只执行设备 Shell 命令，请去掉 adb 前缀。"), StatusKind.Error);
                return;
            }
            if (command.Length == 0)
            {
                SetStatus(L.T("请输入要执行的设备命令。"), StatusKind.Error);
                commandBox.SelectAllText();
                return;
            }

            string serial = currentSerial;
            RunTask(L.T("正在执行设备命令…"), delegate
            {
                return adb.Shell(serial, command);
            }, delegate(object result)
            {
                AdbResult r = (AdbResult)result;
                AppendCommandOutput(command, r);
                if (r.Ok) SetStatus(L.T("命令执行完成。"), StatusKind.Online);
                else if (r.TimedOut) SetStatus(L.T("命令执行超时。"), StatusKind.Error);
                else SetStatus(L.T("命令结束，退出码 ") + r.ExitCode + "。", StatusKind.Error);
            });
        }

        private void AppendCommandOutput(string command, AdbResult result)
        {
            if (outputBox == null) return;
            if (outputBox.TextLength > 200000) outputBox.Clear();
            outputBox.AppendText("> " + command + "\r\n");
            string body = (result.All ?? "").Replace("\r\n", "\n").TrimEnd();
            if (body.Length == 0) body = L.T("(无输出)");
            outputBox.AppendText(body.Replace("\n", "\r\n") + "\r\n");
            if (result.TimedOut)
            {
                outputBox.AppendText(L.T("[命令超时]\r\n"));
            }
            else if (!result.Ok)
            {
                outputBox.AppendText(L.T("[退出码 ") + result.ExitCode + "]\r\n");
            }
            outputBox.AppendText("\r\n");
            outputBox.SelectionStart = outputBox.TextLength;
            outputBox.ScrollToCaret();
        }

        private void CopyCommandOutput()
        {
            if (outputBox == null || outputBox.TextLength == 0)
            {
                SetStatus(L.T("当前没有可复制的命令输出。"), StatusKind.Error);
                return;
            }
            try
            {
                Clipboard.SetText(outputBox.Text);
                SetStatus(L.T("命令输出已复制到电脑剪贴板。"), StatusKind.Online);
            }
            catch (Exception ex)
            {
                SetStatus(L.T("复制失败：") + ex.Message, StatusKind.Error);
            }
        }

        private void ChooseUploadFile()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = L.T("选择要上传到设备的文件");
                dialog.Filter = L.T("所有文件 (*.*)|*.*");
                dialog.CheckFileExists = true;
                dialog.Multiselect = false;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    SelectUploadFile(dialog.FileName);
                }
            }
        }

        private void SelectUploadFile(string path)
        {
            try
            {
                FileInfo fi = new FileInfo(path);
                if (!fi.Exists)
                {
                    SetStatus(L.T("文件不存在：") + path, StatusKind.Error);
                    return;
                }
                selectedFilePath = fi.FullName;
                selectedFileLabel.Text = fi.Name + "   ·   " + FormatSize(fi.Length);
                remotePathBox.Text = "/sdcard/Download/AirLink/" + fi.Name;
                uploadStatusLabel.Text = L.T("已选择文件，等待上传");
                uploadStatusLabel.ForeColor = Theme.TextMuted;
                UpdateActionAvailability();
            }
            catch (Exception ex)
            {
                SetStatus(L.T("无法读取文件：") + ex.Message, StatusKind.Error);
            }
        }

        private void UploadSelectedFile()
        {
            if (!EnsureConnected()) return;
            if (selectedFilePath.Length == 0 || !File.Exists(selectedFilePath))
            {
                SetStatus(L.T("请先选择一个要上传的文件。"), StatusKind.Error);
                return;
            }
            string remote = remotePathBox.Text.Trim();
            if (remote.Length == 0 || !remote.StartsWith("/", StringComparison.Ordinal))
            {
                SetStatus(L.T("设备路径需要以 / 开头。"), StatusKind.Error);
                remotePathBox.SelectAllText();
                return;
            }

            string local = selectedFilePath;
            string serial = currentSerial;
            string name = Path.GetFileName(local);
            string shownRemote = remote.EndsWith("/") ? remote + name : remote;
            uploadStatusLabel.Text = L.T("正在上传…");
            uploadStatusLabel.ForeColor = Theme.Amber;
            RunTask(L.T("正在上传 ") + name + "…", delegate
            {
                return adb.PushFile(serial, local, remote);
            }, delegate(object result)
            {
                AdbResult r = (AdbResult)result;
                if (r.Ok)
                {
                    uploadStatusLabel.Text = L.T("已上传 · ") + shownRemote;
                    uploadStatusLabel.ForeColor = Theme.Green;
                    SetStatus(L.T("已上传 ") + name + L.T(" 到 ") + shownRemote, StatusKind.Online);
                }
                else
                {
                    uploadStatusLabel.Text = L.T("上传失败");
                    uploadStatusLabel.ForeColor = Theme.Red;
                    SetStatus(L.T("上传失败：") + FirstLine(r.All), StatusKind.Error);
                }
            });
        }

        private static string FirstLine(string text)
        {
            if (string.IsNullOrEmpty(text)) return L.T("未知错误");
            int i = text.IndexOf('\n');
            string line = (i >= 0 ? text.Substring(0, i) : text).Trim();
            if (line.Length == 0 && i >= 0) line = text.Substring(i + 1).Trim();
            return line.Length == 0 ? L.T("未知错误") : line;
        }

        private static string FormatSize(long bytes)
        {
            if (bytes < 1024) return bytes + " B";
            double kb = bytes / 1024.0;
            if (kb < 1024) return kb.ToString("0.0") + " KB";
            double mb = kb / 1024.0;
            if (mb < 1024) return mb.ToString("0.0") + " MB";
            return (mb / 1024.0).ToString("0.00") + " GB";
        }

        private void WireEvents()
        {
            connectBtn.Click += delegate { StartConnect(); };
            disconnectBtn.Click += delegate { DisconnectCurrent(); };
            usbBtn.Click += delegate { UsbBootstrap(); };
            refreshDevBtn.Click += delegate { RefreshDevice(); };
            ipBox.Inner.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; StartConnect(); }
            };
            portBox.Inner.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; StartConnect(); }
            };

            pasteBtn.Click += delegate { PasteFromPc(); };
            clearBtn.Click += delegate { editor.Clear(); editor.Focus(); };
            sendBtn.Click += delegate { SendToClipboard(autoTapToggle.Checked); };
            shareTile.Click += delegate { ShareToDevice(); };
            saveTile.Click += delegate { SaveToDevice(); };
            openTile.Click += delegate { SendToClipboard(false); };
            autoTapToggle.CheckedChanged += delegate
            {
                SaveConfig();
                autoTapHint.Text = autoTapToggle.Checked
                    ? L.T("如果浏览器未能自动复制，请在设备上手动点一下按钮。")
                    : L.T("已关闭自动点击，发送后请在设备浏览器里点一下「复制到剪贴板」。");
            };
            editor.TextChanged += delegate { UpdateEditorState(); };
            editor.GotFocus += delegate { placeholderLabel.Visible = false; };
            editor.LostFocus += delegate { placeholderLabel.Visible = editor.TextLength == 0; };
            editor.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.Control && e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SendToClipboard(autoTapToggle.Checked);
                }
            };
            placeholderLabel.Click += delegate { editor.Focus(); };

            screenshotBtn.Click += delegate { SaveScreenshot(); };
            screenViewBtn.Click += delegate { OpenScreenView(); };
            copyInfoBtn.Click += delegate { CopyDeviceInfo(); };
            disconnectDeviceBtn.Click += delegate { DisconnectCurrent(); };

            bridgeTimer = new System.Windows.Forms.Timer();
            bridgeTimer.Interval = 180000;
            bridgeTimer.Tick += delegate { CloseBridge(false); };
        }

        private void ApplyConfig()
        {
            ipBox.Text = cfgLastIp;
            portBox.Text = cfgLastPort.ToString();
            autoTapToggle.Checked = cfgAutoTap;
            currentSerial = "";
            UpdateEditorState();
            ClearDeviceUi();
        }

        private void DetectOnStartup()
        {
            RunTask(L.T("正在检测已连接的设备…"), delegate
            {
                adb.StartServer();
                AdbDevice dev = null;
                for (int i = 0; i < 8 && dev == null; i++)
                {
                    dev = adb.FindOnline(cfgLastSerial);
                    if (dev == null) Thread.Sleep(350);
                }
                if (dev == null && cfgLastIp.Length > 0)
                {
                    adb.Connect(cfgLastIp, cfgLastPort);
                    dev = adb.FindOnline(cfgLastIp + ":" + cfgLastPort);
                }
                if (dev == null)
                {
                    // Try one known network endpoint. The adb server often lists
                    // known Wi-Fi devices as offline until it reconnects them.
                    List<AdbDevice> known = adb.Devices();
                    for (int i = 0; i < known.Count; i++)
                    {
                        if (!known[i].Online && known[i].Serial.IndexOf(':') > 0)
                        {
                            string host = known[i].Serial.Substring(0, known[i].Serial.LastIndexOf(':'));
                            adb.Connect(host, 5555);
                            for (int j = 0; j < 8 && dev == null; j++)
                            {
                                Thread.Sleep(350);
                                dev = adb.FindOnline(known[i].Serial);
                            }
                            if (dev != null) break;
                        }
                    }
                }
                if (dev == null)
                {
                    List<AdbDevice> all = adb.Devices();
                    return all;
                }
                DeviceInfo info = adb.GetInfo(dev.Serial, dev.Serial.IndexOf(':') >= 0 ? L.T("无线") : "USB");
                return new object[] { dev, info };
            }, delegate(object result)
            {
                object[] arr = result as object[];
                if (arr != null && arr.Length == 2)
                {
                    AdbDevice dev = (AdbDevice)arr[0];
                    DeviceInfo info = (DeviceInfo)arr[1];
                    SetConnected(dev.Serial, info);
                    SetStatus(L.T("已连接 ") + info.Model + " · " + (info.Ip == "未知" ? dev.Serial : info.Ip), StatusKind.Online);
                }
                else
                {
                    List<AdbDevice> all = result as List<AdbDevice>;
                    if (all != null && all.Count > 0)
                    {
                        bool unauthorized = false;
                        for (int i = 0; i < all.Count; i++) if (all[i].State == "unauthorized") unauthorized = true;
                        SetStatus(unauthorized ? L.T("检测到设备，但尚未授权。请查看设备屏幕并允许 USB 调试。") : L.T("检测到设备但当前离线，请输入 IP 连接。"), StatusKind.Idle);
                    }
                    else
                    {
                        SetStatus(L.T("就绪 · 输入设备 IP，或使用 USB 一键开启无线。"), StatusKind.Idle);
                    }
                }
            });
        }

        private void StartConnect()
        {
            if (taskBusy) return;
            string host = ipBox.Text.Trim();
            if (host.Length == 0)
            {
                SetStatus(L.T("请输入设备的 IP 地址。"), StatusKind.Error);
                ipBox.SelectAllText();
                return;
            }
            int port;
            if (!int.TryParse(portBox.Text.Trim(), out port) || port < 1 || port > 65535)
            {
                SetStatus(L.T("端口无效，请输入 1-65535 之间的数字（默认 5555）。"), StatusKind.Error);
                portBox.SelectAllText();
                return;
            }
            string endpoint = host.IndexOf(':') >= 0 ? host : host + ":" + port;

            RunTask(L.T("正在连接 ") + endpoint + " …", delegate
            {
                adb.StartServer();
                AdbResult cr = adb.Connect(host, port);
                bool online = adb.WaitForOnline(endpoint, 14);
                if (!online)
                {
                    List<AdbDevice> all = adb.Devices();
                    string state = "";
                    for (int i = 0; i < all.Count; i++) if (all[i].Serial == endpoint) state = all[i].State;
                    if (state == "unauthorized") throw new Exception(L.T("设备尚未授权。请在设备屏幕上点「允许」。"));
                    if (state == "offline") throw new Exception(L.T("设备显示为离线。请确认无线调试已开启，然后重试。"));
                    string detail = Clean(cr.All);
                    if (detail.Length > 160) detail = detail.Substring(0, 160) + "…";
                    throw new Exception(L.T("无法连接到设备。") + (detail.Length > 0 ? " " + detail : ""));
                }
                DeviceInfo info = adb.GetInfo(endpoint, L.T("无线"));
                return new object[] { endpoint, info };
            }, delegate(object result)
            {
                object[] arr = (object[])result;
                string serial = (string)arr[0];
                DeviceInfo info = (DeviceInfo)arr[1];
                ipBox.Text = host;
                portBox.Text = port.ToString();
                SetConnected(serial, info);
                SetStatus(L.T("连接成功 · ") + info.Model + " · " + info.Ip, StatusKind.Online);
                SaveConfig();
            });
        }

        private void UsbBootstrap()
        {
            if (taskBusy) return;
            RunTask(L.T("正在通过 USB 开启无线调试…"), delegate
            {
                List<AdbDevice> list = adb.Devices();
                AdbDevice usb = null;
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Online && list[i].Serial.IndexOf(':') < 0) { usb = list[i]; break; }
                }
                if (usb == null)
                {
                    return "NO_USB";
                }
                string ip = GetWifiIp(usb.Serial);
                if (ip.Length == 0) return "NO_IP";
                AdbResult t = adb.Run("-s", usb.Serial, "tcpip", "5555");
                if (!t.Ok)
                {
                    string d = Clean(t.All);
                    throw new Exception(L.T("无法开启无线调试。") + (d.Length > 0 ? " " + d : ""));
                }
                Thread.Sleep(1400);
                adb.Connect(ip, 5555);
                bool online = adb.WaitForOnline(ip + ":5555", 16);
                if (!online)
                {
                    throw new Exception(L.T("已经切换无线模式，但连接失败。请确认设备与电脑在同一个 Wi-Fi，然后手动输入 IP 连接。"));
                }
                DeviceInfo info = adb.GetInfo(ip + ":5555", L.T("无线"));
                return new object[] { ip + ":5555", info, ip };
            }, delegate(object result)
            {
                if (result is string)
                {
                    string code = (string)result;
                    if (code == "NO_USB") SetStatus(L.T("未检测到 USB 设备。请先用数据线连接手机，并在手机上允许 USB 调试。"), StatusKind.Error);
                    else SetStatus(L.T("已经连接 USB，但读取不到设备的 Wi-Fi IP。请确认设备已连接 Wi-Fi。"), StatusKind.Error);
                    return;
                }
                object[] arr = (object[])result;
                string serial = (string)arr[0];
                DeviceInfo info = (DeviceInfo)arr[1];
                string ip = (string)arr[2];
                ipBox.Text = ip;
                portBox.Text = "5555";
                SetConnected(serial, info);
                SetStatus(L.T("无线调试已开启 · 现在可以拔掉数据线 · ") + ip, StatusKind.Online);
                SaveConfig();
            });
        }

        private string GetWifiIp(string serial)
        {
            AdbResult r = adb.Shell(serial, "ip -f inet addr");
            MatchCollection matches = Regex.Matches(r.Out, "inet\\s+(\\d+\\.\\d+\\.\\d+\\.\\d+)");
            for (int i = 0; i < matches.Count; i++)
            {
                string ip = matches[i].Groups[1].Value;
                if (!ip.StartsWith("127.")) return ip;
            }
            r = adb.Shell(serial, "ip route");
            Match m = Regex.Match(r.Out, "src\\s+(\\d+\\.\\d+\\.\\d+\\.\\d+)");
            if (m.Success && !m.Groups[1].Value.StartsWith("127.")) return m.Groups[1].Value;
            return "";
        }

        private void RefreshDevice()
        {
            if (taskBusy) return;
            RunTask(L.T("正在刷新设备信息…"), delegate
            {
                AdbDevice dev = adb.FindOnline(currentSerial);
                if (dev == null)
                {
                    List<AdbDevice> all = adb.Devices();
                    for (int i = 0; i < all.Count; i++) if (all[i].Online) { dev = all[i]; break; }
                }
                if (dev == null) return null;
                DeviceInfo info = adb.GetInfo(dev.Serial, dev.Serial.IndexOf(':') >= 0 ? L.T("无线") : "USB");
                return new object[] { dev, info };
            }, delegate(object result)
            {
                object[] arr = result as object[];
                if (arr == null)
                {
                    ClearDeviceUi();
                    SetStatus(L.T("没有找到在线设备，请重新连接。"), StatusKind.Idle);
                    return;
                }
                AdbDevice dev = (AdbDevice)arr[0];
                DeviceInfo info = (DeviceInfo)arr[1];
                SetConnected(dev.Serial, info);
                SetStatus(L.T("设备信息已刷新 · ") + info.Model, StatusKind.Online);
            });
        }

        private void DisconnectCurrent()
        {
            if (taskBusy) return;
            string serial = currentSerial;
            if (serial.Length == 0)
            {
                SetStatus(L.T("当前没有已连接的设备。"), StatusKind.Idle);
                return;
            }
            CloseBridgeNow();
            RunTask(L.T("正在断开连接…"), delegate
            {
                adb.Disconnect(serial);
                return null;
            }, delegate
            {
                currentSerial = "";
                currentInfo = null;
                cfgLastSerial = "";
                ClearDeviceUi();
                SetStatus(L.T("已断开连接。"), StatusKind.Idle);
                SaveConfig();
            });
        }

        private void SetConnected(string serial, DeviceInfo info)
        {
            if (screenView != null && !screenView.IsDisposed && screenView.Serial != serial)
            {
                CloseScreenView();
            }
            currentSerial = serial;
            currentInfo = info;
            cfgLastSerial = serial;
            if (!string.IsNullOrEmpty(info.Ip) && info.Ip != "未知")
            {
                ipBox.Text = info.Ip;
            }
            else if (serial.IndexOf(':') > 0)
            {
                ipBox.Text = serial.Substring(0, serial.LastIndexOf(':'));
            }

            devModelLabel.Text = info.Model;
            devModelLabel.ForeColor = Theme.Text;
            devMetaLabel.Text = Safe(info.Manufacturer) + " · Android " + Safe(info.Android) + " · SDK " + Safe(info.Sdk);
            devMetricsLabel.Text = info.Resolution + L.T("  ·  电量 ") + info.Battery + "  ·  " + (info.Ip == "未知" ? serial : info.Ip);

            connPill.SetState(L.T("已连接"), StatusKind.Online);
            UpdateHeaderPill(L.T("已连接"), StatusKind.Online);
            sideStatusLabel.Text = L.T("已连接");
            sideStatusLabel.ForeColor = Theme.Green;
            sideModelLabel.Text = info.Model;
            sideSerialLabel.Text = serial;
            statusDot.ForeColor = Theme.Green;

            deviceModelLabel.Text = info.Model;
            deviceModelLabel.ForeColor = Theme.Text;
            deviceMetaLabel.Text = Safe(info.Manufacturer) + " · Android " + Safe(info.Android);
            deviceSerialLabel.Text = L.T("序列号  ") + serial;
            deviceIpLabel.Text = "IP  " + (info.Ip == "未知" ? "—" : info.Ip);
            deviceConnLabel.Text = L.T("传输  ") + (info.ConnectionLabel.Length > 0 ? info.ConnectionLabel : "ADB");

            systemValue.Text = "Android " + Safe(info.Android);
            systemSub.Text = "SDK " + Safe(info.Sdk) + (info.Patch.Length > 0 ? " · " + info.Patch : "");
            resolutionValue.Text = info.Resolution;
            resolutionSub.Text = L.T("物理分辨率");
            batteryValue.Text = info.Battery;
            batterySub.Text = L.T("当前电量");
            storageValue.Text = StorageMain(info.Storage);
            storageSub.Text = StorageSub(info.Storage);

            SaveConfig();
            UpdateActionAvailability();
        }

        private static string StorageMain(string storage)
        {
            if (string.IsNullOrEmpty(storage) || storage == "未知") return "—";
            Match m = Regex.Match(storage, "可用\\s+([^\\s]+)");
            return m.Success ? m.Groups[1].Value : storage;
        }

        private static string StorageSub(string storage)
        {
            if (string.IsNullOrEmpty(storage)) return "";
            Match m = Regex.Match(storage, "共\\s+([^\\s]+)");
            return m.Success ? L.T("共 ") + m.Groups[1].Value : "";
        }

        private void ClearDeviceUi()
        {
            CloseScreenView();
            currentSerial = "";
            currentInfo = null;
            devModelLabel.Text = L.T("尚未连接设备");
            devModelLabel.ForeColor = Theme.TextMuted;
            devMetaLabel.Text = L.T("连接成功后，这里会显示设备型号、系统与电量。");
            devMetricsLabel.Text = "";
            connPill.SetState(L.T("未连接"), StatusKind.Idle);
            UpdateHeaderPill(L.T("未连接"), StatusKind.Idle);

            sideStatusLabel.Text = L.T("未连接");
            sideStatusLabel.ForeColor = Theme.TextMuted;
            sideModelLabel.Text = L.T("等待设备");
            sideSerialLabel.Text = L.T("ADB 端口 ") + AdbClient.ServerPort;
            statusDot.ForeColor = Theme.TextFaint;

            deviceModelLabel.Text = L.T("未连接");
            deviceModelLabel.ForeColor = Theme.TextMuted;
            deviceMetaLabel.Text = L.T("连接设备后显示详细信息");
            deviceSerialLabel.Text = L.T("序列号  —");
            deviceIpLabel.Text = "IP  —";
            deviceConnLabel.Text = L.T("传输  —");
            systemValue.Text = "—";
            systemSub.Text = "";
            resolutionValue.Text = "—";
            resolutionSub.Text = "";
            batteryValue.Text = "—";
            batterySub.Text = "";
            storageValue.Text = "—";
            storageSub.Text = "";
            if (appList != null) appList.Items.Clear();
            installedApps.Clear();
            if (appCountLabel != null) appCountLabel.Text = L.T("尚未读取");
            if (appsStatusLabel != null)
            {
                appsStatusLabel.Text = L.T("连接设备后刷新，或直接切换本页自动读取。");
                appsStatusLabel.ForeColor = Theme.TextFaint;
            }
            if (storeList != null) storeList.Items.Clear();
            if (storeStatusLabel != null)
            {
                storeStatusLabel.Text = L.T("等待选择应用");
                storeStatusLabel.ForeColor = Theme.TextMuted;
            }
            if (storeTipLabel != null)
            {
                storeTipLabel.Text = L.T("提示：部分应用首次启动需要遥控器操作；安装完成后会自动尝试打开。");
                storeTipLabel.ForeColor = Theme.TextFaint;
            }
            if (fileList != null) fileList.Items.Clear();
            remoteEntries.Clear();
            currentRemotePath = "/sdcard";
            if (filePathBox != null) filePathBox.Text = "/sdcard";
            if (fileCountLabel != null) fileCountLabel.Text = L.T("尚未读取目录");
            if (volumeSwitch != null)
            {
                volumeSwitch.SelectedIndex = 0;
                volumeSwitch.SetItemEnabled(1, false);
            }
            remoteVolumes.Clear();
            volumesScanned = false;
            if (volumeInfoLabel != null) volumeInfoLabel.Text = "";
            if (cleanList != null) cleanList.Items.Clear();
            junkEntries.Clear();
            junkScanned = false;
            if (cleanCountLabel != null)
            {
                cleanCountLabel.Text = L.T("还没扫描，点「开始扫描」看看设备上有多少垃圾");
                cleanTotalLabel.Text = "";
            }
            if (cleanStatusLabel != null)
            {
                cleanStatusLabel.Text = L.T("缓存和临时文件可以直接删；安装包列表默认不勾选，确认不需要再勾。");
                cleanStatusLabel.ForeColor = Theme.TextFaint;
            }
            if (fileStatusLabel != null)
            {
                fileStatusLabel.Text = L.T("/sdcard 就是设备的内部存储；系统目录（如 /data）可能没有访问权限。");
                fileStatusLabel.ForeColor = Theme.TextFaint;
            }
            UpdateActionAvailability();
        }

        private void PasteFromPc()
        {
            try
            {
                if (!Clipboard.ContainsText())
                {
                    SetStatus(L.T("电脑剪贴板里没有文本。"), StatusKind.Idle);
                    return;
                }
                string text = Clipboard.GetText();
                if (editor.SelectionLength > 0) editor.SelectedText = text;
                else editor.SelectedText = text;
                editor.Focus();
                SetStatus(L.T("已从电脑剪贴板粘贴 ") + text.Length + L.T(" 个字符。"), StatusKind.Idle);
            }
            catch (Exception ex)
            {
                SetStatus(L.T("读取剪贴板失败：") + ex.Message, StatusKind.Error);
            }
        }

        private void UpdateEditorState()
        {
            int chars = editor.TextLength;
            int lines = editor.Lines.Length;
            if (lines < 1) lines = 1;
            charLabel.Text = chars + L.T(" 字符 · ") + lines + L.T(" 行");
            placeholderLabel.Visible = chars == 0 && !editor.Focused;
            UpdateActionAvailability();
        }

        private void SendToClipboard(bool autoTap)
        {
            if (taskBusy) return;
            if (!EnsureConnected()) return;
            string text = editor.Text;
            if (text.Length == 0)
            {
                SetStatus(L.T("先输入或粘贴要发送的文本。"), StatusKind.Error);
                editor.Focus();
                return;
            }
            if (text.Length > 4000000)
            {
                SetStatus(L.T("文本太长（超过 400 万字符），请改为保存文件。"), StatusKind.Error);
                return;
            }
            CloseBridge(false);
            string model = currentInfo != null ? currentInfo.Model : currentSerial;
            TextBridgeServer server = new TextBridgeServer(text, model);
            bridgeServer = server;
            bridgePort = server.Port;
            bridgeSerial = currentSerial;
            string serial = currentSerial;
            string token = server.Token;
            int port = server.Port;

            RunTask(autoTap ? L.T("正在发送文本并尝试自动复制…") : L.T("正在设备上打开复制页面…"), delegate
            {
                BridgeOutcome outcome = new BridgeOutcome();
                outcome.AutoTap = autoTap;
                try
                {
                    AdbResult rev = adb.ReverseAdd(serial, port);
                    if (!rev.Ok)
                    {
                        throw new Exception(L.T("无法建立反向通道：") + Clean(rev.All));
                    }
                    adb.WakeDevice(serial);
                    string url = "http://127.0.0.1:" + port + "/t/" + token;
                    AdbResult open = adb.OpenUrl(serial, url);
                    if (open.ExitCode != 0 || open.All.IndexOf("Error:", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        throw new Exception(L.T("无法在设备上打开浏览器。") + Clean(open.All));
                    }
                    for (int i = 0; i < 24 && server.PageHits == 0; i++) Thread.Sleep(250);
                    if (server.PageHits == 0)
                    {
                        outcome.PageOpened = false;
                        outcome.Detail = L.T("等待页面加载超时");
                        return outcome;
                    }
                    outcome.PageOpened = true;
                    if (autoTap)
                    {
                        Thread.Sleep(1400);
                        outcome.Copied = TryAutoCopy(serial, server);
                    }
                    return outcome;
                }
                catch
                {
                    try { adb.ReverseRemove(serial, port); } catch { }
                    server.Stop();
                    throw;
                }
            }, delegate(object result)
            {
                BridgeOutcome outcome = (BridgeOutcome)result;
                if (outcome.PageOpened && outcome.Copied)
                {
                    SetStatus(L.T("已复制到设备剪贴板 · 现在可以在设备上直接粘贴。"), StatusKind.Online);
                    StartBridgeTimer();
                }
                else if (outcome.PageOpened)
                {
                    string msg = !outcome.AutoTap ? L.T("复制页面已在设备上打开，请点一下「复制到剪贴板」。")
                        : L.T("已在设备上打开复制页面；自动点击未完成，请手动点一下按钮。");
                    SetStatus(msg, StatusKind.Busy);
                    StartBridgeTimer();
                    WatchManualCopy(server);
                }
                else
                {
                    CloseBridge(false);
                    SetStatus(L.T("页面没能加载。请确认设备已解锁，并且系统有可用浏览器。"), StatusKind.Error);
                }
            });
        }

        private void StartBridgeTimer()
        {
            if (bridgeTimer == null) return;
            bridgeTimer.Stop();
            bridgeTimer.Start();
        }

        private void WatchManualCopy(TextBridgeServer server)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                for (int i = 0; i < 240; i++)
                {
                    if (server.CopyConfirmed)
                    {
                        Post(delegate
                        {
                            if (ReferenceEquals(server, bridgeServer))
                            {
                                SetStatus(L.T("已复制到设备剪贴板 · 现在可以在设备上直接粘贴。"), StatusKind.Online);
                            }
                        });
                        return;
                    }
                    if (!ReferenceEquals(server, bridgeServer)) return;
                    Thread.Sleep(500);
                }
            });
        }

        private bool TryAutoCopy(string serial, TextBridgeServer server)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                string xml = DumpUi(serial);
                if (string.IsNullOrEmpty(xml)) { Thread.Sleep(700); continue; }
                int x, y;
                if (FindTextCenter(xml, L.T("复制到剪贴板"), out x, out y))
                {
                    adb.Tap(serial, x, y);
                    for (int i = 0; i < 20; i++)
                    {
                        if (server.CopyConfirmed) return true;
                        Thread.Sleep(250);
                    }
                    // Older browsers may not support fetch(); check the page text
                    // once before trying the tap again.
                    string after = DumpUi(serial);
                    if (!string.IsNullOrEmpty(after) && after.IndexOf("已复制", StringComparison.Ordinal) >= 0)
                    {
                        return true;
                    }
                }
                Thread.Sleep(500);
            }
            return false;
        }

        private string DumpUi(string serial)
        {
            string[] paths = new string[] { "/sdcard/airlink_ui.xml", "/data/local/tmp/airlink_ui.xml" };
            for (int i = 0; i < paths.Length; i++)
            {
                string path = paths[i];
                adb.Shell(serial, "rm -f " + path);
                AdbResult dump = adb.Shell(serial, "uiautomator dump " + path);
                if (dump.TimedOut) continue;
                AdbResult cat = adb.Shell(serial, "cat " + path);
                if (cat.Ok && cat.Out.IndexOf("<hierarchy", StringComparison.Ordinal) >= 0)
                {
                    return cat.Out;
                }
            }
            return "";
        }

        private static bool FindTextCenter(string xml, string target, out int x, out int y)
        {
            x = 0;
            y = 0;
            int pos = 0;
            while (pos < xml.Length)
            {
                int start = xml.IndexOf("<node", pos, StringComparison.Ordinal);
                if (start < 0) break;
                int end = xml.IndexOf('>', start);
                if (end < 0) break;
                string node = xml.Substring(start, end - start);
                string text = GetAttr(node, "text");
                string cls = GetAttr(node, "class");
                string clickable = GetAttr(node, "clickable");
                if (text.IndexOf(target, StringComparison.Ordinal) >= 0 &&
                    (cls.IndexOf("Button", StringComparison.OrdinalIgnoreCase) >= 0 || clickable == "true"))
                {
                    string bounds = GetAttr(node, "bounds");
                    Match m = Regex.Match(bounds, "\\[(-?\\d+),(-?\\d+)\\]\\[(-?\\d+),(-?\\d+)\\]");
                    if (m.Success)
                    {
                        int x1 = int.Parse(m.Groups[1].Value);
                        int y1 = int.Parse(m.Groups[2].Value);
                        int x2 = int.Parse(m.Groups[3].Value);
                        int y2 = int.Parse(m.Groups[4].Value);
                        if (x2 > x1 && y2 > y1)
                        {
                            x = (x1 + x2) / 2;
                            y = (y1 + y2) / 2;
                            return true;
                        }
                    }
                }
                pos = end + 1;
            }
            return false;
        }

        private static string GetAttr(string node, string name)
        {
            int i = node.IndexOf(name + "=\"", StringComparison.Ordinal);
            if (i < 0) return "";
            int start = i + name.Length + 2;
            int end = node.IndexOf('"', start);
            if (end < 0) return "";
            return node.Substring(start, end - start);
        }

        private void ShareToDevice()
        {
            if (taskBusy) return;
            if (!EnsureConnected()) return;
            string text = editor.Text;
            if (text.Length == 0) { SetStatus(L.T("先输入或粘贴要发送的文本。"), StatusKind.Error); return; }
            if (text.Length > 60000)
            {
                SetStatus(L.T("分享方式不适合超长文本（超过 6 万字符），请使用剪贴板或保存文件。"), StatusKind.Error);
                return;
            }
            string serial = currentSerial;
            RunTask(L.T("正在打开设备分享面板…"), delegate
            {
                AdbResult r = adb.ShareText(serial, text);
                if (r.ExitCode != 0 || r.All.IndexOf("Error:", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    throw new Exception(L.T("设备没有可用的分享目标。") + Clean(r.All));
                }
                return null;
            }, delegate
            {
                SetStatus(L.T("已在设备上打开分享面板，请选择要发送到的应用。"), StatusKind.Online);
            });
        }

        private void SaveToDevice()
        {
            if (taskBusy) return;
            if (!EnsureConnected()) return;
            string text = editor.Text;
            if (text.Length == 0) { SetStatus(L.T("先输入或粘贴要发送的文本。"), StatusKind.Error); return; }
            string serial = currentSerial;
            RunTask(L.T("正在保存文件到设备…"), delegate
            {
                string tempDir = Path.Combine(Path.GetTempPath(), "AirLinkADB");
                Directory.CreateDirectory(tempDir);
                string name = "AirLink_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
                string local = Path.Combine(tempDir, name);
                File.WriteAllText(local, text, new UTF8Encoding(false));
                string remote = "/sdcard/Download/AirLink/" + name;
                AdbResult r = adb.SaveTextFile(serial, local, remote);
                try { File.Delete(local); } catch { }
                if (!r.Ok)
                {
                    throw new Exception(L.T("写入设备失败。") + Clean(r.All));
                }
                return remote;
            }, delegate(object result)
            {
                SetStatus(L.T("已保存到设备：") + (string)result, StatusKind.Online);
            });
        }

        private void SaveScreenshot()
        {
            if (taskBusy) return;
            if (!EnsureConnected()) return;
            string serial = currentSerial;
            RunTask(L.T("正在从设备截屏…"), delegate
            {
                string error;
                byte[] png = adb.Screenshot(serial, out error);
                if (png == null) throw new Exception(error);
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                if (string.IsNullOrEmpty(desktop)) desktop = AppDomain.CurrentDomain.BaseDirectory;
                string dir = Path.Combine(desktop, L.T("AirLink 截图"));
                Directory.CreateDirectory(dir);
                string path = Path.Combine(dir, "airlink_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png");
                File.WriteAllBytes(path, png);
                return path;
            }, delegate(object result)
            {
                string path = (string)result;
                SetStatus(L.T("截图已保存：") + path, StatusKind.Online);
                try { Process.Start("explorer.exe", "/select,\"" + path + "\""); } catch { }
            });
        }

        private void OpenScreenView()
        {
            if (!EnsureConnected()) return;
            if (screenView != null && !screenView.IsDisposed)
            {
                screenView.Activate();
                return;
            }

            string model = currentInfo != null && !string.IsNullOrEmpty(currentInfo.Model)
                ? currentInfo.Model : currentSerial;
            string resolution = currentInfo != null ? currentInfo.Resolution : "";
            ScreenViewForm viewer = new ScreenViewForm(adb, currentSerial, model, resolution);
            viewer.Owner = this;
            viewer.FormClosed += delegate
            {
                if (ReferenceEquals(screenView, viewer)) screenView = null;
            };
            screenView = viewer;
            viewer.Show();
            SetStatus(L.T("屏幕控制窗口已打开 · 高帧率优先，点击画面轻触，拖动滑动。"), StatusKind.Online);
        }

        private void CloseScreenView()
        {
            ScreenViewForm viewer = screenView;
            screenView = null;
            if (viewer != null && !viewer.IsDisposed)
            {
                try { viewer.Close(); } catch { }
            }
        }

        private void CopyDeviceInfo()
        {
            if (currentInfo == null)
            {
                SetStatus(L.T("还没有可复制的设备信息。"), StatusKind.Idle);
                return;
            }
            DeviceInfo i = currentInfo;
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(L.T("AirLink ADB 设备信息"));
            sb.AppendLine(L.T("型号：") + i.Model);
            sb.AppendLine(L.T("厂商：") + i.Manufacturer);
            sb.AppendLine(L.T("系统：Android ") + i.Android + "（SDK " + i.Sdk + "）");
            sb.AppendLine(L.T("架构：") + i.Abi);
            sb.AppendLine(L.T("分辨率：") + i.Resolution);
            sb.AppendLine(L.T("电池：") + i.Battery);
            sb.AppendLine(L.T("存储：") + i.Storage);
            sb.AppendLine("IP：" + i.Ip);
            sb.AppendLine(L.T("序列号：") + i.Serial);
            sb.AppendLine(L.T("连接：") + i.ConnectionLabel);
            try
            {
                Clipboard.SetText(sb.ToString());
                SetStatus(L.T("设备信息已复制到电脑剪贴板。"), StatusKind.Online);
            }
            catch (Exception ex)
            {
                SetStatus(L.T("复制失败：") + ex.Message, StatusKind.Error);
            }
        }

        private bool EnsureConnected()
        {
            if (!string.IsNullOrEmpty(currentSerial)) return true;
            SetStatus(L.T("请先连接一台设备。"), StatusKind.Error);
            ShowPage(0);
            ipBox.SelectAllText();
            return false;
        }

        private void ShowPage(int index)
        {
            if (pageConnect == null) return;
            currentPageIndex = index;
            pageConnect.Visible = index == 0;
            pageTransfer.Visible = index == 1;
            pageDevice.Visible = index == 2;
            pageTools.Visible = index == 3;
            pageApps.Visible = index == 4;
            pageStore.Visible = index == 5;
            pageFiles.Visible = index == 6;
            pageClean.Visible = index == 7;
            navConnect.Selected = index == 0;
            navTransfer.Selected = index == 1;
            navDevice.Selected = index == 2;
            navTools.Selected = index == 3;
            navApps.Selected = index == 4;
            navStore.Selected = index == 5;
            navFiles.Selected = index == 6;
            navClean.Selected = index == 7;
            if (index == 0)
            {
                headerTitle.Text = L.T("连接设备");
                headerSub.Text = L.T("通过 Wi-Fi 或 USB 引导，把 Android 设备接入工作台");
            }
            else if (index == 1)
            {
                headerTitle.Text = L.T("文字传输");
                headerSub.Text = L.T("把电脑上的文本送进设备剪贴板，支持中文与长文本");
            }
            else if (index == 2)
            {
                headerTitle.Text = L.T("设备信息");
                headerSub.Text = L.T("查看设备状态、屏幕控制、截屏与常用操作");
            }
            else if (index == 3)
            {
                headerTitle.Text = L.T("命令行 / 上传");
                headerSub.Text = L.T("执行 ADB Shell 命令，或把电脑文件上传到设备");
            }
            else if (index == 4)
            {
                headerTitle.Text = L.T("安装应用");
                headerSub.Text = L.T("安装本地 APK，查看、打开或卸载设备上已安装的应用");
            }
            else if (index == 5)
            {
                headerTitle.Text = L.T("应用市场");
                headerSub.Text = L.T("从官方源一键下载并安装常用应用，适合电视与盒子");
            }
            else if (index == 6)
            {
                headerTitle.Text = L.T("文件管理");
                headerSub.Text = L.T("浏览设备文件，下载到电脑或从电脑上传");
            }
            else
            {
                headerTitle.Text = L.T("清理无用文件");
                headerSub.Text = L.T("扫描缓存与临时文件，勾选后一键清理，释放设备空间");
            }
            if (index == 4 && currentSerial.Length > 0 && installedApps.Count == 0 && !taskBusy)
            {
                RefreshApps("");
            }
            if (index == 5 && !taskBusy)
            {
                FillStoreList();
                if (currentSerial.Length > 0 && installedApps.Count == 0) RefreshApps("");
            }
            if (index == 6 && currentSerial.Length > 0 && !taskBusy && (remoteEntries.Count == 0 || !volumesScanned))
            {
                LoadRemoteDir(currentRemotePath, "", true);
            }
            if (index == 7 && currentSerial.Length > 0 && !junkScanned && !taskBusy)
            {
                ScanJunkFiles();
            }
            if (index == 7 && currentSerial.Length == 0)
            {
                cleanStatusLabel.Text = L.T("还没连接设备。连上设备后再点「开始扫描」。");
                cleanStatusLabel.ForeColor = Theme.Amber;
            }
        }

        private void SetStatus(string message, StatusKind kind)
        {
            if (message == null) message = "";
            statusText.Text = message;
            Color c = kind == StatusKind.Online ? Theme.Green : (kind == StatusKind.Busy ? Theme.Amber : (kind == StatusKind.Error ? Theme.Red : Theme.TextMuted));
            statusText.ForeColor = c;
            statusDot.ForeColor = c;
            if (kind == StatusKind.Online && currentInfo != null)
            {
                UpdateHeaderPill(L.T("已连接"), StatusKind.Online);
            }
            else if (kind == StatusKind.Busy)
            {
                UpdateHeaderPill(taskBusy ? L.T("处理中") : L.T("已连接"), taskBusy ? StatusKind.Busy : StatusKind.Online);
            }
            else if (kind == StatusKind.Error)
            {
                UpdateHeaderPill(currentSerial.Length > 0 ? L.T("连接异常") : L.T("未连接"), currentSerial.Length > 0 ? StatusKind.Error : StatusKind.Idle);
            }
            else if (currentSerial.Length == 0 && !taskBusy)
            {
                UpdateHeaderPill(L.T("未连接"), StatusKind.Idle);
            }
            Log(message);
        }

        private void UpdateHeaderPill(string text, StatusKind kind)
        {
            if (headerPill == null) return;
            headerPill.SetState(text, kind);
            headerPill.Left = ContentW - 28 - headerPill.Width;
        }

        private void UpdateActionAvailability()
        {
            bool connected = currentSerial.Length > 0;
            bool can = connected && !taskBusy;
            if (sendBtn != null) sendBtn.Enabled = can;
            if (shareTile != null) shareTile.Enabled = can;
            if (saveTile != null) saveTile.Enabled = can;
            if (openTile != null) openTile.Enabled = can;
            if (screenshotBtn != null) screenshotBtn.Enabled = can;
            if (screenViewBtn != null) screenViewBtn.Enabled = can;
            if (copyInfoBtn != null) copyInfoBtn.Enabled = can;
            if (refreshInfoBtn != null) refreshInfoBtn.Enabled = can;
            if (disconnectBtn != null) disconnectBtn.Enabled = can;
            if (disconnectDeviceBtn != null) disconnectDeviceBtn.Enabled = can;
            if (runBtn != null) runBtn.Enabled = can;
            if (commandBox != null) commandBox.Enabled = !taskBusy;
            if (chooseFileBtn != null) chooseFileBtn.Enabled = !taskBusy;
            if (remotePathBox != null) remotePathBox.Enabled = !taskBusy;
            if (uploadBtn != null)
            {
                bool hasFile = selectedFilePath.Length > 0 && File.Exists(selectedFilePath);
                bool hasPath = remotePathBox != null && remotePathBox.Text.Trim().Length > 0;
                uploadBtn.Enabled = can && hasFile && hasPath;
            }
            if (chooseApkBtn != null) chooseApkBtn.Enabled = !taskBusy;
            if (installApkBtn != null)
            {
                bool hasApk = selectedApkPath.Length > 0 && File.Exists(selectedApkPath) &&
                              selectedApkPath.EndsWith(".apk", StringComparison.OrdinalIgnoreCase);
                installApkBtn.Enabled = can && hasApk;
            }
            if (refreshAppsBtn != null) refreshAppsBtn.Enabled = can;
            if (storeInstallBtn != null) storeInstallBtn.Enabled = can && SelectedStoreApp() != null;
            if (storeHomeBtn != null) storeHomeBtn.Enabled = SelectedStoreApp() != null;
            if (storeList != null) storeList.Enabled = !taskBusy;
            if (systemAppsToggle != null) systemAppsToggle.Enabled = can;
            if (appFilterBox != null) appFilterBox.Enabled = !taskBusy;
            if (openAppBtn != null)
            {
                openAppBtn.Enabled = can && appList != null && appList.SelectedItems.Count > 0;
            }
            if (uninstallAppBtn != null)
            {
                bool selectedThirdParty = false;
                if (appList != null && appList.SelectedItems.Count > 0)
                {
                    InstalledApp selectedApp = appList.SelectedItems[0].Tag as InstalledApp;
                    selectedThirdParty = selectedApp != null && !selectedApp.System;
                }
                uninstallAppBtn.Enabled = can && selectedThirdParty;
            }
            bool hasAppSelection = can && appList != null && appList.SelectedItems.Count > 0;
            if (clearCacheBtn != null) clearCacheBtn.Enabled = hasAppSelection;
            if (clearDataBtn != null) clearDataBtn.Enabled = hasAppSelection;
            if (forceStopBtn != null) forceStopBtn.Enabled = hasAppSelection;
            if (exportApkBtn != null) exportApkBtn.Enabled = hasAppSelection;
            if (connectBtn != null) connectBtn.Enabled = !taskBusy;
            if (usbBtn != null) usbBtn.Enabled = !taskBusy;
            if (refreshDevBtn != null) refreshDevBtn.Enabled = !taskBusy;
            if (autoTapToggle != null) autoTapToggle.Enabled = !taskBusy;

            bool hasEntry = fileList != null && fileList.SelectedItems.Count > 0;
            if (fileUpBtn != null) fileUpBtn.Enabled = can;
            if (fileRefreshBtn != null) fileRefreshBtn.Enabled = can;
            if (filePathBox != null) filePathBox.Enabled = !taskBusy;
            if (fileOpenBtn != null) fileOpenBtn.Enabled = can && hasEntry;
            if (fileDownloadBtn != null) fileDownloadBtn.Enabled = can && hasEntry;
            if (fileUploadBtn != null) fileUploadBtn.Enabled = can;
            if (fileNewFolderBtn != null) fileNewFolderBtn.Enabled = can;
            if (fileRenameBtn != null) fileRenameBtn.Enabled = can && hasEntry && fileList.SelectedItems.Count == 1;
            if (fileDeleteBtn != null) fileDeleteBtn.Enabled = can && hasEntry;
            if (fileCopyPathBtn != null) fileCopyPathBtn.Enabled = hasEntry;
            if (volumeSwitch != null) volumeSwitch.Enabled = !taskBusy;

            bool hasJunk = cleanList != null && cleanList.Items.Count > 0;
            int selectedJunk = cleanList == null ? 0 : MultiSelectCount();
            if (cleanScanBtn != null) cleanScanBtn.Enabled = can;
            if (cleanAllBtn != null) cleanAllBtn.Enabled = hasJunk;
            if (cleanNoneBtn != null) cleanNoneBtn.Enabled = hasJunk;
            if (cleanSafeBtn != null) cleanSafeBtn.Enabled = hasJunk;
            if (cleanRunBtn != null) cleanRunBtn.Enabled = can && selectedJunk > 0;
            if (cleanList != null) cleanList.Enabled = !taskBusy;
            if (cleanOpenBtn != null) cleanOpenBtn.Enabled = hasJunk;
        }

        private int MultiSelectCount()
        {
            int count = 0;
            for (int i = 0; i < junkEntries.Count; i++) if (junkEntries[i].Selected) count++;
            return count;
        }

        private void RunTask(string status, Func<object> work, Action<object> done)
        {
            if (taskBusy)
            {
                SetStatus(L.T("还有操作正在进行，请稍候…"), StatusKind.Busy);
                return;
            }
            taskBusy = true;
            SetStatus(status, StatusKind.Busy);
            UpdateActionAvailability();
            ThreadPool.QueueUserWorkItem(delegate
            {
                object result = null;
                Exception error = null;
                try { result = work(); }
                catch (Exception ex) { error = ex; }
                Post(delegate
                {
                    taskBusy = false;
                    if (closing) return;
                    if (error != null)
                    {
                        Log("ERROR " + error.Message);
                        SetStatus(L.T("操作失败：") + error.Message, StatusKind.Error);
                        if (bridgeServer != null && bridgePort > 0) CloseBridge(false);
                        UpdateActionAvailability();
                        return;
                    }
                    try
                    {
                        if (done != null) done(result);
                    }
                    catch (Exception ex2)
                    {
                        Log("ERROR callback " + ex2.Message);
                        SetStatus(L.T("操作失败：") + ex2.Message, StatusKind.Error);
                    }
                    UpdateActionAvailability();
                });
            });
        }

        private void Post(Action action)
        {
            if (closing || IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(action); } catch { }
        }

        private void CloseBridge(bool updateStatus)
        {
            if (bridgeTimer != null) bridgeTimer.Stop();
            if (bridgeServer != null)
            {
                try { bridgeServer.Stop(); } catch { }
                bridgeServer = null;
            }
            if (bridgePort > 0 && bridgeSerial.Length > 0)
            {
                try { adb.ReverseRemove(bridgeSerial, bridgePort); } catch { }
            }
            bridgePort = 0;
            bridgeSerial = "";
            if (updateStatus && currentSerial.Length == 0) SetStatus(L.T("已断开连接。"), StatusKind.Idle);
        }

        private void CloseBridgeNow()
        {
            if (bridgeTimer != null) bridgeTimer.Stop();
            if (bridgeServer != null) { try { bridgeServer.Stop(); } catch { } bridgeServer = null; }
            if (bridgePort > 0 && bridgeSerial.Length > 0)
            {
                try { adb.ReverseRemove(bridgeSerial, bridgePort); } catch { }
            }
            bridgePort = 0;
            bridgeSerial = "";
        }

        private void LoadConfig()
        {
            try
            {
                if (!File.Exists(configFile)) return;
                string[] lines = File.ReadAllLines(configFile, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    int eq = lines[i].IndexOf('=');
                    if (eq <= 0) continue;
                    string key = lines[i].Substring(0, eq).Trim();
                    string val = lines[i].Substring(eq + 1).Trim();
                    if (key == "lastIp") cfgLastIp = val;
                    else if (key == "lang") cfgLang = L.Parse(val);
                    else if (key == "lastPort")
                    {
                        int p;
                        if (int.TryParse(val, out p) && p > 0 && p < 65536) cfgLastPort = p;
                    }
                    else if (key == "autoTap") cfgAutoTap = val == "1";
                    else if (key == "lastSerial") cfgLastSerial = val;
                }
            }
            catch { }
        }

        private void SaveConfig()
        {
            try
            {
                Directory.CreateDirectory(configDir);
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("lastIp=" + ipBox.Text.Trim());
                sb.AppendLine("lastPort=" + portBox.Text.Trim());
                sb.AppendLine("autoTap=" + (autoTapToggle.Checked ? "1" : "0"));
                sb.AppendLine("lastSerial=" + currentSerial);
                sb.AppendLine("lang=" + L.Code(cfgLang));
                File.WriteAllText(configFile, sb.ToString(), new UTF8Encoding(false));
            }
            catch { }
        }

        private void Log(string message)
        {
            try
            {
                Directory.CreateDirectory(configDir);
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + message + Environment.NewLine;
                File.AppendAllText(logFile, line, Encoding.UTF8);
            }
            catch { }
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            closing = true;
            CloseScreenView();
            SaveConfig();
            CloseBridgeNow();
        }

        private static string Clean(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            text = text.Replace("\r", " ").Replace("\n", " ").Trim();
            if (text.Length > 220) text = text.Substring(0, 220) + "…";
            return text;
        }

        private static string Safe(string text)
        {
            return string.IsNullOrEmpty(text) ? "—" : text;
        }
    }
}