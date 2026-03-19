using System.Windows;
using WpfBindingsLab.Services;

namespace WpfBindingsLab
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DictionaryLocalizationManager.Instance.Initialize();
        }
    }
}
