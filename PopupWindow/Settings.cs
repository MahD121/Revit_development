using System;
using System.IO;
using Newtonsoft.Json;

namespace BIM2Print
{
    public class Settings
    {
        public bool DoNotShowPopup { get; set; }

        private static string settingsFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BIM2PrintSettings.json");

        public static Settings Load()
        {
            if (File.Exists(settingsFilePath))
            {
                return JsonConvert.DeserializeObject<Settings>(File.ReadAllText(settingsFilePath));
            }
            else
            {
                return new Settings();
            }
        }

        public void Save()
        {
            File.WriteAllText(settingsFilePath, JsonConvert.SerializeObject(this));
        }
    }
}
