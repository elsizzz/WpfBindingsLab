using System.Windows;
using WpfBindingsLab.ViewModels;

namespace WpfBindingsLab
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
