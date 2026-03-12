using System.Net.NetworkInformation;
using System.Windows;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer
{
    public partial class App : Application
    {
        private Update updater = new Update();

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            bool isNetworkAvailable = NetworkInterface.GetIsNetworkAvailable();
            if (!isNetworkAvailable)
            {
                MessageBox.Show("لا يوجد اتصال بالانترنت.");
                return;
            }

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