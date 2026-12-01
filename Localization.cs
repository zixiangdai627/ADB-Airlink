using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace AirLink
{
    internal enum Lang
    {
        Chinese = 0,
        English = 1,
        French = 2,
        Italian = 3,
        German = 4,
        Spanish = 5,
        TraditionalChinese = 6
    }

    internal static class L
    {
        private static Lang _current = Lang.Chinese;
        private static readonly string[] Columns = new string[] { "en", "fr", "it", "de", "es", "hant" };

        public static Lang Current
        {
            get { return _current; }
        }

        public static void SetLang(Lang lang)
        {
            _current = lang;
        }

        public static string Name(Lang lang)
        {
            switch (lang)
            {
                case Lang.Chinese: return "简体中文";
                case Lang.English: return "English";
                case Lang.French: return "Français";
                case Lang.Italian: return "Italiano";
                case Lang.German: return "Deutsch";
                case Lang.Spanish: return "Español";
                case Lang.TraditionalChinese: return "繁體中文";
            }
            return "English";
        }

        public static string ShortName(Lang lang)
        {
            switch (lang)
            {
                case Lang.Chinese: return "中文";
                case Lang.English: return "EN";
                case Lang.French: return "FR";
                case Lang.Italian: return "IT";
                case Lang.German: return "DE";
                case Lang.Spanish: return "ES";
                case Lang.TraditionalChinese: return "繁";
            }
            return "EN";
        }

        public static string[] AllNames()
        {
            return new string[]
            {
                Name(Lang.Chinese), Name(Lang.English), Name(Lang.French),
                Name(Lang.Italian), Name(Lang.German), Name(Lang.Spanish),
                Name(Lang.TraditionalChinese)
            };
        }

        public static Lang Parse(string value)
        {
            if (string.IsNullOrEmpty(value)) return Lang.Chinese;
            string v = value.Trim().ToLowerInvariant();
            if (v == "zh" || v == "chs" || v == "zh-cn" || v == "zh-hans" || v == "0") return Lang.Chinese;
            if (v == "en" || v == "1") return Lang.English;
            if (v == "fr" || v == "2") return Lang.French;
            if (v == "it" || v == "3") return Lang.Italian;
            if (v == "de" || v == "4") return Lang.German;
            if (v == "es" || v == "5") return Lang.Spanish;
            if (v == "zh-tw" || v == "zh-hk" || v == "zh-hant" || v == "cht" || v == "6" || v == "hant" || v == "tw")
                return Lang.TraditionalChinese;
            return Lang.Chinese;
        }

        public static string Code(Lang lang)
        {
            switch (lang)
            {
                case Lang.Chinese: return "zh";
                case Lang.English: return "en";
                case Lang.French: return "fr";
                case Lang.Italian: return "it";
                case Lang.German: return "de";
                case Lang.Spanish: return "es";
                case Lang.TraditionalChinese: return "zh-tw";
            }
            return "zh";
        }

        public static Lang FromSystem()
        {
            string code = "";
            try
            {
                code = CultureInfo.CurrentUICulture.Name;
            }
            catch (Exception)
            {
                return Lang.Chinese;
            }
            if (string.IsNullOrEmpty(code)) return Lang.Chinese;
            string lower = code.ToLowerInvariant();
            if (lower.StartsWith("zh"))
            {
                if (lower.IndexOf("tw", StringComparison.Ordinal) >= 0 ||
                    lower.IndexOf("hk", StringComparison.Ordinal) >= 0 ||
                    lower.IndexOf("mo", StringComparison.Ordinal) >= 0 ||
                    lower.IndexOf("hant", StringComparison.Ordinal) >= 0)
                    return Lang.TraditionalChinese;
                return Lang.Chinese;
            }
            if (lower.StartsWith("en")) return Lang.English;
            if (lower.StartsWith("fr")) return Lang.French;
            if (lower.StartsWith("it")) return Lang.Italian;
            if (lower.StartsWith("de")) return Lang.German;
            if (lower.StartsWith("es")) return Lang.Spanish;
            return Lang.English;
        }

        public static bool IsLatin
        {
            get
            {
                return _current != Lang.Chinese && _current != Lang.TraditionalChinese;
            }
        }

        public static string T(string zh)
        {
            if (zh == null) return "";
            if (_current == Lang.Chinese) return zh;
            string[] row;
            if (!Strings.Map.TryGetValue(zh, out row)) return zh;
            int index = (int)_current - 1;
            if (index < 0 || index >= row.Length) return zh;
            string value = row[index];
            if (value == null || value.Length == 0) return zh;
            return value;
        }

        public static string F(string zh, params object[] args)
        {
            string template = T(zh);
            if (args == null || args.Length == 0) return template;
            try
            {
                return string.Format(template, args);
            }
            catch (FormatException)
            {
                return template;
            }
        }

        public static string T(string zh, Lang lang)
        {
            Lang saved = _current;
            _current = lang;
            try
            {
                return T(zh);
            }
            finally
            {
                _current = saved;
            }
        }
    }
}