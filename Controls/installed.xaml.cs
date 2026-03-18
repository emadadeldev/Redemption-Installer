using System.Threading.Tasks;
using System;
using System.Windows.Controls;
using System.IO;
using System.Diagnostics;
using System.Windows;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    public partial class installed : UserControl
    {
        public installed()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            string filePath = System.IO.Path.Combine(
                 AppDomain.CurrentDomain.BaseDirectory,
                 "lml/RT/Subtitles/install.xml"
             );

            if (File.Exists(filePath))
            {
                _lmlMods.SelectedIndex = 1;
            }
        }

        public void ApplyLML()
        {
            switch (_lmlMods.SelectedIndex)
            { 
                case 0:
                    Helpers.CheckHleper.DisableLML();
                    Debug.WriteLine("تم تعطيل المودات");
                    break;
                case 1:
                    Helpers.CheckHleper.EnableLML();
                    Debug.WriteLine("تم تفعيل المودات");
                    break;
            }
        }
        
        public void ApplyRTEA()
        {
        }
    }
}
