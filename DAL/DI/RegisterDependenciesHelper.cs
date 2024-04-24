using DAL.Interfaces;
using DAL.Interfaces.Models;
using DAL.Models;
using Microsoft.Extensions.DependencyInjection;

namespace DAL;

public static class RegisterDependenciesHelper
{
    public static IServiceCollection RegisterDependenciesForDal(this IServiceCollection services)
    {
        return services
            .AddTransient<IUser, User>()
            .AddSingleton<IUserRepository, UserRepository>();
    }
}