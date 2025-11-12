using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Diagnostics;

namespace JNLOS
{
    public class FileManager
    {
        public string SaveLocation { get; set; }

        public FileManager()
        {
            // 确保保存目录存在
            // 尝试从配置读取保存位置
            var cfg = ConfigManager.GetSaveLocation();
            if (!string.IsNullOrEmpty(cfg))
            {
                SaveLocation = cfg;
            }
            else
            {
                SaveLocation = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "JNLOS");
            }
            try
            {
                Directory.CreateDirectory(SaveLocation);
            }
            catch
            {
                // 忽略目录创建失败，保留 SaveLocation 值（后续操作会提示错误）
            }
        }

        public string? GetFileContent(string? filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                return null;
            
            try
            {
                return File.ReadAllText(filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("读取文件内容失败: " + ex.Message);
                return null;
            }
        }

        public void SetupDragAndDrop(UIElement target)
        {
            target.AllowDrop = true;
            target.Drop += OnDrop;
            target.DragOver += OnDragOver;
        }

        private void OnDragOver(object sender, DragEventArgs e)
        {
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

        private void OnDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                foreach (string file in files)
                {
                    HandleDroppedFile(file);
                }
            }
        }

        private void HandleDroppedFile(string filePath)
        {
            if (Path.GetExtension(filePath).Equals(".fept", StringComparison.OrdinalIgnoreCase))
            {
                // 处理.fept文件
                ProcessFeptFile(filePath);
            }
            else if (Path.GetExtension(filePath).Equals(".exe", StringComparison.OrdinalIgnoreCase))
            {
                // 为安全起见，先复制可执行文件到沙盒保存目录，然后询问是否运行
                try
                {
                    string dest = Path.Combine(SaveLocation, Path.GetFileName(filePath));
                    File.Copy(filePath, dest, true);
                    var res = MessageBox.Show($"已将可执行文件复制到沙盒: {dest}\n是否现在运行它？", "运行可执行文件", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (res == MessageBoxResult.Yes)
                    {
                        if (IsX64Exe(dest))
                            RunExeFile(dest);
                        else
                            MessageBox.Show("该可执行文件不是x64架构，可能无法运行。", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"处理可执行文件时出错: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                // 复制到保存目录
                string destination = Path.Combine(SaveLocation, Path.GetFileName(filePath));
                File.Copy(filePath, destination, true);
                MessageBox.Show($"文件已复制到: {destination}", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        public void ProcessFeptFile(string filePath)
        {
            try
            {
                // 读取.fept文件内容
                byte[] content = File.ReadAllBytes(filePath);
                // 这里可以添加自定义处理逻辑
                MessageBox.Show($"FEPT文件已处理: {filePath}\n大小: {content.Length} 字节", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"处理FEPT文件时出错: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public bool IsX64Exe(string filePath)
        {
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                using (BinaryReader br = new BinaryReader(fs))
                {
                    // 检查DOS头
                    if (br.ReadUInt16() != 0x5A4D) // MZ
                        return false;

                    // 跳到PE头
                    fs.Position = 0x3C;
                    uint peHeaderOffset = br.ReadUInt32();
                    fs.Position = peHeaderOffset;

                    // 检查PE头
                    if (br.ReadUInt32() != 0x00004550) // PE00
                        return false;

                    // 读取机器类型
                    fs.Position += 4;
                    ushort machineType = br.ReadUInt16();
                    return machineType == 0x8664; // IMAGE_FILE_MACHINE_AMD64
                }
            }
            catch
            {
                return false;
            }
        }

        public void RunExeFile(string filePath)
        {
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
                MessageBox.Show($"运行可执行文件时出错: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void SaveState(object state, string fileName = "state.hyc")
        {
            try
            {
                string filePath = Path.Combine(SaveLocation, fileName);
                string json = JsonSerializer.Serialize(state);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存状态时出错: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public T LoadState<T>(string fileName = "state.hyc") where T : new()
        {
            try
            {
                string filePath = Path.Combine(SaveLocation, fileName);
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    var result = JsonSerializer.Deserialize<T>(json);
                    return result ?? new T();
                }
            }
            catch
            {
                // 文件不存在或损坏，返回默认值
            }
            return new T();
        }

        public List<string> GetFilesInDirectory(string? directory, params string[]? extensions)
        {
            List<string> files = new List<string>();
            
            // 检查目录是否为null或空
            if (string.IsNullOrEmpty(directory))
                return files;
            
            // 检查目录是否存在
            if (!Directory.Exists(directory))
                return files;
            
            try
            {
                if (extensions == null || extensions.Length == 0)
                {
                    // 如果没有指定扩展名，返回所有文件
                    files.AddRange(Directory.GetFiles(directory, "*", SearchOption.AllDirectories));
                }
                else
                {
                    foreach (string ext in extensions)
                    {
                        // 确保扩展名不为null或空
                        if (!string.IsNullOrEmpty(ext))
                        {
                            // 确保目录仍然存在
                            if (!Directory.Exists(directory))
                                break;
                                
                            files.AddRange(Directory.GetFiles(directory, $"*{ext}", SearchOption.AllDirectories));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("获取目录文件失败: " + ex.Message);
            }
            
            return files;
        }
    }
}