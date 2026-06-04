using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarSalesSystem.Models;

namespace CarSalesSystem.Services
{
    public class SettingsService
    {
        private const string SettingsFile =
            "Data/settings.json";

        public AppSettings GetSettings()
        {
            return JsonStorageService
                .Load<AppSettings>(SettingsFile)
                ?? new AppSettings();
        }

        public void SaveSettings(
            AppSettings settings)
        {
            JsonStorageService.Save(
                SettingsFile,
                settings);
        }
    }
}