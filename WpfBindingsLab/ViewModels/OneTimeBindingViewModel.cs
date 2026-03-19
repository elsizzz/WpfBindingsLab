using LocalizationLibrary;

namespace WpfBindingsLab.ViewModels
{
    public class OneTimeBindingViewModel : ViewModelBase
    {
        private readonly LocalizationService _localizationService;
        private string _initialValue = "Начальное значение (загружается один раз)";

        public OneTimeBindingViewModel()
        {
            _localizationService = LocalizationService.Instance;
            _localizationService.LanguageChanged += (_, __) => RaiseLocalizationChanged();
        }

        public string InitialValue
        {
            get => _initialValue;
            set => SetProperty(ref _initialValue, value);
        }

        public string TitleText => _localizationService.GetString("OneTime.Title");
        public string DescriptionText => _localizationService.GetString("OneTime.Description");
        public string TextBoxLabel => _localizationService.GetString("OneTime.TextBoxLabel");
        public string HintText => _localizationService.GetString("OneTime.HintText");

        private void RaiseLocalizationChanged()
        {
            OnPropertyChanged(nameof(TitleText));
            OnPropertyChanged(nameof(DescriptionText));
            OnPropertyChanged(nameof(TextBoxLabel));
            OnPropertyChanged(nameof(HintText));
        }
    }
}
