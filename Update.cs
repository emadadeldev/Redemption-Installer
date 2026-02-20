using System;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Linq;

namespace Installer
{
    internal class Update
    {
        private const string UpdaterResourceName = "Installer.Updater.exe";
        private const string VerUrl = "https://raw.githubusercontent.com/emadadeldev/Redemption-Installer/refs/heads/main/ver.txt";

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

                    // لو في نسخة أحدث
                    if (currentVersion != latestVersion)
                    {
                        string tempPath = Path.Combine(Path.GetTempPath(), "Updater.exe");

                        // استخراج Updater من الموارد
                        using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(UpdaterResourceName))
                        {
                            if (stream == null) return false;

                            using (FileStream fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write))
                            {
                                stream.CopyTo(fs);
                            }
                        }

                        // 🔥 قتل أي نسخة سابقة من نفس Updater.exe
                        KillMyUpdaterProcesses(tempPath);

                        // تشغيل النسخة الجديدة
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = tempPath,
                            Arguments = $"\"{Path.GetDirectoryName(current.Location)}\" \"{Path.GetFileName(current.Location)}\"",
                            UseShellExecute = true,
                            WindowStyle = ProcessWindowStyle.Normal,
                            CreateNoWindow = false
                        });

                        // إغلاق الـ Installer الحالي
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

        /// <summary>
        /// قتل أي نسخة شغالة من نفس Updater.exe بالمسار المحدد
        /// </summary>
        /// <param name="updaterPath">مسار النسخة الحالية</param>
        private void KillMyUpdaterProcesses(string updaterPath)
        {
            try
            {
                var processes = Process.GetProcessesByName("Updater");
                foreach (var process in processes)
                {
                    try
                    {
                        // نتأكد إن هذا الـ Updater هو نسختنا
                        if (string.Equals(process.MainModule.FileName, updaterPath, StringComparison.OrdinalIgnoreCase))
                        {
                            process.Kill();
                            process.WaitForExit();
                        }
                    }
                    catch
                    {
                        // تجاهل أي خطأ للوصول إلى MainModule
                    }
                }
            }
            catch
            {
                // تجاهل أي خطأ عام
            }
        }
    }
}