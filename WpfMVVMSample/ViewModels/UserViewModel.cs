using WpfMVVMSample.Models;

namespace WpfMVVMSample.ViewModels;

public class UserViewModel : ViewModelBase
{
    private int userId;
    private string firstName = string.Empty;
    private string lastName = string.Empty;
    private string city = string.Empty;
    private string state = string.Empty;
    private string country = string.Empty;

    public UserViewModel(User u)
    {
        FirstName = u.FirstName;
        UserId = u.UserId;
        LastName = u.LastName;
        City = u.City;
        State = u.State;
        Country = u.Country;
    }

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
}