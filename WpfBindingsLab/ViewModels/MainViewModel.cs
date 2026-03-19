using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using LocalizationLibrary;

namespace WpfBindingsLab.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly LocalizationService _localizationService;
        private LanguageOption _selectedLanguage;

        public MainViewModel()
        {
            _localizationService = LocalizationService.Instance;
            _localizationService.LanguageChanged += (_, __) => RaiseLocalizationChanged();

            DefaultBindingViewModel = new DefaultBindingViewModel();
            TwoWayBindingViewModel = new TwoWayBindingViewModel();
            OneTimeBindingViewModel = new OneTimeBindingViewModel();
            OneWayBindingViewModel = new OneWayBindingViewModel();
            TriggersViewModel = new TriggersViewModel();

            Languages = new ObservableCollection<LanguageOption>
            {
                new LanguageOption("ru", "Русский"),
                new LanguageOption("en", "English")
            };

            ShowLocalizedMessageCommand = new RelayCommand(ShowLocalizedMessage);
            SelectedLanguage = Languages[0];
        }

        public ObservableCollection<LanguageOption> Languages { get; }
        public ICommand ShowLocalizedMessageCommand { get; }
        public DefaultBindingViewModel DefaultBindingViewModel { get; }
        public TwoWayBindingViewModel TwoWayBindingViewModel { get; }
        public OneTimeBindingViewModel OneTimeBindingViewModel { get; }
        public OneWayBindingViewModel OneWayBindingViewModel { get; }
        public TriggersViewModel TriggersViewModel { get; }

        public LanguageOption SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (SetProperty(ref _selectedLanguage, value) && value != null)
                {
                    _localizationService.SetLanguage(value.Code);
                }
            }
        }

        public string WindowTitle => _localizationService.GetString("Main.WindowTitle");
        public string LanguageLabel => _localizationService.GetString("Main.LanguageLabel");
        public string ShowMessageButtonText => _localizationService.GetString("Main.ShowMessageButton");
        public string DefaultBindingTabHeader => _localizationService.GetString("Tabs.DefaultBinding");
        public string TwoWayBindingTabHeader => _localizationService.GetString("Tabs.TwoWayBinding");
        public string OneTimeBindingTabHeader => _localizationService.GetString("Tabs.OneTimeBinding");
        public string OneWayBindingTabHeader => _localizationService.GetString("Tabs.OneWayBinding");
        public string TriggersTabHeader => _localizationService.GetString("Tabs.Triggers");

        private void ShowLocalizedMessage()
        {
            MessageBox.Show(
                _localizationService.GetString("Runtime.MessageText"),
                _localizationService.GetString("Runtime.MessageTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void RaiseLocalizationChanged()
        {
            OnPropertyChanged(nameof(WindowTitle));
            OnPropertyChanged(nameof(LanguageLabel));
            OnPropertyChanged(nameof(ShowMessageButtonText));
            OnPropertyChanged(nameof(DefaultBindingTabHeader));
            OnPropertyChanged(nameof(TwoWayBindingTabHeader));
            OnPropertyChanged(nameof(OneTimeBindingTabHeader));
            OnPropertyChanged(nameof(OneWayBindingTabHeader));
            OnPropertyChanged(nameof(TriggersTabHeader));
        }
    }
}
