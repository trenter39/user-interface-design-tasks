using System.Windows;
using System.Windows.Controls;

namespace TaskList
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TaskListBox.SelectedItem is ListBoxItem selectedItem)
            {
                TaskDescription.Text = selectedItem.Tag?.ToString() ?? "";
            }
            else
            {
                TaskDescription.Text = "";
            }
        }
    }
}