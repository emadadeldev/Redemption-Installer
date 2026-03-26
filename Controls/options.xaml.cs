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
        private void UserControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            Helpers.OptionsHelper.LoadUserSettingsFromXml(this);
            Helpers.OptionsHelper.SetColoredText(_fontPreview, _subtitlesColor.SelectedIndex);
        }

        public bool ApplyOptions_Click()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            var fontMap = new Dictionary<int, string>
            {
                { 0, Path.Combine(baseDir, "lml/RTEA/Subtitles/fonts/opensans") },
                { 1, Path.Combine(baseDir, "lml/RTEA/Subtitles/fonts/arial") }
            };

            var GameContentMap = new Dictionary<int, string>
            {
                { 0, Path.Combine(baseDir, "lml/RTEA/Subtitles/full_") },
                { 1, Path.Combine(baseDir, "lml/RTEA/Subtitles/custom_") }
            };

            string destDir = Path.Combine(baseDir, "lml/RTEA/Subtitles/");
            Directory.CreateDirectory(destDir);

            if (fontMap.ContainsKey(_subtitlesfont.SelectedIndex))
            {
                OptionsHelper.CopyFolder(fontMap[_subtitlesfont.SelectedIndex], destDir);
            }

            if (fontMap.ContainsKey(_gameContent.SelectedIndex))
            {
                OptionsHelper.CopyFolder(GameContentMap[_gameContent.SelectedIndex], destDir);
            }

            OptionsHelper.RenameColors(_subtitlesColor.SelectedIndex);
            string localXmlPath = Path.Combine(destDir, "install.xml");
            OptionsHelper.SaveUserSettingsToXml(localXmlPath, _subtitlesfont.SelectedIndex, _subtitlesColor.SelectedIndex, _gameContent.SelectedIndex);
            return true;
        }

        private void _BGSubtitles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Helpers.OptionsHelper.SetColoredText(_fontPreview, _subtitlesColor.SelectedIndex);
        }
    }
}