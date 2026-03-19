using System;
using System.Windows.Threading;
using LocalizationLibrary;

namespace WpfBindingsLab.ViewModels
{
    public class OneWayBindingViewModel : ViewModelBase, IDisposable
    {
        private readonly LocalizationService _localizationService;
        private string _currentTime;
        private readonly DispatcherTimer _timer;

        public OneWayBindingViewModel()
        {
            _localizationService = LocalizationService.Instance;
            _localizationService.LanguageChanged += (_, __) => RaiseLocalizationChanged();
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

        public string TitleText => _localizationService.GetString("OneWay.Title");
        public string DescriptionText => _localizationService.GetString("OneWay.Description");
        public string CurrentTimeLabel => _localizationService.GetString("OneWay.CurrentTimeLabel");

        public void Dispose()
        {
            _timer?.Stop();
        }

        private void RaiseLocalizationChanged()
        {
            OnPropertyChanged(nameof(TitleText));
            OnPropertyChanged(nameof(DescriptionText));
            OnPropertyChanged(nameof(CurrentTimeLabel));
        }
    }
}
