using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace ImageViewer
{
    public partial class MainWindow : Window
    {
        private string[] imageFiles;
        private int currentIndex = -1;
        private const double ZoomFactorStep = 1.2;
        private System.Windows.Point lastMousePosition;
        private bool isDragging = false;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
        }
        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (imageFiles == null || imageFiles.Length == 0) return;

            if(e.Key == Key.Right)
            {
                Next_Click(sender, e);
            }
            else if (e.Key == Key.Left)
            {
                Previous_Click(sender, e);
            }
        }
        private void OpenFile_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog {
                Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp;*.gif"
            };
            if(dlg.ShowDialog() == true)
            {
                imageFiles = new string[] { dlg.FileName };
                currentIndex = 0;
                ShowImage(dlg.FileName);
            }
        }
        private void OpenFolder_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new FolderBrowserDialog();
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                imageFiles = Directory.GetFiles(dlg.SelectedPath, "*.*")
                    .Where(f => f.EndsWith(".png") || f.EndsWith(".jpg") ||
                                f.EndsWith(".jpeg") || f.EndsWith(".bmp"))
                    .ToArray();
                if (imageFiles.Length > 0 )
                {
                    currentIndex = 0;
                    ShowImage(imageFiles[currentIndex]);
                }
            }
        }
        private void ShowImage(string path)
        {
            try
            {
                BitmapImage img = new BitmapImage();
                img.BeginInit();
                img.UriSource = new Uri(path);
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.EndInit();

                imageDisplay.Source = img;

                imageScale.ScaleX = 1;
                imageScale.ScaleY = 1;
                imageTranslate.X = 0;
                imageTranslate.Y = 0;

                prevButton.Visibility = currentIndex > 0 ? Visibility.Visible : Visibility.Collapsed;
                nextButton.Visibility = currentIndex < imageFiles.Length - 1 ? Visibility.Visible : Visibility.Collapsed;

                zoomInButton.Visibility = Visibility.Visible;
                zoomOutButton.Visibility = Visibility.Visible;

                FileInfo fi = new FileInfo(path);
                imageName.Text = $"Name: {Path.GetFileName(path)}";
                imageDetails.Text = $"Resolution: {img.PixelWidth}x{img.PixelHeight} | {fi.Length / 1024.0:F2} KB";
                imagePath.Text = $"Path: {path}";

                Storyboard sb = (Storyboard)FindResource("ShowInfoStoryboard");
                sb.Begin();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Failed to load image:\n{ex.Message}");
            }
        }
        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (imageFiles == null || imageFiles.Length == 0) return;
            currentIndex = Math.Min(currentIndex + 1, imageFiles.Length - 1);
            ShowImage(imageFiles[currentIndex]);
        }
        private void Previous_Click(object sender, RoutedEventArgs e)
        {
            if (imageFiles == null || imageFiles.Length == 0) return;
            currentIndex = Math.Max(currentIndex - 1, 0);
            ShowImage(imageFiles[currentIndex]);
        }
        private void ActualSize_Click(object sender, RoutedEventArgs e)
        {
            if (imageDisplay.Source == null) return;
            imageScale.ScaleX = 1;
            imageScale.ScaleY = 1;
            imageTranslate.X = 0;
            imageTranslate.Y = 0;
            imageDisplay.Stretch = Stretch.None;
            imageDisplay.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
            imageDisplay.VerticalAlignment = VerticalAlignment.Center;
        }
        private void FitToWindow_Click(object sender, RoutedEventArgs e)
        {
            if(imageDisplay.Source == null) return;
            imageScale.ScaleX = 1;
            imageScale.ScaleY = 1;
            imageTranslate.X = 0;
            imageTranslate.Y = 0;
            imageDisplay.Stretch = Stretch.Uniform;
            imageDisplay.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
            imageDisplay.VerticalAlignment = VerticalAlignment.Center;
        }
        private void ZoomIn_Click(object sender, RoutedEventArgs e) => AnimateZoom(ZoomFactorStep);
        private void ZoomOut_Click(object sender, RoutedEventArgs e) => AnimateZoom(1 /  ZoomFactorStep);
        private void AnimateZoom(double scaleFactor)
        {
            double startX = imageScale.ScaleX;
            double startY = imageScale.ScaleY;
            double targetX = imageScale.ScaleX * scaleFactor;
            double targetY = imageScale.ScaleY * scaleFactor;
            var duration = TimeSpan.FromMilliseconds(300);
            var easing = new QuadraticEase { EasingMode = EasingMode.EaseOut };
            var animationX = new DoubleAnimation(startX, targetX, duration) { EasingFunction = easing };
            var animationY = new DoubleAnimation(startY, targetY, duration) { EasingFunction = easing };
            imageScale.BeginAnimation(ScaleTransform.ScaleXProperty, animationX);
            imageScale.BeginAnimation(ScaleTransform.ScaleYProperty, animationY);
        }
        private void imageDisplay_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (imageDisplay.Source == null) return;
            isDragging = true;
            lastMousePosition = e.GetPosition(this);
            imageDisplay.CaptureMouse();
        }
        private void imageDisplay_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            isDragging = false;
            imageDisplay.ReleaseMouseCapture();
        }
        private void imageDisplay_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if(!isDragging) return;
            System.Windows.Point currentPos = e.GetPosition(this);
            Vector delta = currentPos - lastMousePosition;
            imageTranslate.X += delta.X;
            imageTranslate.Y += delta.Y;
            lastMousePosition = currentPos;
        }
        private void Exit_Click(object sender, RoutedEventArgs e) => Close();
    }
}