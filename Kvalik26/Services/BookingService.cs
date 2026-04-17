using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Kvalik26.Models;
using Kvalik26.Repositories;

namespace Kvalik26.Services;

public class BookingService : IBookingService
{
    private readonly BookingRepository _bookingRepo;
    private readonly QueueRepository _queueRepo;
    private readonly UserRepository _userRepo;
    private readonly ServiceRepository _serviceRepo;

    public BookingService(
        BookingRepository bookingRepo,
        QueueRepository queueRepo,
        UserRepository userRepo,
        ServiceRepository serviceRepo)
    {
        _bookingRepo = bookingRepo;
        _queueRepo = queueRepo;
        _userRepo = userRepo;
        _serviceRepo = serviceRepo;
    }

    public async Task<Result<Booking>> CreateBookingAsync(int userId, int serviceId, int masterId, DateTime scheduledAt)
    {
        var user = await _userRepo.GetByIdAsync(userId);
        if (user == null)
            return Result<Booking>.Fail("Пользователь не найден");

        var service = await _serviceRepo.GetByIdAsync(serviceId);
        if (service == null)
            return Result<Booking>.Fail("Услуга не найдена");

        if (user.Balance < service.Price)
            return Result<Booking>.Fail("Недостаточно средств");

        user.Balance -= service.Price;
        await _userRepo.UpdateAsync(user);

        var booking = new Booking
        {
            UserId = userId,
            ServiceId = serviceId,
            MasterId = masterId,
            ScheduledAt = scheduledAt,
            CreatedAt = DateTime.UtcNow,
            Status = "active"
        };
        var created = await _bookingRepo.AddAsync(booking);

        var queueNumber = await _queueRepo.GetNextQueueNumberAsync();
        var entry = new QueueEntry
        {
            BookingId = created.Id,
            QueueNumber = queueNumber
        };
        await _queueRepo.AddAsync(entry);

        return Result<Booking>.Ok(created);
    }

    public async Task<IEnumerable<Booking>> GetUserBookingsAsync(int userId)
        => await _bookingRepo.GetByUserIdAsync(userId);

    public async Task<IEnumerable<Booking>> GetMasterBookingsAsync(int masterId)
        => await _bookingRepo.GetByMasterIdAsync(masterId);

    public async Task<Result<Booking>> CompleteBookingAsync(int bookingId, int masterId)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId);
        if (booking == null)
            return Result<Booking>.Fail("Запись не найдена");
        if (booking.MasterId != masterId)
            return Result<Booking>.Fail("Нет доступа");
        if (booking.Status == "cancelled")
            return Result<Booking>.Fail("Запись отменена");
        if (booking.Status == "completed")
            return Result<Booking>.Fail("Запись уже завершена");

        booking.Status = "completed";
        await _bookingRepo.UpdateAsync(booking);
        return Result<Booking>.Ok(booking);
    }

    public async Task<Result<decimal>> CancelBookingByMasterAsync(int bookingId, int masterId)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId);
        if (booking == null)
            return Result<decimal>.Fail("Запись не найдена");
        if (booking.MasterId != masterId)
            return Result<decimal>.Fail("Нет доступа");
        if (booking.Status == "cancelled")
            return Result<decimal>.Fail("Запись уже отменена");

        var service = await _serviceRepo.GetByIdAsync(booking.ServiceId);
        var refund = service?.Price ?? 0;

        booking.Status = "cancelled";
        await _bookingRepo.UpdateAsync(booking);

        // Возврат клиенту
        var client = await _userRepo.GetByIdAsync(booking.UserId);
        if (client != null)
        {
            client.Balance += refund;
            await _userRepo.UpdateAsync(client);
        }

        return Result<decimal>.Ok(refund);
    }

    public async Task<Result<decimal>> CancelBookingAsync(int bookingId, int userId)
    {
        var booking = await _bookingRepo.GetByIdAsync(bookingId);
        if (booking == null)
            return Result<decimal>.Fail("Запись не найдена");
        if (booking.UserId != userId)
            return Result<decimal>.Fail("Нет доступа");
        if (booking.Status == "cancelled")
            return Result<decimal>.Fail("Запись уже отменена");
        if (booking.Status == "completed")
            return Result<decimal>.Fail("Нельзя отменить завершённую услугу");

        var service = await _serviceRepo.GetByIdAsync(booking.ServiceId);
        var refund = service?.Price ?? 0;

        booking.Status = "cancelled";
        await _bookingRepo.UpdateAsync(booking);

        var user = await _userRepo.GetByIdAsync(userId);
        if (user != null)
        {
            user.Balance += refund;
            await _userRepo.UpdateAsync(user);
        }

        return Result<decimal>.Ok(refund);
    }
}
