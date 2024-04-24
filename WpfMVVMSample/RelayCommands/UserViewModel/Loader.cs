using DAL.Interfaces;
using System;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfMVVMSample.ViewModels;

public sealed class Loader : ICommand
{
    private readonly IUserRepository _userRepository;

    public Loader(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    #region ICommand Members  

    public bool CanExecute(object? parameter)
    {
        return true;
    }

    public event EventHandler? CanExecuteChanged;

    public void Execute(object? parameter)
    {
        if (parameter is ListView l)
        {
            l.ItemsSource = _userRepository.GetUsers();
        }
    }

    #endregion
}
