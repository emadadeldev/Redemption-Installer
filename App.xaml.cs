using System.Windows;
using Installer.Helpers;

namespace Installer
{
    public partial class App : Application
    {
        private Update updater = new Update();

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            //Check for updates
            bool updated = await updater.CheckAndRunUpdaterAsync();

            if (!updated)
            {
                Helper.ExtractOptionsToTemp();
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