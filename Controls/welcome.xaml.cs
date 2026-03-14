using System.Windows.Controls;
using EmadAdel.RedemptionTeam.Installer.Helpers;


namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    /// <summary>
    /// Interaction logic for welcome.xaml
    /// </summary>
    public partial class welcome : UserControl
    {
        public string InstallerVersion { get; set; }

        public welcome()
        {
            InitializeComponent();
            InstallerVersion = OptionsHelper.GetProgramVersion();
            this.DataContext = this;
        }
    }
}
