using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace MenuPanel
{
    public partial class MainWindow : Window
    {
        private readonly DoubleAnimation _fadeInAnimation;
        private readonly DoubleAnimation _fadeOutAnimation;
        public MainWindow()
        {
            InitializeComponent();

            const double fadeDuration = 0.3;
            _fadeInAnimation = new DoubleAnimation(0.25, 1.0, TimeSpan.FromSeconds(fadeDuration));
            _fadeOutAnimation = new DoubleAnimation(1.0, 0.25, TimeSpan.FromSeconds(fadeDuration));
        }
        private void Label_MouseEnter(object sender, MouseEventArgs e)
        {
            if(sender is FrameworkElement element)
            {
                element.BeginAnimation(OpacityProperty, _fadeInAnimation);
            }
        }
        private void Label_MouseLeave(object sender, MouseEventArgs e)
        {
            if(sender is FrameworkElement element)
            {
                element.BeginAnimation(OpacityProperty, _fadeOutAnimation);
            }
        }
    }
}