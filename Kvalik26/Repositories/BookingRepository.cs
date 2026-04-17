using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Kvalik26.Data;
using Kvalik26.Models;
using Kvalik26.Services;

namespace Kvalik26.Repositories;

public class BookingRepository : IRepository<Booking>
{
    private readonly AppDbContextFactory _factory;

    public BookingRepository(AppDbContextFactory factory)
    {
        _factory = factory;
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        using var db = _factory.Create();
        return await db.Bookings
            .Include(b => b.User)
            .Include(b => b.Master).ThenInclude(m => m!.User)
            .Include(b => b.Service)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IEnumerable<Booking>> GetAllAsync()
    {
        using var db = _factory.Create();
        return await db.Bookings
            .Include(b => b.User)
            .Include(b => b.Master).ThenInclude(m => m!.User)
            .Include(b => b.Service)
            .ToListAsync();
    }

    public async Task<Booking> AddAsync(Booking entity)
    {
        using var db = _factory.Create();
        db.Bookings.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Booking entity)
    {
        using var db = _factory.Create();
        db.Bookings.Update(entity);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var db = _factory.Create();
        var booking = await db.Bookings.FindAsync(id);
        if (booking != null)
        {
            db.Bookings.Remove(booking);
            await db.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Booking>> GetByUserIdAsync(int userId)
    {
        using var db = _factory.Create();
        return await db.Bookings
            .Include(b => b.Service)
            .Include(b => b.Master).ThenInclude(m => m!.User)
            .Where(b => b.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Booking>> GetByMasterIdAsync(int masterId)
    {
        using var db = _factory.Create();
        return await db.Bookings
            .Include(b => b.Service)
            .Include(b => b.User)
            .Where(b => b.MasterId == masterId)
            .ToListAsync();
    }
}
