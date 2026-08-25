using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;
using EmadAdel.RedemptionTeam.Installer.Controls;

namespace EmadAdel.RedemptionTeam.Installer.Helpers
{
    public static class Urls
    {
        public static string GetInstallerVersion()
        {
            return Api.GetApi("_InstallerVersion");
        }

        public static string GetDownloadLink()
        {
            return Api.GetApi("_DownloadLink");
        }

        public static string GetChangelog()
        {
            return Api.GetApi("_changlog");
        }

        public static string GetHowTolog()
        {
            return Api.GetApi("_howtolog");
        }

        public static string GetLMLVersion()
        {
            return Api.GetApi("_lmlVer");
        }

        public static string GetLMLUpdate(string gamever)
        {
            return Api.GetGameApi(gamever, "_LmlUpdate");
        }

        public static string GetExtraFiles(string gamever)
        {
            return Api.GetGameApi(gamever, "extrafiles");
        }

        public static void UpdaterNotify(string message)
        {
            MainWindow.MainAppWindow._Overlay.Visibility = Visibility.Visible;
            MainWindow.MainAppWindow._okBtn.Visibility = Visibility.Visible;
            MainWindow.MainAppWindow._tipText.Text = message;
            MainWindow.MainAppWindow._tipText.FontSize = 20;
        }
    }

    public static class OptionsHelper
    {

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

        public static void CopyFile(string selectedFilePath, string destDir)
        {
            if (!File.Exists(selectedFilePath))
            {
                //Console.WriteLine("الملف المحدد غير موجود: " + selectedFilePath);
                return;
            }

            if (!Directory.Exists(destDir))
                Directory.CreateDirectory(destDir);

            string destFile = Path.Combine(destDir, "install.xml");

            if (File.Exists(destFile))
                File.Delete(destFile);

            File.Copy(selectedFilePath, destFile);
            //Console.WriteLine($"تم نسخ الملف إلى: {destFile}");
        }


        public static void RenameColors(int subBoxIndex)
        {
            string folderPath = "lml/RTEA/subtitles/";

            string fileColor = Path.Combine(folderPath, "colors.xml");
            string fileNo = Path.Combine(folderPath, "_co");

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

        public static void RenameYldb(int subIndex)
        {
            string folderPath = "lml/RTEA/subtitles/texts/";

            string fileGlobal = Path.Combine(folderPath, "global.yldb");
            string fileSubs = Path.Combine(folderPath, "subs.yldb");
            string fileNo = Path.Combine(folderPath, "_no.yldb");

            try
            {
                if (subIndex == 1)
                {
                    // تفعيل subs
                    if (File.Exists(fileGlobal))
                    {
                        if (File.Exists(fileNo))
                            File.Delete(fileNo);

                        File.Move(fileGlobal, fileNo); // global -> _no
                    }

                    if (File.Exists(fileSubs))
                    {
                        File.Move(fileSubs, fileGlobal); // subs -> global
                    }
                }
                else
                {
                    // استرجاع النسخة القديمة
                    if (File.Exists(fileNo))
                    {
                        if (File.Exists(fileGlobal))
                            File.Delete(fileGlobal);

                        File.Move(fileNo, fileGlobal); // _no -> global
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error toggling yldb: " + ex.Message);
            }
        }

        public static void UpdateSubtitleFontSize(int selectedIndex)
        {
            int selectedFontSize;

            switch (selectedIndex)
            {
                case 0:
                    selectedFontSize = 71;
                    break;
                case 1:
                    selectedFontSize = 84;
                    break;
                case 2:
                    selectedFontSize = 92;
                    break;
                default:
                    return;
            }

            string xmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/replace/update_4/x64/data/ui/stylescatalog.ymt");

            if (!File.Exists(xmlPath))
                return;

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlPath);

            XmlNode hudSubtitleNode = xmlDoc.SelectSingleNode("//Item[ID='HUD_SUBTITLE_TEXT']/StyleVariants");

            if (hudSubtitleNode != null)
            {
                XmlNodeList textStyleNodes = hudSubtitleNode.SelectNodes(".//Item[@type='UITextStyleProperty']/FontSize");

                foreach (XmlNode fontSizeNode in textStyleNodes)
                {
                    XmlAttribute valueAttr = fontSizeNode.Attributes["value"];
                    if (valueAttr != null)
                        valueAttr.Value = selectedFontSize.ToString();
                    else
                    {
                        XmlAttribute newAttr = xmlDoc.CreateAttribute("value");
                        newAttr.Value = selectedFontSize.ToString();
                        fontSizeNode.Attributes.Append(newAttr);
                    }
                }

                xmlDoc.Save(xmlPath);
            }
        }

        public static void SaveUserSettingsToXml(string xmlPath, int fontIndex, int subColorIndex, int contentIndex, int FontSizeIndex)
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
                    //خط الحوارات
                    XmlNode fontNode = metadataNode.SelectSingleNode("Font");
                    if (fontNode != null)
                        fontNode.InnerText = fontIndex.ToString();
                    else
                    {
                        XmlElement newFont = xmlDoc.CreateElement("Font");
                        newFont.InnerText = fontIndex.ToString();
                        metadataNode.AppendChild(newFont);
                    }

                    //لون الحوارات
                    XmlNode subColorNode = metadataNode.SelectSingleNode("SubColor");
                    if (subColorNode != null)
                        subColorNode.InnerText = subColorIndex.ToString();
                    else
                    {
                        XmlElement newSubColor = xmlDoc.CreateElement("SubColor");
                        newSubColor.InnerText = subColorIndex.ToString();
                        metadataNode.AppendChild(newSubColor);
                    }

                    //محتوى التعريب
                    XmlNode contentNode = metadataNode.SelectSingleNode("Content");
                    if (contentNode != null)
                        contentNode.InnerText = contentIndex.ToString();
                    else
                    {
                        XmlElement newContent = xmlDoc.CreateElement("Content");
                        newContent.InnerText = contentIndex.ToString();
                        metadataNode.AppendChild(newContent);
                    }

                    //حجم خط الحوارات
                    XmlNode FontSizeNode = metadataNode.SelectSingleNode("FontSize");
                    if (FontSizeNode != null)
                        FontSizeNode.InnerText = FontSizeIndex.ToString();
                    else
                    {
                        XmlElement newContent = xmlDoc.CreateElement("FontSize");
                        newContent.InnerText = FontSizeIndex.ToString();
                        metadataNode.AppendChild(newContent);
                    }

                    xmlDoc.Save(xmlPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("فشل حفظ الاختيارات في install.xml: " + ex.Message);
            }
        }

        public static void LoadUserSettingsFromXml(options opt)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string xmlPath = Path.Combine(baseDir, "lml/RTEA/Subtitles/install.xml");

                if (!File.Exists(xmlPath))
                    return;

                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(xmlPath);

                XmlNode metadataNode = xmlDoc.SelectSingleNode("/EasyInstall/Metadata");
                if (metadataNode == null)
                    return;

                if (metadataNode["Font"] != null)
                    opt._subtitlesfont.SelectedIndex = int.Parse(metadataNode["Font"].InnerText);

                if (metadataNode["SubColor"] != null)
                    opt._subtitlesColor.SelectedIndex = int.Parse(metadataNode["SubColor"].InnerText);

                if (metadataNode["Content"] != null)
                    opt._gameContent.SelectedIndex = int.Parse(metadataNode["Content"].InnerText);

                if (metadataNode["FontSize"] != null)
                    opt._subfontsize.SelectedIndex = int.Parse(metadataNode["FontSize"].InnerText);

            }
            catch (Exception ex)
            {
                Console.WriteLine("فشل تحميل الإعدادات: " + ex.Message);
            }
        }


        public static string GetProgramVersion() => Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1998";
    }

    public static class CheckHleper
    {
        static MainWindow main = Application.Current.Windows
       .OfType<MainWindow>()
       .FirstOrDefault();

        private static string GameFolder = AppDomain.CurrentDomain.BaseDirectory;


        public static void CheckGamePath()
        {
            string exePath = Path.Combine(GameFolder, "RDR2.exe");

            if (!File.Exists(exePath))
            {
                main._Overlay.Visibility = Visibility.Visible;
                main._tipText.Text = "من فضلك أنقل المثبت في مجلد اللعبة وقم بتشغيله مجدداً";
                return;
            }
        }

        public static async Task<bool> CheckForConnection()
        {
            try
            {
                if (Api.IsDataLoaded)
                {
                    return true;
                }

                await Api.FetchApiAsync();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"CheckForConnection Error: {ex.Message}");
                return false;
            }
        }

        public static async Task<bool> CheckForUpdate()
        {
            try
            {
                bool isConnected = await CheckForConnection();

                if (!isConnected)
                {
                    return false;
                }

                string currentVersion = OptionsHelper.GetProgramVersion();
                string latestVersion = Api.GetApi("_InstallerVersion");

                if (string.IsNullOrWhiteSpace(latestVersion) ||
                    latestVersion.Equals("1998", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                bool hasUpdate = !currentVersion.Equals(
                    latestVersion,
                    StringComparison.OrdinalIgnoreCase);

                if (hasUpdate)
                {
                    Debug.WriteLine($"Update available: Current={currentVersion}, Latest={latestVersion}");
                }

                return hasUpdate;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"CheckForUpdate Error: {ex.Message}");

                MessageBox.Show(
                    "حدث خطأ أثناء التحقق من التحديث\n" +
                    "الخطأ: " + ex.Message +
                    "\n\nقم بإرسال هذه الرسالة للمطور لمعرفة سبب المشكلة",
                    "خطأ في التحقق من التحديث",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                return false;
            }
        }

        // Get RDR2.exe version
        public static string GetRDR2Version()
        {
            string exePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "RDR2.exe"
            );

            if (!File.Exists(exePath))
                return null;

            FileVersionInfo versionInfo =
                FileVersionInfo.GetVersionInfo(exePath);

            string version = versionInfo.FileVersion;

            if (string.IsNullOrWhiteSpace(version))
                return null;

            string[] parts = version.Split('.');

            if (parts.Length >= 3)
                return parts[2];

            return version;
        }

        //Check lml folder
        public static void CheckLML()
        {
            string filePath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "lml/RTEA/Subtitles/install.xml"
            );

            if (File.Exists(filePath))
            {
                // Show thoes buttons only on go topage
                MainWindow.MainAppWindow.pages[3].DeleteVisible = true;
                MainWindow.MainAppWindow.pages[4].BackEnabled = true;
                // Show thoes buttons only


                MainWindow.MainAppWindow.GoToPage(4);
                MainWindow.MainAppWindow._back.Content = "خيارات";
                MainWindow.MainAppWindow._next.Content = "إصلاح الملفات";
                MainWindow.MainAppWindow._back.IsEnabled = true;
                MainWindow.MainAppWindow._download._changelogBtn.Visibility = Visibility.Visible;
            }
            else
            {
                MainWindow.MainAppWindow.ShowPage(MainWindow.MainAppWindow.currentPage);
            }
        }

        //Delete Mod files
        public static void DeleteRTEAFolder()
        {
            var basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml");
            var basePath2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory);

            var file1 = Path.Combine(basePath, "replace", "update", "x64", "patch", "textures", "ui", "ui_startup_textures", "landing_page.ytd");
            var file3 = Path.Combine(basePath, "replace", "update_4", "x64", "data", "ui", "stylescatalog.ymt");

            var extraFiles = new string[]
            {
                Path.Combine(basePath2, "dinput8.dll"),
                Path.Combine(basePath2, "ModManager.Core.dll"),
                Path.Combine(basePath2, "ModManager.NativeInterop.dll"),
                Path.Combine(basePath2, "NLog.dll"),
                Path.Combine(basePath2, "ScriptHookRDR2.dll"),
                Path.Combine(basePath2, "vfs.asi"),
                Path.Combine(basePath2, "lml.ini"),
                Path.Combine(basePath2, "asiloader.log")
            };

            var folderRTEA = Path.Combine(basePath, "RTEA");

            if (File.Exists(file1)) File.Delete(file1);
            if (File.Exists(file3)) File.Delete(file3);

            foreach (var f in extraFiles)
            {
                if (File.Exists(f)) File.Delete(f);
            }

            if (Directory.Exists(folderRTEA)) Directory.Delete(folderRTEA, true);
        }
    }
}