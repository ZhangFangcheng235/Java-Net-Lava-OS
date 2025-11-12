using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media;

namespace JNLOS
{
    public partial class MainWindow : Window
    {
        private UserSystem userSystem = null!;
        private ActivationSystem activationSystem = null!;
        private FileManager fileManager = null!;
        private DispatcherTimer clockTimer = null!;
        private List<Window> runningApplications = new List<Window>();

        public MainWindow(UserSystem userSystem, ActivationSystem activationSystem, FileManager fileManager)
        {
            InitializeComponent();
            this.userSystem = userSystem;
            this.activationSystem = activationSystem;
            this.fileManager = fileManager;

            // 修复图标显示
            FixApplicationIcons();
            
            try { ImageIconHelper.FixWindowIcons(this); } catch { }

            // 设置拖放功能
            fileManager.SetupDragAndDrop(this);

            // 初始化时钟
            InitializeClock();

            // 设置事件处理程序
            SetupEventHandlers();
        }

        private void FixApplicationIcons()
        {
            try
            {
                // 为应用程序按钮设置图标
                SetButtonIcon(ExplorerButton, "Resources/Icons/explorer_icon.xaml");
                SetButtonIcon(SettingsButton, "Resources/Icons/settings_icon.xaml");
                SetButtonIcon(BrowserButton, "Resources/Icons/browser_icon.xaml");
                SetButtonIcon(EditorButton, "Resources/Icons/editor_icon.xaml");
                SetButtonIcon(CalculatorButton, "Resources/Icons/calculator_icon.xaml");
                SetButtonIcon(ClockButton, "Resources/Icons/clock_icon.xaml");
                SetButtonIcon(TaskManagerButton, "Resources/Icons/taskmanager_icon.xaml");
            }
            catch (Exception ex)
            {
                Console.WriteLine("设置应用程序图标时出错: " + ex.Message);
            }
        }

        private void SetButtonIcon(Button button, string iconPath)
        {
            try
            {
                if (File.Exists(iconPath))
                {
                    // 使用ImageIconHelper加载图标
                    var iconSource = ImageIconHelper.LoadXamlIcon(iconPath);
                    if (iconSource != null)
                    {
                        // 查找按钮中的Image控件并设置图标
                        var stackPanel = button.Template?.LoadContent() as StackPanel;
                        if (stackPanel != null)
                        {
                            foreach (var child in stackPanel.Children)
                            {
                                if (child is Image image)
                                {
                                    image.Source = iconSource;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"设置按钮图标失败 {iconPath}: {ex.Message}");
            }
        }

        private void SetupEventHandlers()
        {
            // 应用程序按钮点击事件
            ExplorerButton.Click += ExplorerButton_Click;
            SettingsButton.Click += SettingsButton_Click;
            BrowserButton.Click += BrowserButton_Click;
            EditorButton.Click += EditorButton_Click;
            CalculatorButton.Click += CalculatorButton_Click;
            ClockButton.Click += ClockButton_Click;
            TaskManagerButton.Click += TaskManagerButton_Click;

            // 开始按钮点击事件
            StartButton.Click += StartButton_Click;
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            // 打开开始菜单
            var startMenu = new StartMenuWindow();
            startMenu.Owner = this;
            startMenu.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            startMenu.ShowDialog();
        }

        private void InitializeClock()
        {
            clockTimer = new DispatcherTimer();
            clockTimer.Interval = TimeSpan.FromSeconds(1);
            clockTimer.Tick += ClockTimer_Tick;
            clockTimer.Start();
            UpdateDateTime();
        }

        private void ClockTimer_Tick(object? sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void UpdateDateTime()
        {
            DateTimeText.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        }

        private void AddTaskButton(string appName, Window window)
        {
            // 检查是否已存在该应用的任务按钮
            foreach (Border existingButton in TaskButtonsPanel.Children)
            {
                if (existingButton.Tag as string == window.GetType().FullName)
                    return;
            }

            // 创建新的任务按钮
            Border taskButton = new Border { Style = FindResource("TaskbarButton") as Style };
            taskButton.Tag = window.GetType().FullName;
            taskButton.MouseLeftButtonDown += (s, e) =>
            {
                if (window.WindowState == WindowState.Minimized)
                    window.WindowState = WindowState.Normal;
                window.Activate();
            };

            // 添加到任务栏
            TaskButtonsPanel.Children.Add(taskButton);
        }

        private void RemoveTaskButton(Window window)
        {
            for (int i = TaskButtonsPanel.Children.Count - 1; i >= 0; i--)
            {
                if (TaskButtonsPanel.Children[i] is Border button && button.Tag as string == window.GetType().FullName)
                {
                    TaskButtonsPanel.Children.RemoveAt(i);
                    break;
                }
            }
        }

        private void RegisterApplication(Window window)
        {
            runningApplications.Add(window);
            AddTaskButton(window.Title, window);
            window.Closed += (s, e) =>
            {
                runningApplications.Remove(window);
                RemoveTaskButton(window);
            };
        }

        // 应用程序按钮点击事件处理
        private void ExplorerButton_Click(object sender, RoutedEventArgs e)
        {
            // 检查是否已打开
            foreach (var app in runningApplications)
            {
                if (app is ExplorerWindow)
                {
                    app.Activate();
                    return;
                }
            }

            ExplorerWindow explorer = new ExplorerWindow(fileManager);
            RegisterApplication(explorer);
            explorer.Show();
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            // 检查是否已打开
            foreach (var app in runningApplications)
            {
                if (app is SettingsWindow)
                {
                    app.Activate();
                    return;
                }
            }

            SettingsWindow settings = new SettingsWindow(userSystem, activationSystem);
            RegisterApplication(settings);
            settings.Show();
        }

        private void BrowserButton_Click(object sender, RoutedEventArgs e)
        {
            // 检查是否已打开
            foreach (var app in runningApplications)
            {
                if (app is BrowserWindow)
                {
                    app.Activate();
                    return;
                }
            }

            BrowserWindow browser = new BrowserWindow();
            RegisterApplication(browser);
            browser.Show();
        }

        private void EditorButton_Click(object sender, RoutedEventArgs e)
        {
            TextEditorWindow editor = new TextEditorWindow();
            RegisterApplication(editor);
            editor.Show();
        }

        private void CalculatorButton_Click(object sender, RoutedEventArgs e)
        {
            // CalculatorWindow 功能暂未实现
            System.Windows.MessageBox.Show("计算器功能尚未实现", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ClockButton_Click(object sender, RoutedEventArgs e)
        {
            // ClockWindow 功能暂未实现
            System.Windows.MessageBox.Show("时钟功能尚未实现", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void TaskManagerButton_Click(object sender, RoutedEventArgs e)
        {
            // TaskManagerWindow 功能暂未实现
            System.Windows.MessageBox.Show("任务管理器功能尚未实现", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // 仅保留一个事件处理方法
        private void StartButton_Click(object sender, RoutedEventArgs e)
        { /* 保留正确的逻辑 */ }
        
        // 显示开始菜单（这里简化处理）
        MessageBox.Show("开始菜单功能开发中...", "JNL OS", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // 处理ESC键最小化全屏窗口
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