using Bogus;
using DAL.Interfaces;
using DAL.Interfaces.Models;
using DAL.Models;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace DAL;

internal sealed class UserRepository : IUserRepository
{
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(ILogger<UserRepository> logger)
    {
        _logger = logger;
    }

    public IList<IUser> GetUsers(uint nombreDeUser = 20)
    {
        _logger.LogDebug("Demande d'une liste de {0} utilisateur(s).", nombreDeUser);
        List<IUser> users = new();
        var faker = new Faker<User>(CultureInfo.CurrentCulture.TwoLetterISOLanguageName)
            .RuleFor(u => u.UserId, f => f.UniqueIndex)
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.City, f => f.Address.City())
            .RuleFor(u => u.State, f => f.Address.State())
            .RuleFor(u => u.Country, f => f.Address.Country());

        for (var i = 0; i < nombreDeUser; i++)
        {
            users.Add(faker.Generate());
        }
        return users;
        //return (IList<IUser>)faker.Generate((int)nombreDeUser);
    }
}