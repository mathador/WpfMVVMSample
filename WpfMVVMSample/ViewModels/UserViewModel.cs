using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using WpfMVVMSample.Models;
using WpfMVVMSample.WPFHelpers;

namespace WpfMVVMSample.ViewModels;

class UserViewModel
{
    public IList<User> Users { get; set; } = default!;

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
                l.ItemsSource = new List<User>
                {
                    new User{UserId=1,FirstName="Raj",LastName="Beniwal",City="Delhi",State="DEL",Country="INDIA"},
                    new User{UserId=2,FirstName="Mark",LastName="henry",City="New York", State="NY", Country="USA"},
                    new User{UserId=3,FirstName="Mahesh",LastName="Chand",City="Philadelphia", State="PHL", Country="USA"},
                    new User{UserId=4,FirstName="Vikash",LastName="Nanda",City="Noida", State="UP", Country="INDIA"},
                    new User{UserId=5,FirstName="Harsh",LastName="Kumar",City="Ghaziabad", State="UP", Country="INDIA"},
                    new User{UserId=6,FirstName="Reetesh",LastName="Tomar",City="Mumbai", State="MP", Country="INDIA"},
                    new User{UserId=7,FirstName="Deven",LastName="Verma",City="Palwal", State="HP", Country="INDIA"},
                    new User{UserId=8,FirstName="Ravi",LastName="Taneja",City="Delhi", State="DEL", Country="INDIA"}
                };
            }
        }

        #endregion
    }
}
