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
        .ConfigureAppConfiguration(confBuilder =>
        {
            //confBuilder
            //.SetBasePath(ApplicationPath)
            //.AddJsonFile("appsettings.json", false, true);
        })
        .ConfigureServices((hostContext, services) =>
        {
            services
            .RegisterDependencies();
            //.AddSingleton(RTB_Console)
            //.AddOptions<Config>();
        })
        //.ConfigureLogging((hostContext, logging) =>
        //{
        //})
        //.UseSerilog((context, configuration) =>
        //{
        //    var outputTempl = context.Configuration.GetValue<string>($"{SERILOGRICHTEXTBOXPATH}:outputTemplate");
        //    var logLevel = context.Configuration.GetValue<LogEventLevel>($"{SERILOGRICHTEXTBOXPATH}:restrictedToMinimumLevel");

        //    configuration.ReadFrom
        //    .Configuration(context.Configuration)
        //    .WriteTo.RichTextBox(
        //        RTB_Console,
        //        theme: RichTextBoxConsoleTheme.Colored,
        //        outputTemplate: outputTempl,
        //        restrictedToMinimumLevel: logLevel
        //    )
        //    //.WriteTo.Map("SourceContext", (name, wt) => wt.File($"Logs/{name}.log"))
        //    ;
        //})
        .Build();

        //var _logger = host.Services.GetRequiredService<ILogger<App>>();
        //_logger.LogInformation($"Bienvenue dans le certiicateur");

        host.Services.GetRequiredService<MainWindow>().Show();
    }
}
