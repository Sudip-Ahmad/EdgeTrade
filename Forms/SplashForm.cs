using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Borderless splash: the EdgeTrade logo spins like a 3D coin while live FX rates are
    /// preloaded into <see cref="LiveRateStore"/>, the currency catalog is cached and the
    /// database connection is checked — so LoginForm opens with everything ready.
    /// </summary>
    public partial class SplashForm : Form
    {
        private static readonly TimeSpan MinimumDisplay = TimeSpan.FromMilliseconds(2400);
        private static readonly TimeSpan MaximumDisplay = TimeSpan.FromSeconds(14);

        private readonly Stopwatch _clock = new Stopwatch();
        private readonly Timer _animation = new Timer();
        private Task _ratesTask;
        private Task<bool> _dbTask;
        private float _angle;
        private float _progress;
        private string _status = "Starting…";
        private Color _statusColor = Theme.Muted;

        public SplashForm()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = true;
            Text = "EdgeTrade";
            BackColor = Theme.Background;
            ClientSize = new Size(Theme.S(560), Theme.S(460));
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            Theme.ApplyWindowChrome(this);
            _animation.Interval = 16;
            _animation.Tick += Animation_Tick;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x20000; // CS_DROPSHADOW
                return cp;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _clock.Start();
            _status = "Connecting to open.er-api.com…";
            _ratesTask = LiveRateStore.RefreshAsync();
            _dbTask = Task.Run(() =>
            {
                CurrencyCatalog.Reload();
                string error;
                return DbHelper.TestConnection(out error);
            });
            _animation.Start();
        }

        private void Animation_Tick(object sender, EventArgs e)
        {
            _angle += 0.075f;
            if (_angle > (float)(Math.PI * 2))
            {
                _angle -= (float)(Math.PI * 2);
            }

            bool ratesDone = _ratesTask != null && _ratesTask.IsCompleted;
            bool dbDone = _dbTask != null && _dbTask.IsCompleted;
            float target = 0.35f;
            if (ratesDone)
            {
                target = 0.7f;
                _status = LiveRateStore.IsLiveApiConnected
                    ? "Live rates loaded · 1 USD = " + EdgeTrade.Controls.Ui.Rate(LiveRateStore.GetCrossRate("USD", "BDT")) + " BDT"
                    : "Live API unreachable — using cached rates";
                _statusColor = LiveRateStore.IsLiveApiConnected ? Theme.Buy : Theme.Amber;
            }
            if (ratesDone && dbDone)
            {
                target = 1f;
                if (!_dbTask.Result)
                {
                    _status = "Database offline — check LocalDB";
                    _statusColor = Theme.Sell;
                }
            }
            float timeCap = (float)Math.Min(1.0, _clock.Elapsed.TotalMilliseconds / MinimumDisplay.TotalMilliseconds);
            _progress += (Math.Min(target, Math.Max(timeCap, 0.12f)) - _progress) * 0.08f;
            Invalidate();

            bool ready = ratesDone && dbDone && _clock.Elapsed >= MinimumDisplay && _progress > 0.97f;
            if (ready || _clock.Elapsed >= MaximumDisplay)
            {
                _animation.Stop();
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            Rectangle client = ClientRectangle;

            using (LinearGradientBrush bg = new LinearGradientBrush(client, Theme.Blend(Theme.Background, Theme.Violet, 0.12), Theme.Chrome, 90f))
            {
                g.FillRectangle(bg, client);
            }
            using (GraphicsPath glow = new GraphicsPath())
            {
                glow.AddEllipse(client.Width / 2 - Theme.S(170), Theme.S(10), Theme.S(340), Theme.S(260));
                using (PathGradientBrush brush = new PathGradientBrush(glow))
                {
                    brush.CenterColor = Color.FromArgb(70, Theme.Violet);
                    brush.SurroundColors = new[] { Color.FromArgb(0, Theme.Violet) };
                    g.FillPath(brush, glow);
                }
            }
            using (Pen border = new Pen(Theme.Border))
            {
                g.DrawRectangle(border, 0, 0, client.Width - 1, client.Height - 1);
            }

            DrawCoin(g, client.Width / 2f, Theme.S(118f), Theme.S(150f));

            // Badge
            string badge = "P2P FOREIGN EXCHANGE  ·  LIVE RATES  ·  ESCROW";
            Font badgeFont = Theme.UiSemibold(7.75f);
            int bw = Theme.MeasureText(badge, badgeFont).Width + Theme.S(28);
            Rectangle badgeRect = new Rectangle((client.Width - bw) / 2, Theme.S(214), bw, Theme.S(26));
            Theme.FillRounded(g, badgeRect, badgeRect.Height / 2f, Theme.Blend(Theme.Background, Theme.Violet, 0.18));
            Theme.DrawRounded(g, badgeRect, badgeRect.Height / 2f, Theme.Blend(Theme.Background, Theme.Violet, 0.45), 1f);
            Theme.DrawText(g, badge, badgeFont, badgeRect, Theme.Lavender, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);

            // Word mark: "Edge" lavender + "Trade" violet
            Font mark = Theme.DisplayBold(26f);
            Size edge = Theme.MeasureText("Edge", mark);
            Size trade = Theme.MeasureText("Trade", mark);
            int split = client.Width / 2 - (trade.Width - edge.Width) / 2;
            int my = Theme.S(252);
            Theme.DrawText(g, "Edge", mark, new Rectangle(0, my, split, edge.Height), Theme.Text, TextFormatFlags.Right);
            Theme.DrawText(g, "Trade", mark, new Rectangle(split, my, client.Width - split, trade.Height), Theme.Violet, TextFormatFlags.Left);

            Theme.DrawText(g, "Peer-to-peer currency exchange with escrow protection", Theme.Ui(9.5f),
                new Rectangle(0, my + edge.Height + Theme.S(4), client.Width, Theme.S(22)), Theme.Muted, TextFormatFlags.HorizontalCenter);

            // Progress
            int px = Theme.S(70);
            int pw = client.Width - px * 2;
            int py = client.Height - Theme.S(78);
            RectangleF track = new RectangleF(px, py, pw, Theme.S(8));
            Theme.FillRounded(g, track, track.Height / 2f, Theme.Input);
            if (_progress > 0.01f)
            {
                RectangleF fill = new RectangleF(px, py, Math.Max(track.Height, pw * _progress), track.Height);
                using (LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(px, py, pw, track.Height), Theme.Magenta, Theme.Lavender, 0f))
                using (GraphicsPath path = Theme.RoundedRect(fill, track.Height / 2f))
                {
                    g.FillPath(brush, path);
                }
            }
            Rectangle statusRect = new Rectangle(px, py + Theme.S(16), pw - Theme.S(50), Theme.S(20));
            Theme.DrawText(g, _status, Theme.Ui(8.75f), statusRect, _statusColor, TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            Theme.DrawText(g, ((int)Math.Round(_progress * 100)) + "%", Theme.MonoSemibold(8.75f),
                new Rectangle(px, py + Theme.S(16), pw, Theme.S(20)), Theme.Lavender, TextFormatFlags.Right);
        }

        private void DrawCoin(Graphics g, float centerX, float centerY, float diameter)
        {
            float cos = (float)Math.Cos(_angle);
            float width = Math.Max(Theme.S(6f), Math.Abs(cos) * diameter);
            float left = centerX - width / 2f;
            float top = centerY - diameter / 2f;

            // Edge thickness: stacked darker ellipses while the coin turns.
            float depth = (1f - Math.Abs(cos)) * Theme.S(12f) + Theme.S(2f);
            float direction = cos >= 0 ? 1f : -1f;
            using (SolidBrush rim = new SolidBrush(Theme.Blend(Theme.DeepPurple, Theme.Violet, 0.55)))
            {
                for (float i = depth; i > 0; i -= 1f)
                {
                    g.FillEllipse(rim, left + direction * i, top, width, diameter);
                }
            }

            RectangleF face = new RectangleF(left, top, width, diameter);
            using (LinearGradientBrush ring = new LinearGradientBrush(face, Theme.Lavender, Theme.Violet, 45f))
            {
                g.FillEllipse(ring, face);
            }
            RectangleF inner = RectangleF.Inflate(face, -width * 0.07f, -diameter * 0.07f);
            if (inner.Width > 2f)
            {
                using (SolidBrush tile = new SolidBrush(Theme.LogoTile))
                {
                    g.FillEllipse(tile, inner);
                }
                if (width > Theme.S(20f))
                {
                    GraphicsState state = g.Save();
                    using (GraphicsPath clip = new GraphicsPath())
                    {
                        clip.AddEllipse(inner);
                        g.SetClip(clip);
                    }
                    g.TranslateTransform(centerX, centerY);
                    g.ScaleTransform(Math.Max(0.05f, Math.Abs(cos)), 1f);
                    float logo = diameter * 0.74f;
                    g.DrawImage(Theme.Logo, -logo / 2f, -logo / 2f, logo, logo);
                    g.Restore(state);
                }
            }
            using (Pen shine = new Pen(Color.FromArgb(90, Color.White), Theme.S(2f)))
            {
                g.DrawArc(shine, RectangleF.Inflate(face, -width * 0.03f, -diameter * 0.03f), 200, 70);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animation.Dispose();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }
    }
}
