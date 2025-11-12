using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Web.WebView2.Wpf;
using Microsoft.Web.WebView2.Core;

namespace JNLOS
{
    public partial class BrowserWindow : Window
    {
        private List<TabItem> tabs = new List<TabItem>();
        private TabItem activeTab = null!;

        public BrowserWindow()
        {
            InitializeComponent();
            CreateNewTab("about:blank");
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // 窗口加载完成后的初始化
        }

        private void CreateNewTab(string url)
        {
            // 创建标签项
            TabItem tab = new TabItem();
            tab.Height = 35;
            tab.Margin = new Thickness(2, 2, 0, 0);
            tab.Header = CreateTabHeader("新标签页");
            
            // 创建WebView容器
            Grid webViewContainer = new Grid();
            webViewContainer.Tag = tab;
            
            // 创建WebView2控件
            WebView2 webView = new WebView2
            {
                Name = "WebView",
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch
            };
            
            // 配置WebView2事件
            webView.CoreWebView2InitializationCompleted += WebView_CoreWebView2InitializationCompleted;
            webView.NavigationStarting += WebView_NavigationStarting;
            webView.NavigationCompleted += WebView_NavigationCompleted;
            
            // 添加到容器
            webViewContainer.Children.Add(webView);
            
            tab.Content = webViewContainer;
            tabs.Add(tab);
            
            // 添加到标签面板
            Button tabButton = new Button
            {
                Content = "新标签页",
                Height = 30,
                MinWidth = 100,
                Margin = new Thickness(2),
                Background = new SolidColorBrush(Color.FromArgb(255, 240, 240, 240)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(255, 224, 224, 224)),
                BorderThickness = new Thickness(1),
                Tag = tab
            };
            tabButton.Click += (s, args) => ActivateTab(tab);
            TabPanel.Children.Add(tabButton);
            
            // 存储webView引用
            webView.Tag = new Tuple<TabItem, Button>(tab, tabButton);
            
            // 初始化WebView2
            InitializeWebView(webView);
            
            // 激活新标签
            ActivateTab(tab);
            
            // 更新地址栏
            if (!string.IsNullOrEmpty(url) && url != "about:blank")
            {
                AddressBar.Text = url;
                // 导航将在WebView初始化完成后进行
            }
        }

        private StackPanel CreateTabHeader(string title)
        {
            StackPanel header = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Height = 30
            };
            
            TextBlock titleBlock = new TextBlock
            {
                Text = title,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(5, 0, 5, 0),
                MaxWidth = 150
            };
            
            Button closeButton = new Button
            {
                Content = "×",
                Width = 20,
                Height = 20,
                Margin = new Thickness(0, 0, 5, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Background = Brushes.Transparent,
                BorderBrush = Brushes.Transparent
            };
            closeButton.Click += (s, args) => CloseTab((TabItem)((Button)s).Tag);
            
            header.Children.Add(titleBlock);
            header.Children.Add(closeButton);
            
            return header;
        }

        private void ActivateTab(TabItem tab)
        {
            // 清除之前激活的标签样式
            if (activeTab != null)
            {
                // 重置之前激活标签的按钮样式
                foreach (UIElement element in TabPanel.Children)
                {
                    if (element is Button button && button.Tag == activeTab)
                    {
                        button.Background = new SolidColorBrush(Color.FromArgb(255, 240, 240, 240));
                        break;
                    }
                }
            }
            
            // 设置新激活的标签
            activeTab = tab;
            
            // 更新当前激活标签的按钮样式
            foreach (UIElement element in TabPanel.Children)
            {
                if (element is Button button && button.Tag == activeTab)
                {
                    button.Background = new SolidColorBrush(Color.FromArgb(255, 220, 220, 220));
                    break;
                }
            }
            
            // 更新内容显示
            ContentGrid.Children.Clear();
            if (tab.Content is Grid webViewContainer)
            {
                ContentGrid.Children.Add(webViewContainer);
                
                // 完全安全的地址栏更新逻辑
                try
                {
                    WebView2? webView = FindWebViewInContainer(webViewContainer);
                    if (webView != null && webView.CoreWebView2 != null && webView.CoreWebView2.Source != null)
                    {
                        // 确保Source转换为字符串不会返回null
                        AddressBar.Text = Convert.ToString(webView.CoreWebView2.Source) ?? string.Empty;
                    }
                    else
                    {
                        AddressBar.Text = string.Empty;
                    }
                }
                catch
                {
                    AddressBar.Text = string.Empty;
                }
            }
        }
        
        private WebView2? FindWebViewInContainer(Grid container)
        {
            foreach (UIElement element in container.Children)
            {
                if (element is WebView2 webView)
                {
                    return webView;
                }
            }
            return null;
        }
        
        private void InitializeWebView(WebView2 webView)
        {
            try
            {
                // 确保CoreWebView2初始化
                webView.EnsureCoreWebView2Async();
            }
            catch (Exception ex)
            {
                StatusText.Text = "WebView初始化失败: " + ex.Message;
            }
        }
        
        private void WebView_CoreWebView2InitializationCompleted(object? sender, CoreWebView2InitializationCompletedEventArgs e)
        {
            if (sender is WebView2 webView && e.IsSuccess)
            {
                // 设置默认首页
                webView.CoreWebView2.Navigate("about:blank");
                
                // 如果有等待导航的URL
                if (activeTab != null && webView.Tag is Tuple<TabItem, Button> tabInfo && tabInfo.Item1 == activeTab)
                {
                    if (!string.IsNullOrEmpty(AddressBar.Text) && AddressBar.Text != "about:blank")
                    {
                        NavigateToUrl(AddressBar.Text);
                    }
                }
            }
            else
            {
                StatusText.Text = "WebView初始化失败";
            }
        }
        
        private void WebView_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
        {
            if (sender is WebView2 webView && webView.Tag is Tuple<TabItem, Button> tabInfo && tabInfo.Item1 == activeTab)
            {
                StatusText.Text = "正在加载: " + e.Uri;
                AddressBar.Text = e.Uri;
            }
        }
        
        private void WebView_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (sender is WebView2 webView)
            {
                if (webView.Tag is Tuple<TabItem, Button> tabInfo)
                {
                    if (tabInfo.Item1 == activeTab)
                    {
                        StatusText.Text = e.IsSuccess ? "已加载" : "加载失败";
                    }
                }
            }
        }
        


        private void CloseTab(TabItem tab)
        {
            if (tabs.Count <= 1)
            {
                // 保留至少一个标签页
                return;
            }
            
            tabs.Remove(tab);
            
            // 移除标签按钮
            foreach (UIElement element in TabPanel.Children)
            {
                if (element is Button button && button.Tag == tab)
                {
                    TabPanel.Children.Remove(button);
                    break;
                }
            }
            
            // 激活下一个标签
            if (tab == activeTab && tabs.Count > 0)
            {
                ActivateTab(tabs[0]);
            }
        }

        private void NavigateToUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
                return;
            
            // 确保URL格式正确
            if (!url.StartsWith("http://") && !url.StartsWith("https://") && url != "about:blank")
            {
                url = "http://" + url;
            }
            
            // 获取当前激活标签的WebView
            if (activeTab.Content is Grid webViewContainer)
            {
                WebView2? webView = FindWebViewInContainer(webViewContainer);
                if (webView != null && webView.CoreWebView2 != null)
                {
                    webView.CoreWebView2.Navigate(url);
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (activeTab.Content is Grid webViewContainer)
            {
                WebView2? webView = FindWebViewInContainer(webViewContainer);
                if (webView != null && webView.CoreWebView2 != null && webView.CanGoBack)
                {
                    webView.GoBack();
                }
            }
        }

        private void ForwardButton_Click(object sender, RoutedEventArgs e)
        {
            if (activeTab.Content is Grid webViewContainer)
            {
                WebView2? webView = FindWebViewInContainer(webViewContainer);
                if (webView != null && webView.CoreWebView2 != null && webView.CanGoForward)
                {
                    webView.GoForward();
                }
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            if (activeTab.Content is Grid webViewContainer)
            {
                WebView2? webView = FindWebViewInContainer(webViewContainer);
                if (webView != null && webView.CoreWebView2 != null)
                {
                    webView.Reload();
                }
            }
        }

        private void AddressBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                NavigateToUrl(AddressBar.Text);
            }
        }

        private void GoButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToUrl(AddressBar.Text);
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
        
        // 处理文件拖放事件
        private void Window_DragOver(object sender, DragEventArgs e)
        {
            // 检查拖放的数据是否包含文件
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }
        
        private void Window_Drop(object? sender, DragEventArgs e)
        {
            // 检查拖放的数据是否包含文件
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // 获取拖放的文件路径数组
                if (e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
                {
                    // 处理第一个文件
                    string filePath = files[0];
                    
                    // 检查文件类型
                    string extension = System.IO.Path.GetExtension(filePath).ToLower();
                    
                    // 对于HTML文件或其他可在浏览器中打开的文件，直接导航
                    if (activeTab.Content is Grid webViewContainer)
                    {
                        WebView2? webView = FindWebViewInContainer(webViewContainer);
                        if (webView != null && webView.CoreWebView2 != null)
                        {
                            // 使用file://协议打开本地文件
                            webView.CoreWebView2.Navigate("file://" + filePath);
                            StatusText.Text = "已打开本地文件: " + filePath;
                        }
                    }
                }
            }
        }
    }
}