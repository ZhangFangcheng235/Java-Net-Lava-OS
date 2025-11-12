using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace JNLOS
{
    /// <summary>
    /// 开机动画窗口
    /// </summary>
    public partial class SplashScreenWindow : Window
    {
        private DispatcherTimer timer = null!;
        private double progress = 0;
        private int remainingSeconds = 10;
        
    // 直接使用XAML中定义的UI元素
        // 这些元素将由InitializeComponent()自动初始化

        /// <summary>
        /// 动画完成事件
        /// </summary>
        public Action? OnAnimationComplete { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="onComplete">动画完成后的回调函数</param>
        public SplashScreenWindow(Action? onComplete = null)
        {
            SafeInitializeComponent();
            OnAnimationComplete = onComplete;
            InitializeTimer();
            // 确保窗口在屏幕中央并置顶以防被其他窗口遮挡
            try
            {
                this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                this.Topmost = true;
                this.Activate();
                this.WindowState = WindowState.Normal;
            }
            catch { }
        }

        private void SafeInitializeComponent()
        {
            var mi = this.GetType().GetMethod("InitializeComponent", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            if (mi != null)
            {
                mi.Invoke(this, null);
                return;
            }
            try
            {
                Uri resourceLocater = new Uri("/JNLOS;component/SplashScreenWindow.xaml", UriKind.Relative);
                Application.LoadComponent(this, resourceLocater);
            }
            catch
            {
                // ignore - if even this fails, the caller will handle via FindName checks
            }
        }


        private void InitializeTimer()
        {
            // 确保开机动画显示10秒
            // 创建定时器，每100毫秒更新一次进度
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(100);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            // 更新进度
            progress += 1.0; // 总共100次tick，每次1%进度
            if (FindName("ProgressBar") is System.Windows.Controls.ProgressBar progressBar)
            {
                progressBar.Value = progress;
            }
            
            // 计算剩余秒数
            int currentSeconds = (int)(10 - (progress / 10));
            if (currentSeconds != remainingSeconds)
            {
                remainingSeconds = currentSeconds;
                UpdateLoadingText();
            }

            // 动画完成
            if (progress >= 100)
            {
                timer.Stop();
                CompleteSplash();
            }
        }

        private void UpdateLoadingText()
        {
            // 随机显示不同的加载信息，增加用户体验
            string[] loadingMessages = {
                "正在加载系统...",
                "初始化用户界面...",
                "配置系统设置...",
                "准备桌面环境...",
                "加载系统服务...",
                "优化性能..."
            };
            
            Random rand = new Random();
            int index = rand.Next(loadingMessages.Length);
            // 假设LoadingText为XAML中定义的TextBlock控件，需确保其在XAML中已正确定义
            // 若当前代码报错，可能是缺少对该控件的引用，以下代码仅做示例，实际需确保XAML中有对应元素
            if (FindName("LoadingText") is TextBlock textBlock)
            {
                textBlock.Text = $"{loadingMessages[index]} ({remainingSeconds}秒)";
            }
        }

        private void CompleteSplash()
        {
            // 关闭窗口
            // 在触发完成回调前记录日志并先调用回调，让宿主能在关闭前处理展示逻辑
            try { WriteLog("SplashScreen: CompleteSplash invoking OnAnimationComplete"); } catch { }
            try
            {
                // 保证在UI线程调用回调
                if (Application.Current != null)
                {
                    Application.Current.Dispatcher.Invoke(() => { OnAnimationComplete?.Invoke(); });
                }
                else
                {
                    OnAnimationComplete?.Invoke();
                }
            }
            catch (Exception ex)
            {
                try { WriteLog("SplashScreen: OnAnimationComplete threw: " + ex); } catch { }
            }

            // 关闭窗口
            try { this.Topmost = false; } catch { }
            try { this.Close(); } catch { }
        }

        private void WriteLog(string message)
        {
            try
            {
                string appFolder = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "JNLOS");
                System.IO.Directory.CreateDirectory(appFolder);
                string logFile = System.IO.Path.Combine(appFolder, "jnlos.log");
                string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}" + Environment.NewLine;
                System.IO.File.AppendAllText(logFile, line);
            }
            catch { }
        }

        // 防止用户手动关闭窗口
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // 只有在动画完成时才允许关闭
            if (progress < 100)
            {
                e.Cancel = true;
            }
            base.OnClosing(e);
        }
    }
}