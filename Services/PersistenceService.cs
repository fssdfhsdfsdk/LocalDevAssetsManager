using System;
using System.IO;
using System.Text.Json;
using LocalDevAssetsManager.Models;

namespace LocalDevAssetsManager.Services
{
    public class PersistenceService
    {
        private const string ConfigFileName = "config.json";
        private readonly string _configPath;

        public PersistenceService()
        {
            // Store config in the application directory for now (portable-ish)
            _configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigFileName);
        }

        public AppConfig LoadConfig()
        {
            if (!File.Exists(_configPath))
            {
                return new AppConfig();
            }

            try
            {
                string json = File.ReadAllText(_configPath);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var config = JsonSerializer.Deserialize<AppConfig>(json, options);
                return config ?? new AppConfig();
            }
            catch (Exception)
            {
                // If config is corrupted, backup and return default to allow startup
                try
                {
                    string backupPath = _configPath + ".bak_" + DateTime.Now.Ticks;
                    File.Copy(_configPath, backupPath, true);
                    // We don't delete the original here to avoid data loss if it's just a read error,
                    // but returning new AppConfig() means the app starts empty.
                    // If we save, we overwrite.
                }
                catch { }
                
                return new AppConfig();
            }
        }

        public void SaveConfig(AppConfig config)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(config, options);
                File.WriteAllText(_configPath, json);
            }
            catch (Exception)
            {
                // Handle save error
            }
        }
    }
}
