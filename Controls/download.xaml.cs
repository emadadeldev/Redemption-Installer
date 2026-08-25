using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Xml;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    public partial class download : UserControl
    {
        private string zipFilePath;
        private bool isDownloading = false;
        private bool downloadCompleted = false;
        private bool downloadFailed = false;

        public bool IsDownloading => isDownloading;
        public bool DownloadCompleted => downloadCompleted;
        public bool DownloadFailed => downloadFailed;
        public Action OnDownloading { get; set; }
        public Action<bool> OnDownloadCompleted { get; set; }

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

        public async Task CheckNewVer()
        {
            string localXmlPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "lml/RTEA/Subtitles/install.xml"
            );

            string remoteVersion = null;
            string currentVersion = null;

            try
            {
                remoteVersion = Urls.GetLMLVersion();
            }
            catch (Exception)
            {
                _loadingText.Text = "تعذر التحقق من توفر تحديث جديد للتعريب.";
                downloadFailed = true;
                return;
            }

            if (File.Exists(localXmlPath))
            {
                try
                {
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.Load(localXmlPath);

                    XmlNode versionNode =
                        xmlDoc.SelectSingleNode("//EasyInstall/Version");

                    if (versionNode != null)
                        currentVersion = versionNode.InnerText.Trim();
                }
                catch
                {
                    currentVersion = null;
                }
            }

            if (currentVersion == remoteVersion)
            {
                _loadingText.Text =
                    $"لا يتوفر تحديث حالياً.\nالإصدار المثبت من التعريب v{currentVersion}";

                MainWindow.MainAppWindow._next.IsEnabled = true;
            }
            else
            {
                _loadingText.Text =
                    $"يتوفر تحديث جديد من التعريب\nالإصدار v{remoteVersion}";

                MainWindow.MainAppWindow._next.IsEnabled = true;
                MainWindow.MainAppWindow._next.Content = "تنزيل";
            }
        }

        public async void StartDownload()
        {
            if (isDownloading)
                return;

            bool success = false;

            isDownloading = true;

            _loadingText.Text = "جاري تنزيل أحدث نسخة من التعريب...";
            _loadingText.FontSize = 15;

            prog.Value = 0;
            prog.Visibility = Visibility.Visible;

            OnDownloading?.Invoke();

            MainWindow.MainAppWindow._back.IsEnabled = false;
            MainWindow.MainAppWindow._delete.IsEnabled = false;

            try
            {
                string lmlUpdateUrl =
                    Api.GetGameApi(CheckHleper.GetRDR2Version(), "_LmlUpdate");

                string lmlUpdatePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "update.rtea"
                );

                prog.Value = 0;

                bool lmlResult = await DownloadFileAsync(
                    lmlUpdateUrl,
                    lmlUpdatePath,
                    0,
                    50
                );

                if (!lmlResult)
                {
                    _loadingText.Text = "حدث خطأ أثناء تنزيل التعريب.";

                    MainWindow.MainAppWindow._next.IsEnabled = true;
                    MainWindow.MainAppWindow._next.Content = "تنزيل";

                    return;
                }

                _loadingText.Text = "جاري تثبيت تحديث التعريب...";

                await ExtractZip(lmlUpdatePath);


                // ========================
                // 2 - Extra Files
                // ========================

                string extraFilesUrl = null;

                try
                {
                    extraFilesUrl = Api.GetGameApi(CheckHleper.GetRDR2Version(), "extrafiles");
                }
                catch (KeyNotFoundException)
                {

                }

                if (!string.IsNullOrWhiteSpace(extraFilesUrl))
                {
                    string extraFilesPath = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "extra.rtea"
                    );

                    bool extraResult = await DownloadFileAsync(
                        extraFilesUrl,
                        extraFilesPath,
                        50,
                        100
                    );

                    if (!extraResult)
                    {
                        _loadingText.Text =
                            "حدث خطأ أثناء تنزيل الملفات الإضافية.";

                        MainWindow.MainAppWindow._next.IsEnabled = true;
                        MainWindow.MainAppWindow._next.Content = "تنزيل";

                        return;
                    }

                    await ExtractZip(extraFilesPath);
                }
                else
                {
                    prog.Value = 100;
                }

                // ========================
                // Done
                // ========================

                prog.Value = 100;

                success = true;

                _loadingText.Text = "تم التثبيت .";

                MainWindow.MainAppWindow._next.Content = "التالي";
                MainWindow.MainAppWindow._next.IsEnabled = true;

                MainWindow.MainAppWindow.GoToPage(5);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"Error during download or extraction: {ex.Message}"
                );

                _loadingText.Text =
                    "حدث خطأ أثناء التثبيت.";

                MainWindow.MainAppWindow._next.IsEnabled = true;
                MainWindow.MainAppWindow._next.Content = "تنزيل";
            }
            finally
            {
                isDownloading = false;
                OnDownloadCompleted?.Invoke(success);
            }
        }

        private async Task<bool> DownloadFileAsync(string url, string destination, double progressStart, double progressEnd)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("RTEA");

                    using (HttpResponseMessage response =
                        await client.GetAsync(
                            url,
                            HttpCompletionOption.ResponseHeadersRead))
                    {
                        if (!response.IsSuccessStatusCode)
                            return false;

                        long totalBytes =
                            response.Content.Headers.ContentLength ?? -1;

                        long totalRead = 0;

                        byte[] buffer = new byte[81920];

                        using (Stream contentStream =
                            await response.Content.ReadAsStreamAsync())

                        using (FileStream fileStream =
                            new FileStream(
                                destination,
                                FileMode.Create,
                                FileAccess.Write,
                                FileShare.None))
                        {
                            int bytesRead;

                            while ((bytesRead =
                                await contentStream.ReadAsync(
                                    buffer,
                                    0,
                                    buffer.Length)) > 0)
                            {
                                await fileStream.WriteAsync(
                                    buffer,
                                    0,
                                    bytesRead);

                                totalRead += bytesRead;

                                if (totalBytes > 0)
                                {
                                    double fileProgress =
                                        (double)totalRead / totalBytes;

                                    double overallProgress =
                                        progressStart +
                                        (fileProgress *
                                        (progressEnd - progressStart));

                                    int display =
                                        (int)Math.Round(overallProgress);

                                    Dispatcher.Invoke(() =>
                                    {
                                        prog.Value = display;
                                    });
                                }
                            }
                        }

                        // تأكيد الوصول لنهاية المرحلة
                        Dispatcher.Invoke(() =>
                        {
                            prog.Value = progressEnd;
                        });

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    $"Download failed: {ex.Message}"
                );

                return false;
            }
        }

        private async Task ExtractZip(string zipPath)
        {
            string destDir =
                Path.GetFullPath(
                    AppDomain.CurrentDomain.BaseDirectory
                );

            try
            {
                await Task.Run(() =>
                {
                    using (ZipArchive archive =
                        ZipFile.OpenRead(zipPath))
                    {
                        foreach (ZipArchiveEntry entry in archive.Entries)
                        {
                            if (string.IsNullOrEmpty(entry.Name))
                                continue;

                            string fullDestPath =
                                Path.GetFullPath(
                                    Path.Combine(
                                        destDir,
                                        entry.FullName
                                    )
                                );

                            if (!fullDestPath.StartsWith(
                                destDir,
                                StringComparison.OrdinalIgnoreCase))
                            {
                                throw new Exception(
                                    $"Invalid file path detected: {entry.FullName}"
                                );
                            }

                            string dir =
                                Path.GetDirectoryName(fullDestPath);

                            if (!Directory.Exists(dir))
                                Directory.CreateDirectory(dir);

                            if (File.Exists(fullDestPath))
                            {
                                File.SetAttributes(
                                    fullDestPath,
                                    FileAttributes.Normal
                                );
                            }

                            entry.ExtractToFile(
                                fullDestPath,
                                true
                            );
                        }
                    }
                });

                //if (File.Exists(zipPath))
                //  File.Delete(zipPath);
            }
            catch (Exception ex)
            {
                //if (File.Exists(zipPath))
                //  File.Delete(zipPath);

                Debug.WriteLine(
                    $"Error extracting zip: {ex.Message}"
                );

                throw;
            }
        }

        private void _more_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.MainAppWindow.GoToPage(7);
        }
    }
}