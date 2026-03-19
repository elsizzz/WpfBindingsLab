using LocalizationLibrary;

namespace WpfBindingsLab.ViewModels
{
    public class TriggersViewModel : ViewModelBase
    {
        private readonly LocalizationService _localizationService;
        private bool _isConditionEnabled;

        public TriggersViewModel()
        {
            _localizationService = LocalizationService.Instance;
            _localizationService.LanguageChanged += (_, __) => RaiseLocalizationChanged();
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

        public string TitleText => _localizationService.GetString("Triggers.Title");
        public string PropertyTriggerDescription => _localizationService.GetString("Triggers.PropertyTriggerDescription");
        public string HoverButtonText => _localizationService.GetString("Triggers.HoverButtonText");
        public string DataTriggerDescription => _localizationService.GetString("Triggers.DataTriggerDescription");
        public string ConditionCheckBoxText => _localizationService.GetString("Triggers.ConditionCheckBoxText");
        public string ConditionHintText => _localizationService.GetString("Triggers.ConditionHintText");
        public string EventTriggerDescription => _localizationService.GetString("Triggers.EventTriggerDescription");
        public string AnimatedButtonText => _localizationService.GetString("Triggers.AnimatedButtonText");
        public string ConditionStatusText => IsConditionEnabled
            ? _localizationService.GetString("Triggers.ConditionOnText")
            : _localizationService.GetString("Triggers.ConditionOffText");

        private void RaiseLocalizationChanged()
        {
            OnPropertyChanged(nameof(TitleText));
            OnPropertyChanged(nameof(PropertyTriggerDescription));
            OnPropertyChanged(nameof(HoverButtonText));
            OnPropertyChanged(nameof(DataTriggerDescription));
            OnPropertyChanged(nameof(ConditionCheckBoxText));
            OnPropertyChanged(nameof(ConditionHintText));
            OnPropertyChanged(nameof(EventTriggerDescription));
            OnPropertyChanged(nameof(AnimatedButtonText));
            OnPropertyChanged(nameof(ConditionStatusText));
        }
    }
}
