using System.Windows.Controls;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    public partial class game_version : UserControl
    {
        public bool IsVersionCompatible { get; private set; }
        public game_version()
        {
            InitializeComponent();

            _gameversions.SelectionChanged += GameVersions_SelectionChanged;
            CheckSelectedVersion();
        }

        private void GameVersions_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            CheckSelectedVersion();
        }

        private void CheckSelectedVersion()
        {
            if (_gameversions.SelectedIndex == 0)
            {
                checkinfo.Text = $"تم اختيار نسخة {(_gameversions.SelectedItem as ComboBoxItem)?.Content}";
                IsVersionCompatible = true;
            }

            else if (_gameversions.SelectedIndex == 1)
            {
                checkinfo.Text = $"تم اختيار نسخة {(_gameversions.SelectedItem as ComboBoxItem)?.Content}";
                IsVersionCompatible = true;
            }

            else if (_gameversions.SelectedIndex == 2)
            {
                DetectGameVersion();
            }
        }

        private void DetectGameVersion()
        {
            checkinfo.Text = "⏳ جاري أكتشاف نسخة اللعبة...";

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

            if (Update.IsGameVersionSupported(gameVer))
            {
                checkinfo.Text = "✓ تم اكتشاف نسخة متوافقة: " + gameVer;
                IsVersionCompatible = true;
            }
            else
            {
                checkinfo.Text = "❌ نسخة غير متوافقة: " + gameVer;
                IsVersionCompatible = false;
            }
        }
    }
}