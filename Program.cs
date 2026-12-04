using System;
using System.Windows.Forms;
using EdgeTrade.Forms;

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
            // .NET Framework 4.8 may default to older TLS versions; open.er-api.com requires TLS 1.2.
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Splash preloads live FX rates while the coin animation plays.
            using (SplashForm splash = new SplashForm())
            {
                splash.ShowDialog();
            }

            Application.Run(new LoginForm());
        }
    }
}
