using System;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace Installer
{
    internal class Update
    {
        private const string VerUrl = "https://raw.githubusercontent.com/emadadeldev/Redemption-Installer/refs/heads/main/ver.txt";
        private const string officialLink = "https://github.com/emadadeldev/Redemption-Installer/releases/latest";

        public async Task<bool> CheckAndRunUpdaterAsync()
        {
            try
            {
                Assembly current = Assembly.GetEntryAssembly();
                var fvi = FileVersionInfo.GetVersionInfo(current.Location);
                string currentVersion = fvi.FileVersion;

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "RTInstaller/1.0");
                    string latestVersion = (await client.GetStringAsync(VerUrl)).Trim();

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
                            FileName = officialLink,
                            UseShellExecute = true
                        });

                        Application.Current.Shutdown();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء التحقق من التحديث:\n" + ex.Message);
            }

            return false;
        }
    }
}