using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using EmadAdel.RedemptionTeam.Installer.Helpers;

namespace EmadAdel.RedemptionTeam.Installer.Controls
{
    public enum NoteType
    {
        Dmca,
        Changelog,
        HowToRemovePreviousTranslation,
        RockstarNote
    }

    public partial class NoteViewer : UserControl
    {
        private static readonly HttpClient Client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        private NoteType _noteType;
        private CancellationTokenSource _cts;
        private bool _isLoadedOnce;

        public NoteViewer()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        public NoteViewer(NoteType noteType) : this()
        {
            _noteType = noteType;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (_isLoadedOnce)
                return;

            _isLoadedOnce = true;
            await LoadNoteInternalAsync(_noteType);
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
            _isLoadedOnce = false;
        }

        public async Task LoadNoteAsync(NoteType noteType, CancellationToken cancellationToken = default)
        {
            _noteType = noteType;
            _isLoadedOnce = true;
            await LoadNoteInternalAsync(noteType, cancellationToken);
        }

        private async Task LoadNoteInternalAsync(NoteType noteType, CancellationToken externalToken = default)
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = CancellationTokenSource.CreateLinkedTokenSource(externalToken);
            var token = _cts.Token;

            if (!Api.IsDataLoaded)
            {
                await Api.FetchApiAsync();
            }

            SetLoadingState();

            string url = ResolveUrl(noteType);
            if (string.IsNullOrWhiteSpace(url))
            {
                SetErrorState("لم يتم العثور على رابط المحتوى.");
                return;
            }

            try
            {
                using (HttpResponseMessage response = await Client.GetAsync(url, token))
                {
                    response.EnsureSuccessStatusCode();
                    string content = await response.Content.ReadAsStringAsync();
                    HoTowText.Foreground = Brushes.White;
                    HoTowText.Text = content;
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                SetErrorState(ex.Message);
            }
        }

        private static string ResolveUrl(NoteType noteType)
        {
            switch (noteType)
            {
                case NoteType.Dmca:
                    return UrlsHelper.GetDMCA();
                case NoteType.Changelog:
                    return UrlsHelper.GetChangelog();
                case NoteType.HowToRemovePreviousTranslation:
                    return UrlsHelper.GetHowTolog();
                case NoteType.RockstarNote:
                    return UrlsHelper.GetRockstarNote();
                default:
                    return null;
            }
        }

        private void SetLoadingState()
        {
            HoTowText.Text = "⏳";
            HoTowText.Foreground = Brushes.Gray;
            HoTowText.FontSize = 14;
        }

        private void SetErrorState(string message)
        {
            HoTowText.Text = "❌ \n" + message;
            HoTowText.Foreground = Brushes.Red;
        }
    }
}