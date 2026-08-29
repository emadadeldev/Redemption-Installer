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
    public partial class Rockstar_note : UserControl
    {
        private static readonly HttpClient client = new HttpClient();

        public Rockstar_note()
        {
            InitializeComponent();
            Loaded += Rockstar_Note_Loaded;
        }

        private async void Rockstar_Note_Loaded(object sender, System.Windows.RoutedEventArgs e)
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

            try
            {
                string content = await client.GetStringAsync(UrlsHelper.GetRockstarNote());
                HoTowText.TextAlignment = TextAlignment.Left;
                HoTowText.HorizontalAlignment = HorizontalAlignment.Left;
                HoTowText.Foreground = Brushes.White;
                HoTowText.TextWrapping = TextWrapping.Wrap;
                HoTowText.Text = content;
            }
            catch (Exception ex)
            {
                HoTowText.Text = "❌ " + ex.Message;
                HoTowText.Foreground = Brushes.Red;
            }
        }
    }
}
