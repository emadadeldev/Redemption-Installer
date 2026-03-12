using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    public partial class names : UserControl
    {
        private bool _creditsPlayed = false;     
        private bool _creditsSkipped = false;    
        private Storyboard _currentStoryboard = null;

        MainWindow main = Application.Current.Windows
               .OfType<MainWindow>()
               .FirstOrDefault();

        public names()
        {
            InitializeComponent();
        }

        public void StartCredits()
        {
            if (_creditsPlayed) return;

            _creditsPlayed = true;
            _creditsSkipped = false;
            main._next.Content = "تخطي";

            scrollnames.Visibility = System.Windows.Visibility.Collapsed;

            var allSections = new StackPanel[]
            {
                Section1,
                Section2,
                Section3,
                Section4,
                Section5,
                Section6,
                Section7,
                Section8,
                Section9,
                Section10,
            };

            FadeSectionsSequentially(allSections, ShowScrollNames);
        }

        private void FadeSectionsSequentially(StackPanel[] sections, Action onAllCompleted, int index = 0)
        {
            if (index >= sections.Length)
            {
                ShowScrollNames();
                _creditsSkipped = true; 
                return;
            }

            var section = sections[index];

            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(1));
            var stay = new DoubleAnimation(1, 1, TimeSpan.FromSeconds(4.9)) { BeginTime = TimeSpan.FromSeconds(1) };
            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(1)) { BeginTime = TimeSpan.FromSeconds(5) };

            var sb = new Storyboard();
            _currentStoryboard = sb;

            sb.Children.Add(fadeIn);
            sb.Children.Add(stay);
            sb.Children.Add(fadeOut);

            Storyboard.SetTarget(fadeIn, section);
            Storyboard.SetTargetProperty(fadeIn, new System.Windows.PropertyPath("Opacity"));
            Storyboard.SetTarget(stay, section);
            Storyboard.SetTargetProperty(stay, new System.Windows.PropertyPath("Opacity"));
            Storyboard.SetTarget(fadeOut, section);
            Storyboard.SetTargetProperty(fadeOut, new System.Windows.PropertyPath("Opacity"));

            sb.Completed += (s, e) =>
            {
                _currentStoryboard = null;
                FadeSectionsSequentially(sections, onAllCompleted, index + 1);
            };

            sb.Begin();
        }

        public bool NextPressed()
        {
            if (!_creditsSkipped)
            {
                if (_currentStoryboard != null)
                {
                    _currentStoryboard.Stop();
                    _currentStoryboard = null;
                }

                Section1.Opacity = 0;
                Section2.Opacity = 0;
                Section3.Opacity = 0;
                Section4.Opacity = 0;

                //Testers
                Section5.Opacity = 0;


                //Thank to
                Section6.Opacity = 0;
                Section7.Opacity = 0;
                Section8.Opacity = 0;
                Section9.Opacity = 0;
                Section10.Opacity = 0;

                ShowScrollNames();
                _creditsSkipped = true;
                return false; 
            }
            else
            {
                return true;
            }
        }

        private void ShowScrollNames()
        {
            scrollnames.Visibility = System.Windows.Visibility.Visible;
            main._next.Content = "التالي";

        }
    }
}