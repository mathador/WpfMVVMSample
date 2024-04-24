using Microsoft.Extensions.DependencyInjection;
using WpfMVVMSample.Views;

namespace WpfMVVMSample.DI;

internal static class RegisterDependenciesHelper
{
    internal static IServiceCollection RegisterDependencies(this IServiceCollection services)
    {
        return services
            .AddSingleton<MainWindow>();
    }
}