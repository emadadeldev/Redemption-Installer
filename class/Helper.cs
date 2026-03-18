using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;

namespace EmadAdel.RedemptionTeam.Installer.Helpers
{
    public static class Urls
    {
        public const string RTEAVersion = "http://rtea.emadadel4-a0a.workers.dev/?lml-ver";
        public const string LmlUpdate = "http://rtea.emadadel4-a0a.workers.dev/?lml-update";
        public const string _InstallerVersion = "http://rtea.emadadel4-a0a.workers.dev/?installer-version";
        public const string _DownloadLink = "http://rtea.emadadel4-a0a.workers.dev/?download-installer";
    }

    public static class NetworkHelper
    {
        [DllImport("wininet.dll")]
        private static extern bool InternetGetConnectedState(out int flags, int reserved);

        public static bool IsInternetAvailable()
        {
            return InternetGetConnectedState(out int flags, 0);
        }
    }

    public static class OptionsHelper
    {
        private static string GameFolder = AppDomain.CurrentDomain.BaseDirectory;

        static MainWindow main = Application.Current.Windows
               .OfType<MainWindow>()
               .FirstOrDefault();

        public static void CopyFolder(string sourceDir, string destDir)
        {
            if (!Directory.Exists(sourceDir)) return;

            if (!Directory.Exists(destDir))
                Directory.CreateDirectory(destDir);

            foreach (var file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }

            foreach (var folder in Directory.GetDirectories(sourceDir))
            {
                string destSubFolder = Path.Combine(destDir, Path.GetFileName(folder));
                CopyFolder(folder, destSubFolder);
            }
        }

        public static void RenameSubtitle(int subBoxIndex)
        {
            string folderPath = "lml/replace/update/x64/data/ui/widgets/hud/feeds/subtitle/";

            string fileYmt = Path.Combine(folderPath, "subtitle_template.ymt");
            string fileNo = Path.Combine(folderPath, "subtitle_template.no");

            string targetFile = subBoxIndex == 1 ? fileNo : fileYmt;
            string sourceFile = subBoxIndex == 1 ? fileYmt : fileNo;

            try
            {
                if (File.Exists(sourceFile))
                {
                    if (File.Exists(targetFile))
                        File.Delete(targetFile);

                    File.Move(sourceFile, targetFile);
                    Console.WriteLine($"Renamed to {Path.GetFileName(targetFile)}");

                }
           }
            catch (Exception ex)
            {
                Console.WriteLine("Error renaming file: " + ex.Message);
            }
        }

        public static void RenameColors(int subBoxIndex)
        {
            string folderPath = "lml/RTEA/subtitles/";

            string fileColor = Path.Combine(folderPath, "colors.xml");
            string fileNo = Path.Combine(folderPath, "colors.no");

            string targetFile = subBoxIndex == 1 ? fileNo : fileColor;
            string sourceFile = subBoxIndex == 1 ? fileColor : fileNo;

            try
            {
                if (File.Exists(sourceFile))
                {
                    if (File.Exists(targetFile))
                        File.Delete(targetFile);

                    File.Move(sourceFile, targetFile);
                    Console.WriteLine($"Renamed to {Path.GetFileName(targetFile)}");

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error renaming file: " + ex.Message);
            }
        }

        public static void SaveUserSettingsToXml(string xmlPath, int fontIndex, int subColorIndex)
        {
            if (!File.Exists(xmlPath))
                return;

            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(xmlPath);

                XmlNode metadataNode = xmlDoc.SelectSingleNode("/EasyInstall/Metadata");
                if (metadataNode != null)
                {
                    XmlNode fontNode = metadataNode.SelectSingleNode("Font");
                    if (fontNode != null)
                        fontNode.InnerText = fontIndex.ToString();
                    else
                    {
                        XmlElement newFont = xmlDoc.CreateElement("Font");
                        newFont.InnerText = fontIndex.ToString();
                        metadataNode.AppendChild(newFont);
                    }

                    XmlNode subColorNode = metadataNode.SelectSingleNode("SubColor");
                    if (subColorNode != null)
                        subColorNode.InnerText = subColorIndex.ToString();
                    else
                    {
                        XmlElement newSubColor = xmlDoc.CreateElement("SubColor");
                        newSubColor.InnerText = subColorIndex.ToString();
                        metadataNode.AppendChild(newSubColor);
                    }
                    
                    xmlDoc.Save(xmlPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("فشل حفظ الاختيارات في install.xml: " + ex.Message);
            }
        }

        public static string ExtractOptionsToTemp()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "RTEA/installer/options/");
            Directory.CreateDirectory(tempDir);

            var assembly = Assembly.GetExecutingAssembly();

            foreach (var resourceName in assembly.GetManifestResourceNames())
            {
                if (!resourceName.StartsWith("EmadAdel.RedemptionTeam.fonts"))
                    continue;

                string relativePath = resourceName.Substring("EmadAdel.RedemptionTeam.".Length); // "fonts.arial.file.gfx"

                string[] parts = relativePath.Split('.');
                if (parts.Length < 2)
                    continue;

                string fileName = parts[parts.Length - 2] + "." + parts[parts.Length - 1];

                string folderPath = string.Join(Path.DirectorySeparatorChar.ToString(), parts, 0, parts.Length - 2);
                string dir = Path.Combine(tempDir, folderPath);

                Directory.CreateDirectory(dir);

                string outPath = Path.Combine(dir, fileName);

                using (var stream = assembly.GetManifestResourceStream(resourceName))
                using (var file = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                    stream.CopyTo(file);
            }

            return tempDir;
        }

        public static void CheckGamePath()
        {
            string exePath = Path.Combine(GameFolder, "RDR2.exe");

            if (!File.Exists(exePath))
            {
                main._Overlay.Visibility = Visibility.Visible;
                main._tipText.Text = "من فضلك أنقل المثبت في مجلد اللعبة وقم بتشغيله مجدداً";
                return;
            }

            var versionInfo = FileVersionInfo.GetVersionInfo(exePath);
            if (versionInfo.ProductName != "Red Dead Redemption 2")
            {
                main._Overlay.Visibility = Visibility.Visible;
                main._tipText.Text = "انت كدا ناصح ؟ انقل المثبت في فولدر اللعبة وبطل هبل";
                return;
            }
        }
        public static string GetProgramVersion() =>
    Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "Unknown";
    }

    public static class TempFolderHelper
    {
        private static readonly string tempFolder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "RTEA");

        public static string Path => tempFolder;

        public static void CreateClean()
        {
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
            Directory.CreateDirectory(tempFolder);
        }

        public static void Delete()
        {
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
    }

    public static class CheckHleper
    {
        public static void CheckLML()
        {
            string filePath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "lml/RTEA/Subtitles/install.xml"
            );

            if (File.Exists(filePath))
            {
                MainWindow.MainAppWindow.GoToPage(3);
                MainWindow.MainAppWindow._back.Content = "خيارات";
                MainWindow.MainAppWindow._back.IsEnabled = true;
                MainWindow.MainAppWindow._delete.Visibility = Visibility.Visible;  
            }
            else
            {
                MainWindow.MainAppWindow.ShowPage(MainWindow.MainAppWindow.currentPage);
            }
        }

     
        public static void DisableLML()
        {
            string folderPath = AppDomain.CurrentDomain.BaseDirectory;

            Task.Run(() =>
            {
                string[] files = new string[]
                {
                    "dinput8.dll",
                    "ModManager.Core.dll",
                    "ModManager.NativeInterop.dll",
                    "NLog.dll",
                    "ScriptHookRDR2.dll",
                    "vfs.asi"
                };

                foreach (var fileName in files)
                {
                    string filePath = System.IO.Path.Combine(folderPath, fileName);

                    if (File.Exists(filePath))
                    {
                        string newFilePath = System.IO.Path.Combine(
                            folderPath,
                            System.IO.Path.GetFileNameWithoutExtension(fileName) +
                            "_backup" +
                            System.IO.Path.GetExtension(fileName)
                        );

                        try
                        {
                            if (File.Exists(newFilePath))
                                File.Delete(newFilePath);

                            File.Move(filePath, newFilePath);
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"حدث خطأ مع الملف {fileName}: {ex.Message}");
                        }
                    }
                }
            });
        }

        public static void EnableLML()
        {
            string folderPath = AppDomain.CurrentDomain.BaseDirectory;

            Task.Run(() =>
            {
                string[] files = new string[]
                {
                    "dinput8.dll",
                    "ModManager.Core.dll",
                    "ModManager.NativeInterop.dll",
                    "NLog.dll",
                    "ScriptHookRDR2.dll",
                    "vfs.asi"
                };

                foreach (var fileName in files)
                {
                    string backupFilePath = System.IO.Path.Combine(
                        folderPath,
                        System.IO.Path.GetFileNameWithoutExtension(fileName) + "_backup" + System.IO.Path.GetExtension(fileName)
                    );

                    string originalFilePath = System.IO.Path.Combine(folderPath, fileName);

                    if (File.Exists(backupFilePath))
                    {
                        try
                        {
                            if (File.Exists(originalFilePath))
                                File.Delete(originalFilePath);

                            File.Move(backupFilePath, originalFilePath);
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine($"حدث خطأ مع الملف {fileName}: {ex.Message}");
                        }
                    }
                    else
                    {
                        Debug.WriteLine($"{fileName} موجود بالفعل، لا حاجة لإعادة التسمية");
                    }
                }
            });
        }

        public static void DeleteRTEAFolder()
        {
            var basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml");

            var file1 = Path.Combine(basePath, "replace", "update", "x64", "patch", "textures", "ui", "ui_startup_textures", "landing_page.ytd");
            var file2 = Path.Combine(basePath, "replace", "update", "x64", "data", "ui", "widgets", "hud", "feeds", "subtitle", "subtitle_template.ymt");
            var file3 = Path.Combine(basePath, "replace", "update_4", "x64", "data", "ui", "stylescatalog.ymt");

            var folderRTEA = Path.Combine(basePath, "RTEA");

            if (File.Exists(file1)) File.Delete(file1);
            if (File.Exists(file2)) File.Delete(file2);
            if (File.Exists(file3)) File.Delete(file3);

            // حذف فولدر RTEA
            if (Directory.Exists(folderRTEA)) Directory.Delete(folderRTEA, true);
        }
    }
}