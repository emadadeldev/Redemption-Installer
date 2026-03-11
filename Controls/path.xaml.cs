using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    /// <summary>
    /// Interaction logic for path.xaml
    /// </summary>
    public partial class path : UserControl
    {
        public path()
        {
            InitializeComponent();
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            using (var dialog = new System.Windows.Forms.FolderBrowserDialog())
            {
                dialog.Description = "اختر مسار تثبيت التعريب";
                dialog.ShowNewFolderButton = true;

                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    string selectedPath = dialog.SelectedPath;

                    if (!selectedPath.EndsWith("Red Dead Redemption 2", StringComparison.OrdinalIgnoreCase))
                    {
                        System.Windows.MessageBox.Show(
                            "يرجى اختيار المسار الصحيح",
                            "خطأ في المسار",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning
                        );
                        return;
                    }

                    InstallPathTextBox.Text = selectedPath;
                }
            }
        }

        private void InstallBtn_Click(object sender, RoutedEventArgs e)
        {
            // اخفاء الازرار
            PathContent.Visibility = Visibility.Collapsed;
            installBtn.Visibility = Visibility.Collapsed;

            // بدء التحميل و اظهار النسبة
            //ProgressBar.Visibility = Visibility.Visible;
            //DownloadProgressBar.StartDownload(InstallPathTextBox.Text);
        }
    }
}
