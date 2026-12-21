using System;
using System.Windows.Forms;
using EdgeTrade.Forms;

namespace EdgeTrade
{
    internal static class Program
    {
        /// <summary>The app starts here: splash screen first, then the sign-in screen.</summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // The animated splash screen loads the live rates, then closes by itself.
            using (SplashForm splash = new SplashForm())
            {
                splash.ShowDialog();
            }

            Application.Run(new LoginForm());
        }
    }
}
