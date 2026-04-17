using System;
using System.Linq;
using System.Threading.Tasks;
using Kvalik26.Models;
using Kvalik26.Repositories;

namespace Kvalik26.Services;

public class ReviewService : IReviewService
{
    private readonly ReviewRepository _reviewRepo;
    private readonly BookingRepository _bookingRepo;

    public ReviewService(ReviewRepository reviewRepo, BookingRepository bookingRepo)
    {
        _reviewRepo = reviewRepo;
        _bookingRepo = bookingRepo;
    }

    public async Task<Result<Review>> AddReviewAsync(int userId, int? serviceId, int? masterId, int rating, string comment)
    {
        if (rating < 1 || rating > 5)
            return Result<Review>.Fail("Оценка должна быть от 1 до 5");

        // Проверяем что у пользователя есть запись на эту услугу/мастера
        var bookings = await _bookingRepo.GetByUserIdAsync(userId);
        var hasBooking = bookings.Any(b =>
            b.Status != "cancelled" &&
            (serviceId.HasValue && b.ServiceId == serviceId.Value ||
             masterId.HasValue && b.MasterId == masterId.Value));

        if (!hasBooking)
            return Result<Review>.Fail("Вы можете оставить отзыв только после записи на услугу");

        var review = new Review
        {
            UserId = userId,
            ServiceId = serviceId,
            MasterId = masterId,
            Rating = rating,
            Comment = comment,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _reviewRepo.AddAsync(review);
        return Result<Review>.Ok(created);
    }

    public async Task<double> GetAverageRatingAsync(int? serviceId, int? masterId)
    {
        IEnumerable<Review> reviews;

        if (serviceId.HasValue)
            reviews = await _reviewRepo.GetByServiceIdAsync(serviceId.Value);
        else if (masterId.HasValue)
            reviews = await _reviewRepo.GetByMasterIdAsync(masterId.Value);
        else
            reviews = await _reviewRepo.GetAllAsync();

        var list = reviews.ToList();
        return list.Count == 0 ? 0.0 : list.Average(r => r.Rating);
    }

    public async Task<IEnumerable<Review>> GetReviewsAsync(int? serviceId, int? masterId)
    {
        if (serviceId.HasValue)
            return await _reviewRepo.GetByServiceIdAsync(serviceId.Value);
        if (masterId.HasValue)
            return await _reviewRepo.GetByMasterIdAsync(masterId.Value);
        return await _reviewRepo.GetAllAsync();
    }
}
