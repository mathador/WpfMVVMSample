using System;
using System.Windows;
using WpfMVVMSample.ViewModels;
using WpfMVVMSample.Views;

namespace WpfMVVMSample;

/// <summary>
/// Interaction logic for App.xaml
/// Exemple tiré de l'adresse : https://www.c-sharpcorner.com/UploadFile/raj1979/simple-mvvm-pattern-in-wpf/
/// </summary>
public sealed partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        DispatcherUnhandledException += OnDispatcherUnhandledException;

        using MainWindow mainWindow = new();
        mainWindow.DataContext = new MainWindowViewModel();
        mainWindow.ShowDialog();
    }

    private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        // Log or handle the exception
        MessageBox.Show("An unhandled exception occurred: " + e.ExceptionObject.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    private void OnDispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        // Log or handle the exception
        MessageBox.Show("An unhandled UI exception occurred: " + e.Exception.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
