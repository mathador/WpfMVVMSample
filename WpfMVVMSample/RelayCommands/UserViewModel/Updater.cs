using System;
using System.Windows.Input;

namespace WpfMVVMSample.ViewModels;

sealed partial class UserViewModel
{
    internal sealed class Updater : ICommand
    {
        #region ICommand Members  

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public event EventHandler? CanExecuteChanged;

        public void Execute(object? parameter)
        {

        }

        #endregion
    }
}
