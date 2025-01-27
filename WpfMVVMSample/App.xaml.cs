using System.Windows;
using WpfMVVMSample.ViewModels;
using WpfMVVMSample.Views;

namespace WpfMVVMSample;

/// <summary>
/// Interaction logic for App.xaml
/// Exemple tiré de l'adresse : https://www.c-sharpcorner.com/UploadFile/raj1979/simple-mvvm-pattern-in-wpf/
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        MainWindow window = new();
        window.DataContext = new MainWindowModel();
        window.Show();
    }
}
