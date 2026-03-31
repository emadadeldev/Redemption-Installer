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
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("RTEA");

                    HttpResponseMessage response = await client.GetAsync(Urls._InstallerVersion);

                    if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                    {
                        MessageBox.Show(
                           "يبدو أن هناك قيود في منطقتك للوصول إلى سيرفر التحميل.\n" +
                            "VPN حاول الاتصال من شبكة أخرى أو استخدام",
                            "خطأ الاتصال بالسيرفر",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning
                        );
                        return false;
                    }

                    if (!response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(
                            $"تعذر الوصول إلى الرابط أو حدث خطأ في السيرفر.\nكود الخطأ: {(int)response.StatusCode} {response.ReasonPhrase}",
                            "خطأ في التحديث",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning
                        );
                        return false;
                    }

                    string latestVersion = (await response.Content.ReadAsStringAsync())?.Trim();

                    if (string.IsNullOrWhiteSpace(latestVersion) || latestVersion.Equals("unknown", StringComparison.OrdinalIgnoreCase))
                    {
                        return false;
                    }

                    if (!currentVersion.Equals(latestVersion, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }

                    return false;
                }
            }
            catch (HttpRequestException httpEx)
            {
                MessageBox.Show(
                    "تعذر الاتصال بالسيرفر. تحقق من اتصالك بالإنترنت .\nتفاصيل:\n" + httpEx.Message,
                    "خطأ في الاتصال",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ غير متوقع أثناء التحقق من التحديث:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }

            return false;
        }
    }
}