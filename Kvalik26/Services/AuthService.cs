using System;
using System.Threading.Tasks;
using Kvalik26.Models;
using Kvalik26.Repositories;

namespace Kvalik26.Services;

public class AuthService : IAuthService
{
    private readonly UserRepository _userRepo;

    public AuthService(UserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public async Task<User?> LoginAsync(string login, string password)
    {
        var user = await _userRepo.FindByLoginAsync(login);
        if (user == null) return null;
        return user.PasswordHash == password ? user : null;
    }

    public async Task<Result<User>> RegisterAsync(string firstName, string lastName, string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login))
            return Result<User>.Fail("Логин не может быть пустым");

        if (password.Length < 6)
            return Result<User>.Fail("Пароль должен содержать минимум 6 символов");

        var existing = await _userRepo.FindByLoginAsync(login);
        if (existing != null)
            return Result<User>.Fail("Логин уже занят");

        var user = new User
        {
            RoleId = 1,
            FirstName = firstName,
            LastName = lastName,
            Login = login,
            PasswordHash = password,
            Balance = 0,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _userRepo.AddAsync(user);
        return Result<User>.Ok(created);
    }
}
