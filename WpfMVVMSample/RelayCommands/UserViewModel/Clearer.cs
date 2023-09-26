using System;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using WpfMVVMSample.WPFHelpers;

namespace WpfMVVMSample.ViewModels;

partial class UserViewModel
{
    internal sealed class Clearer : ICommand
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
}
