using System;
using System.Windows;

namespace WpfBindingsLab.Services
{
    public sealed class DictionaryLocalizationManager
    {
        private const string LocalizationDictionaryMarker = "Localization.Dictionary.Marker";
        private static readonly Lazy<DictionaryLocalizationManager> _instance =
            new Lazy<DictionaryLocalizationManager>(() => new DictionaryLocalizationManager());

        private string _currentLanguage = "ru";

        public static DictionaryLocalizationManager Instance => _instance.Value;

        public event EventHandler LanguageChanged;

        public string GetString(string key)
        {
            if (Application.Current?.Resources.Contains(key) == true)
            {
                return Application.Current.Resources[key]?.ToString() ?? string.Empty;
            }

            return $"[[{key}]]";
        }

        public void Initialize()
        {
            ApplyDictionary(_currentLanguage);
        }

        public void SetLanguage(string languageCode)
        {
            if (_currentLanguage == languageCode)
            {
                return;
            }

            _currentLanguage = languageCode;
            ApplyDictionary(languageCode);
            LanguageChanged?.Invoke(this, EventArgs.Empty);
        }

        private static void ApplyDictionary(string languageCode)
        {
            if (Application.Current == null)
            {
                return;
            }

            var dictionary = new ResourceDictionary
            {
                Source = new Uri($"Resources/Localization/Strings.{languageCode}.xaml", UriKind.Relative)
            };
            dictionary[LocalizationDictionaryMarker] = true;

            for (var i = Application.Current.Resources.MergedDictionaries.Count - 1; i >= 0; i--)
            {
                if (Application.Current.Resources.MergedDictionaries[i].Contains(LocalizationDictionaryMarker))
                {
                    Application.Current.Resources.MergedDictionaries.RemoveAt(i);
                }
            }

            Application.Current.Resources.MergedDictionaries.Add(dictionary);
        }
    }
}
