using Kvalik26.Models;

namespace Kvalik26.Services;

public interface IReviewService
{
    Task<Result<Review>> AddReviewAsync(int userId, int? serviceId, int? masterId, int rating, string comment);
    Task<double> GetAverageRatingAsync(int? serviceId, int? masterId);
    Task<IEnumerable<Review>> GetReviewsAsync(int? serviceId, int? masterId);
}
