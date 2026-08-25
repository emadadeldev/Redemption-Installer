using System.Windows;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            await Dispatcher.InvokeAsync(() => { });

            bool isConnected = await CheckHleper.CheckForConnection();

            if (isConnected)
            {
                bool hasUpdate = await CheckHleper.CheckForUpdate();

                if (hasUpdate)
                {
                    Urls.UpdaterNotify("تحديث جاهز 🎉\nتم إطلاق نسخة جديدة من المثبت، !");
                }
            }
        }
    }
}