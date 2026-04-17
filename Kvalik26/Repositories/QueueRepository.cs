using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Kvalik26.Data;
using Kvalik26.Models;
using Kvalik26.Services;

namespace Kvalik26.Repositories;

public class QueueRepository : IRepository<QueueEntry>
{
    private readonly AppDbContext _db;

    public QueueRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<QueueEntry?> GetByIdAsync(int id)
        => await _db.QueueEntries.Include(q => q.Booking).FirstOrDefaultAsync(q => q.Id == id);

    public async Task<IEnumerable<QueueEntry>> GetAllAsync()
        => await _db.QueueEntries.Include(q => q.Booking).ToListAsync();

    public async Task<QueueEntry> AddAsync(QueueEntry entity)
    {
        _db.QueueEntries.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(QueueEntry entity)
    {
        _db.QueueEntries.Update(entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entry = await _db.QueueEntries.FindAsync(id);
        if (entry != null)
        {
            _db.QueueEntries.Remove(entry);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<int> GetNextQueueNumberAsync()
    {
        var max = await _db.QueueEntries.MaxAsync(q => (int?)q.QueueNumber) ?? 0;
        return max + 1;
    }
}
