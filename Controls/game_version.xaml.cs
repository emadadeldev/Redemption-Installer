using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    public partial class Game_version : UserControl
    {
        public bool IsVersionCompatible { get; private set; }

        public Game_version()
        {
            InitializeComponent();
            _gameversions.SelectionChanged += GameVersions_SelectionChanged;
            Loaded += Game_version_Loaded;
        }

        private async void Game_version_Loaded(object sender, RoutedEventArgs e)
        {
            await DetectGameVersion();
        }

        private async void GameVersions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            await DetectGameVersion();
        }

        private async Task DetectGameVersion()
        {
            try
            {
                await Api.FetchApiAsync();

                // =========================
                // نسخة اللعبة الحقيقية
                // =========================

                string gameVer = CheckHleper.GetRDR2Version();

                if (string.IsNullOrWhiteSpace(gameVer))
                {
                    Api.SelectedGameVersion = null;
                    checkinfo.Text = "❌ تعذر اكتشاف نسخة اللعبة.";
                    checkinfo.Foreground = Brushes.Red;
                    IsVersionCompatible = false;
                    return;
                }

                // =========================
                // اختيار المستخدم
                // =========================

                string selectedValue = (_gameversions.SelectedItem as ComboBoxItem)?.Tag?.ToString();

                if (string.IsNullOrWhiteSpace(selectedValue))
                {
                    IsVersionCompatible = false;
                    return;
                }

                selectedValue = selectedValue.Trim();

                gameVer = gameVer.Trim();

                // =========================
                // AUTO
                // =========================

                if (string.Equals(selectedValue, "auto", StringComparison.OrdinalIgnoreCase))
                {
                    Api.SelectedGameVersion = gameVer;

                    bool exists = Api.IsGameVersionSupported(gameVer);

                    if (exists)
                    {
                        IsVersionCompatible = true;
                        //checkinfo.Text = $"✅ النسخة المتوافقة: {gameVer}\n" + $"API: {gameVer}";
                        checkinfo.Foreground =
                            Brushes.White;
                    }
                    else
                    {
                        IsVersionCompatible = false;
                        checkinfo.Text = $"نسخة اللعبة غير مدعومة {gameVer}";
                        checkinfo.Foreground = Brushes.Yellow;
                    }

                    return;
                }

                // =========================
                // اختيار نسخة محددة
                // =========================

                bool selectedExists =
                    Api.IsGameVersionSupported(selectedValue);

                if (!selectedExists)
                {
                    // النسخة التي اختارها المستخدم
                    // غير موجودة في API

                    Api.SelectedGameVersion = null;

                    IsVersionCompatible = false;

                    checkinfo.Foreground = Brushes.Yellow;

                    return;
                }

                // =========================
                // النسخة موجودة في API
                // =========================

                Api.SelectedGameVersion = selectedValue;

                IsVersionCompatible = true;

                if (string.Equals(
                    gameVer,
                    selectedValue,
                    StringComparison.OrdinalIgnoreCase))
                {
                    checkinfo.Text = $"✅ النسخة متوافقة: {selectedValue}\n" + $"API: {selectedValue}";
                }
                else
                {
                    checkinfo.Text = $"نسخة لعبتك الفعلية: {gameVer}\n" + $"سيتم تحميل API الخاصة بـ: {selectedValue}";
                }

                checkinfo.Foreground = Brushes.White;
            }
            catch (Exception ex)
            {
                Api.SelectedGameVersion = null;
                IsVersionCompatible = false;
                checkinfo.Text = $"❌ حدث خطأ أثناء التحقق من النسخة.\n" + $"{ex.Message}";
                checkinfo.Foreground = Brushes.Yellow;
            }
        }

        private void HowtologBtn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.MainAppWindow.GoToPage(8);
        }

        private void RockstartBtn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.MainAppWindow.GoToPage(9);
        }
    }
}