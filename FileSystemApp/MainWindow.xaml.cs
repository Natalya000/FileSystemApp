using FileSystemApp.AppData;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace FileSystemApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// поле для хранения и получения текущего пути, используемого файловой системой.
        /// </summary>
        private string _currentPath;

        // поле для хранения и получения пути файла/папки для копирования
        private string _clipboardPath;

        public string FileName { get; private set; }

        public MainWindow()
        {
            InitializeComponent();

            _currentPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            LoadDirectory(_currentPath);

        }

        private void LoadDirectory(string currentPath)
        {
            try
            {
                _currentPath = currentPath;
                SearchTb.Text = currentPath;
                ElementsLb.Items.Clear(); //удаляем старые папки и файлы

                // получаем папки
                var directories = Directory.GetDirectories(_currentPath);

                foreach (var directory in directories)
                {
                    DirectoryInfo directoryInfo = new DirectoryInfo(directory);

                    if (directoryInfo.Exists)
                    {
                        ElementsLb.Items.Add(new FileEntry()
                        {
                            Name = directoryInfo.Name,
                            FullPath = directoryInfo.FullName,
                            IsDirectory = true,
                            LasModified = directoryInfo.LastWriteTime,
                        });
                    }
                }
                // получаем файлы
                var files = Directory.GetFiles(_currentPath);

                foreach (var file in files)
                {
                    FileInfo fileInfo = new FileInfo(file);

                    if (fileInfo.Exists)
                    {
                        ElementsLb.Items.Add(new FileEntry()
                        {
                            Name = fileInfo.Name,
                            FullPath = fileInfo.FullName,
                            IsDirectory = false,
                            Size = fileInfo.Length,
                            LasModified = fileInfo.LastWriteTime
                        });
                    }
                }
                ElementCountTbl.Text = $"Кол-во элементов: {ElementsLb.Items.Count}";
            }
            catch
            {
                ElementCountTbl.Text = $"Кол-во элементов: 0";
            }
        }
        private void UpdateStatus(string messge)
        {
             StatusTbl.Text = messge;
        }

        #region Панель инструментов
        private void UpBtn_Click(object sender, RoutedEventArgs e)
        {
            var parentDirectory = Directory.GetParent(_currentPath);
            if (parentDirectory != null)
            {
                LoadDirectory(parentDirectory.FullName);
            }
            else
            {
                //Если мы на корне диска, то открываем папку "мой компьютер"
                LoadDirectory(Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
            }
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadDirectory(_currentPath);
        }

        private void CreateFolderBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string newPath = Path.Combine(_currentPath, "Новая папка");
                Directory.CreateDirectory(newPath);
                LoadDirectory(_currentPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateFileBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string newPath = Path.Combine(_currentPath, "Новый файл.txt");
                File.Create(newPath).Close();
                LoadDirectory(_currentPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CopyBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ElementsLb.SelectedItem is FileEntry fileEntry)
            {
                _clipboardPath = fileEntry.FullPath;
                UpdateStatus($"Скопировано: {fileEntry.Name}");
            }
        }

        private void PasteBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RemoveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ElementsLb.SelectedItem is FileEntry fileEntry)
            {
                MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить элемент?",
                    "Вопрос", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (fileEntry.IsDirectory)
                        {
                            Directory.Delete(fileEntry.FullPath, true);
                        }
                        else
                        {
                            File.Delete(fileEntry.FullPath);
                        }

                        LoadDirectory(_currentPath);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message, "Ошибка", MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    }
                }
            }
        }
        #endregion

        private void SearchBtn_Click(object sender, RoutedEventArgs e)
        {
            if (Directory.Exists(SearchTb.Text))
            {
                LoadDirectory(SearchTb.Text);
            }
            else
            {
                MessageBox.Show("Путь не существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ElementsLb_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (ElementsLb.SelectedItem is FileEntry fileEntry)
            {
                if (fileEntry.IsDirectory)
                {
                    LoadDirectory(fileEntry.FullPath);
                }
                else
                {
                    try
                    {
                        ProcessStartInfo processStartInfo = new ProcessStartInfo()
                        {
                            FileName = fileEntry.FullPath,
                            UseShellExecute = true,
                            Verb = "open"
                        };
                        Process.Start(processStartInfo);
                    }
                    catch
                    {
                        MessageBox.Show("Не удаётся открыть файл.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ElementsLb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ElementsLb.SelectedItem is FileEntry fileEntry)
            {
                UpdateStatus($"Выбран: {fileEntry.Name}");
            }
            if (ElementsLb.SelectedItem == null)
            {
                UpdateStatus("");
            }
        }
    }
}