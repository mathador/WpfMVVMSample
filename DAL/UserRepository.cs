using Bogus;
using DAL.Models;
using System.Globalization;

namespace DAL;

public sealed class UserRepository
{
    private const int USERNUMBER = 100;

    public IList<User> GetUsers()
    {
        List<User> users = new();
        var faker = new Faker<User>(CultureInfo.CurrentCulture.TwoLetterISOLanguageName)
            .RuleFor(u => u.UserId, f => f.UniqueIndex)
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.City, f => f.Address.City())
            .RuleFor(u => u.State, f => f.Address.State())
            .RuleFor(u => u.Country, f => f.Address.Country());

        for (int i = 0; i < USERNUMBER; i++)
        {
            users.Add(faker.Generate());
        }
        return users;
    }
}