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

        private async void GameVersions_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            await DetectGameVersion();
        }

        private async Task DetectGameVersion()
        {
            try
            {
                await Api.FetchApiAsync();

                string gameVer = CheckHleper.GetRDR2Version();

                if (string.IsNullOrWhiteSpace(gameVer))
                {
                    checkinfo.Text = "❌ تعذر اكتشاف نسخة اللعبة.";
                    checkinfo.Foreground = Brushes.Red;
                    IsVersionCompatible = false;
                    return;
                }

                string selectedValue =
                    (_gameversions.SelectedItem as ComboBoxItem)
                    ?.Tag
                    ?.ToString();

                if (string.IsNullOrWhiteSpace(selectedValue))
                {
                    IsVersionCompatible = false;
                    return;
                }

                // =========================
                // الكشف التلقائي
                // =========================
                if (selectedValue == "auto")
                {
                    if (Api.IsGameVersionSupported(gameVer))
                    {
                        IsVersionCompatible = true;
                        checkinfo.Text = $"✅ النسخة متوافقة: {gameVer}";
                        checkinfo.Foreground = Brushes.White;
                    }
                    else
                    {
                        IsVersionCompatible = false;
                        checkinfo.Text = $"❌ نسخة غير متوافقة: {gameVer}";
                        checkinfo.Foreground = Brushes.Yellow;
                    }

                    return;
                }

                // =========================
                // نسخة محددة يدويًا
                // =========================
                if (!string.Equals(
                    gameVer.Trim(),
                    selectedValue.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    IsVersionCompatible = false;
                    checkinfo.Text = $"نسخة لعبتك: {gameVer}\n" + "يرجى اختيار (النسخ السابقة) أو (اكتشاف تلقائي)";
                    checkinfo.Foreground = Brushes.Yellow;
                    return;
                }

                // =========================
                // النسخة مطابقة ومدعومة
                // =========================
                if (Api.IsGameVersionSupported(gameVer))
                {
                    IsVersionCompatible = true;
                    checkinfo.Text = $"✅ النسخة متوافقة: {gameVer}";
                    checkinfo.Foreground = Brushes.White;
                }
                else
                {
                    IsVersionCompatible = false;
                    checkinfo.Text = $"❌ نسخة غير متوافقة: {gameVer}";
                    checkinfo.Foreground = Brushes.Yellow;
                }
            }
            catch (Exception ex)
            {
                IsVersionCompatible = false;
                checkinfo.Text = $"❌ حدث خطأ أثناء التحقق من النسخة.\n{ex.Message}";
                checkinfo.Foreground = Brushes.Yellow;
            }
        }

        private void HowtologBtn_Click(
            object sender,
            RoutedEventArgs e)
        {
            MainWindow.MainAppWindow.GoToPage(8);
        }

        private void RockstartBtn_Click(
            object sender,
            RoutedEventArgs e)
        {
            MainWindow.MainAppWindow.GoToPage(9);
        }
    }
}