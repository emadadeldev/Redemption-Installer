using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Controls;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    public partial class options : UserControl
    {
        public options()
        {
            InitializeComponent();
        }

        public bool ApplyOptions_Click()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "RTEA");

            var fontMap = new Dictionary<int, string>
            {
                { 0, Path.Combine(tempDir, "installer/options/fonts/", "arial") },
                { 1, Path.Combine(tempDir, "installer/options/fonts/", "opensans") },
            };

            string destDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lml/RTEA/subtitles/");
            Directory.CreateDirectory(destDir);

            if (fontMap.ContainsKey(_subtitlesfont.SelectedIndex))
            {
                OptionsHelper.CopyFolder(fontMap[_subtitlesfont.SelectedIndex], destDir);
            }

            //OptionsHelper.RenameSubtitle(_subBox.SelectedIndex);
            OptionsHelper.RenameColors(_subtitlesColor.SelectedIndex);

            string localXmlPath = Path.Combine(destDir, "install.xml");
            OptionsHelper.SaveUserSettingsToXml(localXmlPath, _subtitlesfont.SelectedIndex, _subtitlesColor.SelectedIndex);

            return true;
        }
    }
}