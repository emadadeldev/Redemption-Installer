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
                string localXmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/RTEA/Subtitles/install.xml");
                string remoteVersion = null;
                string currentVersion = null;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("User-Agent", "RTEA");

                    HttpResponseMessage response = await client.GetAsync(Urls.RTEAVersion);

                    if (!response.IsSuccessStatusCode)
                    {
                        _loadingText.Text = "فشل الاتصال.";
                        MainWindow.MainAppWindow._next.Content = "تنزيل";
                        downloadFailed = true;
                        return;
                    }

                    remoteVersion = (await response.Content.ReadAsStringAsync()).Trim();
                }
            }
            catch (HttpRequestException httpEx)
            {
                _loadingText.Text = "لا يوجد اتصال بالسيرفر حالياً\nتحقق من اتصالك بالإنترنت";
                MainWindow.MainAppWindow._next.Content = "تنزيل";
                downloadFailed = true;
                Console.WriteLine("HTTP Error: " + httpEx.Message);
                return;
            }
            catch (Exception ex)
            {
                _loadingText.Text = "حدث خطأ غير متوقع";
                MainWindow.MainAppWindow._next.Content = "تنزيل";
                downloadFailed = true;
                Console.WriteLine("General Error: " + ex.Message);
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
                _loadingText.Text = "لأ يوجد اتصال بالسيرفر حالياً\nاو تأكد أتصالك بالانترنت";
                downloadFailed = true;
                return;
            }

            if (isDownloading) return;

            zipFilePath = Path.Combine(Path.GetTempPath(), "RTEAlmlUpdate.zip");
            isDownloading = true;
            _loadingText.Text = "جاري تنزيل أحدث نسخة من التعريب...";
            prog.Value = 0;
            prog.Visibility = Visibility.Visible;
            OnDownloading?.Invoke();
            MainWindow.MainAppWindow._back.IsEnabled = false;
            MainWindow.MainAppWindow._delete.IsEnabled = false;

            bool success = false;

            try
            {
                bool downloadResult = await DownloadFileAsync(Urls.LmlUpdate, zipFilePath);
                if (!downloadResult)
                {
                    _loadingText.Text = "فشل التحميل.";
                    MainWindow.MainAppWindow._next.IsEnabled = true;
                    MainWindow.MainAppWindow._next.Content = "تنزيل";
                    return;
                }

                _loadingText.Text = "جاري التثبيت...";
                await Task.Run(() => ExtractZip(zipFilePath));

                if (File.Exists(zipFilePath))
                    File.Delete(zipFilePath);

                success = true;
                MainWindow.MainAppWindow._next.IsEnabled = true;
                MainWindow.MainAppWindow._next.Content = "التالي";
                MainWindow.MainAppWindow.GoToPage(4);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error during download or extraction: {ex.Message}");
                _loadingText.Text = "حدث خطأ أثناء التثبيت.";
            }
            finally
            {
                isDownloading = false;
                OnDownloadCompleted?.Invoke(success);
            }
        }
            private async Task<bool> DownloadFileAsync(string url, string destination)
            {
                try
                {
                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.UserAgent.ParseAdd("RTEA");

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

                            return true; 
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Download failed: {ex.Message}");
                    _loadingText.Text = "فشل التحميل.";
                    return false; 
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
        }
    }