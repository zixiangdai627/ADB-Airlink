using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AirLink
{
    internal static class Theme
    {
        // Core palette
        public static readonly Color Bg = Color.FromArgb(10, 14, 22);
        public static readonly Color BgDeep = Color.FromArgb(8, 11, 18);
        public static readonly Color Title = Color.FromArgb(11, 16, 25);
        public static readonly Color Sidebar = Color.FromArgb(13, 18, 28);
        public static readonly Color Card = Color.FromArgb(20, 26, 38);
        public static readonly Color CardTop = Color.FromArgb(23, 31, 46);
        public static readonly Color CardHover = Color.FromArgb(26, 35, 50);
        public static readonly Color Input = Color.FromArgb(12, 18, 30);
        public static readonly Color Border = Color.FromArgb(35, 44, 61);
        public static readonly Color BorderSoft = Color.FromArgb(28, 36, 51);
        public static readonly Color BorderFocus = Color.FromArgb(91, 140, 255);
        public static readonly Color InputBorder = Color.FromArgb(40, 51, 70);

        public static readonly Color Text = Color.FromArgb(233, 239, 250);
        public static readonly Color TextMuted = Color.FromArgb(146, 160, 181);
        public static readonly Color TextFaint = Color.FromArgb(94, 109, 132);

        public static readonly Color Accent = Color.FromArgb(91, 140, 255);
        public static readonly Color AccentHover = Color.FromArgb(112, 157, 255);
        public static readonly Color Accent2 = Color.FromArgb(123, 108, 255);
        public static readonly Color Green = Color.FromArgb(50, 213, 131);
        public static readonly Color Amber = Color.FromArgb(255, 181, 71);
        public static readonly Color Red = Color.FromArgb(255, 107, 107);

        public static readonly Font FontH1 = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font FontH2 = new Font("Microsoft YaHei UI", 12.5F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font FontH3 = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font FontBody = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontSmall = new Font("Microsoft YaHei UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontTiny = new Font("Microsoft YaHei UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontBrand = new Font("Microsoft YaHei UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font FontMono = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font FontNumber = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font FontNumberSmall = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);

        public static Font UiFont(float size, FontStyle style)
        {
            return new Font("Microsoft YaHei UI", size, style, GraphicsUnit.Point);
        }

        public static GraphicsPath RoundedRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = Math.Max(0.1F, radius * 2F);
            if (radius <= 0.1F)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180F, 90F);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270F, 90F);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0F, 90F);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90F, 90F);
            path.CloseFigure();
            return path;
        }

        public static Color Blend(Color a, Color b, float amount)
        {
            if (amount < 0F) amount = 0F;
            if (amount > 1F) amount = 1F;
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * amount),
                (int)(a.G + (b.G - a.G) * amount),
                (int)(a.B + (b.B - a.B) * amount));
        }

        public static Color Alpha(Color color, int alpha)
        {
            return Color.FromArgb(Math.Max(0, Math.Min(255, alpha)), color);
        }

        public static void DrawText(Graphics g, string text, Font font, Color color, Rectangle bounds)
        {
            TextRenderer.DrawText(g, text, font, bounds, color,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        }

        public static void DrawTextCenter(Graphics g, string text, Font font, Color color, Rectangle bounds)
        {
            TextRenderer.DrawText(g, text, font, bounds, color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        }

        public static string Ellipsis(string text, int maxChars)
        {
            if (string.IsNullOrEmpty(text)) return "";
            if (text.Length <= maxChars) return text;
            return text.Substring(0, maxChars - 1) + "…";
        }
    }
}