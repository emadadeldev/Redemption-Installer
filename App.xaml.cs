using System.Threading.Tasks;
using System.Windows;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer
{
    public partial class App : Application
    {
        private Update updater = new Update();

        // نسخة واحدة من MainWindow لكل التطبيق
        public static MainWindow MainAppWindow { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // تشغيل async بشكل آمن
            _ = StartAsync();
        }

        private async Task StartAsync()
        {
            // إنشاء MainWindow مرة واحدة فقط
            MainAppWindow = new MainWindow();

            // التحقق من التحديث
            bool updated = await updater.CheckAndRunUpdaterAsync();

            if (!updated)
            {
                OptionsHelper.ExtractOptionsToTemp();

                // عرض Splash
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