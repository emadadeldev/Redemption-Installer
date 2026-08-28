using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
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

        private void UserControl_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            Helpers.OptionsHelper.LoadUserSettingsFromXml(this);

            // تحديث القيمة الظاهرة بعد تحميل الإعدادات
            if (rangeValueText != null)
            {
                rangeValueText.Text = ((int)_subfontsize.Value).ToString();
            }
        }

        private void _subtitlesfont_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (!IsLoaded || _fontPreview == null)
                return;

            _fontPreview.Text = "نحن لصوص... في عالم لايريدنا بعد الآن";

            switch (_subtitlesfont.SelectedIndex)
            {
                case 0:
                    var uri = new Uri(
                        "pack://application:,,,/assets/Frutiger LT Arabic 45 Light.ttf",
                        UriKind.Absolute
                    );

                    _fontPreview.FontFamily =
                        new FontFamily(
                            uri,
                            "./#Frutiger LT Arabic 45 Light"
                        );
                    _fontPreview.FontSize = 18;
                    break;

                case 1:
                    _fontPreview.FontFamily =
                        new FontFamily("Arial");
                    _fontPreview.FontSize = 21;
                    break;
            }
        }

        private void _subfontsize_ValueChanged(
            object sender,
            RoutedPropertyChangedEventArgs<double> e)
        {
            if (rangeValueText == null)
                return;

            if (int.TryParse(rangeValueText.Text, out int value) && value >= 100)
            {
                rangeValueText.Foreground = Brushes.Red;
            }
            else
            {
                rangeValueText.Foreground = Brushes.White;
            }

            rangeValueText.Text =
                ((int)_subfontsize.Value).ToString();
        }

        public bool ApplyOptions_Click()
        {
            string baseDir =
                AppDomain.CurrentDomain.BaseDirectory;

            string destDir =
                Path.Combine(
                    baseDir,
                    "lml/RTEA/Subtitles/"
                );

            Directory.CreateDirectory(destDir);

            var fontMap = new Dictionary<int, string>
            {
                {
                    0,
                    Path.Combine(
                        baseDir,
                        "lml/RTEA/Subtitles/options/fonts/opensans"
                    )
                },
                {
                    1,
                    Path.Combine(
                        baseDir,
                        "lml/RTEA/Subtitles/options/fonts/arial"
                    )
                }
            };

            // محتوى التعريب
            var GameContentMap = new Dictionary<int, string>
            {
                {
                    0,
                    Path.Combine(
                        baseDir,
                        "lml/RTEA/Subtitles/options/_full"
                    )
                },
                {
                    1,
                    Path.Combine(
                        baseDir,
                        "lml/RTEA/Subtitles/options/_custom"
                    )
                }
            };

            // الخط
            if (fontMap.ContainsKey(_subtitlesfont.SelectedIndex))
            {
                OptionsHelper.CopyFolder(
                    fontMap[_subtitlesfont.SelectedIndex],
                    destDir
                );
            }

            // محتوى التعريب
            if (GameContentMap.ContainsKey(_gameContent.SelectedIndex))
            {
                OptionsHelper.CopyFile(
                    GameContentMap[_gameContent.SelectedIndex],
                    destDir
                );
            }

            // لون الترجمة
            OptionsHelper.RenameColors(
                _subtitlesColor.SelectedIndex
            );

            // محتوى YLDB
            OptionsHelper.RenameYldb(
                _gameContent.SelectedIndex
            );

            // حجم الخط من Slider
            int subtitleFontSize =
                (int)_subfontsize.Value;

            OptionsHelper.UpdateSubtitleFontSize(
                subtitleFontSize
            );

            // حفظ الإعدادات
            string localXmlPath =
                Path.Combine(
                    destDir,
                    "install.xml"
                );

            OptionsHelper.SaveUserSettingsToXml(
                localXmlPath,
                _subtitlesfont.SelectedIndex,
                _subtitlesColor.SelectedIndex,
                _gameContent.SelectedIndex,
                subtitleFontSize
            );

            return true;
        }
    }
}