using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using WpfMVVMSample.Models;
using WpfMVVMSample.WPFHelpers;

namespace WpfMVVMSample.ViewModels;

class UsersViewModel
{
    public IList<UserViewModel> Users { get; set; } = default!;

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

    private ICommand mClearer = new Clearer();
    public ICommand ClearCommand
    {
        get
        {
            if (mClearer == null)
                mClearer = new Clearer();
            return mClearer;
        }
        set => mClearer = value;
    }

    private ICommand mLoader = new Loader();
    public ICommand LoadDataCommand
    {
        get
        {
            if (mLoader == null)
                mLoader = new Loader();
            return mLoader;
        }
        set => mLoader = value;
    }

    private class Updater : ICommand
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

    private class Clearer : ICommand
    {
        #region ICommand Members  

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public event EventHandler? CanExecuteChanged;

        public void Execute(object? parameter)
        {
            if (parameter is Grid grid)
            {
                foreach (var textBox in WPFTools.FindVisualChildren<TextBox>(grid))
                {
                    textBox.Clear();
                }
                var listView = WPFTools.FindVisualChildren<ListView>(grid).FirstOrDefault();
                listView?.UnselectAll();
            }
        }

        #endregion
    }

    private class Loader : ICommand
    {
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
                l.ItemsSource = new Users().LoadUsersFromDB()
                    .Select(u => new UserViewModel(u));
            }
        }

        #endregion
    }
}
