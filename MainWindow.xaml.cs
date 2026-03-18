using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using EmadAdel.RedemptionTeam.Installer.Helpers;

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
        public Func<bool> OnBack { get; set; }
        public Func<bool> OnDelete { get; set; }

        public Func<bool> OnRepair { get; set; }

        public bool BackVisible { get; set; }
        public bool DeleteVisible { get; set; }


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
        public int currentPage = 0;
        private List<PageInfo> pages;
        public static MainWindow MainAppWindow { get; private set; }
        private string[] quotes =
        {
            "~x~(داتش)~x~, ذهب الى ~y~\"تاهيتي\"~y~",
            "(داتش), ذهب الى \"تاهيتي\""
        };

        public MainWindow()
        {
            InitializeComponent();
            MainAppWindow = this;

            // Events
            _legal._agree.Checked += _agree_Checked;
            _legal._agree.Unchecked += _disagree_Checked;
            _options._subtitlesfont.SelectionChanged += _subtitlesfont_SelectionChanged;
            _options._subtitlesColor.SelectionChanged += _BGSubtitles_SelectionChanged;

            InitPages();
            ShowPage(currentPage);
            OptionsHelper.CheckGamePath();
        }

        public void InitPages()
        {

            pages = new List<PageInfo>
            {
                new PageInfo
                {
                    Control = _welcome,
                    NextEnabled = true,
                    BackVisible = false,

                },

                new PageInfo
                {
                    Control = _names,
                    NextEnabled = true,
                    BackVisible = true,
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

                 new PageInfo
                {
                    Control = _installed,
                    NextEnabled = true,
                    BackEnabled = true,
                    BackVisible = true,
                    DeleteVisible = true,
                    NextContent = "تطبيق",
                    BackContent = "خيارات",

                    OnNext = () =>
                    {
                        _installed.ApplyLML();
                        return false;
                    },
                    OnBack = () =>
                    {
                        currentPage = 4;
                        ShowPage(currentPage);
                        return false;
                    },

                    OnDelete = () =>
                    {

                        MessageBoxResult result = MessageBox.Show(
                            "هل تريد حذف التعريب؟",
                            "تأكيد",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question
                        );

                        if (result == MessageBoxResult.Yes)
                        {
                            //Helpers.CheckHleper.DeleteRTEAFolder();
                            Close();
                        }

                        return true;
                    },

                    OnRepair = () =>
                    {

                        MessageBoxResult result = MessageBox.Show(
                            "هل تريد اصلاح التعريب؟",
                            "تأكيد",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question
                        );

                        if (result == MessageBoxResult.Yes)
                        {
                            //Helpers.CheckHleper.DeleteRTEAFolder();
                            Close();
                        }

                        return true;
                    }
                },
            };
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

            _delete.Visibility = p.DeleteVisible ? Visibility.Visible : Visibility.Collapsed;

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
                if (!canContinue) return;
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
            var page = pages[currentPage];

            // لو فيه دالة OnBack للصفحة الحالية، نفذها
            if (page.OnBack != null)
            {
                bool canGoBack = page.OnBack();
                if (!canGoBack) return; // لو رجوع غير مسموح، نوقف هنا
            }

            if (currentPage > 0)
            {
                currentPage--;
                ShowPage(currentPage);
            }
        }

        private void _delete_Click(object sender, RoutedEventArgs e)
        {
            var page = pages[currentPage];

            if (page.OnDelete != null)
            {
                bool canDelete = page.OnDelete();
                if (!canDelete) return;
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
            {
                TempFolderHelper.Delete();
                Close();
            }
        }
    }
}