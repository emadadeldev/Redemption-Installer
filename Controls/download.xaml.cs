using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Xml;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    public partial class Download : UserControl
    {
        private const int MaxZipEntries = 10_000;
        private const long MaxTotalUncompressedBytes = 4L * 1024 * 1024 * 1024;

        private static readonly HttpClient SharedHttpClient = CreateHttpClient();

        private bool isDownloading;
        private bool downloadCompleted;
        private bool downloadFailed;

        public bool IsDownloading => isDownloading;
        public bool DownloadCompleted => downloadCompleted;
        public bool DownloadFailed => downloadFailed;
        public Action OnDownloading { get; set; }
        public Action<bool> OnDownloadCompleted { get; set; }

        public Download()
        {
            InitializeComponent();
            InitializeProgressBar();
        }

        private static HttpClient CreateHttpClient()
        {
            var client = new HttpClient
            {
                Timeout = TimeSpan.FromMinutes(10)
            };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Redemption-Installer/1.0");
            return client;
        }

        private void InitializeProgressBar()
        {
            prog.Minimum = 0;
            prog.Maximum = 100;
            prog.Value = 0;
        }

        public async Task CheckNewVer()
        {
            downloadFailed = false;

            if (!Api.IsDataLoaded)
            {
                await Api.FetchApiAsync();
            }

            string localXmlPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "lml",
                "RTEA",
                "Subtitles",
                "install.xml"
            );

            string remoteVersion;
            string currentVersion = null;

            try
            {
                remoteVersion = Api.GetApi("_lmlVer");
            }
            catch (Exception)
            {
                downloadFailed = true;
                return;
            }

            if (File.Exists(localXmlPath))
            {
                try
                {
                    var settings = new XmlReaderSettings
                    {
                        DtdProcessing = DtdProcessing.Prohibit,
                        XmlResolver = null
                    };

                    var xmlDoc = new XmlDocument { XmlResolver = null };
                    using (var reader = XmlReader.Create(localXmlPath, settings))
                    {
                        xmlDoc.Load(reader);
                    }

                    XmlNode versionNode = xmlDoc.SelectSingleNode("//EasyInstall/Version");
                    if (versionNode != null)
                        currentVersion = versionNode.InnerText.Trim();
                }
                catch
                {
                    currentVersion = null;
                }
            }

            if (string.Equals(currentVersion, remoteVersion, StringComparison.OrdinalIgnoreCase))
            {
                _loadingText.Text = $"لا يتوفر تحديث حالياً.\nالإصدار المثبت من التعريب v{currentVersion}";
                MainWindow.MainAppWindow._next.IsEnabled = true;
            }
            else
            {
                _loadingText.Text = $"يتوفر تحديث جديد من التعريب\nالإصدار v{remoteVersion}";
                MainWindow.MainAppWindow._next.IsEnabled = true;
                MainWindow.MainAppWindow._next.Content = "تنزيل";
            }
        }

        public async void StartDownload()
        {
            await StartDownloadAsync(CancellationToken.None);
        }

        public async Task StartDownloadAsync(CancellationToken cancellationToken = default)
        {
            if (isDownloading)
                return;

            bool success = false;
            isDownloading = true;
            downloadCompleted = false;
            downloadFailed = false;

            _loadingText.Text = "جارِ تنزيل احدث نسخة من التعريب...";
            _loadingText.FontSize = 16;

            prog.Value = 0;
            prog.Visibility = Visibility.Visible;

            OnDownloading?.Invoke();

            MainWindow.MainAppWindow._back.IsEnabled = false;
            MainWindow.MainAppWindow._delete.IsEnabled = false;

            string docsDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string downloadRoot = Path.Combine(docsDir, "RTEA");
            string extractDir = AppDomain.CurrentDomain.BaseDirectory;

            try
            {
                string selectedGameVersion = Api.SelectedGameVersion;
                if (string.IsNullOrWhiteSpace(selectedGameVersion))
                    throw new InvalidOperationException("لم يتم تحديد نسخة اللعبة.");

                Directory.CreateDirectory(downloadRoot);

                string lmlUpdateUrl = Api.GetGameApi(selectedGameVersion, "_LmlUpdate");
                string lmlZipPath = Path.Combine(downloadRoot, "update.zip");

                bool lmlResult = await DownloadFileAsync(lmlUpdateUrl, lmlZipPath, 0, 50, cancellationToken);
                if (!lmlResult)
                {
                    _loadingText.Text = "حدث خطأ أثناء تنزيل التعريب.";
                    SetRetryButton();
                    downloadFailed = true;
                    return;
                }

                await ExtractZipSafelyAsync(lmlZipPath, extractDir, cancellationToken);

                string extraFilesUrl = null;
                try
                {
                    extraFilesUrl = Api.GetGameApi(selectedGameVersion, "extrafiles");
                }
                catch (KeyNotFoundException)
                {
                    extraFilesUrl = null;
                }

                if (!string.IsNullOrWhiteSpace(extraFilesUrl))
                {
                    string extraZipPath = Path.Combine(downloadRoot, "extra.zip");

                    bool extraResult = await DownloadFileAsync(extraFilesUrl, extraZipPath, 50, 100, cancellationToken);
                    if (!extraResult)
                    {
                        _loadingText.Text = "حدث خطأ أثناء تنزيل الملفات الإضافية.";
                        SetRetryButton();
                        downloadFailed = true;
                        return;
                    }

                    await ExtractZipSafelyAsync(extraZipPath, extractDir, cancellationToken);
                }

                prog.Value = 100;
                success = true;
                downloadCompleted = true;

                MainWindow.MainAppWindow._next.Content = "التالي";
                MainWindow.MainAppWindow._next.IsEnabled = true;
                MainWindow.MainAppWindow.GoToPage(5);
            }
            catch (Exception ex)
            {
                downloadFailed = true;
                _loadingText.Text = $"حدث خطأ أثناء التنزيل أو التثبيت:\n{ex.Message}";
                SetRetryButton();
            }
            finally
            {
                TryDeleteDirectory(downloadRoot);
                isDownloading = false;
                OnDownloadCompleted?.Invoke(success);
            }
        }

        private void SetRetryButton()
        {
            MainWindow.MainAppWindow._next.IsEnabled = true;
            MainWindow.MainAppWindow._next.Content = "تنزيل";
        }

        private async Task<bool> DownloadFileAsync(
            string url,
            string destination,
            double progressStart,
            double progressEnd,
            CancellationToken cancellationToken)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri uri) ||
                (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
            {
                _loadingText.Text = "رابط التنزيل غير صالح.";
                return false;
            }

            try
            {
                using (HttpResponseMessage response = await SharedHttpClient.GetAsync(
                    uri,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken))
                {
                    if (!response.IsSuccessStatusCode)
                        return false;

                    long totalBytes = response.Content.Headers.ContentLength ?? -1;
                    long totalRead = 0;
                    int lastReportedPercent = -1;

                    byte[] buffer = new byte[81920];

                    using (Stream contentStream = await response.Content.ReadAsStreamAsync())
                    using (FileStream fileStream = new FileStream(
                        destination,
                        FileMode.Create,
                        FileAccess.Write,
                        FileShare.None,
                        bufferSize: 81920,
                        useAsync: true))
                    {
                        int bytesRead;
                        while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
                        {
                            await fileStream.WriteAsync(buffer, 0, bytesRead, cancellationToken);
                            totalRead += bytesRead;

                            if (totalBytes > 0)
                            {
                                double fileProgress = (double)totalRead / totalBytes;
                                double overallProgress = progressStart + (fileProgress * (progressEnd - progressStart));
                                int display = (int)Math.Round(overallProgress);

                                if (display != lastReportedPercent)
                                {
                                    lastReportedPercent = display;
                                    await Dispatcher.InvokeAsync(() => prog.Value = display);
                                }
                            }
                        }
                    }

                    await Dispatcher.InvokeAsync(() => prog.Value = progressEnd);
                    return true;
                }
            }
            catch (Exception ex)
            {
                _loadingText.Text = $"حدث خطأ أثناء تنزيل التعريب.\n{ex.Message}";
                return false;
            }
        }

        private async Task ExtractZipSafelyAsync(string zipPath, string destinationRoot, CancellationToken cancellationToken)
        {
            string destDir = Path.GetFullPath(destinationRoot);
            if (!destDir.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal) &&
                !destDir.EndsWith(Path.AltDirectorySeparatorChar.ToString(), StringComparison.Ordinal))
            {
                destDir += Path.DirectorySeparatorChar;
            }

            try
            {
                await Task.Run(() =>
                {
                    using (ZipArchive archive = ZipFile.OpenRead(zipPath))
                    {
                        int entryCount = 0;
                        long totalExtractedBytes = 0;

                        foreach (ZipArchiveEntry entry in archive.Entries)
                        {
                            cancellationToken.ThrowIfCancellationRequested();

                            entryCount++;
                            if (entryCount > MaxZipEntries)
                                throw new InvalidOperationException("Archive exceeds maximum allowed entry count.");

                            if (string.IsNullOrEmpty(entry.Name))
                                continue;

                            string normalizedEntry = entry.FullName.Replace('\\', '/');
                            if (normalizedEntry.StartsWith("/", StringComparison.Ordinal) ||
                                normalizedEntry.Contains("../"))
                            {
                                throw new InvalidOperationException($"Invalid archive entry path: {entry.FullName}");
                            }

                            string fullDestPath = Path.GetFullPath(Path.Combine(destDir, normalizedEntry));
                            if (!fullDestPath.StartsWith(destDir, StringComparison.OrdinalIgnoreCase))
                                throw new InvalidOperationException($"Invalid file path detected: {entry.FullName}");

                            totalExtractedBytes += entry.Length;
                            if (totalExtractedBytes > MaxTotalUncompressedBytes)
                                throw new InvalidOperationException("Archive exceeds maximum allowed uncompressed size.");

                            string dir = Path.GetDirectoryName(fullDestPath);
                            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                                Directory.CreateDirectory(dir);

                            if (File.Exists(fullDestPath))
                            {
                                FileAttributes attrs = File.GetAttributes(fullDestPath);
                                if ((attrs & FileAttributes.ReadOnly) != 0)
                                    File.SetAttributes(fullDestPath, attrs & ~FileAttributes.ReadOnly);
                            }

                            entry.ExtractToFile(fullDestPath, overwrite: true);
                        }
                    }
                }, cancellationToken);
            }
            catch (Exception ex)
            {
                await Dispatcher.InvokeAsync(() => _loadingText.Text = $"Error extracting zip: {ex.Message}");
                throw;
            }
        }

        private static void TryDeleteDirectory(string path)
        {
            try
            {
                if (Directory.Exists(path))
                    Directory.Delete(path, recursive: true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Cleanup skipped for '{path}': {ex.Message}");
            }
        }

        private void More_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.MainAppWindow?.GoToNotePage(NoteType.Changelog);
        }
    }
}