using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace AirLink
{
    internal enum StoreSource
    {
        Fdroid,
        Github
    }

    internal class StoreApp
    {
        public string Name = "";
        public string Package = "";
        public string Description = "";
        public StoreSource Source = StoreSource.Fdroid;
        public string Repo = "";
        public string AssetPattern = "";
        public string HomePage = "";

        public string SourceLabel
        {
            get
            {
                if (Source == StoreSource.Github) return L.T("GitHub 官方发布");
                return L.T("F-Droid 官方源");
            }
        }
    }

    internal static class AppStore
    {
        private const string FdroidRepo = "https://f-droid.org/repo/";
        private const string FdroidApi = "https://f-droid.org/api/v1/packages/";

        static AppStore()
        {
            EnableTls();
        }

        public static void EnableTls()
        {
            try
            {
                ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072 | (SecurityProtocolType)768;
            }
            catch { }
        }

        public static List<StoreApp> Catalog()
        {
            List<StoreApp> list = new List<StoreApp>();
            list.Add(Fdroid(L.T("VLC 播放器"), "org.videolan.vlc", L.T("几乎能播所有格式的视频与音频文件")));
            list.Add(Fdroid(L.T("Kodi 媒体中心"), "org.xbmc.kodi", L.T("把电视变成家庭影院，支持影视库与插件")));
            list.Add(Fdroid(L.T("Termux 终端"), "com.termux", L.T("设备上的 Linux 命令行环境，可跑脚本")));
            list.Add(Fdroid(L.T("F-Droid 商店"), "org.fdroid.fdroid", L.T("开源应用市场客户端，可自行浏览安装")));
            list.Add(Fdroid("NewPipe", "org.schabi.newpipe", L.T("轻量视频客户端，支持后台播放与下载")));
            list.Add(Fdroid("Aurora Store", "com.aurora.store", L.T("匿名浏览与下载 Google Play 应用")));
            list.Add(Fdroid("LocalSend", "org.localsend.localsend_app", L.T("局域网内手机与电脑互传文件")));
            list.Add(Fdroid("Neo Backup", "com.machiav3lli.backup", L.T("备份与恢复设备上的应用和数据")));
            list.Add(Fdroid("AntennaPod", "de.danoeh.antennapod", L.T("播客订阅与离线收听")));
            list.Add(Fdroid("Port Authority", "com.aaronjwood.portauthority", L.T("扫描局域网设备与开放端口")));
            list.Add(Github("SmartTube", "org.smarttube.stable", "yuliskov/SmartTube", L.T("电视端 YouTube 客户端，支持 4K 与去广告"),
                "^SmartTube_stable_.*_(universal|{abi})\\.apk$"));
            list.Add(Github("Jellyfin TV", "org.jellyfin.androidtv", "jellyfin/jellyfin-androidtv", L.T("自建影视库的电视端播放器"),
                "^jellyfin-androidtv-.*-release\\.apk$"));
            list.Add(Github("mpv-android", "is.xyz.mpv", "mpv-android/mpv-android", L.T("轻量硬解播放器，适合低配盒子"),
                "^app-default-(universal|{abi})-release\\.apk$"));
            return list;
        }

        private static StoreApp Fdroid(string name, string package, string description)
        {
            StoreApp app = new StoreApp();
            app.Name = name;
            app.Package = package;
            app.Description = description;
            app.Source = StoreSource.Fdroid;
            return app;
        }

        private static StoreApp Github(string name, string package, string repo, string description, string assetPattern)
        {
            StoreApp app = new StoreApp();
            app.Name = name;
            app.Package = package;
            app.Description = description;
            app.Source = StoreSource.Github;
            app.Repo = repo;
            app.AssetPattern = assetPattern;
            return app;
        }

        public static string Resolve(StoreApp app, string abi, out string version, out string error)
        {
            version = "";
            error = "";
            try
            {
                if (app.Source == StoreSource.Fdroid) return ResolveFdroid(app, out version, out error);
                return ResolveGithub(app, abi, out version, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return "";
            }
        }

        private static string ResolveFdroid(StoreApp app, out string version, out string error)
        {
            version = "";
            error = "";
            string json = HttpGet(FdroidApi + app.Package, "application/json");
            Match code = Regex.Match(json, "\"suggestedVersionCode\"\\s*:\\s*(\\d+)");
            if (!code.Success)
            {
                error = L.T("F-Droid 没有返回可下载版本");
                return "";
            }
            string versionCode = code.Groups[1].Value;

            MatchCollection entries = Regex.Matches(json,
                "\"versionName\"\\s*:\\s*\"([^\"]*)\"\\s*,\\s*\"versionCode\"\\s*:\\s*(\\d+)");
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Groups[2].Value == versionCode)
                {
                    version = entries[i].Groups[1].Value;
                    break;
                }
            }
            return FdroidRepo + app.Package + "_" + versionCode + ".apk";
        }

        private static string ResolveGithub(StoreApp app, string abi, out string version, out string error)
        {
            version = "";
            error = "";
            string json = HttpGet("https://api.github.com/repos/" + app.Repo + "/releases/latest", "application/vnd.github+json");
            Match tag = Regex.Match(json, "\"tag_name\"\\s*:\\s*\"([^\"]+)\"");
            if (tag.Success) version = tag.Groups[1].Value;
            if (!string.IsNullOrEmpty(abi) && !json.Contains(abi)) abi = "";

            MatchCollection assets = Regex.Matches(json, "\"browser_download_url\"\\s*:\\s*\"([^\"]+\\.apk)\"");
            if (assets.Count == 0)
            {
                error = L.T("这个发布里没有 APK 文件");
                return "";
            }
            List<string> urls = new List<string>();
            for (int i = 0; i < assets.Count; i++) urls.Add(assets[i].Groups[1].Value);

            string pattern = app.AssetPattern.Replace("{abi}", string.IsNullOrEmpty(abi) ? "universal" : abi);
            Regex match = new Regex(pattern, RegexOptions.IgnoreCase);
            for (int i = 0; i < urls.Count; i++)
            {
                string name = urls[i].Substring(urls[i].LastIndexOf('/') + 1);
                if (!match.IsMatch(name)) continue;
                if (pattern.Contains(abi) && !string.IsNullOrEmpty(abi) && name.IndexOf(abi, StringComparison.OrdinalIgnoreCase) < 0) continue;
                return urls[i];
            }
            return urls[0];
        }

        private static string HttpGet(string url, string accept)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.Timeout = 20000;
            request.ReadWriteTimeout = 20000;
            request.AllowAutoRedirect = true;
            request.UserAgent = "AirLinkADB/1.0";
            if (!string.IsNullOrEmpty(accept)) request.Accept = accept;
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }

        public static bool Download(string url, string targetPath, Action<int> progress, out string error)
        {
            error = "";
            string dir = Path.GetDirectoryName(targetPath);
            try
            {
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            }
            catch { }

            string temp = targetPath + ".part";
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                request.Timeout = 30000;
                request.ReadWriteTimeout = 30000;
                request.AllowAutoRedirect = true;
                request.UserAgent = "AirLinkADB/1.0";
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    long total = response.ContentLength;
                    if (total <= 0) total = -1;
                    using (Stream input = response.GetResponseStream())
                    using (FileStream output = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        byte[] buffer = new byte[131072];
                        long done = 0;
                        int lastPercent = -1;
                        while (true)
                        {
                            int read = input.Read(buffer, 0, buffer.Length);
                            if (read <= 0) break;
                            output.Write(buffer, 0, read);
                            done += read;
                            if (progress != null && total > 0)
                            {
                                int percent = (int)(done * 100 / total);
                                if (percent != lastPercent)
                                {
                                    lastPercent = percent;
                                    progress(percent);
                                }
                            }
                        }
                    }
                }

                if (!LooksLikeApk(temp))
                {
                    TryDelete(temp);
                    error = L.T("下载到的文件不是有效 APK");
                    return false;
                }
                if (File.Exists(targetPath)) File.Delete(targetPath);
                File.Move(temp, targetPath);
                if (progress != null) progress(100);
                return true;
            }
            catch (Exception ex)
            {
                TryDelete(temp);
                error = ex.Message;
                return false;
            }
        }

        private static bool LooksLikeApk(string path)
        {
            try
            {
                FileInfo info = new FileInfo(path);
                if (!info.Exists || info.Length < 4096) return false;
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    int a = fs.ReadByte();
                    int b = fs.ReadByte();
                    return a == 0x50 && b == 0x4B;
                }
            }
            catch
            {
                return false;
            }
        }

        public static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch { }
        }

        public static string CachePath(StoreApp app, string fileName)
        {
            return Path.Combine(Path.Combine(Path.GetTempPath(), "AirLinkApps"), SafeName(app.Name) + "_" + SafeName(fileName));
        }

        private static string SafeName(string value)
        {
            if (string.IsNullOrEmpty(value)) return "app";
            StringBuilder sb = new StringBuilder(value.Length);
            char[] bad = Path.GetInvalidFileNameChars();
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                bool ok = true;
                for (int j = 0; j < bad.Length; j++)
                {
                    if (c == bad[j]) { ok = false; break; }
                }
                sb.Append(ok ? c : '_');
            }
            return sb.ToString();
        }

        public static string FileNameFromUrl(string url)
        {
            try
            {
                int slash = url.LastIndexOf('/');
                string name = slash >= 0 ? url.Substring(slash + 1) : url;
                int q = name.IndexOf('?');
                if (q > 0) name = name.Substring(0, q);
                return name;
            }
            catch { return "app.apk"; }
        }
    }
}