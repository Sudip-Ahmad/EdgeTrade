using System.Drawing;

namespace EdgeTrade.Utils
{
    /// <summary>
    /// The "Violet Dusk" colours. The forms already have these colours set in the
    /// designer; this class is only used when code has to change a colour while the
    /// app is running (for example highlighting the selected menu button).
    /// </summary>
    public static class AppColors
    {
        public static readonly Color Background = Color.FromArgb(27, 16, 48);     // #1B1030
        public static readonly Color Chrome = Color.FromArgb(21, 12, 39);         // #150C27 sidebar / status bar
        public static readonly Color Card = Color.FromArgb(36, 22, 63);           // #24163F
        public static readonly Color Elevated = Color.FromArgb(48, 32, 90);       // #30205A
        public static readonly Color Input = Color.FromArgb(29, 18, 54);          // #1D1236
        public static readonly Color Border = Color.FromArgb(63, 44, 104);        // #3F2C68
        public static readonly Color Text = Color.FromArgb(248, 243, 255);        // #F8F3FF
        public static readonly Color Muted = Color.FromArgb(179, 163, 214);       // #B3A3D6
        public static readonly Color Violet = Color.FromArgb(197, 73, 255);       // #C549FF main buttons
        public static readonly Color DarkText = Color.FromArgb(26, 11, 46);       // #1A0B2E text on violet
        public static readonly Color Lavender = Color.FromArgb(235, 191, 255);    // #EBBFFF
        public static readonly Color Buy = Color.FromArgb(52, 224, 161);          // #34E0A1 mint
        public static readonly Color Sell = Color.FromArgb(255, 107, 147);        // #FF6B93 coral
        public static readonly Color Escrow = Color.FromArgb(255, 213, 79);       // #FFD54F gold
        public static readonly Color Offline = Color.FromArgb(255, 181, 71);      // #FFB547 amber
    }
}
