using System;
using System.Windows.Forms;
using EdgeTrade.Forms;
using EdgeTrade.Utils;

namespace EdgeTrade
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Render natively at the monitor's scaling (125–150%) instead of being bitmap-stretched (blurry text).
            Theme.InitializeDpiAwareness();

            // .NET Framework 4.8 may default to older TLS versions; open.er-api.com requires TLS 1.2.
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Splash preloads live FX rates, the currency catalog and checks the database.
            using (SplashForm splash = new SplashForm())
            {
                splash.ShowDialog();
            }

            Application.Run(new LoginForm());
        }
    }
}
