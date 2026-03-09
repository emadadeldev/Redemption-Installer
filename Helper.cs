using System;
using System.IO;
using System.Reflection;
using System.Xml;

namespace Installer.Helpers
{
    public static class Helper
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
            string folderPath = "lml/RT/subtitles/";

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

        public static void SaveUserSettingsToXml(string xmlPath, int fontIndex, int subColorIndex, int subBGIndex)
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

                    XmlNode subBGNode = metadataNode.SelectSingleNode("SubBG");
                    if (subBGNode != null)
                        subBGNode.InnerText = subBGIndex.ToString();
                    else
                    {
                        XmlElement newSubBG = xmlDoc.CreateElement("SubBG");
                        newSubBG.InnerText = subBGIndex.ToString();
                        metadataNode.AppendChild(newSubBG);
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
            string tempDir = Path.Combine(Path.GetTempPath(), "RTEA");
            Directory.CreateDirectory(tempDir);

            var assembly = Assembly.GetExecutingAssembly();

            foreach (var resourceName in assembly.GetManifestResourceNames())
            {
                if (resourceName.StartsWith("Installer.options"))
                {
                    string relativePath = resourceName.Substring("Installer.options.".Length);
                    string[] parts = relativePath.Split('.');
                    if (parts.Length < 2)
                        continue;

                    string fileName = parts[parts.Length - 2] + "." + parts[parts.Length - 1];

                    string dir = tempDir;
                    for (int i = 0; i < parts.Length - 2; i++)
                        dir = Path.Combine(dir, parts[i]);

                    if (!Directory.Exists(dir))
                        Directory.CreateDirectory(dir);

                    string outPath = Path.Combine(dir, fileName);

                    using (var stream = assembly.GetManifestResourceStream(resourceName))
                    using (var file = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                        stream.CopyTo(file);
                }
            }

            return tempDir;
        }
    }
}