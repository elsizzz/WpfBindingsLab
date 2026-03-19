using LocalizationLibrary;

namespace WpfBindingsLab.ViewModels
{
    public class DefaultBindingViewModel : ViewModelBase
    {
        private readonly LocalizationService _localizationService;
        private string _text = "Текст по умолчанию";
        private int _number = 42;
        private bool _flag;
        private double _value = 0.5;

        public DefaultBindingViewModel()
        {
            _localizationService = LocalizationService.Instance;
            _localizationService.LanguageChanged += (_, __) => RaiseLocalizationChanged();
        }

        public string Text
        {
            get => _text;
            set => SetProperty(ref _text, value);
        }

        public int Number
        {
            get => _number;
            set => SetProperty(ref _number, value);
        }

        public bool Flag
        {
            get => _flag;
            set => SetProperty(ref _flag, value);
        }

        public double Value
        {
            get => _value;
            set => SetProperty(ref _value, value);
        }

        public string TitleText => _localizationService.GetString("Default.Title");
        public string DescriptionText => _localizationService.GetString("Default.Description");
        public string TextLabel => _localizationService.GetString("Default.TextLabel");
        public string NumberLabel => _localizationService.GetString("Default.NumberLabel");
        public string FlagLabel => _localizationService.GetString("Default.FlagLabel");
        public string FlagContent => _localizationService.GetString("Default.FlagContent");
        public string SliderLabel => _localizationService.GetString("Default.SliderLabel");

        private void RaiseLocalizationChanged()
        {
            OnPropertyChanged(nameof(TitleText));
            OnPropertyChanged(nameof(DescriptionText));
            OnPropertyChanged(nameof(TextLabel));
            OnPropertyChanged(nameof(NumberLabel));
            OnPropertyChanged(nameof(FlagLabel));
            OnPropertyChanged(nameof(FlagContent));
            OnPropertyChanged(nameof(SliderLabel));
        }
    }
}
