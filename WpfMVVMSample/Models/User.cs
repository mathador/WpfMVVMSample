using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfMVVMSample.Models;

public class User : INotifyPropertyChanged
{
    private int userId;
    private string firstName = string.Empty;
    private string lastName = string.Empty;
    private string city = string.Empty;
    private string state = string.Empty;
    private string country = string.Empty;

    public int UserId
    {
        get => userId;
        set
        {
            userId = value;
            OnPropertyChanged();
        }
    }
    public string FirstName
    {
        get => firstName;
        set
        {
            firstName = value;
            OnPropertyChanged();
        }
    }
    public string LastName
    {
        get => lastName;
        set
        {
            lastName = value;
            OnPropertyChanged();
        }
    }
    public string City
    {
        get => city;
        set
        {
            city = value;
            OnPropertyChanged();
        }
    }
    public string State
    {
        get => state;
        set
        {
            state = value;
            OnPropertyChanged();
        }
    }
    public string Country
    {
        get => country;
        set
        {
            country = value;
            OnPropertyChanged();
        }
    }

    #region INotifyPropertyChanged Members  

    public event PropertyChangedEventHandler PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    #endregion
}
