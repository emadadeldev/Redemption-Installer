using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Installer.Controls
{
    public partial class options : UserControl
    {
        public options()
        {
            InitializeComponent();
        }

        public bool ApplyOptions_Click()
        {
            int fontIndex = _subtitlesfont.SelectedIndex;
            int colorIndex = _subtitlesColor.SelectedIndex;
            int SubBoxIndex = _subBox.SelectedIndex;

            var fontMap = new Dictionary<int, string>
            {
                { 0, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "options/fonts/arial") },
                { 1, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "options/fonts/opensans") },
            };

            var colorMap = new Dictionary<int, string>
            {
                { 0, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "options/colors/") },
                { 1, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "options/nocolors/") },
            };

            string destFontDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/RT/subtitles/");
            string destColorDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/RT/subtitles/");

            if (fontMap.ContainsKey(fontIndex))
            {
                CopyFolder(fontMap[fontIndex], destFontDir);
            }

            if (colorMap.ContainsKey(colorIndex))
            {
                CopyFolder(colorMap[colorIndex], destColorDir);
            }

            RenameSubtitle(SubBoxIndex);


            //var rte = new RTEA();
            //rte.SaveUserSettings(SubBoxIndex, fontIndex, colorIndex);

            return true;
        }

        private void RenameSubtitle(int subBoxIndex)
        {
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/RT/replace/update/x64/data/ui/widgets//hud/feeds/subtitle/");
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

        private void CopyFolder(string sourceDir, string destDir)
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
    }
}