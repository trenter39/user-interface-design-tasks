using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace TaskHub
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var tasksDirectory = FindTasksDirectory();
            var tasks = tasksDirectory is null
                ? []
                : Directory.EnumerateDirectories(tasksDirectory)
                    .Select(CreateTaskItem)
                    .Where(task => task is not null)
                    .Select(task => task!)
                    .OrderBy(task => task.Number)
                    .ToList();

            var tasksPerColumn = (tasks.Count + 1) / 2;
            TaskList.ItemsSource = tasks.Take(tasksPerColumn).ToList();
            RightTaskList.ItemsSource = tasks.Skip(tasksPerColumn).ToList();
            TaskCountText.Text = $"{tasks.Count} task{(tasks.Count == 1 ? string.Empty : "s")}";
            EmptyState.Visibility = tasks.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            StatusText.Text = string.Empty;
        }

        private static string? FindTasksDirectory()
        {
            for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            {
                var tasksDirectory = Path.Combine(directory.FullName, "Tasks");
                if (Directory.Exists(tasksDirectory))
                {
                    return tasksDirectory;
                }
            }

            return null;
        }

        private static TaskItem? CreateTaskItem(string directory)
        {
            var directoryName = Path.GetFileName(directory);
            var match = Regex.Match(directoryName, @"^Task(?<number>\d+)(?<name>.+)$");
            if (!match.Success)
            {
                return null;
            }

            var projectPath = Directory.EnumerateFiles(directory, "*.csproj")
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault();

            if (projectPath is null || !int.TryParse(match.Groups["number"].Value, out var number))
            {
                return null;
            }

            var taskName = Regex.Replace(match.Groups["name"].Value, "([a-z0-9])([A-Z])", "$1 $2");
            return new TaskItem(number, taskName, projectPath);
        }

        private void TaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { DataContext: TaskItem task })
            {
                return;
            }

            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    WorkingDirectory = Path.GetDirectoryName(task.ProjectPath)!,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };
                startInfo.ArgumentList.Add("run");
                startInfo.ArgumentList.Add("--project");
                startInfo.ArgumentList.Add(task.ProjectPath);

                Process.Start(startInfo);
                StatusText.Text = $"Running {task.DisplayName}...";
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                StatusText.Text = $"Could not open {task.DisplayName}";
                MessageBox.Show(
                    this,
                    $"Unable to open the task project.\n\n{exception.Message}",
                    "Task Hub",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private sealed record TaskItem(int Number, string DisplayName, string ProjectPath);
    }
}