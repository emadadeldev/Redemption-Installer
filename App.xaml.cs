using System.Windows;

namespace Installer
{
    public partial class App : Application
    {
        private Update updater = new Update();

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            bool updated = await updater.CheckAndRunUpdaterAsync();

            if (!updated)
            {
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