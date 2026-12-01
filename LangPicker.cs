using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AirLink
{
    internal class LangButton : Control
    {
        private bool _hover;

        public LangButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = Theme.FontTiny;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) Focus(); base.OnMouseDown(e); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                e.Handled = true;
                OnClick(EventArgs.Empty);
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
            using (GraphicsPath path = Theme.RoundedRect(rect, 9F))
            {
                if (_hover)
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(22, 30, 46)))
                    {
                        g.FillPath(b, path);
                    }
                }
                using (Pen p = new Pen(_hover ? Theme.Border : Theme.BorderSoft, 1F))
                {
                    g.DrawPath(p, path);
                }
            }

            string label = L.Name(L.Current);
            Color textColor = _hover ? Theme.Text : Theme.TextMuted;
            TextRenderer.DrawText(g, label, Font,
                new Rectangle(10, 0, Width - 24, Height), textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            // small chevron
            using (Pen p = new Pen(textColor, 1.4F))
            {
                int cx = Width - 13;
                int cy = Height / 2 - 1;
                g.DrawLine(p, cx - 3, cy - 2, cx, cy + 1);
                g.DrawLine(p, cx, cy + 1, cx + 3, cy - 2);
            }
        }
    }

    internal class LangPickerForm : Form
    {
        private readonly List<Lang> _langs = new List<Lang>();
        private int _hover = -1;
        private bool _everActive;
        private const int RowH = 40;
        private const int PadY = 8;

        public Lang SelectedLang = Lang.Chinese;

        public LangPickerForm(Lang current)
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            Text = "AirLink Language";
            BackColor = Theme.CardTop;
            Font = Theme.FontBody;
            KeyPreview = true;

            _langs.Add(Lang.Chinese);
            _langs.Add(Lang.TraditionalChinese);
            _langs.Add(Lang.English);
            _langs.Add(Lang.French);
            _langs.Add(Lang.Italian);
            _langs.Add(Lang.German);
            _langs.Add(Lang.Spanish);

            SelectedLang = current;
            for (int i = 0; i < _langs.Count; i++)
            {
                if (_langs[i] == current) { _hover = i; break; }
            }

            ClientSize = new Size(220, _langs.Count * RowH + PadY * 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF outer = new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F);
            using (GraphicsPath path = Theme.RoundedRect(outer, 12F))
            {
                using (LinearGradientBrush b = new LinearGradientBrush(ClientRectangle,
                           Color.FromArgb(26, 34, 50), Color.FromArgb(19, 25, 38), 90F))
                {
                    g.FillPath(b, path);
                }
                using (Pen p = new Pen(Theme.Border, 1F))
                {
                    g.DrawPath(p, path);
                }
            }

            for (int i = 0; i < _langs.Count; i++)
            {
                Rectangle row = new Rectangle(6, PadY + i * RowH, Width - 12, RowH);
                bool isHover = i == _hover;
                bool isCurrent = _langs[i] == L.Current;

                if (isHover)
                {
                    using (GraphicsPath hp = Theme.RoundedRect(new RectangleF(row.X, row.Y, row.Width, row.Height - 2), 8F))
                    {
                        using (SolidBrush b = new SolidBrush(Color.FromArgb(255, 34, 46, 68)))
                        {
                            g.FillPath(b, hp);
                        }
                    }
                }

                Color textColor = isCurrent ? Theme.Accent : (isHover ? Theme.Text : Theme.TextMuted);
                TextRenderer.DrawText(g, L.Name(_langs[i]), isCurrent ? Theme.UiFont(9.5F, FontStyle.Bold) : Theme.FontBody,
                    new Rectangle(row.X + 14, row.Y, row.Width - 50, row.Height - 2), textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                if (isCurrent)
                {
                    TextRenderer.DrawText(g, "✓", Theme.UiFont(10F, FontStyle.Bold),
                        new Rectangle(row.Right - 34, row.Y, 24, row.Height - 2), Theme.Accent,
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int index = (e.Y - PadY) / RowH;
            if (e.Y < PadY || index < 0 || index >= _langs.Count) index = -1;
            if (index != _hover) { _hover = index; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = -1;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            int index = (e.Y - PadY) / RowH;
            if (e.Y >= PadY && index >= 0 && index < _langs.Count)
            {
                SelectedLang = _langs[index];
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            base.OnMouseDown(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            if (e.KeyCode == Keys.Up)
            {
                _hover = _hover <= 0 ? _langs.Count - 1 : _hover - 1;
                Invalidate();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Down)
            {
                _hover = _hover < 0 || _hover >= _langs.Count - 1 ? 0 : _hover + 1;
                Invalidate();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                if (_hover >= 0 && _hover < _langs.Count)
                {
                    SelectedLang = _langs[_hover];
                    DialogResult = DialogResult.OK;
                    Close();
                }
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if (!_everActive) return;
            if (DialogResult == DialogResult.None)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            _everActive = true;
        }
    }
}