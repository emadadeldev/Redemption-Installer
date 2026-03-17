using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Windows;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer
{
    internal class Update
    {

        public async Task<bool> CheckAndRunUpdaterAsync()
        {
            try
            {
                Assembly current = Assembly.GetEntryAssembly();
                var fvi = FileVersionInfo.GetVersionInfo(current.Location);
                string currentVersion = fvi.FileVersion;

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "rtea.Installer.exe");

                    var response = await client.GetAsync(Urls._InstallerVersion);
                    if (!response.IsSuccessStatusCode) return false;

                    string latestVersion = (await response.Content.ReadAsStringAsync()).Trim();

                    if (currentVersion != latestVersion)
                    {
                        MessageBox.Show(
                            "أنت تستخدم نسخة أقدم من المثبت. سيتم توجيهك لتحميل النسخة الأحدث.",
                            "تحديث مطلوب",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information
                        );

                        Process.Start(new ProcessStartInfo
                        {
                            FileName = Urls._DownloadLink,
                            UseShellExecute = true
                        });

                        Application.Current.Shutdown();
                        return true;
                    }
                }
            }
            catch
            {

            }

            return false;
        }
    }
}