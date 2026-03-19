using WpfBindingsLab.Services;

namespace WpfBindingsLab.ViewModels
{
    public class DefaultBindingViewModel : ViewModelBase
    {
        private readonly LocalizationManager _localizationManager;
        private string _text = "Текст по умолчанию";
        private int _number = 42;
        private bool _flag;
        private double _value = 0.5;

        public DefaultBindingViewModel()
        {
            _localizationManager = LocalizationManager.Instance;
            _localizationManager.LanguageChanged += (_, __) => OnLanguageChanged();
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

        public string TitleText => _localizationManager.GetString("Default_Title");
        public string DescriptionText => _localizationManager.GetString("Default_Description");
        public string TextLabel => _localizationManager.GetString("Default_TextLabel");
        public string NumberLabel => _localizationManager.GetString("Default_NumberLabel");
        public string FlagLabel => _localizationManager.GetString("Default_FlagLabel");
        public string FlagContent => _localizationManager.GetString("Default_FlagContent");
        public string SliderLabel => _localizationManager.GetString("Default_SliderLabel");

        private void OnLanguageChanged()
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
