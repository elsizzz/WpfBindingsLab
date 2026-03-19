using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using WpfBindingsLab.Services;

namespace WpfBindingsLab.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly DictionaryLocalizationManager _localizationManager;
        private LanguageOption _selectedLanguage;

        public MainViewModel()
        {
            _localizationManager = DictionaryLocalizationManager.Instance;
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
        public TwoWayBindingViewModel TwoWayBindingViewModel { get; }
        public OneTimeBindingViewModel OneTimeBindingViewModel { get; }
        public OneWayBindingViewModel OneWayBindingViewModel { get; }
        public DefaultBindingViewModel DefaultBindingViewModel { get; }
        public TriggersViewModel TriggersViewModel { get; }
        public ICommand ShowLocalizedMessageCommand { get; }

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

        private void ShowLocalizedMessage()
        {
            MessageBox.Show(
                _localizationManager.GetString("Runtime.MessageText"),
                _localizationManager.GetString("Runtime.MessageTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void OnLanguageChanged()
        {
            TwoWayBindingViewModel.NotifyLanguageChanged();
            OneTimeBindingViewModel.NotifyLanguageChanged();
            OneWayBindingViewModel.NotifyLanguageChanged();
            DefaultBindingViewModel.NotifyLanguageChanged();
        }
    }
}
