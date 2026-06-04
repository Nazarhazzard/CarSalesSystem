using System;
using System.Windows;
using CarSalesSystem.Models;

namespace CarSalesSystem.Services
{
    public static class ThemeService
    {
        public static void SetTheme(
            string themeName)
        {
            string themePath =
                $"Themes/{themeName}.xaml";

            ResourceDictionary theme =
                new ResourceDictionary
                {
                    Source = new Uri(
                        themePath,
                        UriKind.Relative)
                };

            Application.Current.Resources
                .MergedDictionaries[0] = theme;

            SettingsService settingsService =
                new SettingsService();

            AppSettings settings =
                settingsService.GetSettings();

            settings.Theme =
                themeName;

            settingsService.SaveSettings(
                settings);
        }

        public static void LoadSavedTheme()
        {
            SettingsService settingsService =
                new SettingsService();

            AppSettings settings =
                settingsService.GetSettings();

            SetTheme(settings.Theme);
        }
    }
}