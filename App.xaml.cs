using System.Net.NetworkInformation;
using System.Windows;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer
{
    public partial class App : Application
    {
        private Update updater = new Update();
        public static MainWindow MainAppWindow { get; private set; }

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            MainAppWindow = new MainWindow();

            //Check for updates
            bool updated = await updater.CheckAndRunUpdaterAsync();

            if (!updated)
            {
                OptionsHelper.ExtractOptionsToTemp();
                SplashWindow splash = new SplashWindow();
                splash.Show();
            }
            else
            {
                Shutdown();
            }
        }
    }
}