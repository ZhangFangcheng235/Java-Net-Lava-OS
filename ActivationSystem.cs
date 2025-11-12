using System;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace JNLOS
{
    public enum LicenseType
    {
        Free,
        Standard,
        Pro,
        ProS,
        Prov
    }

    public class ActivationSystem
    {
        private const string ActivationDataPath = "activation_data.json";
        public bool IsActivated { get; private set; }
        public LicenseType LicenseType { get; private set; }
        public string ActivationKey { get; private set; } = string.Empty;
        public string SecondaryActivationKey { get; private set; } = string.Empty;
        public DateTime ActivationDate { get; private set; } = DateTime.Now;

        public ActivationSystem()
        {
            LoadActivationData();
        }

        public bool Activate(string? key, string? secondaryKey = null)
        {
            if (string.IsNullOrEmpty(key))
                return false;

            LicenseType? licenseType = ValidateActivationKey(key, secondaryKey);
            if (!licenseType.HasValue)
                return false;

            IsActivated = true;
            LicenseType = licenseType.Value;
            ActivationKey = key ?? string.Empty;
            SecondaryActivationKey = secondaryKey ?? string.Empty;
            ActivationDate = DateTime.Now;
            SaveActivationData();
            return true;
        }

        private LicenseType? ValidateActivationKey(string? key, string? secondaryKey)
        {
            if (string.IsNullOrEmpty(key))
                return null;
                
            key = key.Trim();

            // 基础版和普通版无需激活
            if (key.ToLower() == "free" || key.ToLower() == "standard")
            {
                return key.ToLower() == "free" ? LicenseType.Free : LicenseType.Standard;
            }

            // 普通版：00-JS-9K-P0（8位）
            if (Regex.IsMatch(key, @"^[A-Z0-9]{2}-[A-Z0-9]{2}-[A-Z0-9]{2}-[A-Z0-9]{2}$"))
            {
                return LicenseType.Standard;
            }

            // Pro版：0000-UI7S-LK0P-J8SM（16位）
            if (Regex.IsMatch(key, @"^[A-Z0-9]{4}-[A-Z0-9]{4}-[A-Z0-9]{4}-[A-Z0-9]{4}$"))
            {
                return LicenseType.Pro;
            }

            // Pro S版：00000-LS8DJ-5DBFI-3SHD8-9S6CJ（25位）
            if (Regex.IsMatch(key, @"^[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}$"))
            {
                return LicenseType.ProS;
            }

            // Prov版：双重密钥验证
            if (Regex.IsMatch(key, @"^[A-Z0-9]{6}-[A-Z0-9]{6}-[A-Z0-9]{6}-[A-Z0-9]{6}$") && 
                !string.IsNullOrEmpty(secondaryKey) && 
                Regex.IsMatch(secondaryKey, @"^[A-Z0-9]{6}-[A-Z0-9]{6}-[A-Z0-9]{6}-[A-Z0-9]{6}$"))
            {
                return LicenseType.Prov;
            }

            return null;
        }

        public void Deactivate()
        {
            IsActivated = false;
            LicenseType = LicenseType.Free;
            ActivationKey = string.Empty;
            SecondaryActivationKey = string.Empty;
            ActivationDate = DateTime.MinValue;
            SaveActivationData();
        }

        private void SaveActivationData()
        {
            try
            {
                var activationData = new ActivationData
                {
                    IsActivated = IsActivated,
                    LicenseType = LicenseType,
                    ActivationKey = ActivationKey ?? string.Empty,
                    SecondaryActivationKey = SecondaryActivationKey ?? string.Empty,
                    ActivationDate = ActivationDate
                };

                string json = JsonSerializer.Serialize(activationData);
                if (!string.IsNullOrEmpty(ActivationDataPath))
                {
                    // 确保目录存在
                    Directory.CreateDirectory(Path.GetDirectoryName(ActivationDataPath) ?? string.Empty);
                    File.WriteAllText(ActivationDataPath, json);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("保存激活数据失败: " + ex.Message);
            }
        }

        private void LoadActivationData()
        {
            // 初始化默认值
            IsActivated = false;
            LicenseType = LicenseType.Free;
            ActivationKey = string.Empty;
            SecondaryActivationKey = string.Empty;
            ActivationDate = DateTime.MinValue;
            
            if (!File.Exists(ActivationDataPath))
            {
                return;
            }

            try
            {
                if (!string.IsNullOrEmpty(ActivationDataPath) && File.Exists(ActivationDataPath))
                {
                    string json = File.ReadAllText(ActivationDataPath);
                    var activationData = JsonSerializer.Deserialize<ActivationData>(json);
                    if (activationData != null)
                    {
                        IsActivated = activationData.IsActivated;
                        LicenseType = activationData.LicenseType;
                        ActivationKey = activationData.ActivationKey ?? string.Empty;
                        SecondaryActivationKey = activationData.SecondaryActivationKey ?? string.Empty;
                        ActivationDate = activationData.ActivationDate;
                    }
                }
            }
            catch
            {
                // 数据损坏，重置为免费版
                LicenseType = LicenseType.Free;
            }
        }

        private class ActivationData
        {
            public bool IsActivated { get; set; }
            public LicenseType LicenseType { get; set; }
            public string ActivationKey { get; set; } = string.Empty;
            public string SecondaryActivationKey { get; set; } = string.Empty;
            public DateTime ActivationDate { get; set; }
        }
    }
}