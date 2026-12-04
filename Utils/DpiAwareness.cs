using System;
using System.Runtime.InteropServices;

namespace EdgeTrade.Utils
{
    /// <summary>
    /// Opts the process into system DPI awareness so Windows renders text natively at
    /// 125–150% scaling instead of bitmap-stretching it (blurry / pixelated text).
    /// Must run first in Main — before anything touches GDI+, fonts or <see cref="Theme"/>,
    /// because GDI+ caches the DPI it sees when it starts.
    /// </summary>
    public static class DpiAwareness
    {
        public static void Enable()
        {
            try
            {
                SetProcessDpiAwareness(1); // PROCESS_SYSTEM_DPI_AWARE
            }
            catch (Exception)
            {
                try
                {
                    SetProcessDPIAware();
                }
                catch (Exception)
                {
                    // Very old Windows: default behaviour.
                }
            }
        }

        /// <summary>System DPI as Windows reports it (96 when the process is not DPI-aware).</summary>
        public static int SystemDpi
        {
            get
            {
                try
                {
                    uint dpi = GetDpiForSystem();
                    return dpi == 0 ? 96 : (int)dpi;
                }
                catch (Exception)
                {
                    return 96;
                }
            }
        }

        [DllImport("shcore.dll")]
        private static extern int SetProcessDpiAwareness(int value);

        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        private static extern uint GetDpiForSystem();
    }
}
