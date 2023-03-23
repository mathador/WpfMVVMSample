using System.Windows;
using WpfMVVMSample.Views;
using WpfMVVMSample.ViewModels;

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

        UserViewModel VM = new UserViewModel();
        MainWindow window = new MainWindow();
        window.DataContext = VM;
        window.Show();
    }
}
