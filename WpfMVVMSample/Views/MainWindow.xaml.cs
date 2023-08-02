using System.Windows;
using WpfMVVMSample.ViewModels;

namespace WpfMVVMSample.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        new UsersViewModel().LoadDataCommand.Execute(UserGrid);
    }
}
