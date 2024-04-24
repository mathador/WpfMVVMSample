namespace DAL.Interfaces.Models;

public interface IUser
{
    string? City { get; set; }
    string? Country { get; set; }
    string? FirstName { get; set; }
    string? LastName { get; set; }
    string? State { get; set; }
    int UserId { get; set; }
}