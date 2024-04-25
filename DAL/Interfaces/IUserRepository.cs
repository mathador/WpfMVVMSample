using DAL.Interfaces.Models;

namespace DAL.Interfaces;

public interface IUserRepository
{
    IList<IUser> GetUsers(uint nombreDeUser = 20);
}