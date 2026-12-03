using System.Windows;
using System.Windows.Input;

namespace DesertPalm
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private bool palmesVisible = true;
        private void MainGrid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (palmesVisible)
            {
                palm1.Visibility = Visibility.Hidden;
                palm2.Visibility = Visibility.Hidden;
                palmesVisible = false;
            } else
            {
                palm1.Visibility = Visibility.Visible;
                palm2.Visibility = Visibility.Visible;
                palmesVisible = true;
            }
        }
    }
}