using System.Windows;
using System.Windows.Media.Animation;

namespace FlickeringEffect
{
    public partial class MainWindow : Window
    {
        private bool isPlaying = true;
        private Storyboard labelStoryboard;
        public MainWindow()
        {
            InitializeComponent();
            labelStoryboard = (Storyboard)this.Resources["FlickeringAnimation"];
            labelStoryboard.Begin(this, true);
        }
        private void MyButton_Click(object sender, RoutedEventArgs e)
        {
            if (!isPlaying)
            {
                labelStoryboard.Begin(this, true);
                labelStoryboard.Resume();
                isPlaying = true;
                MyButton.Content = "Stop";
            }
            else
            {
                labelStoryboard.Pause(this);
                isPlaying = false;
                MyButton.Content = "Start";
            }
        }
    }
}