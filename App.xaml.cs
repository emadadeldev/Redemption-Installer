using System.Windows;

namespace Installer
{
    public partial class App : Application
    {
        private Update updater = new Update();

        protected override async void OnStartup(System.Windows.StartupEventArgs e)
        {
            base.OnStartup(e);

            bool updated = await updater.CheckAndRunUpdaterAsync();

            if (!updated)
            {
                MainWindow main = new MainWindow();
                main.Show();
            }
        }
    }
}