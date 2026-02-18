using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
namespace Installer.Controls
{
    /// <summary>
    /// Interaction logic for download.xaml
    /// </summary>
    public partial class download : UserControl
    {
        private bool isDownloading = false;
        private string zipFilePath;

        MainWindow main = Application.Current.Windows
                       .OfType<MainWindow>()
                       .FirstOrDefault();

        public download()
        {
            InitializeComponent();
            InitializeProgressBar();
        }



        private void InitializeProgressBar()
        {
            prog.Minimum = 0;
            prog.Maximum = 100;
            prog.Value = 0;
        }



    private async Task<bool> IsInternetAvailableAsync()
    {
        try
        {
            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(5); // وقت الانتظار 5 ثواني
                                                          // نحاول نرسل طلب HEAD لأي موقع موثوق (Google أو GitHub)
                var request = new HttpRequestMessage(HttpMethod.Head, "https://www.google.com");
                var response = await client.SendAsync(request);
                return response.IsSuccessStatusCode;
            }
        }
        catch
        {
            return false;
        }
    }


        /// <summary>
        /// بدء تحميل وفك الملفات
        /// </summary>
        public async void StartDownload()
        {
            if (isDownloading) return;

            // التحقق الرسمي من الإنترنت
            bool internetAvailable = await IsInternetAvailableAsync();
            if (!internetAvailable)
            {
                MessageBox.Show("لا يوجد اتصال بالإنترنت. يرجى التحقق من الاتصال والمحاولة مرة أخرى.");
                return;
            }

            string url = "https://github.com/emadadeldev/rdr2ar/releases/latest/download/lml.zip";
            string fileName = Path.GetFileName(new Uri(url).LocalPath);
            zipFilePath = Path.Combine(Path.GetTempPath(), fileName);

            try
            {
                isDownloading = true;
                prog.Value = 0;
                _loadingText.Text = "..جاري تنزيل أحدث نسخة من التعريب";

                await DownloadFileAsync(url, zipFilePath);

                _loadingText.Text = "...جاري تثبيت التعريب";

                string extractPath = AppDomain.CurrentDomain.BaseDirectory;
                ExtractZipWithOverride(zipFilePath, extractPath);

                if (File.Exists(zipFilePath))
                    File.Delete(zipFilePath);

                Dispatcher.Invoke(() => prog.Value = 100);
                _loadingText.Text = ".تم التثبيت بنجاح";
                main._next.IsEnabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ: " + ex.Message);
            }
            finally
            {
                isDownloading = false;
            }
        }

        /// <summary>
        /// تحميل الملف مع عرض التقدم
        /// </summary>
        private async Task DownloadFileAsync(string url, string destination)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd(
                    "RDR2AR-Updater/1.0 (+https://github.com/emadadeldev)"
                );

                using (HttpResponseMessage response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead))
                {
                    response.EnsureSuccessStatusCode();

                    long totalBytes = response.Content.Headers.ContentLength ?? -1L;
                    long totalRead = 0L;

                    byte[] buffer = new byte[81920];

                    using (Stream contentStream = await response.Content.ReadAsStreamAsync())
                    using (FileStream fileStream = new FileStream(destination, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        int bytesRead;
                        while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                        {
                            await fileStream.WriteAsync(buffer, 0, bytesRead);
                            totalRead += bytesRead;

                            if (totalBytes > 0)
                            {
                                double progress = ((double)totalRead / totalBytes) * 100.0;
                                if (progress > 100) progress = 100;
                                int displayProgress = (int)Math.Round(progress);
                                Dispatcher.Invoke(() => prog.Value = displayProgress);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// فك الملفات مع استبدال الموجود والحفاظ على هيكل المجلدات
        /// </summary>
        private void ExtractZipWithOverride(string zipPath, string extractPath)
        {
            using (ZipArchive archive = ZipFile.OpenRead(zipPath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    string fullPath = Path.Combine(extractPath, entry.FullName);

                    // إذا entry مجلد
                    if (string.IsNullOrEmpty(entry.Name))
                    {
                        Directory.CreateDirectory(fullPath);
                        continue;
                    }

                    Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

                    // إزالة أي خصائص تمنع الاستبدال
                    if (File.Exists(fullPath))
                        File.SetAttributes(fullPath, FileAttributes.Normal);

                    entry.ExtractToFile(fullPath, true); // true = replace
                }
            }
        }

        public void StopDownload()
        {
            isDownloading = false;
        }

        public void GoToValue(double value)
        {
            if (value >= 0 && value <= 100)
                prog.Value = value;
        }

        private void prog_MouseDown(object sender, MouseButtonEventArgs e)
        {
            //للتجربة فقط
            StartDownload();
        }
    }
}
