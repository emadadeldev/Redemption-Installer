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

            //Check for updates
            bool updated = await updater.CheckAndRunUpdaterAsync();

            if (!updated)
            {
                OptionsHelper.ExtractOptionsToTemp();
            }

            // NOT FIRST TIME TO START
            CheckHleper.CheckLML();
        }
    }
}