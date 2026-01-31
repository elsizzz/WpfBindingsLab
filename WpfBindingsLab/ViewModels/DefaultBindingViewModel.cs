using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfBindingsLab.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации привязки по умолчанию (без указания Mode).
    /// </summary>
    public class DefaultBindingViewModel : ViewModelBase
    {
        private string _text = "Текст по умолчанию";
        public string Text
        {
            get => _text;
            set => SetProperty(ref _text, value);
        }

        private int _number = 42;
        public int Number
        {
            get => _number;
            set => SetProperty(ref _number, value);
        }

        private bool _flag = false;
        public bool Flag
        {
            get => _flag;
            set => SetProperty(ref _flag, value);
        }

        private double _value = 0.5;
        public double Value
        {
            get => _value;
            set => SetProperty(ref _value, value);
        }
    }
}
