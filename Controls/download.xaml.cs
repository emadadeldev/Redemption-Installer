using System;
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
        public Action OnDownloadCompleted { get; set; }
        public bool SubBG { get; private set; } = false;
        public bool SubColor { get; private set; } = false;
        public int Font { get; private set; } = 0;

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
            string localXmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/RTEA/Subtitles/install.xml");
            string remoteVersion = null;
            string currentVersion = null;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "rtea.Installer.exe");
                    remoteVersion = (await client.GetStringAsync(Urls.RTEAVersion)).Trim();
                }
            }
            catch
            {
                _loadingText.Text = "لا يوجد اتصال بالسيرفر حالياً.";
                MainWindow.MainAppWindow._next.Content = "تنزيل";
                downloadFailed = true;
                return;
            }

            if (File.Exists(localXmlPath))
            {
                try
                {
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.Load(localXmlPath);

                    XmlNode versionNode = xmlDoc.SelectSingleNode("//EasyInstall/Version");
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
                _loadingText.Text = $"لا يتوفر تحديث حالياً.\nالإصدار المثبت من التعريب: v{currentVersion}";
                MainWindow.MainAppWindow._next.IsEnabled = true;
            }
            else
            {
                _loadingText.Text = $"يتوفر تحديث جديد من التعريب\nالإصدار v{remoteVersion}.";
                 MainWindow.MainAppWindow._next.IsEnabled = true;
                MainWindow.MainAppWindow._next.Content = "تنزيل";
            }
        }

        public async void StartDownload()
        {
            if (!NetworkHelper.IsInternetAvailable())
            {
                _loadingText.Text = "لا يوجد اتصال بالإنترنت.";
                downloadFailed = true;
                return;
            }

            if (isDownloading) return;

            try
            {
                _loadingText.Text = "جاري تنزيل أحدث نسخة من التعريب...";
                OnDownloading?.Invoke();
                isDownloading = true;
                downloadFailed = false;
                downloadCompleted = false;

                MainWindow.MainAppWindow._back.IsEnabled = false;
                MainWindow.MainAppWindow._delete.IsEnabled = false;

                prog.Value = 0;
                prog.Visibility = Visibility.Visible;

                zipFilePath = Path.Combine(Path.GetTempPath(), "update.zip");

                await DownloadFileAsync(Urls.LmlUpdate, zipFilePath);

                _loadingText.Text = "جاري التثبيت...";

                try
                {
                    await Task.Run(() => ExtractZip(zipFilePath));
                }
                catch
                {
                    _loadingText.Text = "حدث خطأ أثناء التثبيت.";
                    return;
                }

                if (File.Exists(zipFilePath))
                    File.Delete(zipFilePath);

                prog.Value = 100;

                _loadingText.Text = "تم التثبيت بنجاح.";
                MainWindow.MainAppWindow._next.Content = "التالي";
                MainWindow.MainAppWindow.GoToPage(4);

                downloadCompleted = true;
                downloadFailed = false;
                MainWindow.MainAppWindow._next.IsEnabled = true;
            }
            catch
            {
                downloadFailed = true;
                downloadCompleted = false;
                MainWindow.MainAppWindow._next.IsEnabled = true;
                MainWindow.MainAppWindow._next.Content = "تنزيل";
                _loadingText.Text = "فشل التحميل.";
            }
            finally
            {
                isDownloading = false;
                OnDownloadCompleted?.Invoke();
            }
        }
        private async Task DownloadFileAsync(string url, string destination)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd("rtea.Installer.exe");

                using (HttpResponseMessage response = await client.GetAsync(
                    url,
                    HttpCompletionOption.ResponseHeadersRead))
                {
                    response.EnsureSuccessStatusCode();

                    long totalBytes = response.Content.Headers.ContentLength ?? -1;
                    long totalRead = 0;

                    byte[] buffer = new byte[81920];

                    using (Stream contentStream = await response.Content.ReadAsStreamAsync())
                    using (FileStream fileStream = new FileStream(
                        destination,
                        FileMode.Create,
                        FileAccess.Write,
                        FileShare.None))
                    {
                        int bytesRead;

                        while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                        {
                            await fileStream.WriteAsync(buffer, 0, bytesRead);

                            totalRead += bytesRead;

                            if (totalBytes > 0)
                            {
                                double progress = ((double)totalRead / totalBytes) * 100;
                                int display = (int)Math.Round(progress);

                                Dispatcher.Invoke(() =>
                                {
                                    prog.Value = display;
                                });
                            }
                        }
                    }
                }
            }
        }
        private async Task ExtractZip(string zipPath)
        {
            string tempFolder = TempFolderHelper.Path;
            string destDir = AppDomain.CurrentDomain.BaseDirectory;

            TempFolderHelper.CreateClean();

            try
            {
                await Task.Run(() =>
                {
                    ZipFile.ExtractToDirectory(zipPath, tempFolder);
                });

                foreach (string file in Directory.GetFiles(tempFolder, "*", SearchOption.AllDirectories))
                {
                    string relativePath = file.Substring(tempFolder.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    string fullDestPath = Path.GetFullPath(Path.Combine(destDir, relativePath));

                    if (!fullDestPath.StartsWith(destDir, StringComparison.OrdinalIgnoreCase))
                        throw new Exception($"Invalid file path detected: {relativePath}");

                    string dir = Path.GetDirectoryName(fullDestPath);
                    if (!Directory.Exists(dir))
                        Directory.CreateDirectory(dir);

                    if (File.Exists(fullDestPath))
                        File.SetAttributes(fullDestPath, FileAttributes.Normal);

                    File.Copy(file, fullDestPath, true);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error extracting zip: {ex.Message}");
                throw;
            }
            finally
            {
                try
                {
                    TempFolderHelper.Delete();
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Failed to delete temp folder: {ex.Message}");
                }
            }
        }
        public void GoToValue(double value)
        {
            if (value >= 0 && value <= 100)
                prog.Value = value;
        }
        public bool Retry()
        {
            if (isDownloading) return false;

            if (downloadFailed)
            {
                StartDownload();
                return false;
            }

            return true;
        }
    }
}