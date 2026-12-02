using System.IO;
using System.Windows;
using Microsoft.Win32;
using System.Windows.Media.Imaging;

namespace ImageConverter
{
    public partial class MainWindow : Window
    {
        private BitmapImage? loadedImage;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SaveAs_Click(object sender, RoutedEventArgs e)
        {
            BitmapImage? image = loadedImage;
            if (image == null)
            {
                MessageBox.Show("Open image first!", "Error!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Bitmap (*.bmp)|*.bmp|JPEG (*.jpg)|*.jpg|PNG (*.png)|*.png|TIFF (*.tiff)|*.tiff";
            dialog.DefaultExt = ".png";

            if (dialog.ShowDialog() == true)
            {
                SaveImage(dialog.FileName, image);
                MessageBox.Show("Image is saved!", "Success!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void OpenImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image|*.png;*.jpg;*.jpeg;*.bmp;*.tiff";

            if(dialog.ShowDialog() == true)
            {
                loadedImage = new BitmapImage(new Uri(dialog.FileName));
                previewImage.Source = loadedImage;
            }
        }
        private void SaveBmp_Click(object sender, RoutedEventArgs e) => QuickSave(".bmp", new BmpBitmapEncoder());
        private void SaveJpeg_Click(object sender, RoutedEventArgs e) => QuickSave(".jpg", new JpegBitmapEncoder());
        private void SavePng_Click(object sender, RoutedEventArgs e) => QuickSave(".png", new PngBitmapEncoder());
        private void SaveTiff_Click(object sender, RoutedEventArgs e) => QuickSave(".tiff", new  TiffBitmapEncoder());

        private void QuickSave(string extension, BitmapEncoder encoder)
        {
            BitmapImage? image = loadedImage;
            if (image == null)
            {
                MessageBox.Show("Open image first!", "Error!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = $"{extension.ToUpper().Trim('.')} (*{extension})|*{extension}";
            dialog.DefaultExt = extension;

            if (dialog.ShowDialog() == true)
            {
                SaveImage(dialog.FileName, image, encoder);
                MessageBox.Show("You converted image successfully!", "Success!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void SaveImage(string filePath, BitmapImage image, BitmapEncoder? encoder = null)
        {
            string ext = System.IO.Path.GetExtension(filePath);
            encoder ??= GetEncoderByExtension(ext);

            encoder.Frames.Add(BitmapFrame.Create(image));

            using(FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                encoder.Save(fs);
            }
        }

        private BitmapEncoder GetEncoderByExtension(string ext)
        {
            return ext.ToLower() switch
            {
                ".bmp" => new BmpBitmapEncoder(),
                ".jpg" or ".jpeg" => new JpegBitmapEncoder(),
                ".png" => new PngBitmapEncoder(),
                _ => new TiffBitmapEncoder(),
            };
        }
        private void PreviewImage_DragOver(object sender, DragEventArgs e)
        {
            e.Handled = true;
            e.Effects = DragDropEffects.None;

            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
                return;

            if (e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
            {
                string ext = System.IO.Path.GetExtension(files[0]).ToLowerInvariant();
                if (ext == ".bmp" || ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".tiff")
                {
                    e.Effects = DragDropEffects.Copy;
                }
            }
        }
        private void PreviewImage_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files.Length > 0)
                {
                    string file = files[0];

                    try
                    {
                        BitmapImage image = new BitmapImage(new Uri(file));
                        loadedImage = image;
                        previewImage.Source = loadedImage;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Couldn't open file:\n{ex.Message}", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}