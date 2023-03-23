using System.ComponentModel;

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
            OnPropertyChanged("UserId");
        }
    }
    public string FirstName
    {
        get => firstName;
        set
        {
            firstName = value;
            OnPropertyChanged("FirstName");
        }
    }
    public string LastName
    {
        get => lastName;
        set
        {
            lastName = value;
            OnPropertyChanged("LastName");
        }
    }
    public string City
    {
        get => city;
        set
        {
            city = value;
            OnPropertyChanged("City");
        }
    }
    public string State
    {
        get => state;
        set
        {
            state = value;
            OnPropertyChanged("State");
        }
    }
    public string Country
    {
        get => country;
        set
        {
            country = value;
            OnPropertyChanged("Country");
        }
    }

    #region INotifyPropertyChanged Members  

    public event PropertyChangedEventHandler PropertyChanged;

    private void OnPropertyChanged(string propertyName)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    #endregion

}