using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Controls;

namespace JNLOS
{
    /// <summary>
    /// Windows 11 风格的欢迎界面
    /// </summary>
    public partial class WelcomeWindow : Window
    {
        private UserSystem? userSystem;
        private ActivationSystem? activationSystem;
        private FileManager? fileManager;
        private Action? onWelcomeComplete;
        
        /// <summary>
        /// 欢迎完成事件
        /// </summary>
        public Action? OnWelcomeComplete { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="userSystem">用户系统实例</param>
        /// <param name="activationSystem">激活系统实例</param>
        /// <param name="fileManager">文件管理器实例</param>
        /// <param name="onComplete">欢迎完成后的回调函数</param>
        public WelcomeWindow(UserSystem? userSystem = null, 
                           ActivationSystem? activationSystem = null, 
                           FileManager? fileManager = null,
                           Action? onComplete = null)
        {
            InitializeComponent();
            this.userSystem = userSystem;
            this.activationSystem = activationSystem;
            this.fileManager = fileManager;
            this.onWelcomeComplete = onComplete;
            
            // 初始化用户信息
            InitializeUserInfo();

            // fix icons if svg not supported
            try { ImageIconHelper.FixWindowIcons(this); } catch { }

            // Start menu wiring
            try
            {
                if (FindName("OpenStartMenuButton") is Button startBtn)
                {
                    startBtn.Click += (s, e) =>
                    {
                        StartMenuWindow sm = new StartMenuWindow();
                        sm.Owner = this;
                        sm.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                        sm.ShowDialog();
                    };
                }
            }
            catch { }
        }

        /// <summary>
        /// 初始化用户信息
        /// </summary>
        private void InitializeUserInfo()
        {
            // 获取当前用户名
            string username = userSystem?.GetCurrentUsername() ?? Environment.UserName;
            WelcomeUsername.Text = $"您好，{username}";
            
            // 获取系统版本信息
            string systemVersion = "JNL OS 6.0";
            SystemInfo.Text = systemVersion;
            
            // 更新激活状态显示
            UpdateActivationStatus();
        }

        private void UpdateActivationStatus()
        {
            if (activationSystem.IsActivated)
            {
                string licenseType = activationSystem.LicenseType switch
                {
                    LicenseType.Free => "免费版",
                    LicenseType.Standard => "标准版", 
                    LicenseType.Pro => "专业版",
                    LicenseType.ProS => "专业增强版",
                    LicenseType.Prov => "专业Prov版",
                    _ => "未知版本"
                };
                ActivationStatus.Text = $"激活状态：已激活 ({licenseType})";
                ActivateButton.Content = "重新激活";
                ActivateButton.Background = "#FFC107";
            }
            else
            {
                ActivationStatus.Text = "激活状态：未激活";
                ActivateButton.Content = "激活系统";
                ActivateButton.Background = "#28A745";
            }
        }

        private void ActivateButton_Click(object sender, RoutedEventArgs e)
        {
            // 打开激活窗口
            var activationWindow = new InstallationWindow();
            activationWindow.Owner = this;
            activationWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            activationWindow.ShowDialog();
            
            // 更新激活状态
            UpdateActivationStatus();
        }

        private void OpenStartMenuButton_Click(object sender, RoutedEventArgs e)
        {
            StartMenuWindow sm = new StartMenuWindow();
            sm.Owner = this;
            sm.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            sm.ShowDialog();
        }

        private void QuickStartButton_Click(object sender, RoutedEventArgs e)
        {
            // 快速开始，直接进入桌面
            CompleteWelcome();
        }

        private void CustomizeButton_Click(object sender, RoutedEventArgs e)
        {
            // 打开设置窗口进行自定义
            if (userSystem != null && activationSystem != null)
            {
                SettingsWindow settingsWindow = new SettingsWindow(userSystem, activationSystem);
                settingsWindow.Closed += (s, args) =>
                {
                    // 设置完成后回到欢迎界面，等待用户确认进入桌面
                    this.Activate();
                };
                settingsWindow.ShowDialog();
            }
        }

        private void CompleteWelcome()
        {
            // 调用完成回调
            onWelcomeComplete?.Invoke();
            
            // 触发事件
            OnWelcomeComplete?.Invoke();
            
            // 关闭窗口
            this.Close();
        }

        // 处理键盘事件
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            
            // 按Enter键快速开始
            if (e.Key == Key.Enter && QuickStartButton != null)
            {
                QuickStartButton_Click(this, new RoutedEventArgs());
            }
            // 按空格键或Tab键切换到自定义设置
            else if ((e.Key == Key.Space || e.Key == Key.Tab) && CustomizeButton != null)
            {
                CustomizeButton.Focus();
            }
        }

        // 防止用户手动关闭窗口
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // 允许用户关闭窗口
            base.OnClosing(e);
        }
    }
}