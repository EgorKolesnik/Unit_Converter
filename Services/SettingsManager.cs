using System;
using System.IO;
using Newtonsoft.Json;

namespace Unit_Converter
{
    public class AppSettings
    {
        public bool IsDarkTheme { get; set; } = false;
        public string FontFamily { get; set; } = "Segoe UI";
        public float FontSize { get; set; } = 10f;
    }

    public class SettingsManager
    {
        private const string SettingsFilePath = "settings.json";
        private AppSettings settings;

        public SettingsManager()
        {
            settings = new AppSettings();
        }

        public AppSettings GetSettings()
        {
            return settings;
        }

        public void UpdateSettings(bool isDarkTheme, string fontFamily, float fontSize)
        {
            settings.IsDarkTheme = isDarkTheme;
            settings.FontFamily = fontFamily;
            settings.FontSize = fontSize;
        }

        public void Save()
        {
            try
            {
                string json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                File.WriteAllText(SettingsFilePath, json);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Load()
        {
            try
            {
                if (File.Exists(SettingsFilePath))
                {
                    string json = File.ReadAllText(SettingsFilePath);
                    var loadedSettings = JsonConvert.DeserializeObject<AppSettings>(json);
                    if (loadedSettings != null)
                    {
                        settings = loadedSettings;
                    }
                }
            }
            catch (Exception)
            {
                settings = new AppSettings();
                throw;
            }
        }
    }
}
