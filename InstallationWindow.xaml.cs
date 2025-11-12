using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Text.RegularExpressions; // 添加此行

namespace JNLOS
{
    public partial class InstallationWindow : Window
    {
        private UserSystem userSystem = null!;
        private ActivationSystem activationSystem = null!;
        private int currentStep = 1;
    private string selectedVersion = "6.1";

        // 控件缓存（通过 FindName 获取）
        private TextBox hycFilePathTextBox = null!;
        private TextBox osInstallationPathTextBox = null!;
        private Button nextButton = null!;
        private Button backButton = null!;
        private Button finishButton = null!;
        private Button browseHycFileButton = null!;
        private Button browseOsPathButton = null!;
    private RadioButton version60Radio = null!;
    private RadioButton version60BasicRadio = null!;
    private RadioButton version60ProRadio = null!;
    private RadioButton version60ProSRadio = null!;
    private RadioButton version60ProvRadio = null!;
    private RadioButton version61Radio = null!;
    private RadioButton version61BasicRadio = null!;
    private RadioButton version61ProRadio = null!;
    private RadioButton version61ProSRadio = null!;
    private RadioButton version61ProvRadio = null!;
    private TextBox activationKeyTextBox = null!;
    private TextBox activationKeySecondaryTextBox = null!;
        private TextBlock activationErrorMessage = null!;
        private TextBlock activationKeyFormatText = null!;
        private TextBlock activationTitle = null!;
        private ComboBox regionComboBox = null!;
        private RadioButton classicCursorRadio = null!;
        private RadioButton colorfulCursorRadio = null!;
        private RadioButton defaultCursorRadio = null!;
        private Grid languageSelectionPage = null!;
        private Grid versionSelectionPage = null!;
        private Grid networkSettingsPage = null!;
        private Grid installationLocationPage = null!;
        private Grid regionSettingsPage = null!;
        private Grid cursorSelectionPage = null!;
        private Grid activationPage = null!;

        public InstallationWindow(UserSystem userSystem, ActivationSystem activationSystem)
        {
            SafeInitializeComponent();
            this.userSystem = userSystem;
            this.activationSystem = activationSystem;
            ResolveNamedControls();

            // 优先使用上次配置的 hyc 路径或保存位置；如果没有配置则默认保持为空，强制用户选择
            string? cfgHyc = ConfigManager.GetHycPath();
            string? cfgSave = ConfigManager.GetSaveLocation();
            if (hycFilePathTextBox != null) hycFilePathTextBox.Text = !string.IsNullOrEmpty(cfgHyc) ? cfgHyc : (cfgSave ?? string.Empty);
            if (osInstallationPathTextBox != null) osInstallationPathTextBox.Text = !string.IsNullOrEmpty(cfgSave) ? cfgSave : (cfgHyc ?? string.Empty);

            if (nextButton != null) nextButton.Click += NextButton_Click;
            if (backButton != null) backButton.Click += BackButton_Click;
            if (finishButton != null) finishButton.Click += FinishButton_Click;
            if (browseHycFileButton != null) browseHycFileButton.Click += BrowseHycFileButton_Click;
            if (browseOsPathButton != null) browseOsPathButton.Click += BrowseOSPathButton_Click;

            if (version60Radio != null) version60Radio.Checked += (s, e) => UpdateActivationKeyFormatText("6.0");
            if (version60BasicRadio != null) version60BasicRadio.Checked += (s, e) => UpdateActivationKeyFormatText("6.0basic");
            if (version60ProvRadio != null) version60ProvRadio.Checked += (s, e) => UpdateActivationKeyFormatText("6.0prov");
            if (version60ProRadio != null) version60ProRadio.Checked += (s, e) => UpdateActivationKeyFormatText("6.0pro");
            if (version60ProSRadio != null) version60ProSRadio.Checked += (s, e) => UpdateActivationKeyFormatText("6.0proS");
            if (version61Radio != null) version61Radio.Checked += (s, e) => UpdateActivationKeyFormatText("6.1");
            if (version61BasicRadio != null) version61BasicRadio.Checked += (s, e) => UpdateActivationKeyFormatText("6.1basic");
            if (version61ProvRadio != null) version61ProvRadio.Checked += (s, e) => UpdateActivationKeyFormatText("6.1prov");
            if (version61ProRadio != null) version61ProRadio.Checked += (s, e) => UpdateActivationKeyFormatText("6.1pro");
            if (version61ProSRadio != null) version61ProSRadio.Checked += (s, e) => UpdateActivationKeyFormatText("6.1proS");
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
                Uri resourceLocater = new Uri("/JNLOS;component/InstallationWindow.xaml", UriKind.Relative);
                Application.LoadComponent(this, resourceLocater);
            }
            catch
            {
                // ignore
            }
        }

        private void ResolveNamedControls()
        {
            hycFilePathTextBox = this.FindName("HycFilePathTextBox") as TextBox;
            if (hycFilePathTextBox == null)
                throw new InvalidOperationException("HycFilePathTextBox控件未在XAML中找到");
                
            osInstallationPathTextBox = this.FindName("OSInstallationPathTextBox") as TextBox ?? osInstallationPathTextBox;
            nextButton = this.FindName("NextButton") as Button ?? nextButton;
            backButton = this.FindName("BackButton") as Button ?? backButton;
            finishButton = this.FindName("FinishButton") as Button ?? finishButton;
            browseHycFileButton = this.FindName("BrowseHycFileButton") as Button ?? browseHycFileButton;
            browseOsPathButton = this.FindName("BrowseOSPathButton") as Button ?? browseOsPathButton;
            // 兼容旧的控件名和新的控件名（Version60NormalRadio / Version60BaseRadio / Version61NormalRadio 等）
            version60Radio = this.FindName("Version60Radio") as RadioButton
                            ?? this.FindName("Version60NormalRadio") as RadioButton
                            ?? version60Radio;
            version60BasicRadio = this.FindName("Version60BasicRadio") as RadioButton
                                ?? this.FindName("Version60BaseRadio") as RadioButton
                                ?? version60BasicRadio;
            version60ProRadio = this.FindName("Version60ProRadio") as RadioButton
                               ?? this.FindName("Version60ProRadio") as RadioButton
                               ?? this.FindName("Version60ProfessionalRadio") as RadioButton  // 正确的旧名称
                               ?? version60ProRadio;
                               
            version60ProSRadio = this.FindName("Version60ProSRadio") as RadioButton
                                 ?? this.FindName("Version60ProSRadio") as RadioButton
                                 ?? version60ProSRadio;
            version60ProvRadio = this.FindName("Version60ProvRadio") as RadioButton
                                ?? this.FindName("Version60ProvRadio") as RadioButton
                                ?? version60ProvRadio;
            version61Radio = this.FindName("Version61Radio") as RadioButton
                            ?? this.FindName("Version61NormalRadio") as RadioButton
                            ?? version61Radio;
            version61BasicRadio = this.FindName("Version61BasicRadio") as RadioButton
                                 ?? this.FindName("Version61BaseRadio") as RadioButton
                                 ?? version61BasicRadio;
            version61ProRadio = this.FindName("Version61ProRadio") as RadioButton
                               ?? this.FindName("Version61ProRadio") as RadioButton
                               ?? version61ProRadio;
            version61ProSRadio = this.FindName("Version61ProSRadio") as RadioButton
                                  ?? this.FindName("Version61ProSRadio") as RadioButton
                                  ?? version61ProSRadio;
            version61ProvRadio = this.FindName("Version61ProvRadio") as RadioButton
                                ?? this.FindName("Version61ProvRadio") as RadioButton
                                ?? version61ProvRadio;
            activationKeyTextBox = this.FindName("ActivationKeyTextBox") as TextBox ?? activationKeyTextBox;
            activationKeySecondaryTextBox = this.FindName("ActivationKeySecondaryTextBox") as TextBox ?? activationKeySecondaryTextBox;
            activationKeyTextBox = this.FindName("ActivationKeyTextBox") as TextBox ?? activationKeyTextBox;
            activationErrorMessage = this.FindName("ActivationErrorMessage") as TextBlock ?? activationErrorMessage;
            activationKeyFormatText = this.FindName("ActivationKeyFormatText") as TextBlock ?? activationKeyFormatText;
            activationTitle = this.FindName("ActivationTitle") as TextBlock ?? activationTitle;
            regionComboBox = this.FindName("RegionComboBox") as ComboBox ?? regionComboBox;
            classicCursorRadio = this.FindName("ClassicCursorRadio") as RadioButton ?? classicCursorRadio;
            colorfulCursorRadio = this.FindName("ColorfulCursorRadio") as RadioButton ?? colorfulCursorRadio;
            defaultCursorRadio = this.FindName("DefaultCursorRadio") as RadioButton ?? defaultCursorRadio;
            languageSelectionPage = this.FindName("LanguageSelectionPage") as Grid ?? languageSelectionPage;
            versionSelectionPage = this.FindName("VersionSelectionPage") as Grid ?? versionSelectionPage;
            networkSettingsPage = this.FindName("NetworkSettingsPage") as Grid ?? networkSettingsPage;
            installationLocationPage = this.FindName("InstallationLocationPage") as Grid ?? installationLocationPage;
            regionSettingsPage = this.FindName("RegionSettingsPage") as Grid ?? regionSettingsPage;
            cursorSelectionPage = this.FindName("CursorSelectionPage") as Grid ?? cursorSelectionPage;
            activationPage = this.FindName("ActivationPage") as Grid ?? activationPage;
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            switch (currentStep)
            {
                case 1: MoveToStep(2); break;
                case 2: SaveSelectedVersion(); MoveToStep(3); break;
                case 3: MoveToStep(4); break;
                case 4: if (ValidateInstallationPaths()) MoveToStep(5); break;
                case 5: MoveToStep(6); break;
                case 6: MoveToStep(7); UpdateActivationKeyFormatText(selectedVersion); break;
                case 7:
                    string ak = activationKeyTextBox?.Text?.Trim() ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(ak) || ValidateActivation()) MoveToStep(8);
                    break;
                case 8:
                    var userSetupWindow = new UserSetupWindow(userSystem);
                    bool? setupResult = userSetupWindow.ShowDialog();
                    if (setupResult == true)
                    {
                        bool ok = CompleteInstallation();
                        if (ok)
                        {
                            try
                            {
                                string hycDir = hycFilePathTextBox?.Text?.Trim() ?? string.Empty;
                                if (!string.IsNullOrEmpty(hycDir))
                                {
                                    ConfigManager.SetHycPath(hycDir);
                                    ConfigManager.SetSaveLocation(hycDir);
                                }
                            }
                            catch { }
                            this.DialogResult = true;
                            this.Close();
                        }
                    }
                    break;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentStep > 1) MoveToStep(currentStep - 1);
        }

        private void FinishButton_Click(object sender, RoutedEventArgs e)
        {
            SaveCursorSettings();
            bool ok = CompleteInstallation();
            if (!ok) return;
            try
            {
                string hycDir = hycFilePathTextBox?.Text?.Trim() ?? string.Empty;
                if (!string.IsNullOrEmpty(hycDir))
                {
                    ConfigManager.SetHycPath(hycDir);
                    ConfigManager.SetSaveLocation(hycDir);
                }
            }
            catch { }
            DialogResult = true;
            Close();
        }

        private void SaveCursorSettings() { }

        private void MoveToStep(int step)
        {
            currentStep = step;
            if (languageSelectionPage != null) languageSelectionPage.Visibility = Visibility.Collapsed;
            if (versionSelectionPage != null) versionSelectionPage.Visibility = Visibility.Collapsed;
            if (networkSettingsPage != null) networkSettingsPage.Visibility = Visibility.Collapsed;
            if (installationLocationPage != null) installationLocationPage.Visibility = Visibility.Collapsed;
            if (regionSettingsPage != null) regionSettingsPage.Visibility = Visibility.Collapsed;
            if (cursorSelectionPage != null) cursorSelectionPage.Visibility = Visibility.Collapsed;
            if (activationPage != null) activationPage.Visibility = Visibility.Collapsed;

            switch (step)
            {
                case 1:
                    if (languageSelectionPage != null) languageSelectionPage.Visibility = Visibility.Visible;
                    if (backButton != null) backButton.Visibility = Visibility.Collapsed;
                    if (nextButton != null) nextButton.Visibility = Visibility.Visible;
                    if (finishButton != null) finishButton.Visibility = Visibility.Collapsed;
                    break;
                case 2:
                    if (versionSelectionPage != null) versionSelectionPage.Visibility = Visibility.Visible;
                    if (backButton != null) backButton.Visibility = Visibility.Visible;
                    if (nextButton != null) nextButton.Visibility = Visibility.Visible;
                    if (finishButton != null) finishButton.Visibility = Visibility.Collapsed;
                    break;
                case 3:
                    if (networkSettingsPage != null) networkSettingsPage.Visibility = Visibility.Visible;
                    if (backButton != null) backButton.Visibility = Visibility.Visible;
                    if (nextButton != null) nextButton.Visibility = Visibility.Visible;
                    if (finishButton != null) finishButton.Visibility = Visibility.Collapsed;
                    break;
                case 4:
                    if (installationLocationPage != null) installationLocationPage.Visibility = Visibility.Visible;
                    if (backButton != null) backButton.Visibility = Visibility.Visible;
                    if (nextButton != null) nextButton.Visibility = Visibility.Visible;
                    if (finishButton != null) finishButton.Visibility = Visibility.Collapsed;
                    break;
                case 5:
                    if (regionSettingsPage != null) regionSettingsPage.Visibility = Visibility.Visible;
                    if (backButton != null) backButton.Visibility = Visibility.Visible;
                    if (nextButton != null) nextButton.Visibility = Visibility.Visible;
                    if (finishButton != null) finishButton.Visibility = Visibility.Collapsed;
                    break;
                case 6:
                    if (cursorSelectionPage != null) cursorSelectionPage.Visibility = Visibility.Visible;
                    if (backButton != null) backButton.Visibility = Visibility.Visible;
                    if (nextButton != null) nextButton.Visibility = Visibility.Visible;
                    if (finishButton != null) finishButton.Visibility = Visibility.Collapsed;
                    break;
                case 7:
                    if (activationPage != null) activationPage.Visibility = Visibility.Visible;
                    if (backButton != null) backButton.Visibility = Visibility.Visible;
                    if (nextButton != null) nextButton.Visibility = Visibility.Collapsed;
                    if (finishButton != null) finishButton.Visibility = Visibility.Visible;
                    UpdateActivationKeyFormatText(selectedVersion);
                    break;
            }
        }

        private void UpdateActivationKeyFormatText(string version)
        {
            selectedVersion = version;
            if (currentStep != 7) return;
            if (activationKeyFormatText == null && activationTitle == null) return;
            switch (version)
            {
                case "6.0":
                    if (activationKeyFormatText != null) activationKeyFormatText.Text = "密钥格式示例: 00-JS-9K-P0 (8位)";
                    if (activationTitle != null) activationTitle.Text = "激活JNLOS 6.0";
                    break;
                case "6.0basic":
                    if (activationKeyFormatText != null) activationKeyFormatText.Text = "基础版无需激活";
                    if (activationTitle != null) activationTitle.Text = "基础版 6.0";
                    break;
                case "6.0prov":
                    if (activationKeyFormatText != null) activationKeyFormatText.Text = "prov 需要双重密钥：主密钥 + 二级密钥";
                    if (activationTitle != null) activationTitle.Text = "激活 JNLOS prov 6.0 (双密钥)";
                    break;
                case "6.0pro":
                    if (activationKeyFormatText != null) activationKeyFormatText.Text = "密钥格式示例: 0000-UI7S-LK0P-J8SM (16位)";
                    if (activationTitle != null) activationTitle.Text = "激活JNLOS 6.0 Pro";
                    break;
                case "6.0proS":
                    if (activationKeyFormatText != null) activationKeyFormatText.Text = "密钥格式示例: 00000-LS8DJ-5DBFI-3SHD8-9S6CJ (25位)";
                    if (activationTitle != null) activationTitle.Text = "激活JNLOS 6.0 Pro S";
                    break;
                case "6.1":
                    if (activationKeyFormatText != null) activationKeyFormatText.Text = "6.1 标准版（含个性化设置），基础与普通无需激活";
                    if (activationTitle != null) activationTitle.Text = "激活 JNLOS 6.1";
                    break;
                case "6.1basic":
                    if (activationKeyFormatText != null) activationKeyFormatText.Text = "基础版 6.1 无需激活";
                    if (activationTitle != null) activationTitle.Text = "基础版 (6.1)";
                    break;
                case "6.1prov":
                    if (activationKeyFormatText != null) activationKeyFormatText.Text = "prov 6.1 需要双重密钥";
                    if (activationTitle != null) activationTitle.Text = "激活 JNLOS prov 6.1 (双密钥)";
                    break;
                case "6.1pro":
                    if (activationKeyFormatText != null) activationKeyFormatText.Text = "密钥格式示例: 0000-UI7S-LK0P-J8SM (16位)";
                    if (activationTitle != null) activationTitle.Text = "激活 JNLOS 6.1 Pro";
                    break;
                case "6.1proS":
                    if (activationKeyFormatText != null) activationKeyFormatText.Text = "密钥格式示例: 00000-LS8DJ-5DBFI-3SHD8-9S6CJ (25位)";
                    if (activationTitle != null) activationTitle.Text = "激活 JNLOS 6.1 Pro S";
                    break;
            }
            // 显示或隐藏第二激活密钥输入（仅 prov 类型需要）
            bool showSecondary = version != null && version.ToLower().Contains("prov");
            if (activationKeySecondaryTextBox != null) activationKeySecondaryTextBox.Visibility = showSecondary ? Visibility.Visible : Visibility.Collapsed;
            var secondaryLabel = this.FindName("ActivationKeySecondaryLabel") as TextBlock;
            if (secondaryLabel != null) secondaryLabel.Visibility = showSecondary ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BrowseHycFileButton_Click(object sender, RoutedEventArgs e)
        {
            string initial = hycFilePathTextBox?.Text ?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string folderPath = SelectFolder("选择.hyc文件的安装位置", initial);
            if (!string.IsNullOrEmpty(folderPath) && hycFilePathTextBox != null) hycFilePathTextBox.Text = folderPath;
        }

        private void BrowseOSPathButton_Click(object sender, RoutedEventArgs e)
        {
            string initial = osInstallationPathTextBox?.Text ?? Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string folderPath = SelectFolder("选择操作系统的安装位置", initial);
            if (!string.IsNullOrEmpty(folderPath) && osInstallationPathTextBox != null) osInstallationPathTextBox.Text = folderPath;
        }

        private string SelectFolder(string title, string initialPath)
        {
            if (!string.IsNullOrEmpty(initialPath) && Directory.Exists(initialPath)) return initialPath;
            return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }

        private bool ValidateInstallationPaths()
        {
            string hycPath = hycFilePathTextBox?.Text?.Trim() ?? string.Empty;
            string osPath = osInstallationPathTextBox?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(hycPath)) { MessageBox.Show("请选择.hyc文件的安装位置", "错误", MessageBoxButton.OK, MessageBoxImage.Error); return false; }
            if (string.IsNullOrEmpty(osPath)) { MessageBox.Show("请选择操作系统的安装位置", "错误", MessageBoxButton.OK, MessageBoxImage.Error); return false; }
            return true;
        }

        private void SaveSelectedVersion()
        {
            if (version60Radio != null && version60Radio.IsChecked == true) selectedVersion = "6.0";
            else if (version60BasicRadio != null && version60BasicRadio.IsChecked == true) selectedVersion = "6.0basic";
            else if (version60ProvRadio != null && version60ProvRadio.IsChecked == true) selectedVersion = "6.0prov";
            else if (version60ProRadio != null && version60ProRadio.IsChecked == true) selectedVersion = "6.0pro";
            else if (version60ProSRadio != null && version60ProSRadio.IsChecked == true) selectedVersion = "6.0proS";
            else if (version61Radio != null && version61Radio.IsChecked == true) selectedVersion = "6.1";
            else if (version61BasicRadio != null && version61BasicRadio.IsChecked == true) selectedVersion = "6.1basic";
            else if (version61ProvRadio != null && version61ProvRadio.IsChecked == true) selectedVersion = "6.1prov";
            else if (version61ProRadio != null && version61ProRadio.IsChecked == true) selectedVersion = "6.1pro";
            else if (version61ProSRadio != null && version61ProSRadio.IsChecked == true) selectedVersion = "6.1proS";
        }

        private bool ValidateActivation()
        {
            string activationKey = activationKeyTextBox?.Text?.Trim() ?? string.Empty;
            // for prov types, require secondary key
            bool isProv = selectedVersion != null && (selectedVersion.Contains("prov") || selectedVersion.Contains("Prov"));
            if (isProv)
            {
                string secondary = activationKeySecondaryTextBox?.Text?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(activationKey) || string.IsNullOrEmpty(secondary)) { 
                    if (activationErrorMessage != null) activationErrorMessage.Text = "prov 型号需要主密钥和二级密钥"; 
                    return false; 
                }
                
                // Prov版密钥验证：24位格式，6-6-6-6
                if (!Regex.IsMatch(activationKey, @"^[A-Z0-9]{6}-[A-Z0-9]{6}-[A-Z0-9]{6}-[A-Z0-9]{6}$") || 
                    !Regex.IsMatch(secondary, @"^[A-Z0-9]{6}-[A-Z0-9]{6}-[A-Z0-9]{6}-[A-Z0-9]{6}$")) { 
                    if (activationErrorMessage != null) activationErrorMessage.Text = "无效的 prov 密钥格式，应为24位格式：XXXXXX-XXXXXX-XXXXXX-XXXXXX"; 
                    return false; 
                }
                
                if (activationErrorMessage != null) activationErrorMessage.Text = string.Empty;
                return true;
            }
        
            // non-prov validation
            if (string.IsNullOrEmpty(activationKey)) { 
                if (activationErrorMessage != null) activationErrorMessage.Text = "请输入激活密钥"; 
                return false; 
            }
            
            bool isValid = false;
            switch (selectedVersion)
            {
                case "6.0": 
                    isValid = Regex.IsMatch(activationKey, @"^[A-Z0-9]{2}-[A-Z0-9]{2}-[A-Z0-9]{2}-[A-Z0-9]{2}$"); 
                    break;
                case "6.0pro": 
                    isValid = Regex.IsMatch(activationKey, @"^[A-Z0-9]{4}-[A-Z0-9]{4}-[A-Z0-9]{4}-[A-Z0-9]{4}$"); 
                    break;
                case "6.0proS": 
                    isValid = Regex.IsMatch(activationKey, @"^[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}$"); 
                    break;
                case "6.1pro": 
                    isValid = Regex.IsMatch(activationKey, @"^[A-Z0-9]{4}-[A-Z0-9]{4}-[A-Z0-9]{4}-[A-Z0-9]{4}$"); 
                    break;
                case "6.1proS": 
                    isValid = Regex.IsMatch(activationKey, @"^[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}$"); 
                    break;
                case "6.0basic":
                case "6.1basic":
                    // 基础版无需激活
                    isValid = true;
                    break;
            }
            
            if (!isValid) { 
                if (activationErrorMessage != null) activationErrorMessage.Text = "无效的激活密钥，请检查密钥格式"; 
                return false; 
            }
            if (activationErrorMessage != null) activationErrorMessage.Text = string.Empty;
            return true;
        }

        private bool CompleteInstallation()
        {
            try
            {
                string hycDir = hycFilePathTextBox?.Text?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(hycDir)) { MessageBox.Show("安装路径无效", "错误", MessageBoxButton.OK, MessageBoxImage.Error); return false; }
                if (!Directory.Exists(hycDir))
                {
                    try { Directory.CreateDirectory(hycDir); }
                    catch (UnauthorizedAccessException) { MessageBox.Show("无法在所选位置创建目录。请选择其他位置或以管理员身份运行。", "权限错误", MessageBoxButton.OK, MessageBoxImage.Error); return false; }
                }
                string hycFilePath = Path.Combine(hycDir, "JNLOS.hyc");
                try
                {
                        using (var writer = new StreamWriter(hycFilePath, false))
                    {
                        writer.WriteLine($"Version={selectedVersion}");
                        writer.WriteLine($"InstallDate={DateTime.Now}");
                        string region = "中国";
                        if (regionComboBox?.SelectedItem is ComboBoxItem cbi) region = cbi.Content?.ToString() ?? region;
                        else if (regionComboBox?.SelectedItem is string s) region = s;
                        writer.WriteLine($"Region={region}");
                        writer.WriteLine($"CursorType={GetSelectedCursorType()}");
                        writer.WriteLine($"ActivationKey={activationKeyTextBox?.Text?.Trim() ?? string.Empty}");
                        // prov types may include secondary key
                        if (activationKeySecondaryTextBox != null)
                        {
                            writer.WriteLine($"ActivationKeySecondary={activationKeySecondaryTextBox.Text?.Trim() ?? string.Empty}");
                        }
                        // Personalized flag for 6.1
                        bool personalized = selectedVersion != null && selectedVersion.StartsWith("6.1");
                        writer.WriteLine($"Personalized={personalized}");
                    }
                }
                catch (UnauthorizedAccessException) { MessageBox.Show("无法在所选位置创建文件。请尝试其他位置或以管理员身份运行。", "权限错误", MessageBoxButton.OK, MessageBoxImage.Error); return false; }
                SaveCursorSettings();
                MessageBox.Show("JNLOS安装成功！", "安装完成", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) { MessageBox.Show($"安装过程中出现错误: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error); }
            return true;
        }

    private string GetSelectedCursorType()
        {
            if (classicCursorRadio != null && classicCursorRadio.IsChecked == true) return "classic";
            if (colorfulCursorRadio != null && colorfulCursorRadio.IsChecked == true) return "colorful";
            return "default";
        }

        private void UpdateProgressIndicator() 
        { 
            // TODO: 实现安装进度指示逻辑
        }
        
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Key == Key.Escape)
            {
                if (MessageBox.Show("确定要退出安装向导吗？", "确认", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes) Application.Current.Shutdown();
            }
        }
    }
}