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

            //Check Game
            CheckHleper.CheckGamePath();
            //CheckHleper.CheckAdmin();
        }
    }
}