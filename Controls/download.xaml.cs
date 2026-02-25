using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SharpVectors.Dom.Svg;
using System.Xml;
using Installer.Helpers;
namespace Installer.Controls
{
    /// <summary>
    /// Interaction logic for download.xaml
    /// </summary>
    public partial class download : UserControl
    {
        private string zipFilePath;
        private bool isDownloading = false;
        private bool downloadCompleted = false;
        private bool downloadFailed = false;

        public bool SubBG { get; private set; } = false;
        public bool SubColor { get; private set; } = false;
        public int Font { get; private set; } = 0;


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


        public async void StartDownload()
        {
            if (isDownloading) return;

            bool isNetworkAvailable = NetworkInterface.GetIsNetworkAvailable();
            if (!isNetworkAvailable)
            {
                _loadingText.Text = "لا يوجد اتصال بالانترنت.";
                downloadFailed = true;
                return;
            }

            string localXmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/RT/Subtitles/install.xml");
            string remoteVersion = "5.0"; // النسخة الحالية على GitHub أو حسب تحديثك
            string localVersion = null;

            // التحقق من وجود الملف وقراءة النسخة و Metadata
            if (File.Exists(localXmlPath))
            {
                try
                {
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.Load(localXmlPath);

                    // قراءة النسخة
                    XmlNode versionNode = xmlDoc.SelectSingleNode("//EasyInstall/Version");
                    if (versionNode != null)
                        localVersion = versionNode.InnerText.Trim();

                    XmlNode metadataNode = xmlDoc.SelectSingleNode("//EasyInstall/Metadata");
                    if (metadataNode != null)
                    {
                        // Font
                        var fontNode = metadataNode.SelectSingleNode("Font");
                        if (fontNode != null && int.TryParse(fontNode.InnerText.Trim(), out int fontVal))
                            Font = fontVal;

                        // SubColor
                        var subColorNode = metadataNode.SelectSingleNode("SubColor");
                        if (subColorNode != null && bool.TryParse(subColorNode.InnerText.Trim(), out bool subColorVal))
                            SubColor = subColorVal;

                        // SubBG
                        var subBGNode = metadataNode.SelectSingleNode("SubBG");
                        if (subBGNode != null && bool.TryParse(subBGNode.InnerText.Trim(), out bool subBGVal))
                            SubBG = subBGVal;
                    }
                }
                catch
                {
                    localVersion = null;
                }
            }

            // مقارنة النسخة
            if (localVersion != null)
            {
                if (localVersion == remoteVersion)
                {
                    _loadingText.Text = "لا يتوفر أي تحديث";
                    main._next.IsEnabled = true;
                    return;
                }
                else
                {
                    _loadingText.Text = "يوجد تحديث جاري التنزيل...";
                }
            }
            else
            {
                _loadingText.Text = "جاري تنزيل احدث نسخة من التعريب";
            }

            // بدء التحميل والتثبيت
            try
            {
                isDownloading = true;
                downloadFailed = false;
                downloadCompleted = false;

                prog.Value = 0;
                prog.Visibility = Visibility.Visible;

                string url = "https://github.com/emadadeldev/rdr2ar/releases/latest/download/lml.zip";
                zipFilePath = Path.Combine(Path.GetTempPath(), "lml.zip");

                await DownloadFileAsync(url, zipFilePath);

                _loadingText.Text = "...جاري التثبيت";
                ExtractZipWithOverride(zipFilePath, AppDomain.CurrentDomain.BaseDirectory);

                if (File.Exists(zipFilePath))
                    File.Delete(zipFilePath);

                prog.Value = 100;
                _loadingText.Text = "تم التثبيت بنجاح";

                downloadCompleted = true;
                downloadFailed = false;
                main._next.IsEnabled = true;
            }
            catch
            {
                downloadFailed = true;
                downloadCompleted = false;
                main._next.IsEnabled = true;
                _loadingText.Text = "فشل التحميل، يتم صيانة السيرفر حاليا حاول في وقت لاحق";
                main._next.Content = "تنزيل";
            }
            finally
            {
                isDownloading = false;
            }
        }


        private void Retry(object sender, RoutedEventArgs e)
        {
            //throw new NotImplementedException();
            MessageBox.Show("تنزيل مرة اخرى");
        }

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

        private void ExtractZipWithOverride(string zipPath, string extractPath)
        {
            using (ZipArchive archive = ZipFile.OpenRead(zipPath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    string fullPath = Path.Combine(extractPath, entry.FullName);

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
            }

            // keep user options
            if (SubBG)
            {
                Helper.RenameSubtitle(0);
            }
            else
            {
                Helper.RenameSubtitle(1);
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
            //للتجربة فقط
            //StartDownload();
        }
    }
}
