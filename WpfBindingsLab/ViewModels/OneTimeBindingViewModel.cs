namespace WpfBindingsLab.ViewModels
{
    public class OneTimeBindingViewModel : ViewModelBase
    {
        private string _initialValue = "Начальное значение (загружается один раз)";

        public string InitialValue
        {
            get => _initialValue;
            set => SetProperty(ref _initialValue, value);
        }

        public void NotifyLanguageChanged()
        {
        }
    }
}
