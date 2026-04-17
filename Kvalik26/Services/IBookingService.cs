using System;
using System.Collections.Generic;
using Kvalik26.Models;

namespace Kvalik26.Services;

public interface IBookingService
{
    Task<Result<Booking>> CreateBookingAsync(int userId, int serviceId, int masterId, DateTime scheduledAt);
    Task<IEnumerable<Booking>> GetUserBookingsAsync(int userId);
    Task<IEnumerable<Booking>> GetMasterBookingsAsync(int masterId);
    Task<Result<decimal>> CancelBookingAsync(int bookingId, int userId);
    Task<Result<decimal>> CancelBookingByMasterAsync(int bookingId, int masterId);
    Task<Result<Booking>> CompleteBookingAsync(int bookingId, int masterId);
}
