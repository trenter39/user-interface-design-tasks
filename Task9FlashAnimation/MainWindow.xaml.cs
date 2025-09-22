using System.Windows;
using System.Windows.Media.Animation;

namespace FlashAnimation
{
    public partial class MainWindow : Window
    {
        private readonly Random rnd = new Random();
        private Storyboard flashStoryboard;
        public MainWindow()
        {
            InitializeComponent();
            flashStoryboard = (Storyboard)Resources["FlashAnimation"];
            StartRandomFlashes();
        }
        private async void StartRandomFlashes()
        {
            while(true)
            {
                await Task.Delay(rnd.Next(300, 1500));
                flashStoryboard.Begin(this, true);
            }
        }
    }
}