using WpfBindingsLab.Services;

namespace WpfBindingsLab.ViewModels
{
    public class TwoWayBindingViewModel : ViewModelBase
    {
        private readonly LocalizationManager _localizationManager;
        private string _userName = "Пользователь";
        private int _age = 25;
        private bool _isActive = true;

        public TwoWayBindingViewModel()
        {
            _localizationManager = LocalizationManager.Instance;
            _localizationManager.LanguageChanged += (_, __) => OnLanguageChanged();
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

        public string TitleText => _localizationManager.GetString("TwoWay_Title");
        public string UserNameLabel => _localizationManager.GetString("TwoWay_UserNameLabel");
        public string UserNameMirrorDescription => _localizationManager.GetString("TwoWay_UserNameMirrorDescription");
        public string UserNameMirrorLabel => UserName;
        public string AgeLabel => _localizationManager.GetString("TwoWay_AgeLabel");
        public string AgeDisplay => string.Format(_localizationManager.GetString("TwoWay_AgeDisplayFormat"), Age);
        public string ActiveCheckBoxText => _localizationManager.GetString("TwoWay_ActiveCheckBoxText");
        public string IsActiveDisplay => string.Format(_localizationManager.GetString("TwoWay_IsActiveDisplayFormat"), IsActive);

        private void OnLanguageChanged()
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
