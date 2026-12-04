using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EdgeTrade.Utils;

namespace EdgeTrade.Controls
{
    /// <summary>Single row of selectable pills (currency tabs). Items that do not fit are hidden.</summary>
    public class ChipStrip : PaintedControl
    {
        private readonly List<KeyValuePair<string, string>> _chips = new List<KeyValuePair<string, string>>();
        private readonly List<Rectangle> _rects = new List<Rectangle>();
        private string _selected;
        private int _hover = -1;

        public event EventHandler SelectedChanged;

        public ChipStrip()
        {
            Height = Theme.S(36);
            Cursor = Cursors.Hand;
        }

        /// <summary>Sets chips as (key, caption) pairs.</summary>
        public void SetChips(IEnumerable<KeyValuePair<string, string>> chips)
        {
            _chips.Clear();
            _chips.AddRange(chips);
            Invalidate();
        }

        public string Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
        }

        private void Measure()
        {
            _rects.Clear();
            int x = 0;
            int h = Theme.S(32);
            foreach (KeyValuePair<string, string> chip in _chips)
            {
                int w = Theme.MeasureText(chip.Value, Theme.UiSemibold(9f)).Width + Theme.S(26);
                _rects.Add(x + w <= Width ? new Rectangle(x, (Height - h) / 2, w, h) : Rectangle.Empty);
                x += w + Theme.S(8);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int hover = -1;
            for (int i = 0; i < _rects.Count; i++)
            {
                if (_rects[i].Contains(e.Location))
                {
                    hover = i;
                }
            }
            if (hover != _hover)
            {
                _hover = hover;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = -1;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            for (int i = 0; i < _rects.Count; i++)
            {
                if (_rects[i].Contains(e.Location))
                {
                    _selected = _chips[i].Key;
                    Invalidate();
                    EventHandler handler = SelectedChanged;
                    if (handler != null)
                    {
                        handler(this, EventArgs.Empty);
                    }
                    return;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            Measure();
            Color surface = Surface;
            for (int i = 0; i < _chips.Count; i++)
            {
                Rectangle r = _rects[i];
                if (r.IsEmpty)
                {
                    continue;
                }
                bool selected = _chips[i].Key == _selected;
                bool hover = i == _hover;
                Color back = selected ? Theme.Violet : Theme.Blend(surface, Theme.Violet, hover ? 0.16 : 0.07);
                Theme.FillRounded(g, r, r.Height / 2f, back);
                if (!selected)
                {
                    Theme.DrawRounded(g, new RectangleF(r.X + 0.5f, r.Y + 0.5f, r.Width - 1f, r.Height - 1f), r.Height / 2f, Theme.BorderSoft, 1f);
                }
                Theme.DrawText(g, _chips[i].Value, Theme.UiSemibold(9f), r, selected ? Theme.OnAccent : (hover ? Theme.Text : Theme.TextSoft),
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            }
        }
    }
}
