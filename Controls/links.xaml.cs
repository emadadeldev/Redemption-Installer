using System.Diagnostics;
using System.Windows.Controls;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    /// <summary>
    /// Interaction logic for links.xaml
    /// </summary>
    public partial class links : UserControl
    {
        public links()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag is string url)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
        }
    }
}
