using System;
using System.IO;
using System.Reflection;
using System.Windows;
using Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer
{
    public partial class SplashWindow : Window
    {
        public SplashWindow()
        {
            InitializeComponent();
            Loaded += SplashWindow_Loaded;
        }

        private void SplashWindow_Loaded(object sender, RoutedEventArgs e)
        {
            string tempVideo = Path.Combine(Path.GetTempPath(), "intro.mp4");

            var assembly = Assembly.GetExecutingAssembly();

            using (Stream stream = assembly.GetManifestResourceStream("EmadAdel.RedemptionTeam.assets.intro.mp4"))
            using (FileStream file = new FileStream(tempVideo, FileMode.Create, FileAccess.Write))
            {
                stream.CopyTo(file);
            }

            SplashVideo.Source = new Uri(tempVideo);
            SplashVideo.Play();
        }

        private void SplashVideo_MediaEnded(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}