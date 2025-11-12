using System;
using System.IO;
using System.Text.Json;

namespace JNLOS
{
    public class ConfigData
    {
        public string? HycPath { get; set; }
        public string? CursorPath { get; set; }
        public string? SaveLocation { get; set; }
    }

    public static class ConfigManager
    {
        private static readonly string AppFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "JNLOS");
        private static readonly string ConfigFile = Path.Combine(AppFolder, "config.json");
        private static ConfigData? cached;

        private static void EnsureFolder()
        {
            try
            {
                Directory.CreateDirectory(AppFolder);
            }
            catch
            {
                // ignore
            }
        }

        public static ConfigData Load()
        {
            if (cached != null)
                return cached;

            try
            {
                EnsureFolder();
                if (File.Exists(ConfigFile))
                {
                    string json = File.ReadAllText(ConfigFile);
                    cached = JsonSerializer.Deserialize<ConfigData>(json) ?? new ConfigData();
                    return cached;
                }
            }
            catch
            {
                // ignore
            }
            cached = new ConfigData();
            return cached;
        }

        public static void Save(ConfigData data)
        {
            try
            {
                EnsureFolder();
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigFile, json);
                cached = data;
            }
            catch
            {
                // ignore
            }
        }

        public static string? GetHycPath()
        {
            return Load().HycPath;
        }

        public static void SetHycPath(string? path)
        {
            var data = Load();
            data.HycPath = path;
            Save(data);
        }

        public static void SetCursorPath(string? path)
        {
            var data = Load();
            data.CursorPath = path;
            Save(data);
        }

        public static string? GetCursorPath() => Load().CursorPath;

        public static void SetSaveLocation(string? path)
        {
            var data = Load();
            data.SaveLocation = path;
            Save(data);
        }

        public static string? GetSaveLocation() => Load().SaveLocation;
    }
}
