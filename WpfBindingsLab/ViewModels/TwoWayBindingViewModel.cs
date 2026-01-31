using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfBindingsLab.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации двухсторонней привязки.
    /// </summary>
    public class TwoWayBindingViewModel : ViewModelBase
    {
        private string _userName = "Пользователь";
        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        private int _age = 25;
        public int Age
        {
            get => _age;
            set => SetProperty(ref _age, value);
        }

        private bool _isActive = true;
        public bool IsActive
        {
            get => _isActive;
            set => SetProperty(ref _isActive, value);
        }
    }
}
