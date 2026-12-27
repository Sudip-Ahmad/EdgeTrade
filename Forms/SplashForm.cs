using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// The opening screen. The EdgeTrade logo spins like a 3D coin while the live
    /// exchange rates load and the database is checked. A progress bar fills up,
    /// and the window closes by itself when everything is ready.
    ///
    /// How the animation works: tmrAnimation ticks about 60 times a second. Each tick
    /// turns the coin a little, moves the progress bar, and calls Invalidate(),
    /// which makes Windows raise the Paint event to draw the next frame.
    /// </summary>
    public partial class SplashForm : Form
    {
        private const int ShortestShowMs = 2400;   // always visible at least this long
        private const int LongestShowMs = 12000;   // never longer than this

        private readonly Stopwatch _clock = new Stopwatch();
        private readonly Image _logo = Properties.Resources.Logo;
        private Task _loading;
        private bool _databaseOk = true;

        private float _angle;      // how far the coin has turned (radians)
        private float _progress;   // 0 = empty bar, 1 = full bar
        private string _status = "Starting...";
        private Color _statusColor = AppColors.Muted;

        public SplashForm()
        {
            InitializeComponent();
        }

        /// <summary>Adds a soft shadow around the borderless window.</summary>
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x20000;   // CS_DROPSHADOW
                return cp;
            }
        }

        private void SplashForm_Shown(object sender, EventArgs e)
        {
            _clock.Start();
            _status = "Connecting to open.er-api.com...";
            _loading = LoadAsync();
            tmrAnimation.Start();
        }

        /// <summary>Loads the live rates (this also proves the database works).</summary>
        private async Task LoadAsync()
        {
            try
            {
                await Rates.RefreshAsync();
            }
            catch (SqlException)
            {
                _databaseOk = false;
            }
        }

        // ---------------------------------------------------------------
        // One animation step (about 60 per second)
        // ---------------------------------------------------------------

        private void tmrAnimation_Tick(object sender, EventArgs e)
        {
            // 1. Turn the coin.
            _angle += 0.075f;

            // 2. Decide how full the bar should be.
            bool loaded = _loading != null && _loading.IsCompleted;
            float target = loaded ? 1f : 0.35f;
            float timeLimit = Math.Min(1f, (float)_clock.ElapsedMilliseconds / ShortestShowMs);
            target = Math.Min(target, Math.Max(timeLimit, 0.12f));
            _progress += (target - _progress) * 0.08f;   // move 8% of the way each tick: a smooth ease

            // 3. Update the status text once loading has finished.
            if (loaded)
            {
                if (!_databaseOk)
                {
                    _status = "Database not found - run setup.sql";
                    _statusColor = AppColors.Sell;
                }
                else if (Rates.IsLive)
                {
                    _status = "Live rates loaded  ·  1 USD = " + Rates.Price("USD", "BDT").ToString("N4") + " BDT";
                    _statusColor = AppColors.Buy;
                }
                else
                {
                    _status = "Rate API unreachable - using saved rates";
                    _statusColor = AppColors.Offline;
                }
            }

            // 4. Ask Windows to redraw (this raises the Paint event).
            Invalidate();

            // 5. Close when everything is ready (or after the longest time).
            bool ready = loaded && _clock.ElapsedMilliseconds >= ShortestShowMs && _progress > 0.97f;
            if (ready || _clock.ElapsedMilliseconds >= LongestShowMs)
            {
                tmrAnimation.Stop();
                DialogResult = DialogResult.OK;
            }
        }

        // ---------------------------------------------------------------
        // Drawing one frame
        // ---------------------------------------------------------------

        private void SplashForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Everything below is laid out for a 560 x 460 window; s scales it to the real size (e.g. 1.5 at 150%).
            float s = ClientSize.Width / 560f;
            Rectangle all = ClientRectangle;

            // Background: a violet-tinted gradient with a soft glow behind the coin.
            using (LinearGradientBrush background = new LinearGradientBrush(all, Shapes.Mix(AppColors.Background, AppColors.Violet, 0.12), AppColors.Chrome, 90f))
            {
                g.FillRectangle(background, all);
            }
            using (GraphicsPath glow = new GraphicsPath())
            {
                glow.AddEllipse(all.Width / 2f - 170 * s, 10 * s, 340 * s, 260 * s);
                using (PathGradientBrush brush = new PathGradientBrush(glow))
                {
                    brush.CenterColor = Color.FromArgb(70, AppColors.Violet);
                    brush.SurroundColors = new[] { Color.FromArgb(0, AppColors.Violet) };
                    g.FillPath(brush, glow);
                }
            }
            using (Pen border = new Pen(AppColors.Border))
            {
                g.DrawRectangle(border, 0, 0, all.Width - 1, all.Height - 1);
            }

            DrawCoin(g, all.Width / 2f, 118 * s, 150 * s);

            // Badge under the coin.
            using (Font badgeFont = new Font("Segoe UI Variable Text Semibold", 7.75f))
            {
                string badge = "P2P FOREIGN EXCHANGE  ·  LIVE RATES  ·  ESCROW";
                int width = TextRenderer.MeasureText(badge, badgeFont).Width + (int)(28 * s);
                RectangleF pill = new RectangleF((all.Width - width) / 2f, 214 * s, width, 26 * s);
                using (GraphicsPath path = Shapes.Rounded(pill, pill.Height / 2))
                using (SolidBrush fill = new SolidBrush(Shapes.Mix(AppColors.Background, AppColors.Violet, 0.18)))
                using (Pen edge = new Pen(Shapes.Mix(AppColors.Background, AppColors.Violet, 0.45)))
                {
                    g.FillPath(fill, path);
                    g.DrawPath(edge, path);
                }
                TextRenderer.DrawText(g, badge, badgeFont, Rectangle.Round(pill), AppColors.Lavender,
                                      TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            // Word mark: "Edge" in white + "Trade" in violet, centred together.
            int top = (int)(252 * s);
            using (Font mark = new Font("Segoe UI Variable Display Semib", 26f))
            using (Font tagline = new Font("Segoe UI Variable Text", 9.5f))
            {
                // "Trade" starts where "Edge" ends: the width of "EdgeTrade" minus the width of "Trade".
                Size whole = TextRenderer.MeasureText("EdgeTrade", mark, Size.Empty, TextFormatFlags.NoPadding);
                Size trade = TextRenderer.MeasureText("Trade", mark, Size.Empty, TextFormatFlags.NoPadding);
                int left = (all.Width - whole.Width) / 2;
                TextRenderer.DrawText(g, "Edge", mark, new Point(left, top), AppColors.Text, TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, "Trade", mark, new Point(left + whole.Width - trade.Width, top), AppColors.Violet, TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, "Peer-to-peer currency exchange with escrow protection", tagline,
                                      new Rectangle(0, top + whole.Height + (int)(6 * s), all.Width, (int)(24 * s)),
                                      AppColors.Muted, TextFormatFlags.HorizontalCenter);
            }

            // Progress bar: a rounded track, filled with a magenta-to-lavender gradient.
            float barLeft = 70 * s, barWidth = all.Width - 2 * barLeft, barTop = all.Height - 78 * s, barHeight = 8 * s;
            RectangleF track = new RectangleF(barLeft, barTop, barWidth, barHeight);
            using (GraphicsPath path = Shapes.Rounded(track, barHeight / 2))
            using (SolidBrush trackBrush = new SolidBrush(AppColors.Input))
            {
                g.FillPath(trackBrush, path);
            }
            if (_progress > 0.01f)
            {
                RectangleF filled = new RectangleF(barLeft, barTop, Math.Max(barHeight, barWidth * _progress), barHeight);
                using (GraphicsPath path = Shapes.Rounded(filled, barHeight / 2))
                using (LinearGradientBrush fill = new LinearGradientBrush(track, Color.FromArgb(226, 68, 159), AppColors.Lavender, 0f))
                {
                    g.FillPath(fill, path);
                }
            }

            // Status text on the left, percentage on the right.
            using (Font small = new Font("Segoe UI Variable Text", 8.75f))
            using (Font percent = new Font("Bahnschrift SemiBold", 9f))
            {
                Rectangle line = new Rectangle((int)barLeft, (int)(barTop + 16 * s), (int)barWidth, (int)(22 * s));
                TextRenderer.DrawText(g, _status, small, line, _statusColor, TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, (int)Math.Round(_progress * 100) + "%", percent, line, AppColors.Lavender, TextFormatFlags.Right);
            }
        }

        /// <summary>
        /// Draws the logo as a spinning coin. A coin seen from the side gets narrower,
        /// so its width is diameter x |cos(angle)|, and darker copies behind it make the edge.
        /// </summary>
        private void DrawCoin(Graphics g, float centerX, float centerY, float diameter)
        {
            float s = ClientSize.Width / 560f;
            float cos = (float)Math.Cos(_angle);
            float width = Math.Max(6 * s, Math.Abs(cos) * diameter);
            float left = centerX - width / 2f;
            float top = centerY - diameter / 2f;

            // The coin's edge: stacked darker ellipses, thickest when the coin is side-on.
            float depth = (1f - Math.Abs(cos)) * 12 * s + 2 * s;
            float direction = cos >= 0 ? 1f : -1f;
            using (SolidBrush rim = new SolidBrush(Shapes.Mix(Color.FromArgb(56, 0, 82), AppColors.Violet, 0.55)))
            {
                for (float i = depth; i > 0; i -= 1f)
                {
                    g.FillEllipse(rim, left + direction * i, top, width, diameter);
                }
            }

            // The face: a lavender-to-violet ring around a light tile with the logo.
            RectangleF face = new RectangleF(left, top, width, diameter);
            using (LinearGradientBrush ring = new LinearGradientBrush(face, AppColors.Lavender, AppColors.Violet, 45f))
            {
                g.FillEllipse(ring, face);
            }
            RectangleF inner = RectangleF.Inflate(face, -width * 0.07f, -diameter * 0.07f);
            if (inner.Width > 2f)
            {
                using (SolidBrush tile = new SolidBrush(Color.FromArgb(246, 238, 255)))
                {
                    g.FillEllipse(tile, inner);
                }
                if (width > 20 * s)
                {
                    // Squash the logo sideways by the same amount as the coin.
                    GraphicsState saved = g.Save();
                    using (GraphicsPath clip = new GraphicsPath())
                    {
                        clip.AddEllipse(inner);
                        g.SetClip(clip);
                    }
                    g.TranslateTransform(centerX, centerY);
                    g.ScaleTransform(Math.Max(0.05f, Math.Abs(cos)), 1f);
                    float size = diameter * 0.74f;
                    g.DrawImage(_logo, -size / 2f, -size / 2f, size, size);
                    g.Restore(saved);
                }
            }

            // A little white shine on the top-left of the coin.
            using (Pen shine = new Pen(Color.FromArgb(90, Color.White), 2 * s))
            {
                g.DrawArc(shine, RectangleF.Inflate(face, -width * 0.03f, -diameter * 0.03f), 200, 70);
            }
        }

        private void SplashForm_Load(object sender, EventArgs e)
        {

        }
    }
}
