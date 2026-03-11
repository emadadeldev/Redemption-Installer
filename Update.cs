using System;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Windows;

namespace EmadAdel.RedemptionTeam.Installer
{
    internal class Update
    {
        private const string _InstallerVersion = "http://rtea.emadadel4-a0a.workers.dev/?installer-version";
        private const string _DownloadLink = "http://rtea.emadadel4-a0a.workers.dev/?download-installer";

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

                    var response = await client.GetAsync(_InstallerVersion);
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
                            FileName = _DownloadLink,
                            UseShellExecute = true
                        });

                        Application.Current.Shutdown();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("لا يوجد اتصال بالانترنت او هناك عطل في سيرفر التعريب حاول في وقت اخر");
            }

            return false;
        }
    }
}