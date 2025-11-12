using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32; // WPF原生命名空间

namespace JNLOS
{
    public partial class SettingsWindow : Window
    {
        private UserSystem userSystem = null!;
        private ActivationSystem activationSystem = null!;
        private FileManager fileManager = null!;

        public SettingsWindow(UserSystem userSystem, ActivationSystem activationSystem)
        {
            InitializeComponent();
            this.userSystem = userSystem;
            this.activationSystem = activationSystem;
            this.fileManager = new FileManager();

            // 如果配置中有保存位置则使用
            var cfgSave = ConfigManager.GetSaveLocation();
            if (!string.IsNullOrEmpty(cfgSave))
            {
                this.fileManager.SaveLocation = cfgSave;
            }

            // 初始化界面数据
            InitializeData();
        }

        private void InitializeData()
        {
            // 账户设置
            UsernameText.Text = userSystem.Username;

            // 激活设置
            ActivationStatusText.Text = activationSystem.IsActivated ? "已激活" : "未激活";
            ActivationStatusText.Foreground = activationSystem.IsActivated ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Red;
            LicenseTypeText.Text = activationSystem.LicenseType.ToString();
            ActivationDateText.Text = activationSystem.ActivationDate > DateTime.MinValue ? activationSystem.ActivationDate.ToString("yyyy-MM-dd HH:mm:ss") : "未激活";
            ActivationKeyTextBox.Text = activationSystem.ActivationKey ?? string.Empty;

            // 存储设置
            SaveLocationTextBox.Text = fileManager.SaveLocation ?? string.Empty;
        }

        private void ChangePasswordButton_Click(object? sender, RoutedEventArgs e)
        {
            string currentPassword = CurrentPasswordBox.Password;
            string newPassword = NewPasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            // 如果用户有密码，验证当前密码
            if (userSystem.HasPassword && !userSystem.VerifyPassword(currentPassword))
            {
                PasswordMessage.Text = "当前密码不正确";
                PasswordMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            // 验证新密码
            if (newPassword != confirmPassword)
            {
                PasswordMessage.Text = "新密码和确认密码不匹配";
                PasswordMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            // 更改密码
            if (userSystem.ChangePassword(currentPassword, newPassword))
            {
                PasswordMessage.Text = "密码修改成功";
                PasswordMessage.Foreground = System.Windows.Media.Brushes.Green;
                // 清空密码框
                CurrentPasswordBox.Clear();
                NewPasswordBox.Clear();
                ConfirmPasswordBox.Clear();
            }
            else
            {
                PasswordMessage.Text = "密码修改失败";
                PasswordMessage.Foreground = System.Windows.Media.Brushes.Red;
            }
        }

        private void ActivateButton_Click(object? sender, RoutedEventArgs e)
        {
            string? key = ActivationKeyTextBox?.Text?.Trim();
            if (activationSystem == null)
            {
                ActivationMessage.Text = "激活系统不可用";
                ActivationMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (string.IsNullOrEmpty(key))
            {
                ActivationMessage.Text = "请输入激活密钥";
                ActivationMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            key = key.ToUpperInvariant();
            if (activationSystem.Activate(key))
            {
                ActivationMessage.Text = "激活成功";
                ActivationMessage.Foreground = System.Windows.Media.Brushes.Green;
                // 更新界面
                InitializeData();
            }
            else
            {
                ActivationMessage.Text = "激活失败，请检查密钥是否正确";
                ActivationMessage.Foreground = System.Windows.Media.Brushes.Red;
            }
        }

        private void DeactivateButton_Click(object? sender, RoutedEventArgs e)
        {
            if (System.Windows.MessageBox.Show("确定要停用当前激活吗？", "确认停用", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                activationSystem.Deactivate();
                ActivationMessage.Text = "已停用激活";
                ActivationMessage.Foreground = System.Windows.Media.Brushes.Green;
                // 更新界面
                InitializeData();
            }
        }

        private void BrowseButton_Click(object? sender, RoutedEventArgs e)
        {
            // 使用WPF原生方式选择文件夹
            // 注意：WPF没有内置的FolderBrowserDialog，这里使用OpenFileDialog作为替代
            // 限制选择文件夹
            var dialog = new OpenFileDialog
            {
                CheckFileExists = false,
                FileName = "选择文件夹",
                ValidateNames = false,
                InitialDirectory = SaveLocationTextBox.Text
            };

            if (dialog.ShowDialog() == true)
            {
                // 提取文件夹路径
                string? selectedPath = System.IO.Path.GetDirectoryName(dialog.FileName);
                if (!string.IsNullOrEmpty(selectedPath))
                {
                    SaveLocationTextBox.Text = selectedPath;
                }
            }
        }

        private void ChangeLocationButton_Click(object? sender, RoutedEventArgs e)
        {
            string newLocation = SaveLocationTextBox.Text.Trim();
            if (string.IsNullOrEmpty(newLocation))
            {
                StorageMessage.Text = "请选择有效的保存位置";
                StorageMessage.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            try
            {
                // 验证路径是否有效
                if (!System.IO.Directory.Exists(newLocation))
                {
                    System.IO.Directory.CreateDirectory(newLocation);
                }
                
                fileManager.SaveLocation = newLocation;
                // 持久化到配置
                ConfigManager.SetSaveLocation(newLocation);
                StorageMessage.Text = "保存位置更改成功";
                StorageMessage.Foreground = System.Windows.Media.Brushes.Green;
            }
            catch (Exception ex)
            {
                StorageMessage.Text = "保存位置更改失败: " + ex.Message;
                StorageMessage.Foreground = System.Windows.Media.Brushes.Red;
            }
        }

        private void ApplyThemeButton_Click(object? sender, RoutedEventArgs e)
        {
            string theme = "Light";
            if (DarkThemeRadio.IsChecked == true)
                theme = "Dark";
            else if (SystemThemeRadio.IsChecked == true)
                theme = "System";

            // 这里可以实现主题切换逻辑
            ThemeMessage.Text = $"{theme}主题已应用";
            ThemeMessage.Foreground = System.Windows.Media.Brushes.Green;
        }

        // 处理ESC键最小化窗口
        protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Key == System.Windows.Input.Key.Escape && WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
            }
        }
    }
}