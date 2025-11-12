using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;

namespace JNLOS
{
    public partial class TextEditorWindow : Window
    {
        private string currentFilePath = string.Empty;
        private string currentLanguage = "纯文本";
        private bool darkThemeEnabled = false;
        private bool showLineNumbers = false;
        private bool wordWrapEnabled = false;

        public TextEditorWindow(string filePath = "")
        {
            InitializeComponent();
            currentFilePath = filePath ?? string.Empty;
            currentLanguage = "纯文本";
            darkThemeEnabled = false;
            showLineNumbers = false;
            wordWrapEnabled = false;

            SetupEventHandlers();
            UpdateLineNumbers();
            
            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
            {
                LoadFile(filePath);
            }
        }

        private void SetupEventHandlers()
        {
            CodeEditor.TextChanged += CodeEditor_TextChanged;
            CodeEditor.SelectionChanged += CodeEditor_SelectionChanged;
            LanguageComboBox.SelectionChanged += LanguageComboBox_SelectionChanged;
        }

        private void LoadFile(string filePath)
        {
            try
            {
                CodeEditor.Text = File.ReadAllText(filePath);
                currentFilePath = filePath;
                Title = $"文本编辑器 - {Path.GetFileName(filePath)} - JNL OS";
                
                // 根据文件扩展名设置语言
                string extension = Path.GetExtension(filePath).ToLower();
                SetLanguageByExtension(extension);
                
                UpdateLineNumbers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"无法加载文件: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SetLanguageByExtension(string extension)
        {
            switch (extension)
            {
                case ".cs":
                    currentLanguage = "C#";
                    break;
                case ".html":
                case ".htm":
                    currentLanguage = "HTML";
                    break;
                case ".css":
                    currentLanguage = "CSS";
                    break;
                case ".js":
                    currentLanguage = "JavaScript";
                    break;
                case ".json":
                    currentLanguage = "JSON";
                    break;
                case ".xml":
                    currentLanguage = "XML";
                    break;
                default:
                    currentLanguage = "纯文本";
                    break;
            }
            
            // 更新语言下拉框
            foreach (ComboBoxItem item in LanguageComboBox.Items)
            {
                if (item.Content.ToString() == currentLanguage)
                {
                    LanguageComboBox.SelectedItem = item;
                    break;
                }
            }
            
            FileTypeText.Text = currentLanguage;
        }

        private void UpdateLineNumbers()
        {
            if (!showLineNumbers)
            {
                LineNumbers.Text = "";
                return;
            }
            
            string[] lines = CodeEditor.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
            string lineNumbersText = "";
            
            for (int i = 1; i <= lines.Length; i++)
            {
                lineNumbersText += i + Environment.NewLine;
            }
            
            LineNumbers.Text = lineNumbersText.TrimEnd();
        }

        private void UpdateStatusBar()
        {            
            int lineIndex = CodeEditor.GetLineIndexFromCharacterIndex(CodeEditor.CaretIndex);
            int columnIndex = CodeEditor.CaretIndex - CodeEditor.GetCharacterIndexFromLineIndex(lineIndex);
            StatusText.Text = $"行: {lineIndex + 1}, 列: {columnIndex + 1}";
        }

        private void ApplySyntaxHighlighting()
        {            
            // 注意：这里只是一个简化的模拟实现
            // 实际的语法高亮需要更复杂的实现或使用第三方库
            
            // 模拟高亮效果
            switch (currentLanguage)
            {
                case "C#":
                    // 这里可以添加C#语法高亮逻辑
                    break;
                case "HTML":
                    // 这里可以添加HTML语法高亮逻辑
                    break;
                // 其他语言类似
            }
        }

        private void ToggleDarkTheme(bool enable)
        {            
            darkThemeEnabled = enable;
            
            if (darkThemeEnabled)
            {
                // 应用深色主题
                CodeEditor.Background = new SolidColorBrush(Color.FromArgb(255, 30, 30, 30));
                CodeEditor.Foreground = new SolidColorBrush(Color.FromArgb(255, 220, 220, 220));
                LineNumbers.Background = new SolidColorBrush(Color.FromArgb(255, 40, 40, 40));
                LineNumbers.Foreground = new SolidColorBrush(Color.FromArgb(255, 150, 150, 150));
                Background = new SolidColorBrush(Color.FromArgb(255, 50, 50, 50));
            }
            else
            {
                // 应用浅色主题
                CodeEditor.Background = Brushes.White;
                CodeEditor.Foreground = Brushes.Black;
                LineNumbers.Background = new SolidColorBrush(Color.FromArgb(255, 240, 240, 240));
                LineNumbers.Foreground = new SolidColorBrush(Color.FromArgb(255, 102, 102, 102));
                Background = Brushes.White;
            }
        }

        private void ToggleWordWrap(bool enable)
        {            
            wordWrapEnabled = enable;
            CodeEditor.TextWrapping = wordWrapEnabled ? TextWrapping.Wrap : TextWrapping.NoWrap;
        }

        private bool SaveFile()
        {            
            if (string.IsNullOrEmpty(currentFilePath))
            {
                return SaveFileAs();
            }
            
            try
            {
                File.WriteAllText(currentFilePath, CodeEditor.Text);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存文件失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private bool SaveFileAs()
        {            
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "所有文件|*.*|文本文件|*.txt|C#文件|*.cs|HTML文件|*.html|CSS文件|*.css|JavaScript文件|*.js|JSON文件|*.json|XML文件|*.xml",
                Title = "保存文件"
            };
            
            if (saveDialog.ShowDialog() == true)
            {
                currentFilePath = saveDialog.FileName;
                Title = $"文本编辑器 - {Path.GetFileName(currentFilePath)} - JNL OS";
                return SaveFile();
            }
            
            return false;
        }

        // 事件处理程序
        private void NewFileMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            // 询问是否保存当前文件
            if (!string.IsNullOrEmpty(CodeEditor.Text))
            {
                var result = MessageBox.Show("是否保存当前文件?", "确认", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                if (result == MessageBoxResult.Cancel)
                    return;
                if (result == MessageBoxResult.Yes && !SaveFile())
                    return;
            }
            
            // 新建文件
            CodeEditor.Text = "";
            currentFilePath = string.Empty;
            Title = "文本编辑器 - 未命名 - JNL OS";
            currentLanguage = "纯文本";
            SetLanguageByExtension("");
            UpdateLineNumbers();
        }

        private void OpenFileMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "所有文件|*.*|文本文件|*.txt|C#文件|*.cs|HTML文件|*.html|CSS文件|*.css|JavaScript文件|*.js|JSON文件|*.json|XML文件|*.xml",
                Title = "打开文件"
            };
            
            if (openDialog.ShowDialog() == true)
            {
                LoadFile(openDialog.FileName);
            }
        }

        private void SaveFileMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            SaveFile();
        }

        private void SaveAsFileMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            SaveFileAs();
        }

        private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            Close();
        }

        private void UndoMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            if (CodeEditor.CanUndo)
                CodeEditor.Undo();
        }

        private void RedoMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            if (CodeEditor.CanRedo)
                CodeEditor.Redo();
        }

        private void CutMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            CodeEditor.Cut();
        }

        private void CopyMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            CodeEditor.Copy();
        }

        private void PasteMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            CodeEditor.Paste();
        }

        private void DeleteMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            if (CodeEditor.SelectionLength > 0)
                CodeEditor.SelectedText = "";
        }

        private void FindText(string? searchText)
        {
            // 实现查找功能
            if (!string.IsNullOrEmpty(searchText) && CodeEditor != null)
            {
                int index = CodeEditor.Text.IndexOf(searchText, CodeEditor.CaretIndex, StringComparison.OrdinalIgnoreCase);
                if (index >= 0)
                {
                    CodeEditor.SelectionStart = index;
                    CodeEditor.SelectionLength = searchText.Length;
                    CodeEditor.Focus();
                }
                else
                {
                    // 如果在光标位置之后未找到，从头开始查找
                    index = CodeEditor.Text.IndexOf(searchText, 0, StringComparison.OrdinalIgnoreCase);
                    if (index >= 0)
                    {
                        CodeEditor.SelectionStart = index;
                        CodeEditor.SelectionLength = searchText.Length;
                        CodeEditor.Focus();
                    }
                    else
                    {
                        MessageBox.Show("未找到指定文本", "查找结果", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
        }

        private void ReplaceText(string? searchText, string? replaceText)
        {
            // 实现替换功能
            if (!string.IsNullOrEmpty(searchText) && CodeEditor != null)
            {
                FindText(searchText);
                // 检查是否找到了文本
                if (CodeEditor.SelectionLength > 0 && CodeEditor.SelectedText == searchText)
                {
                    CodeEditor.SelectedText = replaceText ?? string.Empty;
                }
            }
        }

        private void FindMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            // 创建自定义查找对话框
            var findDialog = new Window
            {
                Title = "查找",
                Width = 300,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                WindowStyle = WindowStyle.ToolWindow
            };
            
            // 简单的查找对话框布局
            var stackPanel = new StackPanel { Margin = new Thickness(10) };
            stackPanel.Children.Add(new Label { Content = "查找内容:" });
            var textBox = new TextBox { Margin = new Thickness(0, 5, 0, 10) };
            stackPanel.Children.Add(textBox);
            
            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var okButton = new Button { Content = "确定", Width = 75, Margin = new Thickness(0, 0, 5, 0) };
            var cancelButton = new Button { Content = "取消", Width = 75 };
            
            okButton.Click += (s, args) => findDialog.DialogResult = true;
            cancelButton.Click += (s, args) => findDialog.DialogResult = false;
            
            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            stackPanel.Children.Add(buttonPanel);
            
            findDialog.Content = stackPanel;
            findDialog.ShowDialog();
            
            FindText(textBox.Text);
        }

        private void ReplaceMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            // 创建自定义替换对话框
            var replaceDialog = new Window
            {
                Title = "替换",
                Width = 300,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                WindowStyle = WindowStyle.ToolWindow
            };
            
            // 简单的替换对话框布局
            var stackPanel = new StackPanel { Margin = new Thickness(10) };
            stackPanel.Children.Add(new Label { Content = "查找内容:" });
            var findTextBox = new TextBox { Margin = new Thickness(0, 5, 0, 10) };
            stackPanel.Children.Add(findTextBox);
            
            stackPanel.Children.Add(new Label { Content = "替换为:" });
            var replaceTextBox = new TextBox { Margin = new Thickness(0, 5, 0, 10) };
            stackPanel.Children.Add(replaceTextBox);
            
            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var okButton = new Button { Content = "确定", Width = 75, Margin = new Thickness(0, 0, 5, 0) };
            var cancelButton = new Button { Content = "取消", Width = 75 };
            
            okButton.Click += (s, args) => replaceDialog.DialogResult = true;
            cancelButton.Click += (s, args) => replaceDialog.DialogResult = false;
            
            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            stackPanel.Children.Add(buttonPanel);
            
            replaceDialog.Content = stackPanel;
            replaceDialog.ShowDialog();
            
            ReplaceText(findTextBox.Text, replaceTextBox.Text);
        }

        private void LineNumbersMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            if (sender is MenuItem menuItem)
            {
                showLineNumbers = menuItem.IsChecked;
                LineNumbers.Visibility = showLineNumbers ? Visibility.Visible : Visibility.Collapsed;
                UpdateLineNumbers();
            }
        }

        private void WordWrapMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            if (sender is MenuItem menuItem)
            {
                ToggleWordWrap(menuItem.IsChecked);
            }
        }

        private void ThemeMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            // 主题菜单点击处理
        }

        private void LightThemeMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            ToggleDarkTheme(false);
        }

        private void DarkThemeMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            ToggleDarkTheme(true);
        }

        private void IndentMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            // 实现缩进功能
            if (CodeEditor.SelectionLength > 0)
            {
                string[] selectedLines = CodeEditor.SelectedText.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
                for (int i = 0; i < selectedLines.Length; i++)
                {
                    selectedLines[i] = "    " + selectedLines[i];
                }
                CodeEditor.SelectedText = string.Join(Environment.NewLine, selectedLines);
            }
        }

        private void OutdentMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            // 实现取消缩进功能
            if (CodeEditor.SelectionLength > 0)
            {
                string[] selectedLines = CodeEditor.SelectedText.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
                for (int i = 0; i < selectedLines.Length; i++)
                {
                    if (selectedLines[i].StartsWith("    "))
                    {
                        selectedLines[i] = selectedLines[i].Substring(4);
                    }
                }
                CodeEditor.SelectedText = string.Join(Environment.NewLine, selectedLines);
            }
        }

        private void AboutMenuItem_Click(object sender, RoutedEventArgs e)
        {            
            MessageBox.Show("JNL OS 文本编辑器\n版本 1.0\n支持多种编程语言的代码高亮和编辑功能", "关于", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CodeEditor_TextChanged(object? sender, TextChangedEventArgs e)
        {
            UpdateLineNumbers();
            ApplySyntaxHighlighting();
        }

        private void CodeEditor_SelectionChanged(object? sender, RoutedEventArgs e)
        {
            UpdateStatusBar();
        }

        private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {            
            if (LanguageComboBox.SelectedItem is ComboBoxItem item)
            {
                currentLanguage = item.Content?.ToString() ?? string.Empty;
                FileTypeText.Text = currentLanguage;
                ApplySyntaxHighlighting();
            }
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

        // 窗口关闭前保存确认
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {            
            // 询问是否保存未保存的更改
            if (CodeEditor != null && !string.IsNullOrEmpty(CodeEditor.Text) && (string.IsNullOrEmpty(currentFilePath) || (File.Exists(currentFilePath) && CodeEditor.Text != File.ReadAllText(currentFilePath))))
            {
                var result = MessageBox.Show("是否保存当前文件的更改?", "确认", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
                if (result == MessageBoxResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
                if (result == MessageBoxResult.Yes && !SaveFile())
                {
                    e.Cancel = true;
                    return;
                }
            }
            base.OnClosing(e);
        }
    }
}