using System;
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
                if (current == null) return false;

                var fvi = FileVersionInfo.GetVersionInfo(current.Location);
                string currentVersion = fvi.FileVersion;

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "rtea.Installer.exe");

                    HttpResponseMessage response = await client.GetAsync(Urls._InstallerVersion);
                    if (!response.IsSuccessStatusCode) return false;

                    string latestVersion = (await response.Content.ReadAsStringAsync())?.Trim();
                    if (string.IsNullOrWhiteSpace(latestVersion)) return false;

                    if (!currentVersion.Equals(latestVersion, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show(
                            "أنت تستخدم نسخة أقدم من المثبت. سيتم توجيهك لتحميل النسخة الأحدث.",
                            "تحديث مطلوب",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information
                        );

                        try
                        {
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = Urls._DownloadLink,
                                UseShellExecute = true
                            });
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                "حدث خطأ أثناء محاولة فتح رابط التحميل:\n" + ex.Message,
                                "خطأ",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error
                            );
                        }

                        Application.Current.Shutdown();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء التحقق من التحديث :\n" + ex.Message,
                    "خطأ",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }

            return false;
        }
    }
}