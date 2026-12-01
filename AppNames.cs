using System;
using System.Collections.Generic;
using System.Text;

namespace AirLink
{
    internal static class AppNames
    {
        private static readonly Dictionary<string, string> Known =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "android", "Android 系统" },
            { "android.rockchip.update.service", "Rockchip 系统更新" },
            { "bin.mt.plus", "MT管理器" },
            { "com.adups.fota", "Adups 系统升级" },
            { "com.andoridxh.store", "AndoridXH 应用商店" },
            { "com.android.backupconfirm", "备份确认" },
            { "com.android.bluetooth", "蓝牙" },
            { "com.android.bookmarkprovider", "浏览器书签" },
            { "com.android.calculator2", "计算器" },
            { "com.android.camera2", "相机" },
            { "com.android.captiveportallogin", "Wi-Fi 登录页" },
            { "com.android.certinstaller", "证书安装器" },
            { "com.android.chensen.fota", "辰森系统升级" },
            { "com.android.chrome", "Chrome 浏览器" },
            { "com.android.companiondevicemanager", "配套设备管理" },
            { "com.android.cts.ctsshim", "CTS 测试组件" },
            { "com.android.cts.priv.ctsshim", "CTS 私有测试组件" },
            { "com.android.defcontainer", "默认容器" },
            { "com.android.documentsui", "文件" },
            { "com.android.dreams.basic", "基础屏保" },
            { "com.android.externalstorage", "外部存储" },
            { "com.android.gallery", "相册" },
            { "com.android.htmlviewer", "HTML 查看器" },
            { "com.android.inputdevices", "输入设备" },
            { "com.android.inputmethod.latin", "Android 键盘" },
            { "com.android.inputmethod.pinyin", "拼音输入法" },
            { "com.android.keychain", "密钥链" },
            { "com.android.location.fused", "融合定位" },
            { "com.android.music", "音乐" },
            { "com.android.pacprocessor", "代理脚本" },
            { "com.android.printspooler", "打印服务" },
            { "com.android.providers.calendar", "日历存储" },
            { "com.android.providers.contacts", "联系人存储" },
            { "com.android.providers.downloads", "下载管理" },
            { "com.android.providers.media", "媒体存储" },
            { "com.android.providers.partnerbookmarks", "合作方书签" },
            { "com.android.providers.settings", "设置存储" },
            { "com.android.providers.tv", "电视数据" },
            { "com.android.providers.userdictionary", "用户词典" },
            { "com.android.provision", "设备初始化" },
            { "com.android.proxyhandler", "代理处理" },
            { "com.android.rockchip", "Rockchip 系统服务" },
            { "com.android.se", "安全元件" },
            { "com.android.settings", "系统设置" },
            { "com.android.sharedstoragebackup", "共享存储备份" },
            { "com.android.shell", "Shell 命令" },
            { "com.android.statementservice", "应用链接验证" },
            { "com.android.systemui", "系统界面" },
            { "com.android.tv.settings", "电视设置" },
            { "com.android.vending", "Google Play 商店" },
            { "com.android.vpndialogs", "VPN 对话框" },
            { "com.android.wallpaperbackup", "壁纸备份" },
            { "com.cghs.stresstest", "压力测试" },
            { "com.chinamobile.mcloudtv2", "中国移动云盘 TV" },
            { "com.droidlogic.mboxlauncher", "电视桌面" },
            { "com.example.changeled", "指示灯控制" },
            { "com.ftest", "工厂测试" },
            { "com.google.android.apps.docs.editors.docs", "Google 文档" },
            { "com.google.android.backuptransport", "Google 备份传输" },
            { "com.google.android.configupdater", "Google 配置更新" },
            { "com.google.android.ext.services", "Google 扩展服务" },
            { "com.google.android.ext.shared", "Google 共享组件" },
            { "com.google.android.gms", "Google Play 服务" },
            { "com.google.android.gms.policy_sidecar_aps", "Google 服务策略组件" },
            { "com.google.android.googlequicksearchbox", "Google 搜索" },
            { "com.google.android.gsf", "Google 服务框架" },
            { "com.google.android.onetimeinitializer", "Google 初始化" },
            { "com.google.android.packageinstaller", "软件包安装器" },
            { "com.google.android.partnersetup", "Google 合作伙伴设置" },
            { "com.google.android.platform.telemetry", "Google 平台遥测" },
            { "com.google.android.syncadapters.contacts", "Google 联系人同步" },
            { "com.google.android.tts", "Google 文字转语音" },
            { "com.google.android.youtube.tv", "YouTube TV" },
            { "com.liajt.otaapk", "OTA 升级" },
            { "com.microsoft.emmx", "Microsoft Edge" },
            { "com.netflix.mediaclient", "Netflix" },
            { "com.rockchip.devicetest", "Rockchip 设备测试" },
            { "com.rockchip.wfd", "Rockchip 无线投屏" },
            { "com.rockchips.dlna", "Rockchip DLNA" },
            { "com.rockchips.mediacenter", "Rockchip 媒体中心" },
            { "com.tencent.wetype", "微信输入法" },
            { "com.termux", "Termux 终端" },
            { "com.waxrain.airplaydmr", "AirPlay 接收器" },
            { "com.www.productdeclare", "产品声明" },
            { "com.xiaodianshi.tv.yst", "小电视影视" },
            { "com.xytv.tvhd", "XYTV 高清影视" },
            { "com.ystv", "云视听" },
            { "org.xbmc.kodi", "Kodi 媒体中心" },
            { "org.zwanoo.android.speedtest", "Speedtest 测速" },
            { "tv.ifvod.classic", "iFun 影视" }
        };

        public static string Get(string package)
        {
            if (string.IsNullOrEmpty(package)) return L.T("未知应用");
            string name;
            if (Known.TryGetValue(package, out name)) return Localize(name);
            return Fallback(package);
        }

        private static string Localize(string zhName)
        {
            if (L.Current == Lang.Chinese) return zhName;
            string[] row;
            if (!AppNameStrings.Map.TryGetValue(zhName, out row)) return zhName;
            int index = (int)L.Current - 1;
            if (index < 0 || index >= row.Length) return zhName;
            string value = row[index];
            return string.IsNullOrEmpty(value) ? zhName : value;
        }

        private static string Fallback(string package)
        {
            if (package.StartsWith("com.android.", StringComparison.OrdinalIgnoreCase))
                return L.T("系统组件 · ") + Pretty(package.Substring(12));
            if (package.StartsWith("com.google.android.", StringComparison.OrdinalIgnoreCase))
                return L.T("Google 组件 · ") + Pretty(package.Substring(19));
            if (package.StartsWith("com.google.", StringComparison.OrdinalIgnoreCase))
                return "Google · " + Pretty(package.Substring(11));
            if (package.StartsWith("com.tencent.", StringComparison.OrdinalIgnoreCase))
                return L.T("腾讯 · ") + Pretty(package.Substring(12));
            if (package.StartsWith("com.rockchip.", StringComparison.OrdinalIgnoreCase))
                return "Rockchip · " + Pretty(package.Substring(13));
            if (package.StartsWith("com.rockchips.", StringComparison.OrdinalIgnoreCase))
                return "Rockchip · " + Pretty(package.Substring(14));
            if (package.StartsWith("com.droidlogic.", StringComparison.OrdinalIgnoreCase))
                return "DroidLogic · " + Pretty(package.Substring(15));
            return Pretty(package);
        }

        private static string Pretty(string value)
        {
            string[] parts = (value ?? "").Split(new char[] { '.', '_', '-' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return L.T("未知应用");
            int start = parts.Length > 2 ? parts.Length - 2 : 0;
            StringBuilder sb = new StringBuilder();
            for (int i = start; i < parts.Length; i++)
            {
                if (i > start) sb.Append(' ');
                string p = parts[i];
                if (p.Length == 0) continue;
                sb.Append(char.ToUpperInvariant(p[0]));
                if (p.Length > 1) sb.Append(p.Substring(1));
            }
            return sb.Length == 0 ? L.T("未知应用") : sb.ToString();
        }
    }
}