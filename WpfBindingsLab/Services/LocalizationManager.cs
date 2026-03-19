using System;
using System.Globalization;
using System.Threading;
using WpfBindingsLab.Properties;

namespace WpfBindingsLab.Services
{
    public sealed class LocalizationManager
    {
        private static readonly Lazy<LocalizationManager> _instance =
            new Lazy<LocalizationManager>(() => new LocalizationManager());

        private CultureInfo _currentCulture;

        private LocalizationManager()
        {
            _currentCulture = new CultureInfo("ru");
            ApplyCulture(_currentCulture);
        }

        public static LocalizationManager Instance => _instance.Value;

        public event EventHandler LanguageChanged;

        public CultureInfo CurrentCulture => _currentCulture;

        public string GetString(string key)
        {
            return Resources.ResourceManager.GetString(key, _currentCulture) ?? $"[[{key}]]";
        }

        public void SetLanguage(string languageCode)
        {
            var culture = new CultureInfo(languageCode);

            if (Equals(_currentCulture, culture))
            {
                return;
            }

            _currentCulture = culture;
            ApplyCulture(culture);
            LanguageChanged?.Invoke(this, EventArgs.Empty);
        }

        private static void ApplyCulture(CultureInfo culture)
        {
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            Resources.Culture = culture;
        }
    }
}
