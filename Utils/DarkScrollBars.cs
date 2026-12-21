using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace EdgeTrade.Utils
{
    /// <summary>
    /// Makes the scroll bars of a control dark instead of bright white, using the dark
    /// theme built into Windows 10 and 11. On older Windows nothing happens.
    /// </summary>
    public static class DarkScrollBars
    {
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr window, string appName, string idList);

        public static void Apply(Control control)
        {
            try
            {
                SetWindowTheme(control.Handle, "DarkMode_Explorer", null);
            }
            catch (Exception)
            {
                // Not supported on this version of Windows: keep the normal scroll bars.
            }
        }
    }
}
