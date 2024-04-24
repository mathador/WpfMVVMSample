using DAL;
using System;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfMVVMSample.ViewModels;

sealed partial class UserViewModel
{
    internal sealed class Loader : ICommand
    {
        private readonly UserRepository _userRepository;

        public Loader()
        {
            _userRepository = new UserRepository();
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
}
