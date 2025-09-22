using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LoginForm
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;
            if(string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter a username and password.", "Login failed!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (username == "user" && password == "password")
            {
                MessageBox.Show("Login successful!", "Welcome!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Invalid username of password.", "Login failed!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void RegistrationText_Click(object sender, MouseButtonEventArgs e) =>
            MessageBox.Show("Redirecting to the registration page!", "Navigation", MessageBoxButton.OK, MessageBoxImage.Information);
        private void ForgotPasswordText_Click(object sender, MouseButtonEventArgs e) =>
            MessageBox.Show("Redirecting to the password recovery page!", "Navigation", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}