using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using WpfMVVMSample.DI;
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

        var host = Host.CreateDefaultBuilder()
        .ConfigureServices((hostContext, services) =>
        {
            services
            .RegisterDependencies();
        })
        .Build();

        host.Services.GetRequiredService<MainWindow>().Show();
    }
}
