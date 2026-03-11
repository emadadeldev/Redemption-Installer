using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using EmadAdel.RedemptionTeam.Installer.Music;

namespace EmadAdel.RedemptionTeam.Installer
{
    // معلومات لكل صفحة
    public class PageInfo
    {
        public UIElement Control { get; set; }

        public bool NextEnabled { get; set; }

        public bool BackEnabled { get; set; }

        public string BackContent { get; set; }

        public string NextContent { get; set; }

        public Action OnShow { get; set; }

        public Func<bool> OnNext { get; set; }

        public bool BackVisible { get; set; }


        public PageInfo()
        {
            NextContent = "التالي";
            BackContent = "رجوع";
            OnShow = null;
            BackEnabled = true;
            BackVisible = true;

        }
    }

    public partial class MainWindow : Window
    {
        private int currentPage = 0;
        private List<PageInfo> pages;
        private string GameFolder = AppDomain.CurrentDomain.BaseDirectory;

        private string[] quotes =
        {
            "~x~(داتش)~x~, ذهب الى ~y~\"تاهيتي\"~y~",
            "(داتش), ذهب الى \"تاهيتي\""
        };

        public MainWindow()
        {
            InitializeComponent();
            // Events
            _legal._agree.Checked += _agree_Checked;
            _legal._agree.Unchecked += _disagree_Checked;

            _options._subtitlesfont.SelectionChanged += _subtitlesfont_SelectionChanged;
            _options._subtitlesColor.SelectionChanged += _BGSubtitles_SelectionChanged;

                pages = new List<PageInfo>
                {
                    new PageInfo 
                    {
                        Control = _welcome,
                        NextEnabled = true,
                        BackEnabled = false 
                    
                    },

                    new PageInfo
                    {
                        Control = _names,
                        NextEnabled = true,
                        BackEnabled = false,
                        OnShow = _names.StartCredits,    
                        OnNext = () => _names.NextPressed()  
                    },

                    new PageInfo
                    { 
                        Control = _legal,
                        NextEnabled = false,
                        OnShow = LegalCheck,
                        NextContent = "تنزيل"
                    },

                    new PageInfo
                    {
                        Control = _download,
                        NextEnabled = false,
                        BackEnabled = false,
                        BackVisible = false,
                        NextContent = "التالي",
                        OnShow = _download.StartDownload,
                        OnNext = () => _download.Retry()
                    },
                    new PageInfo
                    {
                        Control = _options,
                        NextEnabled = true,
                        BackEnabled = false,
                        BackVisible = false,
                        NextContent = "تطبيق",

                        OnNext = () =>
                        {
                            _options.ApplyOptions_Click();
                            return true;
                        },

                        OnShow = () =>
                        {
                            SetColoredText(quotes[0]);
                        }
                    },

                     new PageInfo
                    {
                        Control = _thankyou,
                        NextEnabled = true,
                        BackEnabled = false,
                        BackVisible = false,
                        NextContent = "شكرا لكم",
                        OnNext = () =>
                        {
                           Close();
                            return true;
                        }

                    },

                };

            ShowPage(currentPage);

            var assembly = Assembly.GetExecutingAssembly();
            var resources = assembly.GetManifestResourceNames();
            foreach (var r in resources)
            {
                Console.WriteLine(r); // شوف الأسماء الفعلية
            }

            PlayMusic.Play("music.mp3", loop: true, volume: 1.0);

            string exePath = Path.Combine(GameFolder, "RDR2.exe");

            if (!File.Exists(exePath))
            {
                _Overlay.Visibility = Visibility.Visible;
                _tipText.Text = "من فضلك أنقل المثبت في مجلد اللعبة وقم بتشغيله مجدداً";
                return;
            }

            var versionInfo = FileVersionInfo.GetVersionInfo(exePath);
            if (versionInfo.ProductName != "Red Dead Redemption 2")
            {
                _Overlay.Visibility = Visibility.Visible;
                _tipText.Text = "انت كدا ناصح ؟ انقل المثبت في فولدر اللعبة وبطل هبل";
                return;
            }
        }

        // عرض الصفحة الحالية
        public void ShowPage(int pageIndex)
        {
            if (pageIndex < 0 || pageIndex >= pages.Count) return;

            // إخفاء كل الصفحات
            foreach (var page in pages)
                page.Control.Visibility = Visibility.Collapsed;

            // عرض الصفحة المطلوبة
            var p = pages[pageIndex];
            p.Control.Visibility = Visibility.Visible;

            // إعداد زر Next
            _next.IsEnabled = p.NextEnabled;
            _next.Content = p.NextContent;

            // إعداد زر Back
            _back.IsEnabled = p.BackEnabled;
            _back.Content = p.BackContent;

            // التحكم في زر Back
            _back.Visibility = p.BackVisible ? Visibility.Visible : Visibility.Collapsed;

            // أي أكشن إضافي
            if (p.OnShow != null) p.OnShow();
        }

        // زر Next
        private void _next_Click(object sender, RoutedEventArgs e)
        {
            var page = pages[currentPage];

            // لو فيه دالة OnNext للصفحة، نفذها
            if (page.OnNext != null)
            {
                bool canContinue = page.OnNext();
                if (!canContinue) return; // لو رجعت false يمنع الانتقال
            }

            if (currentPage < pages.Count - 1)
            {
                currentPage++;
                ShowPage(currentPage);
            }
        }


        // زر Back
        private void _back_Click(object sender, RoutedEventArgs e)
        {
            if (currentPage > 0)
            {
                currentPage--;
                ShowPage(currentPage);
            }
        }

        // تحقق من Legal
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

        // تغيير خط الـ Subtitles
        private void _subtitlesfont_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string fontResource = "";
            string fontName = "";

            switch (_options._subtitlesfont.SelectedIndex)
            {
                case 0:
                    _options._fontPreview.FontFamily = new FontFamily("arial");
                    break;
                case 1:
                    fontResource = "assets/frutiger LT Arabic 67 Bold Cn bold.ttf";
                    fontName = "frutiger LT Arabic 67 Bold Cn bold";
                    var uri = new Uri($"pack://application:,,,/{fontResource}", UriKind.Absolute);
                    _options._fontPreview.FontFamily = new FontFamily(uri, $"./#{fontName}");
                    break;
                default:
                    return;
            }
        }

        // تغيير ألوان النصوص
        private void _BGSubtitles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int idx = _options._subtitlesColor.SelectedIndex;
            if (idx < 0 || idx >= quotes.Length) return;
            SetColoredText(quotes[idx]);
        }

        // نصوص ملونة بـ ~x~ و ~y~
        private void SetColoredText(string input)
        {
            _options._fontPreview.Inlines.Clear();
            string pattern = @"(~x~.*?~x~)|(~y~.*?~y~)";
            var parts = Regex.Split(input, pattern);

            for (int i = 0; i < parts.Length; i++)
            {
                if (i % 2 == 0)
                {
                    _options._fontPreview.Inlines.Add(new Run(parts[i]));
                }
                else
                {
                    string coloredText = parts[i];
                    if (coloredText.StartsWith("~x~") && coloredText.EndsWith("~x~"))
                    {
                        coloredText = coloredText.Substring(3, coloredText.Length - 6);
                        _options._fontPreview.Inlines.Add(new Run(coloredText) { Foreground = Brushes.DeepSkyBlue });
                    }
                    else if (coloredText.StartsWith("~y~") && coloredText.EndsWith("~y~"))
                    {
                        coloredText = coloredText.Substring(3, coloredText.Length - 6);
                        _options._fontPreview.Inlines.Add(new Run(coloredText) { Foreground = Brushes.Gold });
                    }
                }
            }
        }

        // زر إغلاق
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
