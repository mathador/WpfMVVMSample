using Bogus;
using System;
using System.Collections.Generic;
using System.Windows.Input;
using WpfMVVMSample.Models;

namespace WpfMVVMSample.ViewModels;

class MainWindowViewModel
{
    public MainWindowViewModel()
    {
        var faker = new Faker<User>()
            .RuleFor(u => u.UserId, f => f.IndexFaker + 1)
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.City, f => f.Address.City())
            .RuleFor(u => u.State, f => f.Address.StateAbbr())
            .RuleFor(u => u.Country, f => f.Address.Country());

        Users = faker.Generate(10);
    }

    public IList<User> Users { get; set; }

    public User? SelectedUser { get; set; }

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

    private sealed class Updater : ICommand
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
}
