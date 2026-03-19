using WpfBindingsLab.Services;

namespace WpfBindingsLab.ViewModels
{
    public class TriggersViewModel : ViewModelBase
    {
        private readonly DictionaryLocalizationManager _localizationManager;
        private bool _isConditionEnabled;

        public TriggersViewModel()
        {
            _localizationManager = DictionaryLocalizationManager.Instance;
            _localizationManager.LanguageChanged += (_, __) => OnPropertyChanged(nameof(ConditionStatusText));
        }

        public bool IsConditionEnabled
        {
            get => _isConditionEnabled;
            set
            {
                if (SetProperty(ref _isConditionEnabled, value))
                {
                    OnPropertyChanged(nameof(ConditionStatusText));
                }
            }
        }

        public string ConditionStatusText => IsConditionEnabled
            ? _localizationManager.GetString("Triggers.ConditionOnText")
            : _localizationManager.GetString("Triggers.ConditionOffText");
    }
}
