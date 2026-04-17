using Kvalik26.Models;

namespace Kvalik26.Services;

public interface IAuthService
{
    Task<User?> LoginAsync(string login, string password);
    Task<Result<User>> RegisterAsync(string firstName, string lastName, string login, string password);
}
