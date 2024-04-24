using DAL;
using Microsoft.Extensions.DependencyInjection;
using WpfMVVMSample.ViewModels;
using WpfMVVMSample.Views;

namespace WpfMVVMSample.DI;

internal static class RegisterDependenciesHelper
{
    internal static IServiceCollection RegisterDependencies(this IServiceCollection services)
    {
        return services
            .RegisterDependenciesForDal()
            .AddSingleton<Loader>()
            .AddSingleton<UserViewModel>()
            .AddSingleton<MainWindow>();
    }
}