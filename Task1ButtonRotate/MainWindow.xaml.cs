using System.Windows;
using System.Windows.Media.Animation;

namespace ButtonRotate
{
    public partial class MainWindow : Window
    {
        private readonly Storyboard _rotateAnimation;
        private bool _isRotationInProgress;

        public MainWindow()
        {
            InitializeComponent();

            _rotateAnimation = (Storyboard)Resources["rotateAnimation"];
            _rotateAnimation.Completed += RotateAnimation_Completed;
        }

        private void InteractiveButton_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (_isRotationInProgress)
            {
                return;
            }

            _rotateAnimation.Begin(InteractiveButton, HandoffBehavior.SnapshotAndReplace, true);
            _isRotationInProgress = true;
        }

        private void RotateAnimation_Completed(object? sender, System.EventArgs e)
        {
            _isRotationInProgress = false;
        }
    }
}