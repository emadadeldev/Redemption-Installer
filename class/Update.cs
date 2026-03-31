using System;
using System.Net.Http;
using System.Threading.Tasks;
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
                string currentVersion = Helpers.OptionsHelper.GetProgramVersion();
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd($"RTEA/{currentVersion}");
                    client.DefaultRequestHeaders.UserAgent.ParseAdd($"({Environment.OSVersion.Platform})");

                    HttpResponseMessage response = await client.GetAsync(Urls._InstallerVersion);
                    if (!response.IsSuccessStatusCode) return false;

                    string latestVersion = (await response.Content.ReadAsStringAsync())?.Trim();
                    if (string.IsNullOrWhiteSpace(latestVersion)) return false;

                    if (!currentVersion.Equals(latestVersion, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء التحقق من التحديث:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }

            return false;
        }
    }
}