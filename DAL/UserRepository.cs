using Bogus;
using DAL.Interfaces;
using DAL.Interfaces.Models;
using DAL.Models;
using System.Globalization;

namespace DAL;

internal sealed class UserRepository : IUserRepository
{
    private const int USERNUMBER = 100;

    public IList<IUser> GetUsers()
    {
        List<IUser> users = new();
        var faker = new Faker<User>(CultureInfo.CurrentCulture.TwoLetterISOLanguageName)
            .RuleFor(u => u.UserId, f => f.UniqueIndex)
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.City, f => f.Address.City())
            .RuleFor(u => u.State, f => f.Address.State())
            .RuleFor(u => u.Country, f => f.Address.Country());

        for (var i = 0; i < USERNUMBER; i++)
        {
            users.Add(faker.Generate());
        }
        return users;
    }
}