using System;
using System.Collections.Generic;

namespace LocalizationLibrary
{
    public sealed class LocalizationService
    {
        private static readonly Lazy<LocalizationService> _instance =
            new Lazy<LocalizationService>(() => new LocalizationService());

        private readonly Dictionary<string, IReadOnlyDictionary<string, string>> _translations;
        private string _currentLanguage;

        private LocalizationService()
        {
            _translations = TranslationsRepository.Create();
            _currentLanguage = "ru";
        }

        public static LocalizationService Instance => _instance.Value;

        public event EventHandler LanguageChanged;

        public string CurrentLanguage => _currentLanguage;

        public void SetLanguage(string languageCode)
        {
            if (string.IsNullOrWhiteSpace(languageCode) || !_translations.ContainsKey(languageCode))
            {
                return;
            }

            if (_currentLanguage == languageCode)
            {
                return;
            }

            _currentLanguage = languageCode;
            LanguageChanged?.Invoke(this, EventArgs.Empty);
        }

        public string GetString(string key)
        {
            if (_translations.TryGetValue(_currentLanguage, out var current) && current.TryGetValue(key, out var value))
            {
                return value;
            }

            if (_translations.TryGetValue("ru", out var fallback) && fallback.TryGetValue(key, out var fallbackValue))
            {
                return fallbackValue;
            }

            return $"[[{key}]]";
        }
    }
}
