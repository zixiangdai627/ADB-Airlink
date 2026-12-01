using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace AirLink
{
    internal static class TestHarness
    {
        private static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            AdbClient adb = new AdbClient(AdbClient.DefaultAdbPath());
            Console.WriteLine("ADB: " + adb.AdbPath);
            AdbResult st = adb.StartServer();
            Console.WriteLine("start-server: " + st.ExitCode + " " + OneLine(st.All));
            List<AdbDevice> devices = adb.Devices();
            Console.WriteLine("devices: " + devices.Count);
            for (int i = 0; i < devices.Count; i++)
                Console.WriteLine("  " + devices[i].Serial + "  " + devices[i].State + "  " + devices[i].Model);

            AdbDevice dev = adb.FindOnline(args.Length > 0 ? args[0] : "");
            if (dev == null)
            {
                Console.WriteLine("NO ONLINE DEVICE");
                return 2;
            }
            Console.WriteLine("selected: " + dev.Serial);
            AdbResult wake = adb.WakeDevice(dev.Serial);
            Console.WriteLine("wake: " + wake.ExitCode);

            DeviceInfo info = adb.GetInfo(dev.Serial, "无线");
            Console.WriteLine("info model=" + info.Model + " android=" + info.Android + " sdk=" + info.Sdk + " res=" + info.Resolution + " bat=" + info.Battery + " storage=" + info.Storage + " ip=" + info.Ip);
            if (string.IsNullOrEmpty(info.Model) || info.Model == "—") return 3;

            string text = "中文测试 Hello 123\n第二行 <tag> & \"quote\"\n" + new string('长', 300);
            Console.WriteLine("bridge test, chars=" + text.Length);
            TextBridgeServer server = new TextBridgeServer(text, info.Model);
            Console.WriteLine("server port=" + server.Port + " token=" + server.Token);
            AdbResult rev = adb.ReverseAdd(dev.Serial, server.Port);
            Console.WriteLine("reverse: " + rev.ExitCode + " " + OneLine(rev.All));
            if (!rev.Ok)
            {
                server.Stop();
                return 4;
            }
            string url = "http://127.0.0.1:" + server.Port + "/t/" + server.Token;
            AdbResult open = adb.OpenUrl(dev.Serial, url);
            Console.WriteLine("open: " + open.ExitCode + " " + OneLine(open.All));
            for (int i = 0; i < 30 && server.PageHits == 0; i++) Thread.Sleep(250);
            Console.WriteLine("page hits=" + server.PageHits);
            if (server.PageHits == 0)
            {
                adb.ReverseRemove(dev.Serial, server.Port);
                server.Stop();
                return 5;
            }
            Thread.Sleep(700);
            bool copied = false;
            string xml = DumpUi(adb, dev.Serial);
            Console.WriteLine("ui xml len=" + (xml == null ? 0 : xml.Length));
            int x, y;
            if (FindTextCenter(xml, "复制到剪贴板", out x, out y))
            {
                Console.WriteLine("tap " + x + "," + y);
                adb.Tap(dev.Serial, x, y);
                Thread.Sleep(900);
                string after = DumpUi(adb, dev.Serial);
                copied = after != null && after.IndexOf("已复制", StringComparison.Ordinal) >= 0;
                Console.WriteLine("after copied=" + copied);
            }
            adb.ReverseRemove(dev.Serial, server.Port);
            server.Stop();

            string share = "分享测试 中文 456";
            AdbResult sr = adb.ShareText(dev.Serial, share);
            Console.WriteLine("share: " + sr.ExitCode + " " + OneLine(sr.All));
            adb.Shell(dev.Serial, "input keyevent KEYCODE_BACK");
            adb.Shell(dev.Serial, "input keyevent KEYCODE_HOME");

            string temp = Path.Combine(Path.GetTempPath(), "airlink_test.txt");
            File.WriteAllText(temp, "保存文件测试 中文", new UTF8Encoding(false));
            string remote = "/sdcard/Download/AirLink/airlink_test.txt";
            AdbResult save = adb.SaveTextFile(dev.Serial, temp, remote);
            Console.WriteLine("save: " + save.ExitCode + " " + OneLine(save.All));
            try { File.Delete(temp); } catch { }
            AdbResult check = adb.Shell(dev.Serial, "ls -l " + remote);
            Console.WriteLine("ls: " + check.ExitCode + " " + OneLine(check.All));

            string err;
            byte[] png = adb.Screenshot(dev.Serial, out err);
            Console.WriteLine("screenshot: " + (png == null ? "FAIL " + err : png.Length + " bytes"));
            Console.WriteLine("RESULT copied=" + copied + " share=" + sr.Ok + " save=" + save.Ok + " screenshot=" + (png != null));
            return (copied && sr.Ok && save.Ok && png != null) ? 0 : 6;
        }

        private static string DumpUi(AdbClient adb, string serial)
        {
            string[] paths = new string[] { "/sdcard/airlink_test_ui.xml", "/data/local/tmp/airlink_test_ui.xml" };
            for (int i = 0; i < paths.Length; i++)
            {
                adb.Shell(serial, "rm -f " + paths[i]);
                AdbResult dump = adb.Shell(serial, "uiautomator dump " + paths[i]);
                AdbResult cat = adb.Shell(serial, "cat " + paths[i]);
                if (cat.Ok && cat.Out.IndexOf("<hierarchy", StringComparison.Ordinal) >= 0) return cat.Out;
            }
            return "";
        }

        private static bool FindTextCenter(string xml, string target, out int x, out int y)
        {
            x = 0;
            y = 0;
            if (string.IsNullOrEmpty(xml)) return false;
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
                    Match m = Regex.Match(GetAttr(node, "bounds"), "\\[(-?\\d+),(-?\\d+)\\]\\[(-?\\d+),(-?\\d+)\\]");
                    if (m.Success)
                    {
                        int x1 = int.Parse(m.Groups[1].Value);
                        int y1 = int.Parse(m.Groups[2].Value);
                        int x2 = int.Parse(m.Groups[3].Value);
                        int y2 = int.Parse(m.Groups[4].Value);
                        x = (x1 + x2) / 2;
                        y = (y1 + y2) / 2;
                        return true;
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

        private static string OneLine(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace("\r", " ").Replace("\n", " ").Trim();
            if (s.Length > 180) s = s.Substring(0, 180) + "...";
            return s;
        }
    }
}