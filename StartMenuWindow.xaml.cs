using System;
using System.Windows;
using System.Windows.Controls;

namespace JNLOS
{
    public partial class StartMenuWindow : Window
    {
        private UserSystem userSystem;
        private ActivationSystem activationSystem;

        public StartMenuWindow()
        {
            InitializeComponent();
            
            // 获取系统实例
            userSystem = App.UserSystem;
            activationSystem = App.ActivationSystem;
            
            // 设置数据上下文
            DataContext = this;
            
            // 修复图标显示
            try { ImageIconHelper.FixWindowIcons(this); } catch { }
        }

        // 属性绑定
        public string CurrentUser => userSystem?.GetCurrentUsername() ?? Environment.UserName;
        public string SystemVersion => "JNL OS 6.0";
        public string ActivationStatus => activationSystem?.IsActivated == true ? "已激活" : "未激活";

        private void OpenBrowserButton_Click(object sender, RoutedEventArgs e)
        {
            var browser = new BrowserWindow();
            browser.Show();
            Close();
        }

        private void OpenFilesButton_Click(object sender, RoutedEventArgs e)
        {
            var explorer = new ExplorerWindow();
            explorer.Show();
            Close();
        }

        private void OpenEditorButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("文本编辑器功能正在开发中", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenCalculatorButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("计算器功能正在开发中", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenClockButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("时钟功能正在开发中", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenTaskManagerButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("任务管理器功能正在开发中", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            var settings = new SettingsWindow();
            settings.Show();
            Close();
        }

        private void ShutdownButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("确定要关机吗？", "关机确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("确定要重启系统吗？", "重启确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                // 重启逻辑（这里简化处理）
                Application.Current.Shutdown();
                System.Diagnostics.Process.Start(Application.ResourceAssembly.Location);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}