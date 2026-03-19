using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using WpfBindingsLab.Services;

namespace WpfBindingsLab.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly LocalizationManager _localizationManager;
        private LanguageOption _selectedLanguage;

        public MainViewModel()
        {
            _localizationManager = LocalizationManager.Instance;
            _localizationManager.LanguageChanged += (_, __) => OnLanguageChanged();

            TwoWayBindingViewModel = new TwoWayBindingViewModel();
            OneTimeBindingViewModel = new OneTimeBindingViewModel();
            OneWayBindingViewModel = new OneWayBindingViewModel();
            DefaultBindingViewModel = new DefaultBindingViewModel();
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

        public LanguageOption SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (SetProperty(ref _selectedLanguage, value) && value != null)
                {
                    _localizationManager.SetLanguage(value.Code);
                }
            }
        }

        public ICommand ShowLocalizedMessageCommand { get; }

        public TwoWayBindingViewModel TwoWayBindingViewModel { get; }
        public OneTimeBindingViewModel OneTimeBindingViewModel { get; }
        public OneWayBindingViewModel OneWayBindingViewModel { get; }
        public DefaultBindingViewModel DefaultBindingViewModel { get; }
        public TriggersViewModel TriggersViewModel { get; }

        public string WindowTitle => _localizationManager.GetString("Main_WindowTitle");
        public string LanguageLabel => _localizationManager.GetString("Main_LanguageLabel");
        public string ShowMessageButtonText => _localizationManager.GetString("Main_ShowMessageButton");
        public string DefaultBindingTabHeader => _localizationManager.GetString("Tabs_DefaultBinding");
        public string TwoWayBindingTabHeader => _localizationManager.GetString("Tabs_TwoWayBinding");
        public string OneTimeBindingTabHeader => _localizationManager.GetString("Tabs_OneTimeBinding");
        public string OneWayBindingTabHeader => _localizationManager.GetString("Tabs_OneWayBinding");
        public string TriggersTabHeader => _localizationManager.GetString("Tabs_Triggers");

        private void ShowLocalizedMessage()
        {
            MessageBox.Show(
                _localizationManager.GetString("Runtime_MessageText"),
                _localizationManager.GetString("Runtime_MessageTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void OnLanguageChanged()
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
