using System;
using System.Linq;
using System.Windows;

namespace CarSalesSystem.Services
{
    public static class LanguageService
    {
        public static string CurrentLanguage
        {
            get;
            private set;
        } = "UA";

        public static void SetLanguage(
            string language)
        {
            var dictionaries =
                Application.Current.Resources
                .MergedDictionaries;

            var oldLanguage =
                dictionaries.FirstOrDefault(
                    d =>
                    d.Source != null &&
                    d.Source.OriginalString.Contains(
                        "Lang"));

            if (oldLanguage != null)
            {
                dictionaries.Remove(
                    oldLanguage);
            }

            ResourceDictionary dictionary =
                new ResourceDictionary();

            if (language == "EN")
            {
                dictionary.Source =
                    new Uri(
                        "Resources/Languages/LangEN.xaml",
                        UriKind.Relative);

                CurrentLanguage = "EN";
            }
            else
            {
                dictionary.Source =
                    new Uri(
                        "Resources/Languages/LangUA.xaml",
                        UriKind.Relative);

                CurrentLanguage = "UA";
            }

            dictionaries.Insert(
                1,
                dictionary);
        }
    }
}