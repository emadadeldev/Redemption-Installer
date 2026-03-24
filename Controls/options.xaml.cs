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
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            var fontMap = new Dictionary<int, string>
            {
                { 0, Path.Combine(baseDir, "lml/RTEA/Subtitles/fonts/arial") },
                { 1, Path.Combine(baseDir, "lml/RTEA/Subtitles/fonts/opensans") },
            };

            string destDir = Path.Combine(baseDir, "lml/RTEA/Subtitles/");
            Directory.CreateDirectory(destDir);

            if (fontMap.ContainsKey(_subtitlesfont.SelectedIndex))
            {
                OptionsHelper.CopyFolder(fontMap[_subtitlesfont.SelectedIndex], destDir);
            }

            OptionsHelper.RenameColors(_subtitlesColor.SelectedIndex);
            string localXmlPath = Path.Combine(destDir, "install.xml");
            OptionsHelper.SaveUserSettingsToXml(localXmlPath, _subtitlesfont.SelectedIndex, _subtitlesColor.SelectedIndex);
            return true;
        }
    }
}