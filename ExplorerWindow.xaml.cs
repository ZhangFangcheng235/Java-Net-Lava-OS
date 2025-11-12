using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Diagnostics;

namespace JNLOS
{
    public partial class ExplorerWindow : Window
    {
        private FileManager fileManager = null!;
        private string currentPath = string.Empty;

        public ExplorerWindow(FileManager fileManager)
        {
            InitializeComponent();
            this.fileManager = fileManager;

            // 初始化文件管理器的拖放功能
            fileManager.SetupDragAndDrop(this);

            // 初始化文件列表
            InitializeFileExplorer();

            // 设置事件处理程序
            SetupEventHandlers();
        }

        private void SetupEventHandlers()
        {
            // 工具栏按钮事件
            BackButton.Click += BackButton_Click;
            ForwardButton.Click += ForwardButton_Click;
            UpButton.Click += UpButton_Click;
            GoButton.Click += GoButton_Click;

            // 文件夹树和文件列表事件
            FolderTree.SelectedItemChanged += FolderTree_SelectedItemChanged;
            FileList.MouseDoubleClick += FileList_MouseDoubleClick;

            // 路径文本框事件
            PathTextBox.KeyDown += PathTextBox_KeyDown;
        }
        
        private void BrowseButton_Click(object? sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog
            {
                Title = "选择工作目录",
                InitialDirectory = currentPath ?? string.Empty
            };
            
            if (dialog.ShowDialog() == true)
            {
                currentPath = dialog.FolderName;
                PathTextBox.Text = currentPath ?? string.Empty;
                LoadFiles(currentPath);
            }
        }

        private void InitializeFileExplorer()
        {
            // 获取系统驱动器
            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in drives)
            {
                try
                {
                    TreeViewItem driveItem = new TreeViewItem();
                    driveItem.Header = drive.Name + " (" + drive.VolumeLabel + ")";
                    driveItem.Tag = drive.Name;
                    driveItem.Items.Add("Loading...");
                    driveItem.Expanded += DriveItem_Expanded;
                    FolderTree.Items.Add(driveItem);
                }
                catch
                {
                    // 跳过无法访问的驱动器
                }
            }

            // 默认显示当前目录
            currentPath = Environment.CurrentDirectory;
            PathTextBox.Text = currentPath;
            LoadFiles(currentPath);
        }

        private void DriveItem_Expanded(object sender, RoutedEventArgs e)
        {
            if (sender is TreeViewItem item && item.Items.Count == 1 && item.Items[0] is string && (string)item.Items[0] == "Loading...")
            {
                item.Items.Clear();
                if (item.Tag is string path)
                {
                    LoadDirectories(item, path);
                }
            }
        }

        private void LoadDirectories(TreeViewItem parent, string path)
        {
            try
            {
                string[] directories = Directory.GetDirectories(path);
                foreach (string dir in directories)
                {
                    TreeViewItem dirItem = new TreeViewItem();
                    dirItem.Header = new DirectoryInfo(dir).Name;
                    dirItem.Tag = dir;
                    dirItem.Items.Add("Loading...");
                    dirItem.Expanded += DriveItem_Expanded;
                    parent.Items.Add(dirItem);
                }
            }
            catch
            {
                // 无法访问的目录
            }
        }

        private void FolderTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is TreeViewItem selectedItem && selectedItem.Tag is string path)
            {
                if (Directory.Exists(path))
                {
                    currentPath = path;
                    PathTextBox.Text = path;
                    LoadFiles(path);
                }
            }
        }

        private void LoadFiles(string? path)
        {
            if (string.IsNullOrEmpty(path))
            {
                StatusText.Text = "无效路径";
                return;
            }

            FileList.Items.Clear();
            StatusText.Text = "正在加载...";

            try
            {
                if (Directory.Exists(path))
                {
                    // 添加返回上一级按钮
                    DirectoryInfo? parentDir = Directory.GetParent(path);
                    if (parentDir != null)
                    {
                        FileList.Items.Add(new FileItem
                        {
                            Name = "..",
                            Path = parentDir.FullName,
                            Size = "",
                            Type = "文件夹",
                            Modified = parentDir.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            IsDirectory = true
                        });
                    }

                    // 加载目录
                    string[] directories = Directory.GetDirectories(path);
                    foreach (string dir in directories)
                    {
                        if (!string.IsNullOrEmpty(dir))
                        {
                            DirectoryInfo dirInfo = new DirectoryInfo(dir);
                            FileList.Items.Add(new FileItem
                            {
                                Name = dirInfo.Name,
                                Path = dir,
                                Size = "",
                                Type = "文件夹",
                                Modified = dirInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                IsDirectory = true
                            });
                        }
                    }

                    // 加载文件
                    string[] files = Directory.GetFiles(path);
                    foreach (string file in files)
                    {
                        if (!string.IsNullOrEmpty(file))
                        {
                            FileInfo fileInfo = new FileInfo(file);
                            string extension = Path.GetExtension(file).ToLower();
                            string fileType = "文件";
                            if (extension == ".fept")
                                fileType = "FEPT文件";
                            else if (extension == ".exe")
                                fileType = "可执行文件";
                            else if (extension == ".hyc")
                                fileType = "状态文件";

                            FileList.Items.Add(new FileItem
                            {
                                Name = fileInfo.Name,
                                Path = file,
                                Size = FormatFileSize(fileInfo.Length),
                                Type = fileType,
                                Modified = fileInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                IsDirectory = false
                            });
                        }
                    }

                    StatusText.Text = $"共 {FileList.Items.Count} 个项目";
                }
                else
                {
                    StatusText.Text = "路径不存在或无法访问";
                }
            }
            catch (UnauthorizedAccessException)
            {
                StatusText.Text = "无法访问该目录: 访问被拒绝";
            }
            catch (Exception ex)
            {
                StatusText.Text = "无法访问此文件夹: " + ex.Message;
            }
        }

        private void FileList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (FileList.SelectedItem is FileItem selectedFile)
            {
                if (selectedFile.IsDirectory)
                {
                    // 打开文件夹
                    currentPath = selectedFile.Path;
                    PathTextBox.Text = currentPath;
                    LoadFiles(currentPath);
                }
                else
                {
                    // 打开文件
                    if (!string.IsNullOrEmpty(selectedFile.Path))
                    {
                        ProcessFile(selectedFile.Path);
                    }
                }
            }
        }

        private void ProcessFile(string? filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                MessageBox.Show("文件路径无效", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            
            string extension = Path.GetExtension(filePath).ToLower();
            
            if (extension == ".fept")
            {
                // 预览FEPT文件
                fileManager.ProcessFeptFile(filePath);
            }
            else if (extension == ".exe")
            {
                // 检查并运行x64 exe
                if (fileManager.IsX64Exe(filePath))
                {
                    fileManager.RunExeFile(filePath);
                }
                else
                {
                    MessageBox.Show("仅支持运行x64架构的可执行文件。", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                // 使用默认程序打开
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"无法打开文件: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // 实现后退功能
            StatusText.Text = "后退功能开发中...";
        }

        private void ForwardButton_Click(object sender, RoutedEventArgs e)
        {
            // 实现前进功能
            StatusText.Text = "前进功能开发中...";
        }

        private void UpButton_Click(object sender, RoutedEventArgs e)
        {
            // 向上一级目录
            if (!string.IsNullOrEmpty(currentPath))
            {
                DirectoryInfo? parentDir = Directory.GetParent(currentPath);
                if (parentDir != null)
                {
                    currentPath = parentDir.FullName;
                    PathTextBox.Text = currentPath;
                    LoadFiles(currentPath);
                }
            }
        }

        private void GoButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPath(PathTextBox.Text);
        }

        private void PathTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                NavigateToPath(PathTextBox.Text);
            }
        }

        private void NavigateToPath(string path)
        {
            if (!string.IsNullOrEmpty(path) && Directory.Exists(path))
            {
                currentPath = path;
                LoadFiles(path);
            }
            else
            {
                StatusText.Text = "路径不存在或无法访问";
                PathTextBox.Text = currentPath ?? string.Empty;
            }
        }

        private string FormatFileSize(long bytes)
        {
            if (bytes < 1024)
                return bytes + " B";
            else if (bytes < 1024 * 1024)
                return (bytes / 1024.0).ToString("0.00") + " KB";
            else if (bytes < 1024 * 1024 * 1024)
                return (bytes / (1024.0 * 1024)).ToString("0.00") + " MB";
            else
                return (bytes / (1024.0 * 1024 * 1024)).ToString("0.00") + " GB";
        }

        // 文件项数据类
        private class FileItem
        {
            public string Name { get; set; } = string.Empty;
            public string Path { get; set; } = string.Empty;
            public string Size { get; set; } = string.Empty;
            public string Type { get; set; } = string.Empty;
            public string Modified { get; set; } = string.Empty;
            public bool IsDirectory { get; set; } = false;
        }

        // 处理ESC键最小化窗口
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Key == Key.Escape && WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
            }
        }
    }
}