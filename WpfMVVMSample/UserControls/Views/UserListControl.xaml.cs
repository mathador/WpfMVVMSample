using System.Windows;
using System.Windows.Controls;
using WpfMVVMSample.Models;

namespace WpfMVVMSample.UserControls.Views;
/// <summary>
/// Logique d'interaction pour UserListControl.xaml
/// </summary>
public partial class UserListControl : UserControl
{
    public UserListControl()
    {
        InitializeComponent();
    }

    public static readonly DependencyProperty SelectedUserProperty =
    DependencyProperty.Register("SelectedUser", typeof(User), typeof(UserListControl), new PropertyMetadata(null));

    public User SelectedUser
    {
        get { return (User)GetValue(SelectedUserProperty); }
        set { SetValue(SelectedUserProperty, value); }
    }
}
