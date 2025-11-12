using System;
using System.Windows;

namespace JNLOS
{
    public partial class App : Application
    {
        public static UserSystem UserSystem { get; private set; } = null!;
        public static ActivationSystem ActivationSystem { get; private set; } = null!;
        public static FileManager FileManager { get; private set; } = null!;

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // 初始化系统组件
            UserSystem = new UserSystem();
            ActivationSystem = new ActivationSystem();
            FileManager = new FileManager();

            // 显示欢迎窗口
            var welcomeWindow = new WelcomeWindow(UserSystem, ActivationSystem);
            welcomeWindow.Show();
        }
    }
}