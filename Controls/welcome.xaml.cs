using System;
using System.Windows.Controls;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    public partial class welcome : UserControl
    {
        public string InstallerVersion { get; set; }
        public string LMLVer { get; set; }


        public welcome()
        {
            InitializeComponent();

            Version version;
            if (Version.TryParse(OptionsHelper.GetProgramVersion(), out version))
            {
                InstallerVersion = $"v{version.Major}.{version.Minor}";
            }
            else
            {
                InstallerVersion = "مجهول";
            }

            this.DataContext = this;
        }
    }
}