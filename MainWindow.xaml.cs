using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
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
        public bool NextVisible { get; set; } = true;
        public bool DeleteVisible { get; set; } = false;
        public bool RepairVisible { get; set; } = false;

    }

    public partial class MainWindow : Window
    {
        public static MainWindow MainAppWindow { get; private set; }
        public List<PageInfo> pages;
        private Stack<int> pageHistory = new Stack<int>();
        public int currentPage = 0;

        public MainWindow()
        {
            InitializeComponent();
            MainAppWindow = this;

            // Events
            _legal._agree.Checked += Agree_Checked;
            _legal._agree.Unchecked += Disagree_Checked;
            Api.OnFetchStarted += Api_OnFetchStarted;
            Api.OnFetchCompleted += Api_OnFetchCompleted;
            Api.OnFetchFailed += Api_OnFetchFailed;

            InitPages();
            ShowPage(currentPage);

            // Not first time to start
            CheckHleper.CheckLML();
        }

        // ========================
        // API Event Handlers
        // ========================
        private void Api_OnFetchStarted()
        {
            Dispatcher.Invoke(() =>
            {
                _Overlay.Visibility = Visibility.Visible;

            });
        }
        private void Api_OnFetchCompleted()
        {
            Dispatcher.Invoke(async () =>
            {
                bool hasUpdate = await CheckHleper.CheckForUpdate();

                if (hasUpdate)
                {
                    UIHelper.UpdaterNotify("تحديث جاهز 🎉\nتم إطلاق نسخة جديدة من المثبت");
                }
                else
                {
                    MainAppWindow._Overlay.Visibility = Visibility.Collapsed;
                }
            });
        }
        private void Api_OnFetchFailed(string errorMessage)
        {
            Dispatcher.Invoke(() =>
            {
                _tipText.Text = "❌\nفشل الاتصال بالخادم!\n" + "قد يكون الخادم محظورًا في بلدك، ننصح باستخدام VPN";
                _tipText.Foreground = Brushes.Black;
                _Overlay.Background = Brushes.Red;
                closeBtnText.Foreground = Brushes.Black;
                infoBtnText.Foreground = Brushes.Black;
            });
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
                    Control = _gamever,
                    NextVisible = true,
                    BackEnabled = false,
                    NextEnabled = true,
                    BackVisible = true,
                    BackContent = "رجوع",
                    OnNext = () =>
                    {
                        return _gamever.IsVersionCompatible;
                    },
                    OnBack = () =>
                    {
                        return true;
                    }
                },
                new PageInfo
                {
                    Control = _download,
                    NextEnabled = false,
                    BackEnabled = false,
                    BackContent = "رجوع",
                    OnShow = () =>
                    {
                        _ = _download.CheckNewVer();
                        _next.IsEnabled = !_download.DownloadCompleted && !_download.IsDownloading;
                    },
                    OnNext = () =>
                    {
                        if (_download.DownloadCompleted)
                            return true;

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
                        GoToPage(5);
                        _next.Content = "تطبيق";
                        return false;
                    }
                },
                new PageInfo
                {
                    Control = _options,
                    NextEnabled = true,
                    BackEnabled = false,
                    BackVisible = true,
                    NextContent = "تطبيق",
                    BackContent = "رجوع",
                    OnNext = () =>
                    {
                        _options.ApplyOptions_Click();
                        return true;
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
                    Control = _changlog,
                    NextVisible = false,
                    BackEnabled = true,
                    BackVisible = true,
                    NextContent = "تطبيق",
                    BackContent = "رجوع",
                    OnNext = () =>
                    {
                        //_changlog.re();
                        return true;
                    },
                    OnBack = () =>
                    {
                        CheckHleper.CheckLML();
                        return false;
                    }
                },
                new PageInfo
                {
                    Control = _howto,
                    NextVisible = false,
                    BackEnabled = true,
                    BackVisible = true,
                    NextContent = "تطبيق",
                    BackContent = "رجوع",
                    OnNext = () =>
                    {
                        return true;
                    },
                    OnBack = () =>
                    {
                        CheckHleper.CheckLML();
                        return true;
                    }
                },
                new PageInfo
                {
                    Control = _rockstarNote,
                    NextVisible = false,
                    BackEnabled = true,
                    BackVisible = true,
                    NextContent = "تطبيق",
                    BackContent = "رجوع",
                    OnNext = () =>
                    {
                        return true;
                    },
                    OnBack = () =>
                    {
                        CheckHleper.CheckLML();
                        return true;
                    }
                }
            };
        }
        public void GoToPage(int pageIndex)
        {
            if (currentPage != pageIndex)
            {
                pageHistory.Push(currentPage);
            }
            ShowPage(pageIndex);
        }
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
            _next.Visibility = p.NextVisible ? Visibility.Visible : Visibility.Collapsed;

            _delete.Visibility = p.DeleteVisible ? Visibility.Visible : Visibility.Collapsed;
            _repair.Visibility = p.RepairVisible ? Visibility.Visible : Visibility.Collapsed;

            p.OnShow?.Invoke();
        }
        private void Next_Click(object sender, RoutedEventArgs e)
        {
            var page = pages[currentPage];

            if (page.OnNext != null && !page.OnNext()) return;

            if (currentPage < pages.Count - 1)
                GoToPage(currentPage + 1);
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            var page = pages[currentPage];

            if (page.OnBack != null && !page.OnBack()) return;

            if (pageHistory.Count > 0)
            {
                int previousPage = pageHistory.Pop();
                ShowPage(previousPage);
            }
        }
        private void Repair_Click(object sender, RoutedEventArgs e)
        {
            var page = pages[currentPage];
            page.OnRepair?.Invoke();
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(
                            "هل تريد حذف التعريب؟",
                            "تأكيد",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Helpers.CleanupHelper.DeleteRTEAFolder();
                Close();
            }
        }
        private void LegalCheck() => _next.IsEnabled = _legal._agree.IsChecked == true;
        private void Agree_Checked(object sender, RoutedEventArgs e) => LegalCheck();
        private void Disagree_Checked(object sender, RoutedEventArgs e) => LegalCheck();
        private void CloseBtn(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(
                "هل أنت متأكد تريد الخروج؟",
                "تأكيد",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Close();
            }
        }
        private void GoToDownloadPage(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = Api.GetApi("_DownloadLink"),
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }
    }
}