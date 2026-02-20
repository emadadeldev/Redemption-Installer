using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace Installer.Controls
{
    /// <summary>
    /// Interaction logic for options.xaml
    /// </summary>
    public partial class options : UserControl
    {
        public options()
        {
            InitializeComponent();
        }

        public bool ApplyOptions_Click()
        {
            // اختيارات المستخدم
            int fontIndex = _subtitlesfont.SelectedIndex;
            int colorIndex = _subtitlesColor.SelectedIndex;

            // Dictionary للخطوط
            var fontMap = new Dictionary<int, string>
            {
                { 0, System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "options/fonts/arial") },
                { 1, System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "options/fonts/opensans") },
            };

            // Dictionary للألوان
            var colorMap = new Dictionary<int, string>
            {
                { 0, System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "options/colors/") },
                { 1, System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "options/nocolors/") },
            };

            // فولدرات الوجهة
            string destFontDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/RT/subtitles/");
            string destColorDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/RT/subtitles/");

            // نسخ الخط
            if (fontMap.ContainsKey(fontIndex))
            {
                CopyFolder(fontMap[fontIndex], destFontDir);
            }

            // نسخ اللون
            if (colorMap.ContainsKey(colorIndex))
            {
                CopyFolder(colorMap[colorIndex], destColorDir);
            }

            //debug
            MessageBox.Show("تم تطبيق الخط واللون بنجاح!");
            return true;
        }

        private void CopyFolder(string sourceDir, string destDir)
        {
            if (!Directory.Exists(sourceDir)) return;

            if (!Directory.Exists(destDir))
                Directory.CreateDirectory(destDir);

            foreach (var file in Directory.GetFiles(sourceDir))
            {
                string destFile = System.IO.Path.Combine(destDir, System.IO.Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }

            foreach (var folder in Directory.GetDirectories(sourceDir))
            {
                string destSubFolder = System.IO.Path.Combine(destDir, System.IO.Path.GetFileName(folder));
                CopyFolder(folder, destSubFolder);
            }
        }
    }
}
