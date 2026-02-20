using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.NetworkInformation;
using System.Windows;

namespace Updater
{
    public partial class App : Application
    {
        protected override void OnStartup(System.Windows.StartupEventArgs e)
        {

            base.OnStartup(e);

            MainWindow main = new MainWindow();
            main.Show();


            if (e.Args.Length < 2)
            {
                Environment.Exit(1);
                return;
            }

            string programPath = e.Args[0]; 
            string mainExeName = e.Args[1];

            try
            {
                if (!Directory.Exists(programPath))
                    Directory.CreateDirectory(programPath);

                if (!NetworkInterface.GetIsNetworkAvailable())
                {
                    MessageBox.Show("لا يوجد اتصال بالإنترنت");
                    Environment.Exit(2);
                    return;
                }

                string zipUrl = "https://github.com/emadadeldev/ittea/archive/refs/tags/26.2.15.zip";

                DownloadAndExtractZip(zipUrl, programPath);

                string mainExePath = Path.Combine(programPath, mainExeName);
                if (File.Exists(mainExePath))
                {
                    Process.Start(mainExePath);
                }

                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء التحديث:\n" + ex.Message);
                Environment.Exit(3);
            }
        }

        private void DownloadAndExtractZip(string zipUrl, string targetPath)
        {
            string tempZipPath = Path.Combine(Path.GetTempPath(), "update.zip");

            using (WebClient client = new WebClient())
            {
                client.DownloadFile(zipUrl, tempZipPath);
            }

            ExtractZipOverwrite(tempZipPath, targetPath);

            if (File.Exists(tempZipPath))
                File.Delete(tempZipPath);
        }

        private void ExtractZipOverwrite(string zipPath, string extractPath)
        {
            using (ZipArchive archive = ZipFile.OpenRead(zipPath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (string.IsNullOrEmpty(entry.Name))
                        continue;

                    string relativePath = entry.FullName;
                    int index = entry.FullName.IndexOf('/');
                    if (index >= 0)
                        relativePath = entry.FullName.Substring(index + 1);

                    string fullPath = Path.Combine(extractPath, relativePath);
                    string directory = Path.GetDirectoryName(fullPath);
                    if (!Directory.Exists(directory))
                        Directory.CreateDirectory(directory);

                    entry.ExtractToFile(fullPath, true);
                }
            }
        }
    }
}