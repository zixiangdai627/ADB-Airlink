using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AirLink
{
    internal class RemoteEntry
    {
        public string Name = "";
        public string FullPath = "";
        public bool IsDir;
        public bool IsLink;
        public long Size;
        public string Modified = "";
        public string Perms = "";

        public string SizeText
        {
            get
            {
                if (IsDir) return L.T("文件夹");
                return FormatSize(Size);
            }
        }

        public string KindText
        {
            get
            {
                if (IsDir) return L.T("文件夹");
                if (IsLink) return L.T("链接");
                return L.T("文件");
            }
        }

        public static string FormatSize(long bytes)
        {
            if (bytes < 0) return "—";
            if (bytes < 1024) return bytes + " B";
            double kb = bytes / 1024.0;
            if (kb < 1024) return kb.ToString("0.#") + " KB";
            double mb = kb / 1024.0;
            if (mb < 1024) return mb.ToString("0.#") + " MB";
            return (mb / 1024.0).ToString("0.##") + " GB";
        }
    }

    internal static class RemoteListing
    {
        // -rw-rw----  1 root sdcard_rw 8672 2026-11-21 17:57 name
        private static readonly Regex WithGroup = new Regex(
            "^([dlbcps-][rwxsStT-]{9})[.@+]?\\s+(\\d+)\\s+(\\S+)\\s+(\\S+)\\s+(\\d+)\\s+(\\d{4}-\\d{2}-\\d{2})\\s+(\\d{2}:\\d{2})\\s+(.*)$",
            RegexOptions.Compiled);

        // -rw-rw----  1 root 8672 2026-11-21 17:57 name
        private static readonly Regex WithoutGroup = new Regex(
            "^([dlbcps-][rwxsStT-]{9})[.@+]?\\s+(\\d+)\\s+(\\S+)\\s+(\\d+)\\s+(\\d{4}-\\d{2}-\\d{2})\\s+(\\d{2}:\\d{2})\\s+(.*)$",
            RegexOptions.Compiled);

        public static List<RemoteEntry> Parse(string output, string dir)
        {
            List<RemoteEntry> list = new List<RemoteEntry>();
            if (string.IsNullOrEmpty(output)) return list;
            string[] lines = output.Replace("\r", "").Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line.StartsWith("total ")) continue;
                Match m = WithGroup.Match(line);
                string perms, size, date, time, name;
                if (m.Success)
                {
                    perms = m.Groups[1].Value;
                    size = m.Groups[5].Value;
                    date = m.Groups[6].Value;
                    time = m.Groups[7].Value;
                    name = m.Groups[8].Value;
                }
                else
                {
                    m = WithoutGroup.Match(line);
                    if (!m.Success) continue;
                    perms = m.Groups[1].Value;
                    size = m.Groups[4].Value;
                    date = m.Groups[5].Value;
                    time = m.Groups[6].Value;
                    name = m.Groups[7].Value;
                }

                if (name == "." || name == "..") continue;
                bool isLink = perms[0] == 'l';
                if (isLink)
                {
                    int arrow = name.IndexOf(" -> ", StringComparison.Ordinal);
                    if (arrow > 0) name = name.Substring(0, arrow);
                }
                if (name.Length == 0) continue;

                RemoteEntry entry = new RemoteEntry();
                entry.Name = name;
                entry.Perms = perms;
                entry.IsLink = isLink;
                entry.IsDir = perms[0] == 'd';
                entry.Modified = date + " " + time;
                long parsed;
                entry.Size = long.TryParse(size, out parsed) ? parsed : 0;
                entry.FullPath = Join(dir, name);
                list.Add(entry);
            }
            list.Sort(delegate(RemoteEntry a, RemoteEntry b)
            {
                if (a.IsDir != b.IsDir) return a.IsDir ? -1 : 1;
                return string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase);
            });
            return list;
        }

        public static string Join(string dir, string name)
        {
            if (string.IsNullOrEmpty(dir)) dir = "/";
            if (dir.EndsWith("/")) return dir + name;
            return dir + "/" + name;
        }

        public static string Normalize(string path)
        {
            if (string.IsNullOrEmpty(path)) return "/";
            string p = path.Trim().Replace('\\', '/');
            if (!p.StartsWith("/")) p = "/" + p;
            while (p.Length > 1 && p.EndsWith("/")) p = p.Substring(0, p.Length - 1);
            return p;
        }

        public static string Parent(string path)
        {
            string p = Normalize(path);
            if (p == "/") return "/";
            int slash = p.LastIndexOf('/');
            if (slash <= 0) return "/";
            return p.Substring(0, slash);
        }

        public static string FirstError(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return L.T("目录不可访问");
            string[] lines = raw.Replace("\r", "").Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            string fallback = "";
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line.StartsWith("total ")) continue;
                if (line.StartsWith("ls: ", StringComparison.Ordinal)) line = line.Substring(4).Trim();
                if (line.IndexOf("Permission denied", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    line.IndexOf("No such file", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    line.IndexOf("Not a directory", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return line;
                }
                if (fallback.Length == 0) fallback = line;
            }
            return fallback.Length == 0 ? L.T("目录不可访问") : fallback;
        }

        public static List<string> ParseVolumes(string raw)
        {
            List<string> list = new List<string>();
            if (string.IsNullOrEmpty(raw)) return list;
            string[] lines = raw.Replace("\r", "").Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || !line.StartsWith("/")) continue;
                if (line.IndexOf("emulated", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (line.EndsWith("/self")) continue;
                bool known = false;
                for (int j = 0; j < list.Count; j++)
                {
                    if (list[j] == line) { known = true; break; }
                }
                if (!known) list.Add(line);
            }
            list.Sort(delegate(string a, string b)
            {
                bool pa = a.StartsWith("/storage/", StringComparison.OrdinalIgnoreCase);
                bool pb = b.StartsWith("/storage/", StringComparison.OrdinalIgnoreCase);
                if (pa != pb) return pa ? -1 : 1;
                return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
            });
            return list;
        }

        public static string ParseSpace(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string[] lines = raw.Replace("\r", "").Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = lines.Length - 1; i >= 0; i--)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line.StartsWith("Filesystem")) continue;
                string[] parts = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 4) continue;
                return L.T("剩余 ") + parts[3] + L.T(" · 共 ") + parts[1];
            }
            return "";
        }

        public static bool IsUnder(string path, string root)
        {
            if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(root)) return false;
            string p = Normalize(path);
            string r = Normalize(root);
            if (p == r) return true;
            if (!p.StartsWith(r, StringComparison.OrdinalIgnoreCase)) return false;
            return p.Length > r.Length && p[r.Length] == '/';
        }
    }

    internal class JunkEntry
    {
        public string Category = "";
        public string Path = "";
        public long Size;
        public bool Safe;
        public bool Selected;

        public string Name
        {
            get
            {
                int slash = Path.LastIndexOf('/');
                string name = slash >= 0 ? Path.Substring(slash + 1) : Path;
                if (name.Length == 0) name = Path;
                return name;
            }
        }

        public string Location
        {
            get
            {
                int slash = Path.LastIndexOf('/');
                return slash > 0 ? Path.Substring(0, slash) : "/";
            }
        }

        public string SizeText
        {
            get { return RemoteEntry.FormatSize(Size); }
        }
    }

    internal static class JunkListing
    {
        public static string CategoryLabel(string key)
        {
            switch (key)
            {
                case "cache": return L.T("缓存");
                case "thumbnails": return L.T("缩略图");
                case "temp": return L.T("临时文件");
                case "trash": return L.T("回收站");
                case "apk": return L.T("安装包");
                case "adbtmp": return L.T("ADB 临时");
                default: return key;
            }
        }

        public static List<JunkEntry> Parse(string raw)
        {
            List<JunkEntry> list = new List<JunkEntry>();
            if (string.IsNullOrEmpty(raw)) return list;
            string[] lines = raw.Replace("\r", "").Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                string[] parts = line.Split('|');
                if (parts.Length < 4) continue;
                long kb;
                if (!long.TryParse(parts[0], out kb)) continue;
                if (kb <= 0) continue;
                JunkEntry entry = new JunkEntry();
                entry.Size = kb * 1024;
                entry.Category = JunkListing.CategoryLabel(parts[1].Trim());
                entry.Safe = parts[2].Trim() == "1";
                entry.Path = parts[3].Trim();
                if (entry.Path.Length == 0 || entry.Path == "/sdcard") continue;
                entry.Selected = entry.Safe;
                list.Add(entry);
            }
            list.Sort(delegate(JunkEntry a, JunkEntry b)
            {
                if (a.Size != b.Size) return b.Size.CompareTo(a.Size);
                return string.Compare(a.Path, b.Path, StringComparison.OrdinalIgnoreCase);
            });
            return list;
        }
    }

    internal class PromptForm : Form
    {
        private readonly TextBox _box;
        private readonly Label _hint;

        public PromptForm(string title, string label, string initial, string hint)
        {
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Theme.Card;
            ForeColor = Theme.Text;
            ClientSize = new Size(430, 168);
            Font = Theme.FontBody;

            Label caption = new Label();
            caption.Text = label;
            caption.SetBounds(20, 16, 390, 20);
            caption.ForeColor = Theme.TextMuted;
            caption.Font = Theme.FontSmall;
            Controls.Add(caption);

            _box = new TextBox();
            _box.Text = initial ?? "";
            _box.SetBounds(20, 40, 390, 26);
            _box.BackColor = Theme.Input;
            _box.ForeColor = Theme.Text;
            _box.BorderStyle = BorderStyle.FixedSingle;
            _box.Font = Theme.FontBody;
            Controls.Add(_box);

            _hint = new Label();
            _hint.Text = hint ?? "";
            _hint.SetBounds(20, 72, 390, 18);
            _hint.ForeColor = Theme.TextFaint;
            _hint.Font = Theme.FontTiny;
            Controls.Add(_hint);

            FlatButton ok = new FlatButton();
            ok.Text = L.T("确定");
            ok.Kind = ButtonKind.Primary;
            ok.SetBounds(234, 108, 86, 36);
            ok.Click += delegate { DialogResult = DialogResult.OK; Close(); };
            Controls.Add(ok);

            FlatButton cancel = new FlatButton();
            cancel.Text = L.T("取消");
            cancel.Kind = ButtonKind.Ghost;
            cancel.SetBounds(326, 108, 84, 36);
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancel);

            AcceptButton = null;
            KeyPreview = true;
            KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { DialogResult = DialogResult.OK; Close(); }
                else if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
            };
            Shown += delegate { _box.Focus(); _box.SelectAll(); };
        }

        public string Value
        {
            get { return _box.Text.Trim(); }
        }

        public static string Ask(IWin32Window owner, string title, string label, string initial, string hint)
        {
            using (PromptForm form = new PromptForm(title, label, initial, hint))
            {
                if (form.ShowDialog(owner) != DialogResult.OK) return null;
                return form.Value;
            }
        }
    }
}