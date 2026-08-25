using System;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    /// <summary>
    /// Interaction logic for how_to.xaml
    /// </summary>
    public partial class how_to : UserControl
    {
        private static readonly HttpClient client = new HttpClient();

        public how_to()
        {
            InitializeComponent();
            Loaded += HowToLog_Loaded;
        }

        private async void HowToLog_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            if (!Api.IsDataLoaded)
            {
                await Api.FetchApiAsync();
            }

            HoTowText.Text = "⏳";
            HoTowText.Foreground = Brushes.Gray;
            HoTowText.FontSize = 14;
            HoTowText.TextWrapping = TextWrapping.Wrap;
            HoTowText.TextAlignment = TextAlignment.Center;
            HoTowText.HorizontalAlignment = HorizontalAlignment.Center;
            HoTowText.VerticalAlignment = VerticalAlignment.Center;
            HoTowText.TextAlignment = TextAlignment.Left;
            HoTowText.HorizontalAlignment = HorizontalAlignment.Left;
            HoTowText.Foreground = Brushes.White;
            HoTowText.FontSize = 19;
            HoTowText.TextWrapping = TextWrapping.Wrap;

            try
            {
                string content = await client.GetStringAsync(Urls.GetHowTolog());
                HoTowText.Text = content;
            }
            catch (Exception ex)
            {
                HoTowText.Text = "❌ حدث خطاء\n" + ex.Message;
                HoTowText.Foreground = Brushes.Red;
            }
        }
    }
}
