using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace Installer
{
    public partial class MainWindow : Window
    {
        private int currentPage = 0;
        private const int MaxPage = 3;


        private string[] quotes =
        {
            "اين (داتش)!, اعتقد انه ذهب الى \"تاهيتي\"",
            "اين ~x~(داتش)~x~!, اعتقد انه ذهب الى ~y~\"تاهيتي\"~y~"
        };




        public MainWindow()
        {
            InitializeComponent();

            // Events
            _legal._agree.Checked += _agree_Checked;
            _legal._agree.Unchecked += _disagree_Checked;

            _options._subtitlesfont.SelectionChanged += _subtitlesfont_SelectionChanged;
            _options._SubtitlesColor.SelectionChanged += _BGSubtitles_SelectionChanged;

            _next.Click += _next_Click;
            _back.Click += _back_Click;

            // Start Page
            NextPage();
        }
        private void SetColoredText(string input)
        {
            _options._fontPreview.Inlines.Clear();

            string pattern = @"(~x~.*?~x~)|(~y~.*?~y~)";
            var parts = Regex.Split(input, pattern);

            for (int i = 0; i < parts.Length; i++)
            {
                if (i % 2 == 0)
                {
                    // نص عادي
                    _options._fontPreview.Inlines.Add(new Run(parts[i]));
                }
                else
                {
                    string coloredText = parts[i];

                    if (coloredText.StartsWith("~x~") && coloredText.EndsWith("~x~"))
                    {
                        // نص أزرق بنفس أسلوبك
                        coloredText = coloredText.Substring(3, coloredText.Length - 6);
                        _options._fontPreview.Inlines.Add(
                            new Run(coloredText)
                            {
                                Foreground = Brushes.DeepSkyBlue
                            });
                    }
                    else if (coloredText.StartsWith("~y~") && coloredText.EndsWith("~y~"))
                    {
                        // نص أصفر بنفس أسلوبك
                        coloredText = coloredText.Substring(3, coloredText.Length - 6);
                        _options._fontPreview.Inlines.Add(
                            new Run(coloredText)
                            {
                                Foreground = Brushes.Gold
                            });
                    }
                }
            }
        }


        private void NextPage()
        {
            // حماية من الخروج عن النطاق
            if (currentPage < 0) currentPage = 0;
            if (currentPage > MaxPage) currentPage = MaxPage;

            _welcome.Visibility = Visibility.Collapsed;
            _names.Visibility = Visibility.Collapsed;
            _legal.Visibility = Visibility.Collapsed;
            _options.Visibility = Visibility.Collapsed;

            _back.Visibility = currentPage == 0 ? Visibility.Collapsed : Visibility.Visible;

            switch (currentPage)
            {
                case 0: // Welcome
                    _welcome.Visibility = Visibility.Visible;
                    _next.IsEnabled = true;
                    break;

                case 1: // Names
                    _names.Visibility = Visibility.Visible;
                    _next.IsEnabled = true;
                    break;

                case 2: // Legal
                    _legal.Visibility = Visibility.Visible;
                    _next.IsEnabled = false;
                    LegalCheck();
                    break;

                case 3: // Options
                    _options.Visibility = Visibility.Visible;
                    _next.IsEnabled = true;
                    break;
            }
        }

        private void _next_Click(object sender, RoutedEventArgs e)
        {
            currentPage++;
            NextPage();
        }

        private void _back_Click(object sender, RoutedEventArgs e)
        {
            currentPage--;
            NextPage();
        }

        private void LegalCheck()
        {
            _next.IsEnabled = _legal._agree.IsChecked == true;
        }

        private void _agree_Checked(object sender, RoutedEventArgs e)
        {
            LegalCheck();
        }

        private void _disagree_Checked(object sender, RoutedEventArgs e)
        {
            LegalCheck();
        }

        private void _subtitlesfont_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (_options._subtitlesfont.SelectedIndex)
            {
                case 0:
                    _options._fontPreview.FontFamily = new FontFamily("Arial");
                    break;
                case 1:
                    _options._fontPreview.FontFamily = new FontFamily("Cairo");
                    break;
            }
        }

        private void _BGSubtitles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            var brush = _options._bgSubtitlesPreview.Background as ImageBrush;

            if (brush == null)
                return;

            switch (_options._SubtitlesColor.SelectedIndex)
            {
                case 0: // ON
                    SetColoredText(quotes[_options._SubtitlesColor.SelectedIndex]);
                    break;

                case 1: // OFF
                    SetColoredText(quotes[_options._SubtitlesColor.SelectedIndex]);
                    break;
            }
        }

        private void CloseBtn(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "هل أنت متأكد من الخروج؟",
                "تأكيد",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
                Close();
        }
    }
}
