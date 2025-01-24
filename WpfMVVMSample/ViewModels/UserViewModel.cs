using Bogus;
using System;
using System.Collections.Generic;
using System.Windows.Input;
using WpfMVVMSample.Models;

namespace WpfMVVMSample.ViewModels;

class UserViewModel
{
    private IList<User> _UsersList;

    public UserViewModel()
    {
        _UsersList = GenerateUsers(10); // Générer 10 utilisateurs
    }

    public IList<User> Users
    {
        get => _UsersList;
        set => _UsersList = value;
    }

    private ICommand mUpdater = new Updater();
    public ICommand UpdateCommand
    {
        get
        {
            if (mUpdater == null)
                mUpdater = new Updater();
            return mUpdater;
        }
        set => mUpdater = value;
    }

    private class Updater : ICommand
    {
        #region ICommand Members  

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public event EventHandler CanExecuteChanged;

        public void Execute(object parameter)
        {

        }

        #endregion
    }

    private IList<User> GenerateUsers(int count)
    {
        var faker = new Faker<User>()
            .RuleFor(u => u.UserId, f => f.IndexFaker + 1)
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.City, f => f.Address.City())
            .RuleFor(u => u.State, f => f.Address.StateAbbr())
            .RuleFor(u => u.Country, f => f.Address.Country());

        return faker.Generate(count);
    }
}
