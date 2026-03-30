using System;
using System.IO;
using Newtonsoft.Json;

namespace ReBIM121
{
    public class Settings
    {
        public bool DoNotShowPopup { get; set; }

        private static readonly string SettingsFilePath =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ReBIM121_Printables_Settings.json");

        public static Settings Load()
        {
            if (File.Exists(SettingsFilePath))
            {
                return JsonConvert.DeserializeObject<Settings>(
                    File.ReadAllText(SettingsFilePath)) ?? new Settings();
            }
            return new Settings();
        }

        public void Save()
        {
            File.WriteAllText(SettingsFilePath, JsonConvert.SerializeObject(this));
        }
    }
}
