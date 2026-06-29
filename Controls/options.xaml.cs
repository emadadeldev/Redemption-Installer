using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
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
        }

        private void _subtitlesfont_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded || _fontPreview == null)
                return;

            _fontPreview.Text = "الصمت قد يقول أكثر من الكلمات";

            switch (_subtitlesfont.SelectedIndex)
            {
                case 0:
                    var uri = new Uri("pack://application:,,,/assets/Frutiger LT Arabic 45 Light.ttf", UriKind.Absolute);
                    _fontPreview.FontFamily = new FontFamily(uri, "./#Frutiger LT Arabic 45 Light");
                    break;
                case 1:
                    _fontPreview.FontFamily = new FontFamily("Arial");
                    break;
            }
        }

        public bool ApplyOptions_Click()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string destDir = Path.Combine(baseDir, "lml/RTEA/Subtitles/");
            Directory.CreateDirectory(destDir);


            var fontMap = new Dictionary<int, string>
            {
                { 0, Path.Combine(baseDir, "lml/RTEA/Subtitles/options/fonts/opensans") },
                { 1, Path.Combine(baseDir, "lml/RTEA/Subtitles/options/fonts/arial") }
            };

            //محتوى التعريب
            var GameContentMap = new Dictionary<int, string>
            {
                { 0, Path.Combine(baseDir, "lml/RTEA/Subtitles/options/_full") },
                { 1, Path.Combine(baseDir, "lml/RTEA/Subtitles/options/_custom") }
            };

            if (fontMap.ContainsKey(_subtitlesfont.SelectedIndex))
            {
                OptionsHelper.CopyFolder(fontMap[_subtitlesfont.SelectedIndex], destDir);
            }

            OptionsHelper.CopyFile(GameContentMap[_gameContent.SelectedIndex], destDir);
            OptionsHelper.RenameColors(_subtitlesColor.SelectedIndex);
            OptionsHelper.RenameYldb(_gameContent.SelectedIndex);
            OptionsHelper.UpdateSubtitleFontSize(_subfontsize.SelectedIndex);

            string localXmlPath = Path.Combine(destDir, "install.xml");
            OptionsHelper.SaveUserSettingsToXml(localXmlPath, _subtitlesfont.SelectedIndex, _subtitlesColor.SelectedIndex, _gameContent.SelectedIndex, _subfontsize.SelectedIndex);
            return true;
        }
    }
}