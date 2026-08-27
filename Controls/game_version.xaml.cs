using System.Windows.Controls;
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
            CheckSelectedVersion();
        }

        private void GameVersions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CheckSelectedVersion();
        }

        private void CheckSelectedVersion()
        {
            if (_gameversions.SelectedIndex == 0)
            {
                IsVersionCompatible = true;
            }

            else if (_gameversions.SelectedIndex == 1)
            {
                IsVersionCompatible = true;
            }

            else if (_gameversions.SelectedIndex == 2)
            {
                DetectGameVersion();
            }
        }

        private void DetectGameVersion()
        {
            MainWindow.MainAppWindow._next.Content = "جارِ اكتشاف...";

            string gameVer = CheckHleper.GetRDR2Version();

            if (string.IsNullOrEmpty(gameVer))
            {
                checkinfo.Text = "❌ تعذر اكتشاف نسخة اللعبة.";
                IsVersionCompatible = false;
                return;
            }

            string[] parts = gameVer.Split('.');

            if (parts.Length > 2)
            {
                gameVer = parts[2];
            }

            if (Api.IsGameVersionSupported(gameVer))
            {
                MainWindow.MainAppWindow._next.Content = "التالي";
                IsVersionCompatible = true;
            }
            else
            {
                checkinfo.Text = "❌ نسخة غير متوافقة: " + gameVer;
                MainWindow.MainAppWindow._next.IsEnabled = false;
                IsVersionCompatible = false;
            }
        }

        private void HowtologBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            MainWindow.MainAppWindow.GoToPage(8);
        }

        private void RockstartBtn_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            MainWindow.MainAppWindow.GoToPage(9);
        }
    }
}