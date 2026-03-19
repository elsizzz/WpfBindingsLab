using WpfBindingsLab.Services;

namespace WpfBindingsLab.ViewModels
{
    public class TriggersViewModel : ViewModelBase
    {
        private readonly LocalizationManager _localizationManager;
        private bool _isConditionEnabled;

        public TriggersViewModel()
        {
            _localizationManager = LocalizationManager.Instance;
            _localizationManager.LanguageChanged += (_, __) => OnLanguageChanged();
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

        public string TitleText => _localizationManager.GetString("Triggers_Title");
        public string PropertyTriggerDescription => _localizationManager.GetString("Triggers_PropertyTriggerDescription");
        public string HoverButtonText => _localizationManager.GetString("Triggers_HoverButtonText");
        public string DataTriggerDescription => _localizationManager.GetString("Triggers_DataTriggerDescription");
        public string ConditionCheckBoxText => _localizationManager.GetString("Triggers_ConditionCheckBoxText");
        public string ConditionHintText => _localizationManager.GetString("Triggers_ConditionHintText");
        public string EventTriggerDescription => _localizationManager.GetString("Triggers_EventTriggerDescription");
        public string AnimatedButtonText => _localizationManager.GetString("Triggers_AnimatedButtonText");

        public string ConditionStatusText => IsConditionEnabled
            ? _localizationManager.GetString("Triggers_ConditionOnText")
            : _localizationManager.GetString("Triggers_ConditionOffText");

        private void OnLanguageChanged()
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
