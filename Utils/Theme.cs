using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace EdgeTrade.Utils
{
    /// <summary>
    /// EdgeTrade "violet dusk" design system: palette, fonts, DPI scaling, icons and
    /// drawing helpers shared by every screen. Never hard-code colors in forms — use these.
    /// </summary>
    public static class Theme
    {
        // ---------------------------------------------------------------
        // Palette
        // ---------------------------------------------------------------

        // Base brand colors (from the EdgeTrade color scheme and logo)
        public static readonly Color Violet = Hex("#C549FF");
        public static readonly Color VioletHover = Hex("#D37BFF");
        public static readonly Color VioletPressed = Hex("#A93AE0");
        public static readonly Color DeepPurple = Hex("#380052");
        public static readonly Color Lavender = Hex("#EBBFFF");
        public static readonly Color Magenta = Hex("#E2449F");
        public static readonly Color LogoGold = Hex("#FFD900");

        // Surfaces (deep violet instead of black)
        public static readonly Color Background = Hex("#1B1030");
        public static readonly Color Chrome = Hex("#150C27");
        public static readonly Color Panel = Hex("#24163F");
        public static readonly Color Card = Panel;
        public static readonly Color CardHeader = Hex("#2A1B49");
        public static readonly Color Elevated = Hex("#30205A");
        public static readonly Color Input = Hex("#1D1236");
        public static readonly Color Border = Hex("#3F2C68");
        public static readonly Color BorderSoft = Hex("#33244F");
        public static readonly Color LogoTile = Hex("#F6EEFF");

        // Text
        public static readonly Color Text = Hex("#F8F3FF");
        public static readonly Color TextSoft = Hex("#E4D8FA");
        public static readonly Color Muted = Hex("#B3A3D6");
        public static readonly Color Faint = Hex("#8574AD");
        public static readonly Color OnAccent = Hex("#1A0B2E");

        // Light semantic accents
        public static readonly Color Buy = Hex("#34E0A1");
        public static readonly Color Sell = Hex("#FF6B93");
        public static readonly Color Gold = Hex("#FFD54F");
        public static readonly Color Amber = Hex("#FFB547");
        public static readonly Color Sky = Hex("#7CC4FF");

        // Backwards-compatible aliases
        public static readonly Color AskGreen = Buy;
        public static readonly Color BidRed = Sell;
        public static readonly Color Accent = Violet;
        public static readonly Color Black = Hex("#000000");

        public static Color Hex(string html)
        {
            return ColorTranslator.FromHtml(html);
        }

        /// <summary>Opaque mix: t=0 gives <paramref name="a"/>, t=1 gives <paramref name="b"/>.</summary>
        public static Color Blend(Color a, Color b, double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return Color.FromArgb(
                (int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t),
                (int)Math.Round(a.B + (b.B - a.B) * t));
        }

        /// <summary>A soft, opaque tint of <paramref name="color"/> over <paramref name="surface"/> (for badges and pills).</summary>
        public static Color Soft(Color color, Color surface)
        {
            return Blend(surface, color, 0.18);
        }

        public static Color Soft(Color color)
        {
            return Soft(color, Card);
        }

        // ---------------------------------------------------------------
        // DPI
        // ---------------------------------------------------------------

        private static float _scale = -1f;

        /// <summary>
        /// Makes the process DPI-aware so Windows renders text natively instead of
        /// bitmap-stretching it (the cause of blurry/pixelated text at 125–150% scaling).
        /// Call before any window is created.
        /// </summary>
        public static void InitializeDpiAwareness()
        {
            try
            {
                // PROCESS_SYSTEM_DPI_AWARE
                SetProcessDpiAwareness(1);
            }
            catch (Exception)
            {
                try
                {
                    SetProcessDPIAware();
                }
                catch (Exception)
                {
                    // Older Windows: fall back to default behaviour.
                }
            }
        }

        /// <summary>Device DPI / 96.</summary>
        public static float ScaleFactor
        {
            get
            {
                if (_scale < 0f)
                {
                    using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                    {
                        _scale = g.DpiX / 96f;
                    }
                }
                return _scale;
            }
        }

        /// <summary>Scales a 96-DPI pixel value to the current DPI.</summary>
        public static int S(int pixels)
        {
            return (int)Math.Round(pixels * ScaleFactor);
        }

        public static float S(float pixels)
        {
            return pixels * ScaleFactor;
        }

        public static Padding S(int left, int top, int right, int bottom)
        {
            return new Padding(S(left), S(top), S(right), S(bottom));
        }

        public static Size S(Size size)
        {
            return new Size(S(size.Width), S(size.Height));
        }

        // ---------------------------------------------------------------
        // Fonts
        // ---------------------------------------------------------------

        private static readonly HashSet<string> InstalledFamilies = LoadInstalledFamilies();
        private static readonly Dictionary<string, Font> FontCache = new Dictionary<string, Font>();

        public static readonly string UiFamily = Pick("Segoe UI Variable Text", "Segoe UI");
        public static readonly string UiSemiboldFamily = Pick("Segoe UI Variable Text Semibold", "Segoe UI Semibold");
        public static readonly string DisplayFamily = Pick("Segoe UI Variable Display Semib", "Segoe UI Semibold");
        public static readonly string MonoFamily = Pick("Cascadia Mono", "Consolas");
        public static readonly string MonoSemiboldFamily = Pick("Cascadia Mono SemiBold", "Consolas");
        public static readonly string IconFamily = Pick("Segoe Fluent Icons", "Segoe MDL2 Assets");

        public static Font Ui(float points)
        {
            return GetFont(UiFamily, points, FontStyle.Regular);
        }

        public static Font UiSemibold(float points)
        {
            return GetFont(UiSemiboldFamily, points, FontStyle.Regular);
        }

        public static Font UiBold(float points)
        {
            return GetFont(UiFamily, points, FontStyle.Bold);
        }

        public static Font Display(float points)
        {
            return GetFont(DisplayFamily, points, FontStyle.Regular);
        }

        public static Font DisplayBold(float points)
        {
            return GetFont(DisplayFamily, points, FontStyle.Bold);
        }

        public static Font Mono(float points)
        {
            return GetFont(MonoFamily, points, FontStyle.Regular);
        }

        public static Font MonoSemibold(float points)
        {
            return GetFont(MonoSemiboldFamily, points, FontStyle.Regular);
        }

        public static Font Icon(float points)
        {
            return GetFont(IconFamily, points, FontStyle.Regular);
        }

        // Common sizes
        public static Font BodyFont { get { return Ui(9.75f); } }
        public static Font BoldFont { get { return UiSemibold(9.75f); } }
        public static Font SmallFont { get { return Ui(8.5f); } }
        public static Font CaptionFont { get { return Ui(8f); } }
        public static Font TitleFont { get { return Display(15f); } }

        private static Font GetFont(string family, float points, FontStyle style)
        {
            string key = family + "|" + points + "|" + (int)style;
            Font font;
            if (!FontCache.TryGetValue(key, out font))
            {
                font = new Font(family, points, style, GraphicsUnit.Point);
                FontCache[key] = font;
            }
            return font;
        }

        private static string Pick(string preferred, string fallback)
        {
            return InstalledFamilies.Contains(preferred) ? preferred : fallback;
        }

        private static HashSet<string> LoadInstalledFamilies()
        {
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (InstalledFontCollection fonts = new InstalledFontCollection())
            {
                foreach (FontFamily family in fonts.Families)
                {
                    names.Add(family.Name);
                }
            }
            return names;
        }

        // ---------------------------------------------------------------
        // Icons (Segoe Fluent Icons / MDL2 code points)
        // ---------------------------------------------------------------

        public static class Glyph
        {
            public const string Swap = "";
            public const string Wallet = "";
            public const string Orders = "";
            public const string Chart = "";
            public const string Ledger = "";
            public const string Settings = "";
            public const string SignOut = "";
            public const string Refresh = "";
            public const string Dashboard = "";
            public const string Approve = "";
            public const string Sliders = "";
            public const string Shield = "";
            public const string Add = "";
            public const string Close = "";
            public const string Search = "";
            public const string Copy = "";
            public const string Deposit = "";
            public const string Withdraw = "";
            public const string Target = "";
            public const string Bell = "";
            public const string Globe = "";
            public const string Info = "";
            public const string Warning = "";
            public const string Error = "";
            public const string Check = "";
            public const string User = "";
            public const string People = "";
            public const string Lock = "";
            public const string Eye = "";
            public const string ChevronDown = "";
            public const string ArrowUp = "";
            public const string ArrowDown = "";
            public const string Receipt = "";
            public const string Database = "";
            public const string Coins = "";
        }

        // ---------------------------------------------------------------
        // Logo & icon
        // ---------------------------------------------------------------

        private static Image _logo;
        private static Icon _appIcon;

        /// <summary>The EdgeTrade logo (transparent PNG, square).</summary>
        public static Image Logo
        {
            get
            {
                if (_logo == null)
                {
                    using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("EdgeTrade.Assets.Logo.png"))
                    {
                        _logo = stream == null ? new Bitmap(1, 1) : (Image)new Bitmap(stream);
                    }
                }
                return _logo;
            }
        }

        public static Icon AppIcon
        {
            get
            {
                if (_appIcon == null)
                {
                    using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("EdgeTrade.Assets.EdgeTrade.ico"))
                    {
                        _appIcon = stream == null ? SystemIcons.Application : new Icon(stream);
                    }
                }
                return _appIcon;
            }
        }

        // ---------------------------------------------------------------
        // Window chrome (Windows 11 dark, violet title bar)
        // ---------------------------------------------------------------

        public static void ApplyWindowChrome(Form form)
        {
            form.Icon = AppIcon;
            form.HandleCreated += delegate { ApplyDwmAttributes(form.Handle); };
            if (form.IsHandleCreated)
            {
                ApplyDwmAttributes(form.Handle);
            }
        }

        private static void ApplyDwmAttributes(IntPtr handle)
        {
            try
            {
                int dark = 1;
                DwmSetWindowAttribute(handle, 20, ref dark, 4);              // DWMWA_USE_IMMERSIVE_DARK_MODE
                int caption = ToColorRef(Chrome);
                DwmSetWindowAttribute(handle, 35, ref caption, 4);           // DWMWA_CAPTION_COLOR (Win11)
                int text = ToColorRef(TextSoft);
                DwmSetWindowAttribute(handle, 36, ref text, 4);              // DWMWA_TEXT_COLOR (Win11)
                int border = ToColorRef(Border);
                DwmSetWindowAttribute(handle, 34, ref border, 4);            // DWMWA_BORDER_COLOR (Win11)
                int round = 2;
                DwmSetWindowAttribute(handle, 33, ref round, 4);             // DWMWA_WINDOW_CORNER_PREFERENCE = round
            }
            catch (Exception)
            {
                // Older Windows: keep the default title bar.
            }
        }

        /// <summary>Dark scrollbars / list styling for a native control.</summary>
        public static void ApplyDarkScrollbars(Control control)
        {
            control.HandleCreated += delegate
            {
                try { SetWindowTheme(control.Handle, "DarkMode_Explorer", null); } catch (Exception) { }
            };
            if (control.IsHandleCreated)
            {
                try { SetWindowTheme(control.Handle, "DarkMode_Explorer", null); } catch (Exception) { }
            }
        }

        private static int ToColorRef(Color c)
        {
            return c.R | (c.G << 8) | (c.B << 16);
        }

        // ---------------------------------------------------------------
        // Drawing helpers
        // ---------------------------------------------------------------

        public static void PrepareGraphics(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        }

        public static GraphicsPath RoundedRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float r = Math.Max(0f, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f));
            if (r <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }
            float d = r * 2f;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void FillRounded(Graphics g, RectangleF rect, float radius, Color fill)
        {
            using (GraphicsPath path = RoundedRect(rect, radius))
            using (SolidBrush brush = new SolidBrush(fill))
            {
                g.FillPath(brush, path);
            }
        }

        public static void DrawRounded(Graphics g, RectangleF rect, float radius, Color border, float width)
        {
            using (GraphicsPath path = RoundedRect(rect, radius))
            using (Pen pen = new Pen(border, width))
            {
                g.DrawPath(pen, path);
            }
        }

        /// <summary>Draws text with GDI (crisp ClearType, matches Labels).</summary>
        public static void DrawText(Graphics g, string text, Font font, Rectangle bounds, Color color, TextFormatFlags flags)
        {
            TextRenderer.DrawText(g, text ?? string.Empty, font, bounds, color,
                flags | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }

        public static Size MeasureText(string text, Font font)
        {
            return TextRenderer.MeasureText(text ?? string.Empty, font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }

        private static readonly Color[] AvatarColors =
        {
            Hex("#C549FF"), Hex("#34E0A1"), Hex("#FFD54F"), Hex("#7CC4FF"), Hex("#FF6B93"), Hex("#FFB547"), Hex("#E2449F")
        };

        public static Color AvatarColor(string seed)
        {
            int hash = 0;
            foreach (char ch in seed ?? string.Empty)
            {
                hash = (hash * 31 + ch) & 0x7FFFFFFF;
            }
            return AvatarColors[hash % AvatarColors.Length];
        }

        public static string Initials(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "?";
            }
            string[] parts = name.Trim().Split(new[] { ' ', '_', '.' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
            {
                return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpperInvariant();
            }
            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
        }

        /// <summary>Rounded-square avatar with initials, tinted by the name.</summary>
        public static void DrawAvatar(Graphics g, Rectangle rect, string name, Color surface)
        {
            Color tone = AvatarColor(name);
            FillRounded(g, rect, rect.Height * 0.32f, Blend(surface, tone, 0.24));
            DrawRounded(g, new RectangleF(rect.X + 0.5f, rect.Y + 0.5f, rect.Width - 1f, rect.Height - 1f),
                rect.Height * 0.32f, Blend(surface, tone, 0.5), 1f);
            DrawText(g, Initials(name), UiSemibold(Math.Max(7f, rect.Height / ScaleFactor * 0.34f)), rect, tone,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        /// <summary>Draws the logo on a light lavender rounded tile.</summary>
        public static void DrawLogoTile(Graphics g, Rectangle rect, float radius)
        {
            FillRounded(g, rect, radius, LogoTile);
            int inset = (int)(rect.Width * 0.1f);
            Rectangle inner = Rectangle.Inflate(rect, -inset, -inset);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(Logo, inner);
        }

        // ---------------------------------------------------------------
        // Native
        // ---------------------------------------------------------------

        [DllImport("shcore.dll")]
        private static extern int SetProcessDpiAwareness(int value);

        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);
    }
}
