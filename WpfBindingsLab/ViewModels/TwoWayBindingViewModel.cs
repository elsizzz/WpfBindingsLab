using LocalizationLibrary;

namespace WpfBindingsLab.ViewModels
{
    public class TwoWayBindingViewModel : ViewModelBase
    {
        private readonly LocalizationService _localizationService;
        private string _userName = "Пользователь";
        private int _age = 25;
        private bool _isActive = true;

        public TwoWayBindingViewModel()
        {
            _localizationService = LocalizationService.Instance;
            _localizationService.LanguageChanged += (_, __) => RaiseLocalizationChanged();
        }

        public string UserName
        {
            get => _userName;
            set
            {
                if (SetProperty(ref _userName, value))
                {
                    OnPropertyChanged(nameof(UserNameMirrorLabel));
                }
            }
        }

        public int Age
        {
            get => _age;
            set
            {
                if (SetProperty(ref _age, value))
                {
                    OnPropertyChanged(nameof(AgeDisplay));
                }
            }
        }

        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (SetProperty(ref _isActive, value))
                {
                    OnPropertyChanged(nameof(IsActiveDisplay));
                }
            }
        }

        public string TitleText => _localizationService.GetString("TwoWay.Title");
        public string UserNameLabel => _localizationService.GetString("TwoWay.UserNameLabel");
        public string UserNameMirrorDescription => _localizationService.GetString("TwoWay.UserNameMirrorDescription");
        public string UserNameMirrorLabel => UserName;
        public string AgeLabel => _localizationService.GetString("TwoWay.AgeLabel");
        public string AgeDisplay => string.Format(_localizationService.GetString("TwoWay.AgeDisplayFormat"), Age);
        public string ActiveCheckBoxText => _localizationService.GetString("TwoWay.ActiveCheckBoxText");
        public string IsActiveDisplay => string.Format(_localizationService.GetString("TwoWay.IsActiveDisplayFormat"), IsActive);

        private void RaiseLocalizationChanged()
        {
            OnPropertyChanged(nameof(TitleText));
            OnPropertyChanged(nameof(UserNameLabel));
            OnPropertyChanged(nameof(UserNameMirrorDescription));
            OnPropertyChanged(nameof(AgeLabel));
            OnPropertyChanged(nameof(AgeDisplay));
            OnPropertyChanged(nameof(ActiveCheckBoxText));
            OnPropertyChanged(nameof(IsActiveDisplay));
        }
    }
}
