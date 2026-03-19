using System;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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
                if (MainWindow.MainAppWindow != null)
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

                    XmlNode metadataNode = xmlDoc.SelectSingleNode("//EasyInstall/Metadata");
                    if (metadataNode != null)
                    {
                        XmlNode fontNode = metadataNode.SelectSingleNode("Font");
                        if (fontNode != null && int.TryParse(fontNode.InnerText.Trim(), out int fontVal))
                            Font = fontVal;

                        XmlNode subColorNode = metadataNode.SelectSingleNode("SubColor");
                        if (subColorNode != null && bool.TryParse(subColorNode.InnerText.Trim(), out bool subColorVal))
                            SubColor = subColorVal;

                        XmlNode subBGNode = metadataNode.SelectSingleNode("SubBG");
                        if (subBGNode != null && bool.TryParse(subBGNode.InnerText.Trim(), out bool subBGVal))
                            SubBG = subBGVal;
                    }
                }
                catch
                {
                    currentVersion = null;
                }
            }

            if (currentVersion == remoteVersion)
            {
                _loadingText.Text = $"لا يتوفر تحديث حالياً.\nالإصدار المثبت من التعريب: v{currentVersion}";

                if (MainWindow.MainAppWindow != null)
                {
                    MainWindow.MainAppWindow._next.IsEnabled = true;
                    MainWindow.MainAppWindow._next.Content = "إصلاح الملفات";
                }
            }
            else
            {
                _loadingText.Text = $"يتوفر تحديث جديد من التعريب\nالإصدار v{remoteVersion}.";
                if (MainWindow.MainAppWindow != null)
                {
                    MainWindow.MainAppWindow._next.IsEnabled = true;
                    MainWindow.MainAppWindow._next.Content = "تنزيل";
                }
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
                MainWindow.MainAppWindow._back.IsEnabled = false;
                MainWindow.MainAppWindow._delete.IsEnabled = false;
                isDownloading = true;
                downloadFailed = false;
                downloadCompleted = false;

                prog.Value = 0;
                prog.Visibility = Visibility.Visible;

                zipFilePath = Path.Combine(Path.GetTempPath(), "update.zip");

                await DownloadFileAsync(Urls.LmlUpdate, zipFilePath);

                _loadingText.Text = "جاري التثبيت...";

                try
                {
                    await Task.Run(() => ExtractZipWithOverride(zipFilePath));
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


                downloadCompleted = true;
                downloadFailed = false;

                if (MainWindow.MainAppWindow != null)
                    MainWindow.MainAppWindow._next.IsEnabled = true;
            }
            catch
            {
                downloadFailed = true;
                downloadCompleted = false;

                if (MainWindow.MainAppWindow != null)
                {
                    MainWindow.MainAppWindow._next.IsEnabled = true;
                    MainWindow.MainAppWindow._next.Content = "تنزيل";
                }

                _loadingText.Text = "فشل التحميل.";
            }
            finally
            {
                isDownloading = false;
                OnDownloadCompleted?.Invoke();
                MainWindow.MainAppWindow.GoToPage(4);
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

        private void ExtractZipWithOverride(string zipPath)
        {
            string tempFolder = Path.Combine(Path.GetTempPath(), "RTEA");
            string destDir = AppDomain.CurrentDomain.BaseDirectory;

            TempFolderHelper.CreateClean();

            using (ZipArchive archive = ZipFile.OpenRead(zipPath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    string fullPath = Path.Combine(tempFolder, entry.FullName);

                    if (string.IsNullOrEmpty(entry.Name))
                    {
                        Directory.CreateDirectory(fullPath);
                        continue;
                    }

                    Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

                    if (File.Exists(fullPath))
                        File.SetAttributes(fullPath, FileAttributes.Normal);

                    entry.ExtractToFile(fullPath, true);
                }

                foreach (string file in Directory.GetFiles(tempFolder))
                {
                    string destFile = Path.Combine(destDir, Path.GetFileName(file));
                    File.Copy(file, destFile, true);
                }

                string lmlFolder = Path.Combine(tempFolder, "lml");

                if (Directory.Exists(lmlFolder))
                {
                    string destLml = Path.Combine(destDir, "lml");
                    OptionsHelper.CopyFolder(lmlFolder, destLml);
                }
            }

            //if (SubBG)
              //  OptionsHelper.RenameSubtitle(0);
            //else
              //  OptionsHelper.RenameSubtitle(1);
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

        private void prog_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // StartDownload();
        }
    }
}