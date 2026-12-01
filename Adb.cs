using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace AirLink
{
    internal class AdbResult
    {
        public int ExitCode;
        public string Out = "";
        public string Err = "";
        public bool TimedOut;

        public bool Ok
        {
            get { return !TimedOut && ExitCode == 0; }
        }

        public string All
        {
            get
            {
                if (string.IsNullOrEmpty(Err)) return Out;
                if (string.IsNullOrEmpty(Out)) return Err;
                return Out + Environment.NewLine + Err;
            }
        }
    }

    internal class AdbDevice
    {
        public string Serial = "";
        public string State = "";
        public string Model = "";
        public string Product = "";
        public string Device = "";
        public string TransportId = "";

        public bool Online
        {
            get { return State == "device"; }
        }

        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrEmpty(Model)) return Model;
                if (!string.IsNullOrEmpty(Product)) return Product;
                return Serial;
            }
        }
    }

    internal class DeviceInfo
    {
        public string Serial = "";
        public string Model = "";
        public string Manufacturer = "";
        public string Android = "";
        public string Sdk = "";
        public string Abi = "";
        public string Patch = "";
        public string Resolution = "";
        public string Battery = "";
        public string Storage = "";
        public string Ip = "";
        public string ConnectionLabel = "";
    }

    internal class AdbClient
    {
        public const int ServerPort = 16037;
        public string AdbPath;
        public int TimeoutMs = 20000;

        public AdbClient(string adbPath)
        {
            AdbPath = adbPath;
        }

        public static string DefaultAdbPath()
        {
            string local = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "adb", "adb.exe");
            if (File.Exists(local)) return local;
            string pf = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string candidate = Path.Combine(pf, "platform-tools", "adb.exe");
            if (File.Exists(candidate)) return candidate;
            return "adb.exe";
        }

        public AdbResult Run(params string[] args)
        {
            return RunWithTimeout(TimeoutMs, args);
        }

        public AdbResult RunWithTimeout(int timeoutMs, params string[] args)
        {
            AdbResult result = new AdbResult();
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = AdbPath;
                psi.Arguments = JoinArgs(args);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.WorkingDirectory = Path.GetDirectoryName(AdbPath) ?? AppDomain.CurrentDomain.BaseDirectory;
                psi.EnvironmentVariables["ANDROID_ADB_SERVER_PORT"] = ServerPort.ToString();

                using (Process p = new Process())
                {
                    p.StartInfo = psi;
                    p.Start();
                    string stdout = "";
                    string stderr = "";
                    Thread outThread = new Thread(delegate()
                    {
                        try { stdout = new StreamReader(p.StandardOutput.BaseStream, Encoding.UTF8).ReadToEnd(); }
                        catch { }
                    });
                    Thread errThread = new Thread(delegate()
                    {
                        try { stderr = new StreamReader(p.StandardError.BaseStream, Encoding.UTF8).ReadToEnd(); }
                        catch { }
                    });
                    outThread.IsBackground = true;
                    errThread.IsBackground = true;
                    outThread.Start();
                    errThread.Start();
                    if (!p.WaitForExit(timeoutMs))
                    {
                        result.TimedOut = true;
                        try { p.Kill(); } catch { }
                    }
                    outThread.Join(3000);
                    errThread.Join(3000);
                    result.Out = stdout ?? "";
                    result.Err = stderr ?? "";
                    if (!result.TimedOut)
                    {
                        try { result.ExitCode = p.ExitCode; } catch { result.ExitCode = -1; }
                    }
                    else
                    {
                        result.ExitCode = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                result.ExitCode = -1;
                result.Err = ex.Message;
            }
            return result;
        }

        public AdbResult RunBinary(params string[] args)
        {
            AdbResult result = new AdbResult();
            result.Out = "";
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = AdbPath;
                psi.Arguments = JoinArgs(args);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.WorkingDirectory = Path.GetDirectoryName(AdbPath) ?? AppDomain.CurrentDomain.BaseDirectory;
                psi.EnvironmentVariables["ANDROID_ADB_SERVER_PORT"] = ServerPort.ToString();

                using (Process p = new Process())
                {
                    p.StartInfo = psi;
                    p.Start();
                    MemoryStream ms = new MemoryStream();
                    Thread copy = new Thread(delegate()
                    {
                        try { p.StandardOutput.BaseStream.CopyTo(ms); } catch { }
                    });
                    string stderr = "";
                    Thread err = new Thread(delegate()
                    {
                        try { stderr = new StreamReader(p.StandardError.BaseStream, Encoding.UTF8).ReadToEnd(); } catch { }
                    });
                    copy.IsBackground = true;
                    err.IsBackground = true;
                    copy.Start();
                    err.Start();
                    if (!p.WaitForExit(30000))
                    {
                        result.TimedOut = true;
                        try { p.Kill(); } catch { }
                    }
                    copy.Join(5000);
                    err.Join(3000);
                    result.Err = stderr ?? "";
                    result.ExitCode = result.TimedOut ? -1 : p.ExitCode;
                    result.Out = Convert.ToBase64String(ms.ToArray());
                }
            }
            catch (Exception ex)
            {
                result.ExitCode = -1;
                result.Err = ex.Message;
            }
            return result;
        }

        public AdbResult StartServer()
        {
            return Run("start-server");
        }

        public List<AdbDevice> Devices()
        {
            List<AdbDevice> list = new List<AdbDevice>();
            AdbResult r = Run("devices", "-l");
            string[] lines = r.Out.Replace("\r", "").Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line.StartsWith("List of devices") || line.StartsWith("*")) continue;
                string[] parts = Regex.Split(line, "\\s+");
                if (parts.Length < 2) continue;
                AdbDevice d = new AdbDevice();
                d.Serial = parts[0];
                d.State = parts[1];
                for (int j = 2; j < parts.Length; j++)
                {
                    string p = parts[j];
                    if (p.StartsWith("model:")) d.Model = p.Substring(6);
                    else if (p.StartsWith("product:")) d.Product = p.Substring(8);
                    else if (p.StartsWith("device:")) d.Device = p.Substring(7);
                    else if (p.StartsWith("transport_id:")) d.TransportId = p.Substring(13);
                }
                list.Add(d);
            }
            return list;
        }

        public AdbDevice FindOnline(string preferred)
        {
            List<AdbDevice> list = Devices();
            if (!string.IsNullOrEmpty(preferred))
            {
                for (int i = 0; i < list.Count; i++)
                    if (list[i].Serial == preferred && list[i].Online) return list[i];
            }
            for (int i = 0; i < list.Count; i++)
                if (list[i].Online) return list[i];
            return null;
        }

        public AdbResult Connect(string host, int port)
        {
            string endpoint = host.Trim();
            if (endpoint.IndexOf(':') < 0) endpoint += ":" + port;
            return Run("connect", endpoint);
        }

        public bool WaitForOnline(string serial, int attempts)
        {
            for (int i = 0; i < attempts; i++)
            {
                Thread.Sleep(400);
                List<AdbDevice> list = Devices();
                for (int j = 0; j < list.Count; j++)
                {
                    if (list[j].Serial == serial)
                    {
                        if (list[j].Online) return true;
                        if (list[j].State == "unauthorized") return false;
                    }
                }
            }
            return false;
        }

        public AdbResult Disconnect(string serial)
        {
            return Run("disconnect", serial);
        }

        public AdbResult Shell(string serial, string command)
        {
            return Run("-s", serial, "shell", command);
        }

        public AdbResult ReverseAdd(string serial, int port)
        {
            return RunWithTimeout(8000, "-s", serial, "reverse", "tcp:" + port, "tcp:" + port);
        }

        public AdbResult ReverseRemove(string serial, int port)
        {
            return RunWithTimeout(3000, "-s", serial, "reverse", "--remove", "tcp:" + port);
        }

        public AdbResult WakeDevice(string serial)
        {
            Shell(serial, "input keyevent KEYCODE_WAKEUP");
            return Shell(serial, "wm dismiss-keyguard");
        }

        public AdbResult OpenUrl(string serial, string url)
        {
            return Shell(serial, "am start -a android.intent.action.VIEW -d " + url);
        }

        public AdbResult Tap(string serial, int x, int y)
        {
            return Shell(serial, "input tap " + x + " " + y);
        }

        public AdbResult Swipe(string serial, int x1, int y1, int x2, int y2, int durationMs)
        {
            return Shell(serial, "input swipe " + x1 + " " + y1 + " " + x2 + " " + y2 + " " + durationMs);
        }

        public AdbResult KeyEvent(string serial, string key)
        {
            return Shell(serial, "input keyevent " + key);
        }

        public AdbResult ShareText(string serial, string text)
        {
            if (text == null) text = "";
            string b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(text));
            string command = "TEXT=$(echo '" + b64 + "' | base64 -d); " +
                             "am start -a android.intent.action.SEND -t text/plain " +
                             "--es android.intent.extra.TEXT \"$TEXT\"";
            return Shell(serial, command);
        }

        public AdbResult SaveTextFile(string serial, string localPath, string remotePath)
        {
            AdbResult mk = Shell(serial, "mkdir -p /sdcard/Download/AirLink");
            AdbResult push = Run("-s", serial, "push", localPath, remotePath);
            if (!push.Ok && push.ExitCode != 0)
            {
                return push;
            }
            Shell(serial, "am broadcast -a android.intent.action.MEDIA_SCANNER_SCAN_FILE -d file://" + remotePath);
            if (mk.TimedOut) return mk;
            return push;
        }

        public AdbResult PushFile(string serial, string localPath, string remotePath)
        {
            if (string.IsNullOrEmpty(remotePath)) remotePath = "/sdcard/Download/AirLink/";
            if (remotePath.EndsWith("/")) remotePath += Path.GetFileName(localPath);
            int slash = remotePath.LastIndexOf('/');
            if (slash > 0)
            {
                string dir = remotePath.Substring(0, slash);
                AdbResult mk = Shell(serial, "mkdir -p " + ShellQuote(dir));
                if (!mk.Ok) return mk;
            }
            return RunWithTimeout(600000, "-s", serial, "push", localPath, remotePath);
        }

        public AdbResult ListPackages(string serial, bool thirdPartyOnly)
        {
            return RunWithTimeout(30000, "-s", serial, "shell",
                thirdPartyOnly ? "pm list packages -3" : "pm list packages");
        }

        public AdbResult ListDir(string serial, string path)
        {
            string target = string.IsNullOrEmpty(path) ? "/" : path;
            if (!target.EndsWith("/")) target = target + "/";
            return RunWithTimeout(30000, "-s", serial, "shell", "ls -laL " + ShellQuote(target) + " 2>&1");
        }

        public AdbResult PullFile(string serial, string remotePath, string localDir)
        {
            return RunWithTimeout(600000, "-s", serial, "pull", remotePath, localDir);
        }

        public AdbResult RemovePath(string serial, string remotePath)
        {
            return RunWithTimeout(60000, "-s", serial, "shell", "rm -rf " + ShellQuote(remotePath));
        }

        public AdbResult RenamePath(string serial, string from, string to)
        {
            return RunWithTimeout(30000, "-s", serial, "shell", "mv " + ShellQuote(from) + " " + ShellQuote(to));
        }

        public AdbResult MakeDir(string serial, string remotePath)
        {
            return RunWithTimeout(30000, "-s", serial, "shell", "mkdir -p " + ShellQuote(remotePath));
        }

        public AdbResult DiskUsage(string serial, string remotePath)
        {
            return RunWithTimeout(15000, "-s", serial, "shell", "df -h " + ShellQuote(remotePath) + " 2>&1");
        }

        public AdbResult ListVolumes(string serial)
        {
            const string script =
                "for d in /storage/* /mnt/media_rw/* /mnt/usb_storage/* /mnt/usb* /mnt/udisk* /mnt/extsd* /mnt/extSdCard*; do " +
                "[ -d \"$d\" ] || continue; " +
                "case \"$d\" in */emulated*|*/self*) continue;; esac; " +
                "echo \"$d\"; done; " +
                "cat /proc/mounts 2>/dev/null | while read dev mnt rest; do " +
                "case \"$mnt\" in /storage/*|/mnt/media_rw/*|/mnt/usb_storage/*|/mnt/usb*|/mnt/udisk*|/mnt/extsd*|/mnt/extSdCard*) " +
                "case \"$mnt\" in */emulated*|*/self*) ;; *) echo \"$mnt\";; esac;; esac; done";
            return RunWithTimeout(20000, "-s", serial, "shell", script + " 2>/dev/null");
        }

        public AdbResult InstallApk(string serial, string localPath)
        {
            return RunWithTimeout(180000, "-s", serial, "install", "-r", localPath);
        }

        public AdbResult UninstallPackage(string serial, string packageName)
        {
            return RunWithTimeout(60000, "-s", serial, "uninstall", packageName);
        }

        public AdbResult LaunchPackage(string serial, string packageName)
        {
            return Shell(serial, "monkey -p " + packageName + " -c android.intent.category.LAUNCHER 1");
        }

        private static string ShellQuote(string value)
        {
            if (value == null) return "''";
            return "'" + value.Replace("'", "'\\''") + "'";
        }

        public AdbResult ScanJunk(string serial)
        {
            const string script =
                "scan() { cat=\"$1\"; safe=\"$2\"; shift 2; " +
                "for p in \"$@\"; do [ -e \"$p\" ] || continue; " +
                "sz=$(du -sk \"$p\" 2>/dev/null | cut -f1); [ -z \"$sz\" ] && sz=0; " +
                "echo \"$sz|$cat|$safe|$p\"; done; }; " +
                "scan 'cache' 1 /sdcard/Android/data/*/cache /sdcard/Android/data/*/files/cache /sdcard/.cache; " +
                "scan 'thumbnails' 1 /sdcard/.thumbnails /sdcard/DCIM/.thumbnails /sdcard/Pictures/.thumbnails; " +
                "scan 'temp' 1 /sdcard/*.tmp /sdcard/*.temp /sdcard/*.log /sdcard/*.bak " +
                "/sdcard/Download/*.tmp /sdcard/Download/*.log /sdcard/Download/*.part /sdcard/Download/*.apk.part; " +
                "scan 'trash' 1 /sdcard/.trash /sdcard/.Trash* /sdcard/recyclebin /sdcard/.recycle; " +
                "scan 'apk' 0 /sdcard/*.apk /sdcard/Download/*.apk; " +
                "scan 'adbtmp' 1 /data/local/tmp/*";
            return RunWithTimeout(180000, "-s", serial, "shell", script);
        }

        public AdbResult RemoveMany(string serial, string[] paths)
        {
            if (paths == null || paths.Length == 0) return new AdbResult();
            StringBuilder sb = new StringBuilder("rm -rf");
            for (int i = 0; i < paths.Length; i++)
            {
                sb.Append(' ');
                sb.Append(ShellQuote(paths[i]));
            }
            return RunWithTimeout(300000, "-s", serial, "shell", sb.ToString());
        }

        public static bool IsSafePackageName(string packageName)
        {
            if (string.IsNullOrEmpty(packageName) || packageName.Length > 200) return false;
            for (int i = 0; i < packageName.Length; i++)
            {
                char c = packageName[i];
                bool ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') ||
                          c == '.' || c == '_' || c == '-';
                if (!ok) return false;
            }
            return true;
        }

        public AdbResult ClearAppCache(string serial, string packageName)
        {
            if (!IsSafePackageName(packageName)) return new AdbResult();
            string baseDir = "/sdcard/Android/data/" + packageName;
            const string script =
                "total=0; for d in {0}/cache {0}/files/cache {0}/files/tmp {0}/files/.cache; do " +
                "[ -d \"$d\" ] || continue; " +
                "sz=$(du -sk \"$d\" 2>/dev/null | cut -f1); [ -z \"$sz\" ] && sz=0; " +
                "find \"$d\" -mindepth 1 -maxdepth 1 -exec rm -rf {{}} + 2>/dev/null; " +
                "total=$((total+sz)); done; echo \"freed_kb=$total\"";
            string body = string.Format(script, baseDir);
            return RunWithTimeout(120000, "-s", serial, "shell", body);
        }

        public AdbResult ClearAppData(string serial, string packageName)
        {
            if (!IsSafePackageName(packageName)) return new AdbResult();
            return RunWithTimeout(120000, "-s", serial, "shell", "pm clear " + packageName);
        }

        public AdbResult ForceStopApp(string serial, string packageName)
        {
            if (!IsSafePackageName(packageName)) return new AdbResult();
            return RunWithTimeout(60000, "-s", serial, "shell", "am force-stop " + packageName);
        }

        public string GetApkPath(string serial, string packageName)
        {
            if (!IsSafePackageName(packageName)) return "";
            AdbResult r = Shell(serial, "pm path " + packageName);
            string[] lines = (r.Out ?? "").Replace("\r", "").Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.StartsWith("package:", StringComparison.Ordinal))
                {
                    return line.Substring("package:".Length).Trim();
                }
            }
            return "";
        }

        public AdbResult PullSingle(string serial, string remotePath, string localFile)
        {
            return RunWithTimeout(600000, "-s", serial, "pull", remotePath, localFile);
        }

        public string GetProp(string serial, string name)
        {
            AdbResult r = Shell(serial, "getprop " + name);
            return r.Out.Trim();
        }

        public DeviceInfo GetInfo(string serial, string connectionLabel)
        {
            DeviceInfo info = new DeviceInfo();
            info.Serial = serial;
            info.ConnectionLabel = connectionLabel ?? "";
            info.Model = GetProp(serial, "ro.product.model");
            info.Manufacturer = GetProp(serial, "ro.product.manufacturer");
            info.Android = GetProp(serial, "ro.build.version.release");
            info.Sdk = GetProp(serial, "ro.build.version.sdk");
            info.Abi = GetProp(serial, "ro.product.cpu.abi");
            info.Patch = GetProp(serial, "ro.build.version.security_patch");
            if (string.IsNullOrEmpty(info.Model)) info.Model = serial;

            AdbResult res = Shell(serial, "wm size");
            Match m = Regex.Match(res.Out, "(\\d+)\\s*x\\s*(\\d+)");
            if (m.Success) info.Resolution = m.Groups[1].Value + " × " + m.Groups[2].Value;
            else info.Resolution = L.T("未知");

            AdbResult bat = Shell(serial, "dumpsys battery");
            Match bm = Regex.Match(bat.Out, "level:\\s*(\\d+)");
            if (bm.Success) info.Battery = bm.Groups[1].Value + "%";
            else info.Battery = L.T("未知");

            AdbResult df = Shell(serial, "df -h /data");
            string storage = ParseDf(df.Out);
            info.Storage = string.IsNullOrEmpty(storage) ? L.T("未知") : storage;

            AdbResult ip = Shell(serial, "ip -f inet addr show wlan0");
            Match im = Regex.Match(ip.Out, "inet\\s+(\\d+\\.\\d+\\.\\d+\\.\\d+)");
            if (!im.Success)
            {
                ip = Shell(serial, "ip route");
                im = Regex.Match(ip.Out, "src\\s+(\\d+\\.\\d+\\.\\d+\\.\\d+)");
            }
            info.Ip = im.Success ? im.Groups[1].Value : L.T("未知");
            return info;
        }

        private static string ParseDf(string output)
        {
            if (string.IsNullOrEmpty(output)) return "";
            string[] lines = output.Replace("\r", "").Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length < 2) return "";
            string line = lines[lines.Length - 1].Trim();
            string[] parts = Regex.Split(line, "\\s+");
            if (parts.Length < 4) return "";
            // Filesystem Size Used Avail Use% Mounted
            string size = parts[1];
            string avail = parts[3];
            return L.T("可用 ") + avail + L.T(" / 共 ") + size;
        }

        public byte[] Screenshot(string serial, out string error)
        {
            error = "";
            AdbResult r = RunBinary("-s", serial, "exec-out", "screencap", "-p");
            if (!r.Ok)
            {
                error = string.IsNullOrEmpty(r.All) ? L.T("截屏失败") : r.All.Trim();
                return null;
            }
            try
            {
                byte[] data = Convert.FromBase64String(r.Out);
                if (data.Length < 8 || data[0] != 0x89 || data[1] != 0x50 || data[2] != 0x4E || data[3] != 0x47)
                {
                    error = L.T("设备返回的不是有效 PNG 图像");
                    return null;
                }
                return data;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return null;
            }
        }

        public static string JoinArgs(string[] args)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < args.Length; i++)
            {
                if (i > 0) sb.Append(' ');
                sb.Append(QuoteArg(args[i] ?? ""));
            }
            return sb.ToString();
        }

        public static string QuoteArg(string arg)
        {
            if (arg == null) arg = "";
            if (arg.Length > 0 && arg.IndexOfAny(new char[] { ' ', '\t', '\n', '\v', '"' }) < 0)
                return arg;
            StringBuilder sb = new StringBuilder();
            sb.Append('"');
            int backslashes = 0;
            for (int i = 0; i < arg.Length; i++)
            {
                char c = arg[i];
                if (c == '\\')
                {
                    backslashes++;
                }
                else if (c == '"')
                {
                    sb.Append('\\', backslashes * 2 + 1);
                    sb.Append('"');
                    backslashes = 0;
                }
                else
                {
                    if (backslashes > 0) sb.Append('\\', backslashes);
                    backslashes = 0;
                    sb.Append(c);
                }
            }
            if (backslashes > 0) sb.Append('\\', backslashes * 2);
            sb.Append('"');
            return sb.ToString();
        }
    }
}