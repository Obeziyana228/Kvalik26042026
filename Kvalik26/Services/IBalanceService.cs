using Kvalik26.Models;

namespace Kvalik26.Services;

public interface IBalanceService
{
    Task<decimal> GetBalanceAsync(int userId);
    Task<Result<decimal>> TopUpAsync(int userId, decimal amount, string cardNumber, string expiry, string cvv);
}
