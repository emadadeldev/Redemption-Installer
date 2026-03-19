using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer
{
    public class PageInfo
    {
        public UIElement Control { get; set; }
        public bool NextEnabled { get; set; } = true;
        public bool BackEnabled { get; set; } = true;
        public string BackContent { get; set; } = "رجوع";
        public string NextContent { get; set; } = "التالي";
        public Action OnShow { get; set; }
        public Func<bool> OnNext { get; set; }
        public Func<bool> OnBack { get; set; }
        public Func<bool> OnDelete { get; set; }
        public Action OnDownloading { get; set; }
        public Func<bool> OnRepair { get; set; }
        public bool BackVisible { get; set; } = true;
        public bool DeleteVisible { get; set; } = false;
        public bool RepairVisible { get; set; } = false;

    }

    public partial class MainWindow : Window
    {
        private List<PageInfo> pages;
        private Stack<int> pageHistory = new Stack<int>();
        public static MainWindow MainAppWindow { get; private set; }
        public int currentPage = 0;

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

            //Check Game
            OptionsHelper.CheckGamePath();

            // NOT FIRST TIME TO START
            CheckHleper.CheckLML();

            // Play music
            PlayMusic.Play("music.aac", loop: true, volume: 1);
        }

        public void InitPages()
        {
            pages = new List<PageInfo>
            {
                new PageInfo
                {
                    Control = _welcome,
                    NextEnabled = true,
                    BackVisible = false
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
                    BackEnabled = true,
                    BackVisible = true,
                    OnShow = LegalCheck,
                    NextContent = "التالي",
                },
                new PageInfo
                {
                    Control = _download,
                    NextEnabled = false,
                    BackEnabled = false,
                    BackVisible = true,
                    DeleteVisible = true,
                    BackContent = "رجوع",
                    OnShow = async () =>
                    {
                        await _download.CheckNewVer();

                        if (_download.DownloadCompleted)
                        {
                            _next.Content = "التالي";
                        }

                        _next.IsEnabled = !_download.DownloadCompleted && !_download.IsDownloading;
                        //_next.Content = _download.DownloadCompleted ? "التالي" : "إصلاح الملفات";
                    },
                    OnNext = () =>
                    {
                        if (_download.DownloadCompleted)
                        {
                            return true;
                        }

                        if (_download.DownloadFailed)
                        {
                            _download.StartDownload();
                            _next.Content = "...";
                            _next.IsEnabled = false;
                            return false;
                        }

                        if (!_download.IsDownloading)
                        {
                            _download.StartDownload();
                            _next.Content = "...";
                            _next.IsEnabled = false;
                            return false;
                        }

                        return false;
                    },

                    OnBack = () =>
                    {
                        MainWindow.MainAppWindow.GoToPage(4);
                        return false;
                    }
                },
                new PageInfo
                {
                    Control = _options,
                    NextEnabled = true,
                    BackEnabled = true,
                    BackVisible = true,
                    NextContent = "تطبيق",
                    BackContent = "رجوع",
                    OnNext = () =>
                    {
                        _options.ApplyOptions_Click();
                        return true;
                    },
                    OnShow = () =>
                    {
                        SetColoredText(quotes[0]);
                    },

                    OnBack = () =>
                    {
                        CheckHleper.CheckLML();
                        return false;
                    }
                },

                new PageInfo
                {
                    Control = _thankyou,
                    NextEnabled = true,
                    BackEnabled = true,
                    BackVisible = true,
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
             
                    OnNext = () =>
                    {
                        _installed.ApplyLML();
                        return false;
                    },
                    OnBack = () =>
                    {
                        GoToPage(4);
                        return false;
                    },
                    OnRepair = () =>
                    {
                        GoToPage(3);
                        return true;
                    }
                }
            };
        }

        // الانتقال لأي صفحة وتسجيل التاريخ
        public void GoToPage(int pageIndex)
        {
            if (currentPage != pageIndex)
            {
                pageHistory.Push(currentPage);
            }
            ShowPage(pageIndex);
        }

        // عرض الصفحة الحالية وتحديث زر Back ديناميكي
        public void ShowPage(int pageIndex)
        {
            currentPage = pageIndex;
            var p = pages[pageIndex];

            foreach (var page in pages)
                page.Control.Visibility = Visibility.Collapsed;

            p.Control.Visibility = Visibility.Visible;

            _next.IsEnabled = p.NextEnabled;
            _next.Content = p.NextContent;

            if (pageHistory.Count > 0 && p.BackVisible)
            {
                _back.IsEnabled = p.BackEnabled;
                _back.Content = !string.IsNullOrEmpty(p.BackContent) ? p.BackContent : "رجوع";
            }
            else
            {
                _back.IsEnabled = false;
                _back.Content = "رجوع";
            }

            _back.Visibility = p.BackVisible ? Visibility.Visible : Visibility.Collapsed;
            _delete.Visibility = p.DeleteVisible ? Visibility.Visible : Visibility.Collapsed;
            _repair.Visibility = p.RepairVisible ? Visibility.Visible : Visibility.Collapsed;

            p.OnShow?.Invoke();
        }

        private void _next_Click(object sender, RoutedEventArgs e)
        {
            var page = pages[currentPage];

            if (page.OnNext != null && !page.OnNext()) return;

            if (currentPage < pages.Count - 1)
                GoToPage(currentPage + 1);
        }

        private void _back_Click(object sender, RoutedEventArgs e)
        {
            var page = pages[currentPage];

            if (page.OnBack != null && !page.OnBack()) return;

            if (pageHistory.Count > 0)
            {
                int previousPage = pageHistory.Pop();
                ShowPage(previousPage);
            }
        }

        private void _repair_Click(object sender, RoutedEventArgs e)
        {
            var page = pages[currentPage];
            page.OnRepair?.Invoke();
        }

        private void _delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(
                            "هل تريد حذف التعريب؟",
                            "تأكيد",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Helpers.CheckHleper.DeleteRTEAFolder();
                Close();
            }
        }

        private void LegalCheck() => _next.IsEnabled = _legal._agree.IsChecked == true;
        private void _agree_Checked(object sender, RoutedEventArgs e) => LegalCheck();
        private void _disagree_Checked(object sender, RoutedEventArgs e) => LegalCheck();
        private void _subtitlesfont_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (_options._subtitlesfont.SelectedIndex)
            {
                case 0:
                    _options._fontPreview.FontFamily = new FontFamily("arial");
                    break;
                case 1:
                    var uri = new Uri("pack://application:,,,/assets/frutiger LT Arabic 67 Bold Cn bold.ttf", UriKind.Absolute);
                    _options._fontPreview.FontFamily = new FontFamily(uri, "./#frutiger LT Arabic 67 Bold Cn bold");
                    break;
            }
        }
        private void _BGSubtitles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int idx = _options._subtitlesColor.SelectedIndex;
            if (idx < 0 || idx >= quotes.Length) return;
            SetColoredText(quotes[idx]);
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
                    _options._fontPreview.Inlines.Add(new Run(parts[i]));
                }
                else
                {
                    string text = parts[i].Substring(3, parts[i].Length - 6);
                    Brush color = parts[i].StartsWith("~x~") ? Brushes.DeepSkyBlue : Brushes.Gold;
                    _options._fontPreview.Inlines.Add(new Run(text) { Foreground = color });
                }
            }
        }

        private void CloseBtn(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(
                "هل أنت متأكد من الخروج؟",
                "تأكيد",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                TempFolderHelper.Delete();
                Close();
            }
        }
    }
}