using System.Windows.Controls;
using WpfMVVMSample.ViewModels;

namespace WpfMVVMSample.Views;
/// <summary>
/// Logique d'interaction pour UserFormControl.xaml
/// </summary>
public partial class UserFormControl : UserControl
{
    public UserFormControl()
    {
        InitializeComponent();
        DataContext = new UserViewModel();
    }
}
