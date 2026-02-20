using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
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

        private void ApplySettings_Click(object sender, RoutedEventArgs e)
        {
            // اختيارات المستخدم
            int fontIndex = _subtitlesfont.SelectedIndex;
            int colorIndex = _subtitlesColor.SelectedIndex;

            // Dictionary للخطوط
            var fontMap = new Dictionary<int, string>
            {
                { 0, System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/styles/fonts/arial") },
                { 1, System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/styles/fonts/opensans") },
            };

            // Dictionary للألوان
            var colorMap = new Dictionary<int, string>
            {
                { 0, System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/styles/colors/") },
                { 1, System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/styles/nocolors/") },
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
