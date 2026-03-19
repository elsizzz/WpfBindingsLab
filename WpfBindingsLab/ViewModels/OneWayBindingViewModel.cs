using System;
using System.Windows.Threading;
using WpfBindingsLab.Services;

namespace WpfBindingsLab.ViewModels
{
    public class OneWayBindingViewModel : ViewModelBase, IDisposable
    {
        private readonly LocalizationManager _localizationManager;
        private string _currentTime;
        private readonly DispatcherTimer _timer;

        public OneWayBindingViewModel()
        {
            _localizationManager = LocalizationManager.Instance;
            _localizationManager.LanguageChanged += (_, __) => OnLanguageChanged();
            _currentTime = DateTime.Now.ToString("HH:mm:ss");
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += (s, e) => CurrentTime = DateTime.Now.ToString("HH:mm:ss");
            _timer.Start();
        }

        public string CurrentTime
        {
            get => _currentTime;
            set => SetProperty(ref _currentTime, value);
        }

        public string TitleText => _localizationManager.GetString("OneWay_Title");
        public string DescriptionText => _localizationManager.GetString("OneWay_Description");
        public string CurrentTimeLabel => _localizationManager.GetString("OneWay_CurrentTimeLabel");

        public void Dispose()
        {
            _timer?.Stop();
        }

        private void OnLanguageChanged()
        {
            OnPropertyChanged(nameof(TitleText));
            OnPropertyChanged(nameof(DescriptionText));
            OnPropertyChanged(nameof(CurrentTimeLabel));
        }
    }
}
