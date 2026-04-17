using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Kvalik26.Data;
using Kvalik26.Models;
using Kvalik26.Services;

namespace Kvalik26.Repositories;

public class ReviewRepository : IRepository<Review>
{
    private readonly AppDbContext _db;

    public ReviewRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Review?> GetByIdAsync(int id)
        => await _db.Reviews.FirstOrDefaultAsync(r => r.Id == id);

    public async Task<IEnumerable<Review>> GetAllAsync()
        => await _db.Reviews.ToListAsync();

    public async Task<Review> AddAsync(Review entity)
    {
        _db.Reviews.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Review entity)
    {
        _db.Reviews.Update(entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review != null)
        {
            _db.Reviews.Remove(review);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Review>> GetByServiceIdAsync(int serviceId)
        => await _db.Reviews.Where(r => r.ServiceId == serviceId).ToListAsync();

    public async Task<IEnumerable<Review>> GetByMasterIdAsync(int masterId)
        => await _db.Reviews.Where(r => r.MasterId == masterId).ToListAsync();
}
