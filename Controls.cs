using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AirLink
{
    internal enum ButtonKind
    {
        Primary,
        Secondary,
        Ghost,
        Danger
    }

    internal enum NavKind
    {
        Wifi,
        Text,
        Device,
        Terminal,
        Apps,
        Store,
        Files,
        Clean
    }

    internal enum StatusKind
    {
        Idle,
        Busy,
        Online,
        Error
    }

    internal enum TileIcon
    {
        Share,
        File,
        Globe
    }

    internal static class Icons
    {
        public static void Wifi(Graphics g, RectangleF r, Color color, float width)
        {
            using (Pen pen = new Pen(color, width))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                float cx = r.X + r.Width / 2F;
                float cy = r.Y + r.Height * 0.72F;
                for (int i = 0; i < 3; i++)
                {
                    float radius = r.Width * (0.15F + i * 0.17F);
                    RectangleF arc = new RectangleF(cx - radius, cy - radius, radius * 2F, radius * 2F);
                    g.DrawArc(pen, arc, 220F, 100F);
                }
                using (SolidBrush b = new SolidBrush(color))
                {
                    float d = Math.Max(2.4F, r.Width * 0.11F);
                    g.FillEllipse(b, cx - d / 2F, cy - d / 2F, d, d);
                }
            }
        }

        public static void TextLines(Graphics g, RectangleF r, Color color, float width)
        {
            using (Pen pen = new Pen(color, width))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                float x = r.X + r.Width * 0.20F;
                float y = r.Y + r.Height * 0.27F;
                float w = r.Width * 0.60F;
                g.DrawLine(pen, x, y, x + w, y);
                g.DrawLine(pen, x, y + r.Height * 0.23F, x + w * 0.76F, y + r.Height * 0.23F);
                g.DrawLine(pen, x, y + r.Height * 0.46F, x + w * 0.48F, y + r.Height * 0.46F);
            }
        }

        public static void Terminal(Graphics g, RectangleF r, Color color, float width)
        {
            using (Pen pen = new Pen(color, width))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                float x = r.X + r.Width * 0.18F;
                float y = r.Y + r.Height * 0.25F;
                float h = r.Height * 0.50F;
                g.DrawLine(pen, x, y, x + r.Width * 0.24F, y + h / 2F);
                g.DrawLine(pen, x + r.Width * 0.24F, y + h / 2F, x, y + h);
                g.DrawLine(pen, x + r.Width * 0.38F, y + h, x + r.Width * 0.78F, y + h);
            }
        }

        public static void Apps(Graphics g, RectangleF r, Color color, float width)
        {
            using (Pen pen = new Pen(color, width))
            {
                pen.LineJoin = LineJoin.Round;
                float size = r.Width * 0.28F;
                float gap = r.Width * 0.13F;
                float x = r.X + (r.Width - size * 2F - gap) / 2F;
                float y = r.Y + (r.Height - size * 2F - gap) / 2F;
                using (GraphicsPath p = Theme.RoundedRect(new RectangleF(x, y, size, size), 2.5F))
                {
                    g.DrawPath(pen, p);
                }
                using (GraphicsPath p = Theme.RoundedRect(new RectangleF(x + size + gap, y, size, size), 2.5F))
                {
                    g.DrawPath(pen, p);
                }
                using (GraphicsPath p = Theme.RoundedRect(new RectangleF(x, y + size + gap, size, size), 2.5F))
                {
                    g.DrawPath(pen, p);
                }
                using (GraphicsPath p = Theme.RoundedRect(new RectangleF(x + size + gap, y + size + gap, size, size), 2.5F))
                {
                    g.DrawPath(pen, p);
                }
            }
        }

        public static void Trash(Graphics g, RectangleF r, Color color, float width)
        {
            using (Pen pen = new Pen(color, width))
            {
                pen.LineJoin = LineJoin.Round;
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                float l = r.X + r.Width * 0.22F;
                float rt = r.X + r.Width * 0.78F;
                float lid = r.Y + r.Height * 0.28F;
                float bottom = r.Y + r.Height * 0.82F;
                g.DrawLine(pen, l, lid, rt, lid);
                g.DrawLine(pen, r.X + r.Width * 0.40F, r.Y + r.Height * 0.18F,
                    r.X + r.Width * 0.60F, r.Y + r.Height * 0.18F);
                g.DrawLine(pen, r.X + r.Width * 0.32F, lid, r.X + r.Width * 0.37F, bottom);
                g.DrawLine(pen, r.X + r.Width * 0.68F, lid, r.X + r.Width * 0.63F, bottom);
                g.DrawLine(pen, r.X + r.Width * 0.37F, bottom, r.X + r.Width * 0.63F, bottom);
                g.DrawLine(pen, r.X + r.Width * 0.45F, r.Y + r.Height * 0.40F,
                    r.X + r.Width * 0.47F, r.Y + r.Height * 0.70F);
                g.DrawLine(pen, r.X + r.Width * 0.55F, r.Y + r.Height * 0.40F,
                    r.X + r.Width * 0.53F, r.Y + r.Height * 0.70F);
            }
        }

        public static void Folder(Graphics g, RectangleF r, Color color, float width)
        {
            using (Pen pen = new Pen(color, width))
            {
                pen.LineJoin = LineJoin.Round;
                float left = r.X + r.Width * 0.14F;
                float right = r.X + r.Width * 0.86F;
                float top = r.Y + r.Height * 0.30F;
                float bottom = r.Y + r.Height * 0.78F;
                using (GraphicsPath p = Theme.RoundedRect(new RectangleF(left, top, right - left, bottom - top), 2.5F))
                {
                    g.DrawPath(pen, p);
                }
                using (GraphicsPath tab = Theme.RoundedRect(
                           new RectangleF(left + (right - left) * 0.06F, r.Y + r.Height * 0.18F,
                               (right - left) * 0.42F, r.Height * 0.20F), 2F))
                {
                    g.DrawPath(pen, tab);
                }
            }
        }

        public static void Store(Graphics g, RectangleF r, Color color, float width)
        {
            using (Pen pen = new Pen(color, width))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                float cx = r.X + r.Width / 2F;
                float top = r.Y + r.Height * 0.16F;
                float bottom = r.Y + r.Height * 0.60F;
                g.DrawLine(pen, cx, top, cx, bottom);
                g.DrawLine(pen, cx, bottom, cx - r.Width * 0.18F, bottom - r.Height * 0.16F);
                g.DrawLine(pen, cx, bottom, cx + r.Width * 0.18F, bottom - r.Height * 0.16F);
                g.DrawLine(pen, r.X + r.Width * 0.22F, r.Y + r.Height * 0.76F, r.X + r.Width * 0.78F, r.Y + r.Height * 0.76F);
            }
        }

        public static void Phone(Graphics g, RectangleF r, Color color, float width)
        {
            using (Pen pen = new Pen(color, width))
            {
                pen.LineJoin = LineJoin.Round;
                float w = r.Width * 0.48F;
                float h = r.Height * 0.82F;
                RectangleF body = new RectangleF(r.X + (r.Width - w) / 2F, r.Y + (r.Height - h) / 2F, w, h);
                using (GraphicsPath p = Theme.RoundedRect(body, w * 0.15F))
                {
                    g.DrawPath(pen, p);
                }
                using (SolidBrush b = new SolidBrush(color))
                {
                    g.FillEllipse(b, r.X + r.Width / 2F - 1.4F, body.Bottom - h * 0.14F, 2.8F, 2.8F);
                }
            }
        }

        public static void Share(Graphics g, RectangleF r, Color color)
        {
            using (Pen pen = new Pen(color, 1.7F))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                PointF a = new PointF(r.X + r.Width * 0.26F, r.Y + r.Height * 0.50F);
                PointF b = new PointF(r.X + r.Width * 0.70F, r.Y + r.Height * 0.25F);
                PointF c = new PointF(r.X + r.Width * 0.70F, r.Y + r.Height * 0.75F);
                g.DrawLine(pen, a, b);
                g.DrawLine(pen, a, c);
                using (SolidBrush br = new SolidBrush(color))
                {
                    float d = r.Width * 0.18F;
                    g.FillEllipse(br, a.X - d / 2F, a.Y - d / 2F, d, d);
                    g.FillEllipse(br, b.X - d / 2F, b.Y - d / 2F, d, d);
                    g.FillEllipse(br, c.X - d / 2F, c.Y - d / 2F, d, d);
                }
            }
        }

        public static void File(Graphics g, RectangleF r, Color color)
        {
            using (Pen pen = new Pen(color, 1.6F))
            {
                pen.LineJoin = LineJoin.Round;
                float w = r.Width * 0.48F;
                float h = r.Height * 0.64F;
                RectangleF body = new RectangleF(r.X + (r.Width - w) / 2F, r.Y + (r.Height - h) / 2F, w, h);
                using (GraphicsPath p = Theme.RoundedRect(body, 3F))
                {
                    g.DrawPath(pen, p);
                }
                g.DrawLine(pen, r.X + r.Width * 0.38F, r.Y + r.Height * 0.43F, r.X + r.Width * 0.62F, r.Y + r.Height * 0.43F);
                g.DrawLine(pen, r.X + r.Width * 0.38F, r.Y + r.Height * 0.55F, r.X + r.Width * 0.58F, r.Y + r.Height * 0.55F);
            }
        }

        public static void Globe(Graphics g, RectangleF r, Color color)
        {
            using (Pen pen = new Pen(color, 1.5F))
            {
                float d = r.Width * 0.58F;
                RectangleF c = new RectangleF(r.X + (r.Width - d) / 2F, r.Y + (r.Height - d) / 2F, d, d);
                g.DrawEllipse(pen, c);
                g.DrawEllipse(pen, c.X + d * 0.30F, c.Y, d * 0.40F, d);
                g.DrawLine(pen, c.X, c.Y + d / 2F, c.Right, c.Y + d / 2F);
            }
        }

        public static void Arrow(Graphics g, RectangleF r, Color color)
        {
            using (Pen pen = new Pen(color, 1.6F))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                float x = r.X + r.Width * 0.25F;
                float y = r.Y + r.Height * 0.50F;
                g.DrawLine(pen, x, y, x + r.Width * 0.45F, y);
                g.DrawLine(pen, x + r.Width * 0.36F, y - r.Height * 0.16F, x + r.Width * 0.52F, y);
                g.DrawLine(pen, x + r.Width * 0.36F, y + r.Height * 0.16F, x + r.Width * 0.52F, y);
            }
        }

        public static void Screen(Graphics g, RectangleF r, Color color)
        {
            using (Pen pen = new Pen(color, 1.6F))
            {
                RectangleF body = new RectangleF(r.X + r.Width * 0.18F, r.Y + r.Height * 0.20F, r.Width * 0.64F, r.Height * 0.46F);
                using (GraphicsPath p = Theme.RoundedRect(body, 2F))
                {
                    g.DrawPath(pen, p);
                }
                g.DrawLine(pen, r.X + r.Width * 0.38F, r.Y + r.Height * 0.78F, r.X + r.Width * 0.62F, r.Y + r.Height * 0.78F);
                g.DrawLine(pen, r.X + r.Width * 0.50F, r.Y + r.Height * 0.66F, r.X + r.Width * 0.50F, r.Y + r.Height * 0.78F);
            }
        }

        public static void Refresh(Graphics g, RectangleF r, Color color)
        {
            using (Pen pen = new Pen(color, 1.6F))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                float pad = r.Width * 0.22F;
                RectangleF c = new RectangleF(r.X + pad, r.Y + pad, r.Width - pad * 2F, r.Height - pad * 2F);
                g.DrawArc(pen, c, 35F, 285F);
                float ax = c.Right - c.Width * 0.08F;
                float ay = c.Top + c.Height * 0.10F;
                g.DrawLine(pen, ax, ay, ax, ay + c.Height * 0.26F);
                g.DrawLine(pen, ax, ay, ax - c.Width * 0.24F, ay);
            }
        }
    }

    internal class CardPanel : Panel
    {
        private int _radius = 15;
        private bool _accent = false;
        private bool _hover = false;
        private bool _flat = false;

        public CardPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Card;
            Padding = new Padding(0);
        }

        public int Radius
        {
            get { return _radius; }
            set { _radius = value; UpdateRegion(); Invalidate(); }
        }

        public bool Accent
        {
            get { return _accent; }
            set { _accent = value; Invalidate(); }
        }

        public bool HoverGlow
        {
            get { return _hover; }
            set { if (_hover != value) { _hover = value; Invalidate(); } }
        }

        public bool Flat
        {
            get { return _flat; }
            set { _flat = value; Invalidate(); }
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using (GraphicsPath path = Theme.RoundedRect(new RectangleF(0, 0, Width, Height), _radius))
            {
                Region old = Region;
                Region = new Region(path);
                if (old != null) old.Dispose();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
            using (GraphicsPath path = Theme.RoundedRect(rect, _radius))
            {
                if (_flat)
                {
                    using (SolidBrush brush = new SolidBrush(_hover ? Theme.CardHover : Theme.Input))
                    {
                        g.FillPath(brush, path);
                    }
                }
                else
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(0, 0, Width, Math.Max(2, Height)),
                               _hover ? Theme.CardHover : Theme.CardTop, _hover ? Theme.CardTop : Theme.Card, 90F))
                    {
                        g.FillPath(brush, path);
                    }
                }
                using (Pen pen = new Pen(_accent ? Color.FromArgb(58, 78, 118) : (_flat ? Theme.InputBorder : Theme.Border), 1F))
                {
                    g.DrawPath(pen, path);
                }
                if (_accent)
                {
                    using (Pen glow = new Pen(Color.FromArgb(110, Theme.Accent), 2F))
                    {
                        g.DrawLine(glow, _radius + 6, 1, Width - _radius - 6, 1);
                    }
                }
            }
            base.OnPaint(e);
        }
    }

    internal class FlatButton : Control
    {
        private ButtonKind _kind = ButtonKind.Secondary;
        private bool _hover = false;
        private bool _down = false;

        public FlatButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            TabStop = true;
            Height = 40;
            Font = Theme.FontBody;
            ForeColor = Theme.Text;
        }

        public ButtonKind Kind
        {
            get { return _kind; }
            set { _kind = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if (Parent != null)
            {
                using (SolidBrush b = new SolidBrush(Parent.BackColor))
                {
                    pevent.Graphics.FillRectangle(b, ClientRectangle);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
            using (GraphicsPath path = Theme.RoundedRect(rect, 9F))
            {
                Color fill;
                Color border;
                Color text;
                if (!Enabled)
                {
                    fill = Color.FromArgb(22, 28, 40);
                    border = Color.FromArgb(34, 42, 57);
                    text = Theme.TextFaint;
                }
                else if (_kind == ButtonKind.Primary)
                {
                    fill = _down ? Color.FromArgb(70, 113, 224) : (_hover ? Theme.AccentHover : Theme.Accent);
                    border = fill;
                    text = Color.White;
                }
                else if (_kind == ButtonKind.Danger)
                {
                    fill = _hover ? Color.FromArgb(62, 28, 36) : Color.FromArgb(38, 22, 28);
                    border = _hover ? Color.FromArgb(130, 60, 71) : Color.FromArgb(76, 41, 50);
                    text = Theme.Red;
                }
                else if (_kind == ButtonKind.Ghost)
                {
                    fill = _hover ? Color.FromArgb(24, 32, 46) : Color.Transparent;
                    border = Color.Transparent;
                    text = _hover ? Theme.Text : Theme.TextMuted;
                }
                else
                {
                    fill = _hover ? Color.FromArgb(31, 41, 58) : Color.FromArgb(25, 33, 48);
                    border = _hover ? Color.FromArgb(55, 69, 94) : Theme.Border;
                    text = Theme.Text;
                }

                if (fill.A > 0)
                {
                    using (SolidBrush brush = new SolidBrush(fill))
                    {
                        g.FillPath(brush, path);
                    }
                }
                if (border.A > 0)
                {
                    using (Pen pen = new Pen(border, 1F))
                    {
                        g.DrawPath(pen, path);
                    }
                }
                if (Focused)
                {
                    RectangleF inner = new RectangleF(2.5F, 2.5F, Width - 6F, Height - 6F);
                    using (GraphicsPath p2 = Theme.RoundedRect(inner, 7F))
                    using (Pen pen = new Pen(Color.FromArgb(150, Theme.Accent), 1F))
                    {
                        pen.DashStyle = DashStyle.Dot;
                        g.DrawPath(pen, p2);
                    }
                }
                Rectangle textRect = new Rectangle(8, 0, Width - 16, Height);
                Theme.DrawTextCenter(g, Text, Font, text, textRect);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _down = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _down = true;
                Focus();
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _down = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                e.Handled = true;
                OnClick(EventArgs.Empty);
            }
            base.OnKeyDown(e);
        }
    }

    internal class WindowButton : Control
    {
        public bool IsClose;
        private bool _hover;

        public WindowButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Width = 46;
            Height = 54;
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if (Parent != null)
            {
                using (SolidBrush b = new SolidBrush(Parent.BackColor))
                {
                    pevent.Graphics.FillRectangle(b, ClientRectangle);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (_hover)
            {
                using (SolidBrush b = new SolidBrush(IsClose ? Color.FromArgb(196, 56, 66) : Color.FromArgb(30, 39, 55)))
                {
                    g.FillRectangle(b, 0, 0, Width, Height);
                }
            }
            using (Pen pen = new Pen(_hover && IsClose ? Color.White : Theme.TextMuted, 1.4F))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                float cx = Width / 2F;
                float cy = Height / 2F;
                if (IsClose)
                {
                    g.DrawLine(pen, cx - 5, cy - 5, cx + 5, cy + 5);
                    g.DrawLine(pen, cx + 5, cy - 5, cx - 5, cy + 5);
                }
                else
                {
                    g.DrawLine(pen, cx - 6, cy + 1, cx + 6, cy + 1);
                }
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
    }

    internal class NavItem : Control
    {
        private bool _selected;
        private bool _hover;
        private NavKind _kind;

        public NavItem()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Height = 48;
            Width = 192;
            TabStop = true;
            Font = Theme.FontBody;
        }

        public NavKind Kind
        {
            get { return _kind; }
            set { _kind = value; Invalidate(); }
        }

        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if (Parent != null)
            {
                using (SolidBrush b = new SolidBrush(Parent.BackColor))
                {
                    pevent.Graphics.FillRectangle(b, ClientRectangle);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
            using (GraphicsPath path = Theme.RoundedRect(rect, 10F))
            {
                if (_selected)
                {
                    using (LinearGradientBrush b = new LinearGradientBrush(rect, Color.FromArgb(31, 43, 65), Color.FromArgb(24, 34, 52), 0F))
                    {
                        g.FillPath(b, path);
                    }
                    using (SolidBrush accent = new SolidBrush(Theme.Accent))
                    {
                        using (GraphicsPath bar = Theme.RoundedRect(new RectangleF(0, Height / 2F - 10F, 3F, 20F), 1.5F))
                        {
                            g.FillPath(accent, bar);
                        }
                    }
                }
                else if (_hover)
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(21, 29, 43)))
                    {
                        g.FillPath(b, path);
                    }
                }
            }
            Color iconColor = _selected ? Theme.Accent : Theme.TextMuted;
            RectangleF iconRect = new RectangleF(18, 12, 24, 24);
            if (_kind == NavKind.Wifi) Icons.Wifi(g, iconRect, iconColor, 1.7F);
            else if (_kind == NavKind.Text) Icons.TextLines(g, iconRect, iconColor, 1.7F);
            else if (_kind == NavKind.Terminal) Icons.Terminal(g, iconRect, iconColor, 1.7F);
            else if (_kind == NavKind.Apps) Icons.Apps(g, iconRect, iconColor, 1.7F);
            else if (_kind == NavKind.Store) Icons.Store(g, iconRect, iconColor, 1.7F);
            else if (_kind == NavKind.Files) Icons.Folder(g, iconRect, iconColor, 1.7F);
            else if (_kind == NavKind.Clean) Icons.Trash(g, iconRect, iconColor, 1.7F);
            else Icons.Phone(g, iconRect, iconColor, 1.6F);
            Theme.DrawText(g, Text, Font, _selected ? Theme.Text : Theme.TextMuted, new Rectangle(52, 0, Width - 60, Height));
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) Focus(); base.OnMouseDown(e); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) { OnClick(EventArgs.Empty); e.Handled = true; }
            base.OnKeyDown(e);
        }
    }

    internal class InputBox : Panel
    {
        private string _placeholder = "";
        private bool _numeric = false;
        private readonly TextBox _inner;
        private readonly Label _placeholderLabel;

        public InputBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Input;
            Height = 46;
            _inner = new TextBox();
            _inner.BorderStyle = BorderStyle.None;
            _inner.BackColor = Theme.Input;
            _inner.ForeColor = Theme.Text;
            _inner.Font = Theme.UiFont(11F, FontStyle.Regular);
            _inner.Height = 24;
            _inner.TextChanged += delegate { Invalidate(); UpdatePlaceholder(); OnTextChanged(EventArgs.Empty); };
            _inner.GotFocus += delegate { Invalidate(); UpdatePlaceholder(); };
            _inner.LostFocus += delegate { Invalidate(); UpdatePlaceholder(); };
            _inner.KeyDown += delegate(object sender, KeyEventArgs e) { OnKeyDown(e); };
            _inner.KeyPress += InnerKeyPress;
            Controls.Add(_inner);

            _placeholderLabel = new Label();
            _placeholderLabel.AutoSize = false;
            _placeholderLabel.BackColor = Theme.Input;
            _placeholderLabel.ForeColor = Theme.TextFaint;
            _placeholderLabel.Font = Theme.FontBody;
            _placeholderLabel.TextAlign = ContentAlignment.MiddleLeft;
            _placeholderLabel.Cursor = Cursors.IBeam;
            _placeholderLabel.Visible = false;
            _placeholderLabel.Click += delegate { _inner.Focus(); };
            Controls.Add(_placeholderLabel);
            _placeholderLabel.BringToFront();
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            UpdateRegion();
            LayoutInner();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using (GraphicsPath path = Theme.RoundedRect(new RectangleF(0, 0, Width, Height), 9F))
            {
                Region old = Region;
                Region = new Region(path);
                if (old != null) old.Dispose();
            }
        }

        private void LayoutInner()
        {
            if (_inner == null) return;
            int top = Math.Max(0, (Height - _inner.PreferredHeight) / 2);
            _inner.SetBounds(13, top, Math.Max(10, Width - 26), _inner.PreferredHeight);
            if (_placeholderLabel != null)
            {
                _placeholderLabel.SetBounds(13, 0, Math.Max(10, Width - 26), Height);
                UpdatePlaceholder();
            }
        }

        private void UpdatePlaceholder()
        {
            if (_placeholderLabel == null) return;
            _placeholderLabel.Text = _placeholder;
            _placeholderLabel.Visible = string.IsNullOrEmpty(_inner.Text) && !_inner.Focused && _placeholder.Length > 0;
        }

        public TextBox Inner { get { return _inner; } }

        public string Placeholder
        {
            get { return _placeholder; }
            set { _placeholder = value; UpdatePlaceholder(); Invalidate(); }
        }

        public int MaxLength
        {
            get { return _inner.MaxLength; }
            set { _inner.MaxLength = value; }
        }

        public bool NumericOnly
        {
            get { return _numeric; }
            set { _numeric = value; }
        }

        public override string Text
        {
            get { return _inner.Text; }
            set { _inner.Text = value; }
        }

        public void SelectAllText()
        {
            _inner.SelectAll();
            _inner.Focus();
        }

        private void InnerKeyPress(object sender, KeyPressEventArgs e)
        {
            if (_numeric && !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
            using (GraphicsPath path = Theme.RoundedRect(rect, 9F))
            {
                using (SolidBrush b = new SolidBrush(Theme.Input))
                {
                    g.FillPath(b, path);
                }
                using (Pen p = new Pen(_inner.Focused ? Theme.BorderFocus : Theme.InputBorder, 1F))
                {
                    g.DrawPath(p, path);
                }
            }
            if (string.IsNullOrEmpty(_inner.Text) && !_inner.Focused && _placeholder.Length > 0)
            {
                Theme.DrawText(g, _placeholder, Theme.FontBody, Theme.TextFaint, new Rectangle(13, 0, Width - 26, Height));
            }
            base.OnPaint(e);
        }

        protected override void OnClick(EventArgs e)
        {
            _inner.Focus();
            base.OnClick(e);
        }
    }

    internal class ToggleSwitch : Control
    {
        private bool _checked;
        private bool _hover;

        public event EventHandler CheckedChanged;

        public ToggleSwitch()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Width = 46;
            Height = 26;
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    Invalidate();
                    if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
                }
            }
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if (Parent != null)
            {
                using (SolidBrush b = new SolidBrush(Parent.BackColor))
                {
                    pevent.Graphics.FillRectangle(b, ClientRectangle);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF track = new RectangleF(0.5F, 0.5F, Width - 1F, Height - 1F);
            using (GraphicsPath p = Theme.RoundedRect(track, Height / 2F))
            {
                using (SolidBrush b = new SolidBrush(_checked ? Theme.Accent : (_hover ? Color.FromArgb(53, 65, 86) : Color.FromArgb(38, 48, 65))))
                {
                    g.FillPath(b, p);
                }
            }
            float d = Height - 6F;
            float x = _checked ? Width - d - 3F : 3F;
            using (SolidBrush b = new SolidBrush(Color.White))
            {
                g.FillEllipse(b, x, 3F, d, d);
            }
            if (Focused)
            {
                using (Pen p = new Pen(Color.FromArgb(150, Theme.Accent), 1F))
                {
                    p.DashStyle = DashStyle.Dot;
                    g.DrawEllipse(p, 1, 1, Width - 2, Height - 2);
                }
            }
        }

        protected override void OnClick(EventArgs e)
        {
            Checked = !Checked;
            Focus();
            base.OnClick(e);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) { Checked = !Checked; e.Handled = true; }
            base.OnKeyDown(e);
        }
    }

    internal class ActionTile : Control
    {
        private bool _hover;
        private TileIcon _icon;
        private string _description = "";

        public ActionTile()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Height = 88;
            TabStop = true;
            Font = Theme.FontH3;
        }

        public TileIcon Icon
        {
            get { return _icon; }
            set { _icon = value; Invalidate(); }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if (Parent != null)
            {
                using (SolidBrush b = new SolidBrush(Parent.BackColor))
                {
                    pevent.Graphics.FillRectangle(b, ClientRectangle);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool active = Enabled;
            RectangleF rect = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
            using (GraphicsPath path = Theme.RoundedRect(rect, 12F))
            {
                Color cardFill = !active ? Color.FromArgb(14, 19, 29) : (_hover ? Color.FromArgb(23, 32, 47) : Color.FromArgb(16, 23, 35));
                Color cardBorder = !active ? Color.FromArgb(23, 29, 41) : (_hover ? Color.FromArgb(59, 82, 125) : Theme.BorderSoft);
                using (SolidBrush b = new SolidBrush(cardFill))
                {
                    g.FillPath(b, path);
                }
                using (Pen p = new Pen(cardBorder, 1F))
                {
                    g.DrawPath(p, path);
                }
            }
            RectangleF iconBg = new RectangleF(16, Height / 2F - 18F, 36, 36);
            using (GraphicsPath p = Theme.RoundedRect(iconBg, 10F))
            using (SolidBrush b = new SolidBrush(!active ? Color.FromArgb(21, 27, 39) : (_hover ? Color.FromArgb(35, 50, 82) : Color.FromArgb(27, 37, 56))))
            {
                g.FillPath(b, p);
            }
            RectangleF ir = new RectangleF(iconBg.X + 7, iconBg.Y + 7, 22, 22);
            Color ic = !active ? Theme.TextFaint : (_hover ? Theme.AccentHover : Theme.Accent);
            if (_icon == TileIcon.Share) Icons.Share(g, ir, ic);
            else if (_icon == TileIcon.File) Icons.File(g, ir, ic);
            else Icons.Globe(g, ir, ic);
            Theme.DrawText(g, Text, Font, active ? Theme.Text : Theme.TextFaint, new Rectangle(64, 16, Width - 98, 24));
            Theme.DrawText(g, _description, Theme.FontSmall, active ? Theme.TextMuted : Theme.TextFaint, new Rectangle(64, 42, Width - 98, 28));
            Icons.Arrow(g, new RectangleF(Width - 30, Height / 2F - 8, 18, 16), !active ? Theme.Border : (_hover ? Theme.AccentHover : Theme.TextFaint));
            if (Focused)
            {
                using (GraphicsPath p = Theme.RoundedRect(new RectangleF(2, 2, Width - 4, Height - 4), 10F))
                using (Pen pen = new Pen(Color.FromArgb(140, Theme.Accent), 1F))
                {
                    pen.DashStyle = DashStyle.Dot;
                    g.DrawPath(pen, p);
                }
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) Focus(); base.OnMouseDown(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) { OnClick(EventArgs.Empty); e.Handled = true; }
            base.OnKeyDown(e);
        }
    }

    internal class SegmentSwitch : Control
    {
        private readonly List<string> _items = new List<string>();
        private readonly List<bool> _enabled = new List<bool>();
        private int _selected;
        private int _hover = -1;

        public event EventHandler SelectionChanged;
        public event EventHandler UnavailableClicked;

        public SegmentSwitch()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Height = 30;
            Font = Theme.UiFont(9F, FontStyle.Regular);
            TabStop = false;
        }

        public void SetItems(params string[] items)
        {
            _items.Clear();
            _enabled.Clear();
            if (items != null)
            {
                for (int i = 0; i < items.Length; i++)
                {
                    _items.Add(items[i]);
                    _enabled.Add(true);
                }
            }
            if (_selected >= _items.Count) _selected = 0;
            Invalidate();
        }

        public int SelectedIndex
        {
            get { return _selected; }
            set
            {
                if (value < 0 || value >= _items.Count) return;
                if (_selected == value) return;
                _selected = value;
                Invalidate();
            }
        }

        public void SetItemEnabled(int index, bool enabled)
        {
            if (index < 0 || index >= _enabled.Count) return;
            if (_enabled[index] == enabled) return;
            _enabled[index] = enabled;
            Invalidate();
        }

        public void SetItemText(int index, string text)
        {
            if (index < 0 || index >= _items.Count) return;
            _items[index] = text;
            Invalidate();
        }

        private int IndexAt(int x)
        {
            if (_items.Count == 0 || Width <= 0) return -1;
            float each = (Width - 6F) / (float)_items.Count;
            for (int i = 0; i < _items.Count; i++)
            {
                float left = 3F + each * i;
                if (x >= left && x < left + each) return i;
            }
            return -1;
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if (Parent != null)
            {
                using (SolidBrush b = new SolidBrush(Parent.BackColor))
                {
                    pevent.Graphics.FillRectangle(b, ClientRectangle);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF track = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
            using (GraphicsPath path = Theme.RoundedRect(track, 9F))
            {
                using (SolidBrush b = new SolidBrush(Theme.Input))
                {
                    g.FillPath(b, path);
                }
                using (Pen p = new Pen(Theme.InputBorder, 1F))
                {
                    g.DrawPath(p, path);
                }
            }
            if (_items.Count == 0) return;
            float each = (Width - 6F) / (float)_items.Count;
            for (int i = 0; i < _items.Count; i++)
            {
                bool on = _selected == i;
                bool onEnabled = _enabled[i] && Enabled;
                RectangleF seg = new RectangleF(3F + each * i, 3F, each, Height - 6F);
                if (on && Enabled)
                {
                    using (GraphicsPath sp = Theme.RoundedRect(seg, 7F))
                    {
                        using (SolidBrush b = new SolidBrush(Color.FromArgb(36, 51, 84)))
                        {
                            g.FillPath(b, sp);
                        }
                        using (Pen p = new Pen(Color.FromArgb(150, Theme.Accent), 1F))
                        {
                            g.DrawPath(p, sp);
                        }
                    }
                }
                else if (_hover == i && onEnabled)
                {
                    using (GraphicsPath sp = Theme.RoundedRect(seg, 7F))
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(23, 32, 47)))
                    {
                        g.FillPath(b, sp);
                    }
                }
                Color textColor = !Enabled
                    ? Theme.TextFaint
                    : (on ? Theme.Accent : (onEnabled ? Theme.TextMuted : Theme.TextFaint));
                TextRenderer.DrawText(g, _items[i], Font,
                    new Rectangle((int)seg.X, (int)seg.Y, (int)seg.Width, (int)seg.Height),
                    textColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int idx = IndexAt(e.X);
            if (idx != _hover)
            {
                _hover = idx;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (_hover != -1)
            {
                _hover = -1;
                Invalidate();
            }
            base.OnMouseLeave(e);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
        }

        private int _pending = -1;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) _pending = IndexAt(e.X);
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                int idx = IndexAt(e.X);
                if (idx >= 0 && idx == _pending) ActivateSegment(idx);
                _pending = -1;
            }
            base.OnMouseUp(e);
        }

        private void ActivateSegment(int idx)
        {
            if (idx >= _items.Count) return;
            if (!_enabled[idx])
            {
                if (UnavailableClicked != null) UnavailableClicked(this, EventArgs.Empty);
                return;
            }
            if (idx == _selected)
            {
                if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty);
                return;
            }
            _selected = idx;
            Invalidate();
            if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty);
        }
    }

    internal class StatusPill : Control
    {
        private StatusKind _kind = StatusKind.Idle;

        public StatusPill()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 26;
            Width = 92;
            Font = Theme.FontSmall;
        }

        public StatusKind Kind
        {
            get { return _kind; }
            set { _kind = value; Invalidate(); }
        }

        public void SetState(string text, StatusKind kind)
        {
            Text = text;
            _kind = kind;
            Width = Math.Max(80, TextRenderer.MeasureText(text, Font).Width + 34);
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs pevent) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color color = _kind == StatusKind.Online ? Theme.Green : (_kind == StatusKind.Busy ? Theme.Amber : (_kind == StatusKind.Error ? Theme.Red : Theme.TextFaint));
            using (GraphicsPath path = Theme.RoundedRect(new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F), Height / 2F))
            using (SolidBrush b = new SolidBrush(Color.FromArgb(28, color)))
            {
                g.FillPath(b, path);
            }
            using (SolidBrush b = new SolidBrush(color))
            {
                g.FillEllipse(b, 11, Height / 2F - 3F, 6, 6);
            }
            Theme.DrawText(g, Text, Font, color, new Rectangle(23, 0, Width - 28, Height));
        }
    }
}