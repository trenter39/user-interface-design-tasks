using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace VideoSubtitles
{
    public partial class MainWindow : Window
    {
        private bool IsPlaying = true;
        private bool IsUserDraggingSlider = false;
        private DispatcherTimer inactivityTimer;
        private DispatcherTimer subtitleTimer;
        private DispatcherTimer Timer = new() { Interval = TimeSpan.FromSeconds(0.1) };
        private (int Start, int End, string Text)[] subtitles =
        {
            (0, 5, "Main page of Personal Blog! With Admin Panel"),
            (5, 8, "Add/Update Article Page."),
            (8, 14, "Hover effects on post list and text.")
        };
        public MainWindow()
        {
            InitializeComponent();

            inactivityTimer = new DispatcherTimer();
            inactivityTimer.Interval = TimeSpan.FromSeconds(3);
            inactivityTimer.Tick += InactivityTimer_Tick;
            inactivityTimer.Start();

            subtitleTimer = new DispatcherTimer();
            subtitleTimer.Interval = TimeSpan.FromMilliseconds(500);
            subtitleTimer.Tick += SubtitleTimer_Tick;
            Timer.Tick += Timer_Tick;
            Timer.Start();
        }
        private void InactivityTimer_Tick(object? sender, EventArgs e)
        {
            ControlsPanel.Opacity = 0;
            ControlsPanel.Visibility = Visibility.Collapsed;
            subtitleBlock.Margin = new Thickness(0, 0, 0, 10);
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if(Player.Source != null && Player.NaturalDuration.HasTimeSpan && !IsUserDraggingSlider)
            {
                timelineSlider.Maximum = Player.NaturalDuration.TimeSpan.TotalSeconds;
                timelineSlider.Value = Player.Position.TotalSeconds;
            }
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            string videoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "video.mp4");

            if (File.Exists(videoPath))
            {
                Player.Source = new Uri(videoPath);
                Player.Play();
                subtitleTimer.Start();
                IsPlaying = true;
            } else
            {
                MessageBox.Show("Video file not found: " + videoPath);
            }
        }
        private void PlayPause_Click(object sender, RoutedEventArgs e)
        {
            if (IsPlaying)
            {
                Player.Pause();
                subtitleTimer.Stop();
                IsPlaying = false;
                PlayPauseButton.Content = "▶";
            }
            else
            {
                if(Player.NaturalDuration.HasTimeSpan &&
                    Player.Position >= Player.NaturalDuration.TimeSpan)
                {
                    Player.Position = TimeSpan.Zero;
                }
                Player.Play();
                subtitleTimer.Start();
                IsPlaying = true;
                PlayPauseButton.Content = "⏸";
            }
        }
        private void Rewind_Click(object sender, RoutedEventArgs e)
        {
            if (Player.Source != null)
                Player.Position -= TimeSpan.FromSeconds(5);
        }
        private void Forward_Click(object sender, RoutedEventArgs e)
        {
            if (Player.Source != null)
                Player.Position += TimeSpan.FromSeconds(5);
        }
        private void SubtitleTimer_Tick(object sender, EventArgs e)
        {
            if (Player.Source == null) return;

            double currentTime = Player.Position.TotalSeconds;
            string text = "";

            foreach (var subtitle in subtitles)
            {
                if (currentTime >= subtitle.Start && currentTime <= subtitle.End)
                {
                    text = subtitle.Text;
                    break;
                }
            }
            subtitleBlock.Text = text;
        }
        private void timelineSlider_DragStarted(object sender, System.Windows.Controls.Primitives.DragStartedEventArgs e)
        {
            IsUserDraggingSlider = true;
        }
        private void timelineSlider_DragCompleted(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
        {
            IsUserDraggingSlider = false;
            Player.Position = TimeSpan.FromSeconds(timelineSlider.Value);
        }
        private void timelineSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            timestampLabel.Text = TimeSpan.FromSeconds(timelineSlider.Value).ToString(@"hh\:mm\:ss");
        }
        private void Player_MediaEnded(object sender, RoutedEventArgs e)
        {
            IsPlaying = false;
            Player.Stop();
            subtitleTimer.Stop();
            subtitleBlock.Text = "Click ▶ to play video again!";
            PlayPauseButton.Content = "▶";
        }
        private void Window_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (ControlsPanel.Opacity == 0)
            {
                ControlsPanel.Opacity = 1;
                ControlsPanel.Visibility = Visibility.Visible;
                subtitleBlock.Margin = new Thickness(0, 0, 0, 130);
            }
            inactivityTimer.Stop();
            inactivityTimer.Start();
        }
    }
}