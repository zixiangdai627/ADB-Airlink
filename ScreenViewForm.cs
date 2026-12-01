using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace AirLink
{
    internal class ScreenViewForm : Form
    {
        private readonly AdbClient adb;
        private readonly string serial;
        private readonly string model;
        private readonly string resolution;

        private Panel toolbar;
        private Panel statusBar;
        private Panel controlBar;
        private Panel viewport;
        private PictureBox picture;
        private Panel overlay;
        private Label overlayTitle;
        private Label overlaySub;
        private Label titleLabel;
        private Label subtitleLabel;
        private Label statusDot;
        private Label statusLabel;
        private Label hintLabel;
        private Label controlHint;
        private FlatButton pauseBtn;
        private FlatButton saveBtn;
        private FlatButton fullBtn;
        private FlatButton backBtn;
        private FlatButton homeBtn;
        private FlatButton menuBtn;
        private FlatButton volDownBtn;
        private FlatButton volUpBtn;
        private FlatButton controlToggle;

        private Thread worker;
        private volatile bool stop;
        private volatile bool paused;
        private bool hasFrame;
        private DateTime lastFrameAt;
        private double fps;
        private int failures;
        private bool fullscreen;
        private bool remote = true;
        private bool dragging;
        private Point dragStart;
        private Point dragStartDevice;
        private FormBorderStyle oldBorder;
        private FormWindowState oldState;
        private bool oldToolbarVisible;
        private bool oldStatusVisible;
        private bool oldControlVisible;

        private string ffmpegPath = "";
        private string streamSize = "960x540";
        private bool streamMode;
        private int deviceWidth;
        private int deviceHeight;
        private Process streamAdb;
        private Process streamFfmpeg;
        private readonly object streamLock = new object();
        private DateTime lastStreamPost = DateTime.MinValue;

        public ScreenViewForm(AdbClient adb, string serial, string model, string resolution)
        {
            this.adb = adb;
            this.serial = serial;
            this.model = string.IsNullOrEmpty(model) ? serial : model;
            this.resolution = resolution ?? "";
            Match dm = Regex.Match(this.resolution, @"(\d+)\s*[×xX]\s*(\d+)");
            if (dm.Success)
            {
                int.TryParse(dm.Groups[1].Value, out deviceWidth);
                int.TryParse(dm.Groups[2].Value, out deviceHeight);
            }

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = L.T("屏幕控制 · ") + this.model;
            ClientSize = new Size(1040, 680);
            MinimumSize = new Size(760, 520);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.BgDeep;
            Font = Theme.FontBody;
            DoubleBuffered = true;
            KeyPreview = true;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            BuildUi();
            Shown += delegate { StartWorker(); };
            FormClosing += OnFormClosing;
            KeyDown += OnViewerKeyDown;
        }

        public string Serial
        {
            get { return serial; }
        }

        private void BuildUi()
        {
            viewport = new Panel();
            viewport.Dock = DockStyle.Fill;
            viewport.BackColor = Color.Black;
            Controls.Add(viewport);

            picture = new PictureBox();
            picture.Dock = DockStyle.Fill;
            picture.BackColor = Color.Black;
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            picture.Cursor = Cursors.Cross;
            picture.MouseDown += OnPictureMouseDown;
            picture.MouseMove += OnPictureMouseMove;
            picture.MouseUp += OnPictureMouseUp;
            viewport.Controls.Add(picture);

            overlay = new Panel();
            overlay.Dock = DockStyle.Fill;
            overlay.BackColor = Theme.BgDeep;
            overlay.Resize += delegate { CenterOverlay(); };
            viewport.Controls.Add(overlay);
            overlay.BringToFront();

            overlayTitle = new Label();
            overlayTitle.Text = L.T("正在连接设备画面…");
            overlayTitle.Font = Theme.FontH2;
            overlayTitle.ForeColor = Theme.Text;
            overlayTitle.BackColor = Color.Transparent;
            overlayTitle.TextAlign = ContentAlignment.MiddleCenter;
            overlayTitle.AutoSize = false;
            overlay.Controls.Add(overlayTitle);

            overlaySub = new Label();
            overlaySub.Text = L.T("高帧率模式首次连接可能需要 2–3 秒");
            overlaySub.Font = Theme.FontSmall;
            overlaySub.ForeColor = Theme.TextMuted;
            overlaySub.BackColor = Color.Transparent;
            overlaySub.TextAlign = ContentAlignment.MiddleCenter;
            overlaySub.AutoSize = false;
            overlay.Controls.Add(overlaySub);
            CenterOverlay();

            controlBar = new Panel();
            controlBar.Dock = DockStyle.Bottom;
            controlBar.Height = 50;
            controlBar.BackColor = Theme.Title;
            controlBar.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(Theme.BorderSoft, 1F))
                {
                    e.Graphics.DrawLine(p, 16, 0, controlBar.Width - 16, 0);
                }
            };
            Controls.Add(controlBar);

            backBtn = MakeControlButton(L.T("返回"), 16, 9, 62, 30);
            homeBtn = MakeControlButton(L.T("主页"), 84, 9, 62, 30);
            menuBtn = MakeControlButton(L.T("菜单"), 152, 9, 62, 30);
            volDownBtn = MakeControlButton(L.T("音量−"), 220, 9, 64, 30);
            volUpBtn = MakeControlButton(L.T("音量+"), 290, 9, 64, 30);
            controlToggle = MakeControlButton(L.T("控制：开"), 364, 9, 92, 30);
            controlToggle.Kind = ButtonKind.Secondary;
            controlBar.Controls.Add(backBtn);
            controlBar.Controls.Add(homeBtn);
            controlBar.Controls.Add(menuBtn);
            controlBar.Controls.Add(volDownBtn);
            controlBar.Controls.Add(volUpBtn);
            controlBar.Controls.Add(controlToggle);

            controlHint = new Label();
            controlHint.Text = L.T("点击画面 = 轻触 · 按住拖动 = 滑动");
            controlHint.Font = Theme.FontTiny;
            controlHint.ForeColor = Theme.TextFaint;
            controlHint.BackColor = Color.Transparent;
            controlHint.TextAlign = ContentAlignment.MiddleRight;
            controlHint.AutoEllipsis = true;
            controlHint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            controlHint.SetBounds(ClientSize.Width - 18 - 270, 0, 270, 50);
            controlBar.Controls.Add(controlHint);

            backBtn.Click += delegate { SendKeyAsync("4"); };
            homeBtn.Click += delegate { SendKeyAsync("3"); };
            menuBtn.Click += delegate { SendKeyAsync("82"); };
            volDownBtn.Click += delegate { SendKeyAsync("25"); };
            volUpBtn.Click += delegate { SendKeyAsync("24"); };
            controlToggle.Click += delegate { SetRemoteEnabled(!remote); };

            statusBar = new Panel();
            statusBar.Dock = DockStyle.Bottom;
            statusBar.Height = 32;
            statusBar.BackColor = Theme.Title;
            statusBar.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(Theme.BorderSoft, 1F))
                {
                    e.Graphics.DrawLine(p, 16, 0, statusBar.Width - 16, 0);
                }
            };
            Controls.Add(statusBar);

            statusDot = new Label();
            statusDot.Text = "●";
            statusDot.Font = Theme.UiFont(8F, FontStyle.Regular);
            statusDot.ForeColor = Theme.Amber;
            statusDot.BackColor = Color.Transparent;
            statusDot.SetBounds(16, 1, 14, 30);
            statusBar.Controls.Add(statusDot);

            statusLabel = new Label();
            statusLabel.Text = L.T("正在连接屏幕…");
            statusLabel.Font = Theme.FontSmall;
            statusLabel.ForeColor = Theme.TextMuted;
            statusLabel.BackColor = Color.Transparent;
            statusLabel.AutoEllipsis = true;
            statusLabel.SetBounds(32, 0, 470, 32);
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            statusBar.Controls.Add(statusLabel);

            hintLabel = new Label();
            hintLabel.Text = L.T("F11 全屏 · Esc 退出");
            hintLabel.Font = Theme.FontTiny;
            hintLabel.ForeColor = Theme.TextFaint;
            hintLabel.BackColor = Color.Transparent;
            hintLabel.TextAlign = ContentAlignment.MiddleRight;
            hintLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            hintLabel.SetBounds(ClientSize.Width - 230, 0, 214, 32);
            statusBar.Controls.Add(hintLabel);

            toolbar = new Panel();
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 64;
            toolbar.BackColor = Theme.Title;
            toolbar.Paint += PaintToolbar;
            toolbar.Resize += delegate { LayoutToolbar(); };
            Controls.Add(toolbar);

            titleLabel = new Label();
            titleLabel.Text = L.T("屏幕控制");
            titleLabel.Font = Theme.FontH2;
            titleLabel.ForeColor = Theme.Text;
            titleLabel.BackColor = Color.Transparent;
            titleLabel.AutoSize = false;
            titleLabel.SetBounds(18, 7, 420, 26);
            toolbar.Controls.Add(titleLabel);

            subtitleLabel = new Label();
            subtitleLabel.Text = this.model + (this.resolution.Length > 0 ? "  ·  " + this.resolution : "") + L.T("  ·  高帧率画面，可直接点击控制");
            subtitleLabel.Font = Theme.FontSmall;
            subtitleLabel.ForeColor = Theme.TextMuted;
            subtitleLabel.BackColor = Color.Transparent;
            subtitleLabel.AutoSize = false;
            subtitleLabel.AutoEllipsis = true;
            subtitleLabel.SetBounds(18, 33, 420, 20);
            toolbar.Controls.Add(subtitleLabel);

            pauseBtn = new FlatButton();
            pauseBtn.Text = L.T("暂停");
            pauseBtn.Kind = ButtonKind.Secondary;
            pauseBtn.SetBounds(0, 14, 88, 36);
            pauseBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pauseBtn.Click += delegate { TogglePause(); };
            toolbar.Controls.Add(pauseBtn);

            saveBtn = new FlatButton();
            saveBtn.Text = L.T("保存画面");
            saveBtn.Kind = ButtonKind.Secondary;
            saveBtn.SetBounds(0, 14, 104, 36);
            saveBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            saveBtn.Click += delegate { SaveFrame(); };
            toolbar.Controls.Add(saveBtn);

            fullBtn = new FlatButton();
            fullBtn.Text = L.T("全屏");
            fullBtn.Kind = ButtonKind.Primary;
            fullBtn.SetBounds(0, 14, 80, 36);
            fullBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            fullBtn.Click += delegate { ToggleFullscreen(); };
            toolbar.Controls.Add(fullBtn);

            LayoutToolbar();
        }

        private FlatButton MakeControlButton(string text, int x, int y, int w, int h)
        {
            FlatButton b = new FlatButton();
            b.Text = text;
            b.Kind = ButtonKind.Secondary;
            b.SetBounds(x, y, w, h);
            return b;
        }

        private void PaintToolbar(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, toolbar.Width, toolbar.Height),
                       Color.FromArgb(15, 21, 33), Color.FromArgb(11, 16, 25), 0F))
            {
                e.Graphics.FillRectangle(b, toolbar.ClientRectangle);
            }
            using (Pen p = new Pen(Theme.BorderSoft, 1F))
            {
                e.Graphics.DrawLine(p, 16, toolbar.Height - 1, toolbar.Width - 16, toolbar.Height - 1);
            }
        }

        private void LayoutToolbar()
        {
            if (toolbar == null || pauseBtn == null) return;
            int right = toolbar.ClientSize.Width - 18;
            fullBtn.Left = right - fullBtn.Width;
            saveBtn.Left = fullBtn.Left - 10 - saveBtn.Width;
            pauseBtn.Left = saveBtn.Left - 10 - pauseBtn.Width;
            titleLabel.Width = Math.Max(220, pauseBtn.Left - 32);
            subtitleLabel.Width = Math.Max(220, pauseBtn.Left - 32);
        }

        private void CenterOverlay()
        {
            if (overlay == null || overlayTitle == null) return;
            int cy = overlay.ClientSize.Height / 2;
            overlayTitle.SetBounds(24, cy - 38, Math.Max(120, overlay.ClientSize.Width - 48), 34);
            overlaySub.SetBounds(24, cy + 2, Math.Max(120, overlay.ClientSize.Width - 48), 26);
        }

        private void StartWorker()
        {
            if (worker != null) return;
            stop = false;
            ffmpegPath = FindFfmpeg();
            streamSize = PickStreamSize(resolution);
            worker = new Thread(CaptureLoop);
            worker.IsBackground = true;
            worker.Name = "AirLinkScreenView";
            worker.Start();
        }

        private void CaptureLoop()
        {
            if (!string.IsNullOrEmpty(ffmpegPath))
            {
                try
                {
                    StreamLoop();
                    if (stop) return;
                }
                catch (Exception ex)
                {
                    if (stop) return;
                    streamMode = false;
                    PostInfo(L.T("高帧率模式不可用，已切换到截图模式：") + ex.Message);
                }
            }
            ScreenshotLoop();
        }

        private void ScreenshotLoop()
        {
            while (!stop)
            {
                if (paused)
                {
                    Thread.Sleep(120);
                    continue;
                }

                string error = "";
                byte[] png = null;
                try
                {
                    png = adb.Screenshot(serial, out error);
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                }
                if (stop) return;

                if (png != null && png.Length > 0)
                {
                    failures = 0;
                    streamMode = false;
                    PostFrame(png);
                }
                else
                {
                    failures++;
                    PostError(string.IsNullOrEmpty(error) ? L.T("截屏失败") : error);
                }

                int delay = png != null ? 50 : 1000;
                for (int i = 0; i < delay; i += 50)
                {
                    if (stop) return;
                    Thread.Sleep(50);
                }
            }
        }

        private void StreamLoop()
        {
            while (!stop)
            {
                int frames = 0;
                try
                {
                    frames = RunStreamSession();
                }
                catch (Exception)
                {
                    if (stop) return;
                    throw;
                }
                if (stop) return;
                if (frames == 0) throw new Exception(L.T("设备没有返回视频画面"));
                Thread.Sleep(600);
            }
        }

        private int RunStreamSession()
        {
            Process adbProc = null;
            Process ffProc = null;
            try
            {
                adbProc = StartAdbStream();
                ffProc = StartFfmpeg();
                lock (streamLock)
                {
                    streamAdb = adbProc;
                    streamFfmpeg = ffProc;
                }

                Process adbForCopy = adbProc;
                Process ffForCopy = ffProc;
                Thread copy = new Thread(delegate()
                {
                    Pump(adbForCopy.StandardOutput.BaseStream, ffForCopy.StandardInput.BaseStream);
                });
                copy.IsBackground = true;
                copy.Name = "AirLinkH264Pump";
                copy.Start();

                int frames = ReadJpegFrames(ffProc.StandardOutput.BaseStream);
                return frames;
            }
            finally
            {
                lock (streamLock)
                {
                    if (streamAdb == adbProc) streamAdb = null;
                    if (streamFfmpeg == ffProc) streamFfmpeg = null;
                }
                KillProcess(adbProc);
                KillProcess(ffProc);
            }
        }

        private Process StartAdbStream()
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = adb.AdbPath;
            psi.Arguments = "-s " + serial + " exec-out screenrecord --output-format=h264 --bit-rate 4000000 --size " +
                            streamSize + " --time-limit 180 -";
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.EnvironmentVariables["ANDROID_ADB_SERVER_PORT"] = AdbClient.ServerPort.ToString();
            Process p = new Process();
            p.StartInfo = psi;
            p.ErrorDataReceived += delegate { };
            p.Start();
            p.BeginErrorReadLine();
            return p;
        }

        private Process StartFfmpeg()
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = ffmpegPath;
            psi.Arguments = "-hide_banner -loglevel error -fflags nobuffer -probesize 32768 -f h264 -i pipe:0 " +
                            "-vsync 0 -f image2pipe -vcodec mjpeg -q:v 4 pipe:1";
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardInput = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            Process p = new Process();
            p.StartInfo = psi;
            p.ErrorDataReceived += delegate { };
            p.Start();
            p.BeginErrorReadLine();
            return p;
        }

        private void Pump(Stream from, Stream to)
        {
            byte[] buffer = new byte[65536];
            try
            {
                while (!stop)
                {
                    int n = from.Read(buffer, 0, buffer.Length);
                    if (n <= 0) break;
                    to.Write(buffer, 0, n);
                    to.Flush();
                }
            }
            catch { }
            finally
            {
                try { to.Close(); } catch { }
            }
        }

        private int ReadJpegFrames(Stream input)
        {
            byte[] buffer = new byte[65536];
            MemoryStream frame = null;
            int prev = -1;
            int count = 0;
            while (!stop)
            {
                int n;
                try { n = input.Read(buffer, 0, buffer.Length); }
                catch { break; }
                if (n <= 0) break;
                for (int i = 0; i < n; i++)
                {
                    byte b = buffer[i];
                    if (frame == null)
                    {
                        if (prev == 0xFF && b == 0xD8)
                        {
                            frame = new MemoryStream();
                            frame.WriteByte(0xFF);
                            frame.WriteByte(0xD8);
                        }
                    }
                    else
                    {
                        frame.WriteByte(b);
                        if (prev == 0xFF && b == 0xD9)
                        {
                            byte[] jpg = frame.ToArray();
                            frame.Dispose();
                            frame = null;
                            count++;
                            if (!paused)
                            {
                                DateTime now = DateTime.UtcNow;
                                if (lastStreamPost == DateTime.MinValue ||
                                    (now - lastStreamPost).TotalMilliseconds >= 40)
                                {
                                    lastStreamPost = now;
                                    PostJpeg(jpg);
                                }
                            }
                        }
                        else if (frame.Length > 8 * 1024 * 1024)
                        {
                            frame.Dispose();
                            frame = null;
                        }
                    }
                    prev = b;
                }
            }
            if (frame != null) frame.Dispose();
            return count;
        }

        private void PostJpeg(byte[] jpg)
        {
            Bitmap bmp = null;
            try
            {
                using (MemoryStream ms = new MemoryStream(jpg))
                using (Image tmp = Image.FromStream(ms))
                {
                    bmp = new Bitmap(tmp);
                }
            }
            catch
            {
                return;
            }
            try
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    streamMode = true;
                    BeginInvoke(new Action<Bitmap>(ShowBitmap), new object[] { bmp });
                }
                else
                {
                    bmp.Dispose();
                }
            }
            catch
            {
                bmp.Dispose();
            }
        }

        private static string FindFfmpeg()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            List<string> candidates = new List<string>();
            candidates.Add(Path.Combine(baseDir, "ffmpeg.exe"));
            candidates.Add(Path.Combine(baseDir, "ffmpeg", "ffmpeg.exe"));
            candidates.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "bilibili", "ffmpeg", "ffmpeg.exe"));
            candidates.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Programs", "ffmpeg", "ffmpeg.exe"));
            foreach (string path in candidates)
            {
                try { if (File.Exists(path)) return path; }
                catch { }
            }
            string pathEnv = Environment.GetEnvironmentVariable("PATH");
            if (!string.IsNullOrEmpty(pathEnv))
            {
                foreach (string dir in pathEnv.Split(';'))
                {
                    try
                    {
                        if (dir.Trim().Length == 0) continue;
                        string p = Path.Combine(dir.Trim(), "ffmpeg.exe");
                        if (File.Exists(p)) return p;
                    }
                    catch { }
                }
            }
            return "";
        }

        private static string PickStreamSize(string deviceResolution)
        {
            Match m = Regex.Match(deviceResolution ?? "", @"(\d+)\s*[×xX]\s*(\d+)");
            if (m.Success)
            {
                int w, h;
                if (int.TryParse(m.Groups[1].Value, out w) && int.TryParse(m.Groups[2].Value, out h) && h > w)
                {
                    return "540x960";
                }
            }
            return "960x540";
        }

        private void KillProcess(Process p)
        {
            if (p == null) return;
            try
            {
                if (!p.HasExited) p.Kill();
            }
            catch { }
            try { p.Dispose(); } catch { }
        }

        private void StopStreamProcesses()
        {
            Process a = null;
            Process f = null;
            lock (streamLock)
            {
                a = streamAdb;
                f = streamFfmpeg;
                streamAdb = null;
                streamFfmpeg = null;
            }
            KillProcess(a);
            KillProcess(f);
        }

        private void PostFrame(byte[] png)
        {
            try
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke(new Action<byte[]>(ShowFrame), new object[] { png });
                }
            }
            catch { }
        }

        private void PostError(string message)
        {
            try
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke(new Action<string>(ShowError), new object[] { message });
                }
            }
            catch { }
        }

        private void PostInfo(string message)
        {
            try
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke(new Action<string>(ShowInfo), new object[] { message });
                }
            }
            catch { }
        }

        private void ShowInfo(string message)
        {
            if (stop || IsDisposed) return;
            statusLabel.Text = message;
            statusLabel.ForeColor = Theme.Amber;
            statusDot.ForeColor = Theme.Amber;
        }

        private void ShowFrame(byte[] png)
        {
            if (stop || IsDisposed) return;
            Bitmap bmp = null;
            try
            {
                using (MemoryStream ms = new MemoryStream(png))
                using (Image tmp = Image.FromStream(ms))
                {
                    bmp = new Bitmap(tmp);
                }
            }
            catch
            {
                return;
            }
            streamMode = false;
            ShowBitmap(bmp);
        }

        private void ShowBitmap(Bitmap bmp)
        {
            if (stop || IsDisposed)
            {
                bmp.Dispose();
                return;
            }
            if (paused)
            {
                bmp.Dispose();
                return;
            }

            Image old = picture.Image;
            picture.Image = bmp;
            if (old != null) old.Dispose();
            hasFrame = true;
            overlay.Visible = false;

            DateTime now = DateTime.UtcNow;
            if (lastFrameAt != DateTime.MinValue)
            {
                double dt = (now - lastFrameAt).TotalSeconds;
                if (dt > 0.01)
                {
                    double instant = 1.0 / dt;
                    fps = fps <= 0 ? instant : fps * 0.7 + instant * 0.3;
                }
            }
            lastFrameAt = now;
            string rate = fps > 0 ? string.Format(L.T("{0:0.0} 帧/秒 · "), fps) : L.T("首帧 · ");
            statusLabel.Text = rate + bmp.Width + " × " + bmp.Height + (streamMode ? L.T("  ·  高帧率") : L.T("  ·  截图模式"));
            statusLabel.ForeColor = Theme.Green;
            statusDot.ForeColor = Theme.Green;
            failures = 0;
        }

        private void ShowError(string message)
        {
            if (stop || IsDisposed) return;
            string oneLine = (message ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
            if (oneLine.Length > 160) oneLine = oneLine.Substring(0, 160) + "…";
            if (!hasFrame)
            {
                overlay.Visible = true;
                overlay.BringToFront();
                overlayTitle.Text = failures > 1 ? L.T("暂时无法获取画面") : L.T("正在连接设备画面…");
                overlaySub.Text = oneLine;
            }
            statusLabel.Text = L.T("画面中断 · ") + oneLine;
            statusLabel.ForeColor = Theme.Red;
            statusDot.ForeColor = Theme.Red;
        }

        private void SetRemoteEnabled(bool enabled)
        {
            remote = enabled;
            controlToggle.Text = remote ? L.T("控制：开") : L.T("控制：关");
            controlToggle.Kind = remote ? ButtonKind.Secondary : ButtonKind.Ghost;
            backBtn.Enabled = remote;
            homeBtn.Enabled = remote;
            menuBtn.Enabled = remote;
            volDownBtn.Enabled = remote;
            volUpBtn.Enabled = remote;
            picture.Cursor = remote ? Cursors.Cross : Cursors.Default;
            controlHint.Text = remote
                ? L.T("点击画面 = 轻触 · 按住拖动 = 滑动")
                : L.T("控制已关闭 · 仅查看画面");
            if (!remote)
            {
                dragging = false;
                if (picture.Capture) picture.Capture = false;
            }
        }

        private Rectangle GetImageRect()
        {
            if (picture == null || picture.Image == null) return Rectangle.Empty;
            int cw = picture.ClientSize.Width;
            int ch = picture.ClientSize.Height;
            if (cw <= 0 || ch <= 0) return Rectangle.Empty;
            Image img = picture.Image;
            double scale = Math.Min((double)cw / img.Width, (double)ch / img.Height);
            int w = Math.Max(1, (int)Math.Round(img.Width * scale));
            int h = Math.Max(1, (int)Math.Round(img.Height * scale));
            return new Rectangle((cw - w) / 2, (ch - h) / 2, w, h);
        }

        private bool MapPoint(Point p, bool clampToImage, out int x, out int y)
        {
            x = 0;
            y = 0;
            if (picture == null || picture.Image == null) return false;
            Rectangle r = GetImageRect();
            if (r.IsEmpty) return false;
            if (!clampToImage && !r.Contains(p)) return false;
            int px = Math.Max(r.Left, Math.Min(r.Right - 1, p.X));
            int py = Math.Max(r.Top, Math.Min(r.Bottom - 1, p.Y));
            Image img = picture.Image;
            int dw = deviceWidth > 0 ? deviceWidth : img.Width;
            int dh = deviceHeight > 0 ? deviceHeight : img.Height;
            x = (int)((px - r.Left) * (dw - 1) / (double)Math.Max(1, r.Width - 1));
            y = (int)((py - r.Top) * (dh - 1) / (double)Math.Max(1, r.Height - 1));
            x = Math.Max(0, Math.Min(dw - 1, x));
            y = Math.Max(0, Math.Min(dh - 1, y));
            return true;
        }

        private void OnPictureMouseDown(object sender, MouseEventArgs e)
        {
            if (!remote || e.Button != MouseButtons.Left || picture.Image == null) return;
            int x, y;
            if (!MapPoint(e.Location, false, out x, out y)) return;
            dragging = true;
            dragStart = e.Location;
            dragStartDevice = new Point(x, y);
            picture.Capture = true;
        }

        private void OnPictureMouseMove(object sender, MouseEventArgs e)
        {
            // Reserved for a future drag preview. The final point is mapped on mouse-up.
        }

        private void OnPictureMouseUp(object sender, MouseEventArgs e)
        {
            if (!dragging) return;
            dragging = false;
            picture.Capture = false;
            int x2, y2;
            if (!MapPoint(e.Location, true, out x2, out y2)) return;
            int dx = e.X - dragStart.X;
            int dy = e.Y - dragStart.Y;
            if (Math.Abs(dx) + Math.Abs(dy) < 12)
            {
                SendTapAsync(x2, y2);
            }
            else
            {
                int duration = Math.Max(180, Math.Min(700, 120 + Math.Abs(dx) + Math.Abs(dy)));
                SendSwipeAsync(dragStartDevice.X, dragStartDevice.Y, x2, y2, duration);
            }
        }

        private void SendTapAsync(int x, int y)
        {
            if (!remote) return;
            ThreadPool.QueueUserWorkItem(delegate
            {
                try { adb.Tap(serial, x, y); } catch { }
            });
        }

        private void SendSwipeAsync(int x1, int y1, int x2, int y2, int duration)
        {
            if (!remote) return;
            ThreadPool.QueueUserWorkItem(delegate
            {
                try { adb.Swipe(serial, x1, y1, x2, y2, duration); } catch { }
            });
        }

        private void SendKeyAsync(string key)
        {
            if (!remote) return;
            ThreadPool.QueueUserWorkItem(delegate
            {
                try { adb.KeyEvent(serial, key); } catch { }
            });
        }

        private void TogglePause()
        {
            paused = !paused;
            pauseBtn.Text = paused ? L.T("继续") : L.T("暂停");
            if (paused)
            {
                statusLabel.Text = L.T("已暂停 · 最后一帧保留在窗口中");
                statusLabel.ForeColor = Theme.Amber;
                statusDot.ForeColor = Theme.Amber;
            }
            else
            {
                lastFrameAt = DateTime.MinValue;
                fps = 0;
                statusLabel.Text = L.T("正在恢复画面…");
                statusLabel.ForeColor = Theme.TextMuted;
                statusDot.ForeColor = Theme.Amber;
            }
        }

        private void SaveFrame()
        {
            if (!hasFrame || picture.Image == null)
            {
                MessageBox.Show(this, L.T("还没有收到设备画面，请稍等一下再保存。"), "AirLink ADB",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), L.T("AirLink 截图"));
                Directory.CreateDirectory(dir);
                string file = Path.Combine(dir, L.T("屏幕_") + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png");
                using (Bitmap copy = new Bitmap(picture.Image))
                {
                    copy.Save(file, ImageFormat.Png);
                }
                statusLabel.Text = L.T("已保存 · ") + Path.GetFileName(file);
                statusLabel.ForeColor = Theme.Green;
                statusDot.ForeColor = Theme.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, L.T("保存画面失败：") + ex.Message, "AirLink ADB",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ToggleFullscreen()
        {
            if (!fullscreen)
            {
                oldBorder = FormBorderStyle;
                oldState = WindowState;
                oldToolbarVisible = toolbar.Visible;
                oldStatusVisible = statusBar.Visible;
                oldControlVisible = controlBar.Visible;
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
                toolbar.Visible = false;
                statusBar.Visible = false;
                controlBar.Visible = false;
                fullscreen = true;
                fullBtn.Text = L.T("退出全屏");
            }
            else
            {
                FormBorderStyle = oldBorder;
                WindowState = oldState;
                toolbar.Visible = oldToolbarVisible;
                statusBar.Visible = oldStatusVisible;
                controlBar.Visible = oldControlVisible;
                fullscreen = false;
                fullBtn.Text = L.T("全屏");
                LayoutToolbar();
            }
        }

        private void OnViewerKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && fullscreen)
            {
                e.SuppressKeyPress = true;
                ToggleFullscreen();
            }
            else if (e.KeyCode == Keys.F11)
            {
                e.SuppressKeyPress = true;
                ToggleFullscreen();
            }
            else if (remote && e.KeyCode == Keys.Back)
            {
                e.SuppressKeyPress = true;
                SendKeyAsync("4");
            }
            else if (remote && e.KeyCode == Keys.Home)
            {
                e.SuppressKeyPress = true;
                SendKeyAsync("3");
            }
            else if (remote && e.KeyCode == Keys.Apps)
            {
                e.SuppressKeyPress = true;
                SendKeyAsync("82");
            }
        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            stop = true;
            StopStreamProcesses();
            try
            {
                if (worker != null && worker.IsAlive) worker.Join(400);
            }
            catch { }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                stop = true;
                StopStreamProcesses();
                if (picture != null && picture.Image != null)
                {
                    try { picture.Image.Dispose(); } catch { }
                    picture.Image = null;
                }
            }
            base.Dispose(disposing);
        }
    }
}
