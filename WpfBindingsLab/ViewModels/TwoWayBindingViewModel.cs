using WpfBindingsLab.Services;

namespace WpfBindingsLab.ViewModels
{
    public class TwoWayBindingViewModel : ViewModelBase
    {
        private readonly DictionaryLocalizationManager _localizationManager;
        private string _userName = "Пользователь";
        private int _age = 25;
        private bool _isActive = true;

        public TwoWayBindingViewModel()
        {
            _localizationManager = DictionaryLocalizationManager.Instance;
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

        public string UserNameMirrorLabel => UserName;
        public string AgeDisplay => string.Format(_localizationManager.GetString("TwoWay.AgeDisplayFormat"), Age);
        public string IsActiveDisplay => string.Format(_localizationManager.GetString("TwoWay.IsActiveDisplayFormat"), IsActive);

        public void NotifyLanguageChanged()
        {
            OnPropertyChanged(nameof(AgeDisplay));
            OnPropertyChanged(nameof(IsActiveDisplay));
        }
    }
}
