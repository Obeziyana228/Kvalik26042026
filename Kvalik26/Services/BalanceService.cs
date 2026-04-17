using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Kvalik26.Models;
using Kvalik26.Repositories;

namespace Kvalik26.Services;

public class BalanceService : IBalanceService
{
    private readonly UserRepository _userRepo;
    private static readonly Regex CardRegex = new(@"^\d{16}$");

    public BalanceService(UserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public async Task<decimal> GetBalanceAsync(int userId)
    {
        var user = await _userRepo.GetByIdAsync(userId);
        return user?.Balance ?? 0m;
    }

    public async Task<Result<decimal>> TopUpAsync(int userId, decimal amount, string cardNumber, string expiry, string cvv)
    {
        if (amount <= 0)
            return Result<decimal>.Fail("Сумма должна быть больше нуля");

        if (!CardRegex.IsMatch(cardNumber))
            return Result<decimal>.Fail("Некорректный номер карты");

        var user = await _userRepo.GetByIdAsync(userId);
        if (user == null)
            return Result<decimal>.Fail("Пользователь не найден");

        user.Balance += amount;
        await _userRepo.UpdateAsync(user);
        return Result<decimal>.Ok(user.Balance);
    }
}
