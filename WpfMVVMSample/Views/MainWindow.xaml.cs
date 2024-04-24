using System.Windows;
using WpfMVVMSample.ViewModels;

namespace WpfMVVMSample.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public sealed partial class MainWindow : Window
{
    public MainWindow(UserViewModel userViewModel)
    {
        InitializeComponent();

        DataContext = userViewModel;
    }
}
