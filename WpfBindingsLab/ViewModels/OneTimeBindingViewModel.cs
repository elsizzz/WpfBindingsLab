using WpfBindingsLab.Services;

namespace WpfBindingsLab.ViewModels
{
    public class OneTimeBindingViewModel : ViewModelBase
    {
        private readonly LocalizationManager _localizationManager;
        private string _initialValue = "Начальное значение (загружается один раз)";

        public OneTimeBindingViewModel()
        {
            _localizationManager = LocalizationManager.Instance;
            _localizationManager.LanguageChanged += (_, __) => OnLanguageChanged();
        }

        public string InitialValue
        {
            get => _initialValue;
            set => SetProperty(ref _initialValue, value);
        }

        public string TitleText => _localizationManager.GetString("OneTime_Title");
        public string DescriptionText => _localizationManager.GetString("OneTime_Description");
        public string TextBoxLabel => _localizationManager.GetString("OneTime_TextBoxLabel");
        public string HintText => _localizationManager.GetString("OneTime_HintText");

        private void OnLanguageChanged()
        {
            OnPropertyChanged(nameof(TitleText));
            OnPropertyChanged(nameof(DescriptionText));
            OnPropertyChanged(nameof(TextBoxLabel));
            OnPropertyChanged(nameof(HintText));
        }
    }
}
