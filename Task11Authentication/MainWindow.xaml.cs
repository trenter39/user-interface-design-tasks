using System.Windows;
using System.Windows.Input;
using System.Text.Json;
using System.IO;

namespace Authentication
{
    class User
    {
        public string username { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public User(string username, string email, string password)
        {
            this.username = username;
            this.email = email;
            this.password = password;
        }
    }
    public partial class MainWindow : Window
    {
        private readonly string filePath = "users.json";
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MainTabControl_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (SignInTab.IsSelected)
            {
                EmailSignInBox.Text = string.Empty;
                PasswordSignInBox.Clear();
            }
            else if (SignUpTab.IsSelected)
            {
                UsernameSignUpBox.Text = string.Empty;
                EmailSignUpBox.Text = string.Empty;
                PasswordSignUpBox.Clear();
                RepeatPasswordSignUpBox.Clear();
            }
        }

        private async void SignUpButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameSignUpBox.Text;
            string email = EmailSignUpBox.Text;
            string password = PasswordSignUpBox.Password;
            string repeatPassword = RepeatPasswordSignUpBox.Password;
       
            if(string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(repeatPassword))
            {
                MessageBox.Show("All inputs must be fullfilled!", "Error!", MessageBoxButton.OK);
                return;
            }
            if (password != repeatPassword)
            {
                MessageBox.Show("Passwords don't match!", "Error!", MessageBoxButton.OK);
                return;
            }
            if(!IsValidEmail(email))
            {
                MessageBox.Show("Invalid email address!", "Error!", MessageBoxButton.OK);
                return;
            }
            List<User> users = await LoadUsersAsync();

            if(users.Exists(u => u.email == email))
            {
                MessageBox.Show("User with this email already exists!", "Error!", MessageBoxButton.OK);
                return;
            }
            User newUser = new User(username, email, password);
            users.Add(newUser);

            await SaveUsersAsync(users);

            MessageBox.Show("Account created successfully! You can now sign in.", "Success", MessageBoxButton.OK);
            MainTabControl.SelectedIndex = 0;
        }

        private async void SignInButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailSignInBox.Text;
            string password = PasswordSignInBox.Password;

            if (string.IsNullOrWhiteSpace(email) ||
                 string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("All inputs must be fullfilled!", "Error!", MessageBoxButton.OK);
                return;
            }
            if (!IsValidEmail(email))
            {
                MessageBox.Show("Invalid email address!", "Error!", MessageBoxButton.OK);
                return;
            }

            List<User> users = await LoadUsersAsync();

            var user = users.Find(u => u.email == email && u.password == password);

            if (user == null) {
                MessageBox.Show("User not found or wrong password!", "Error!", MessageBoxButton.OK);
                return;
            }

            string output = $"Email: {user.email}\nPassword: {user.password}";
            WelcomeText.Text += $"{user.username}!";
            EmailAccountBox.Text = user.email;
            PasswordAccountBox.Password = user.password;
            MainTabControl.SelectedIndex = 2;
            SignInTab.Visibility = Visibility.Collapsed;
            SignUpTab.Visibility = Visibility.Collapsed;
        }

        private void SignInLabel_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            MainTabControl.SelectedIndex = 0;
            EmailSignInBox.Text = string.Empty;
            PasswordSignInBox.Password = string.Empty;
        }

        private void SignUpLabel_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            MainTabControl.SelectedIndex = 1;
            UsernameSignUpBox.Text = string.Empty;
            EmailSignUpBox.Text = string.Empty;
            PasswordSignUpBox.Clear();
            RepeatPasswordSignUpBox.Clear();
        }

        private void SignOutButton_Click(object sender, RoutedEventArgs e)
        {
            MainTabControl.SelectedIndex = 0;
            SignInTab.Visibility = Visibility.Visible;
            SignUpTab.Visibility = Visibility.Visible;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private async Task<List<User>> LoadUsersAsync()
        {
            if (!File.Exists(filePath))
                return new List<User>();
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                try
                {
                    return await JsonSerializer.DeserializeAsync<List<User>>(fs) ?? new List<User>();
                } catch
                {
                    return new List<User>();
                }
            }
        }

        private async Task SaveUsersAsync(List<User> users)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                await JsonSerializer.SerializeAsync(fs, users, new JsonSerializerOptions { WriteIndented = true });
            }
        }
    }
}