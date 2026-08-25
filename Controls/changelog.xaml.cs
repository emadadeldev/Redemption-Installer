using System;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    public partial class changelog : UserControl
    {
        private static readonly HttpClient client = new HttpClient();

        public changelog()
        {
            InitializeComponent();
            Loaded += Changelog_Loaded;
        }

        private async void Changelog_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            if (!Api.IsDataLoaded)
            {
                await Api.FetchApiAsync();
            }

            ChangelogText.Text = "⏳";
            ChangelogText.Foreground = Brushes.Gray;
            ChangelogText.FontSize = 14;
            ChangelogText.TextWrapping = TextWrapping.Wrap;
            ChangelogText.TextAlignment = TextAlignment.Center;
            ChangelogText.HorizontalAlignment = HorizontalAlignment.Center;
            ChangelogText.VerticalAlignment = VerticalAlignment.Center;
            ChangelogText.TextAlignment = TextAlignment.Left;
            ChangelogText.HorizontalAlignment = HorizontalAlignment.Left;
            ChangelogText.Foreground = Brushes.White;
            ChangelogText.FontSize = 19;
            ChangelogText.TextWrapping = TextWrapping.Wrap;

            try
            {
                string content = await client.GetStringAsync(Urls.GetChangelog());
                ChangelogText.Text = content;
            }
            catch (Exception ex)
            {
                ChangelogText.Text = "❌ فشل تحميل سجل التحديث\n" + ex.Message;
                ChangelogText.Foreground = Brushes.Red;
            }
        }
    }
}