using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Kvalik26.Data;
using Kvalik26.Models;
using Kvalik26.Services;

namespace Kvalik26.Repositories;

public class MasterRepository : IRepository<Master>
{
    private readonly AppDbContextFactory _factory;

    public MasterRepository(AppDbContextFactory factory)
    {
        _factory = factory;
    }

    public async Task<Master?> GetByIdAsync(int id)
    {
        using var db = _factory.Create();
        return await db.Masters
            .Include(m => m.User)
            .Include(m => m.Qualification)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<IEnumerable<Master>> GetAllAsync()
    {
        using var db = _factory.Create();
        return await db.Masters
            .Include(m => m.User)
            .Include(m => m.Qualification)
            .ToListAsync();
    }

    public async Task<Master> AddAsync(Master entity)
    {
        using var db = _factory.Create();
        db.Masters.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Master entity)
    {
        using var db = _factory.Create();
        db.Masters.Update(entity);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var db = _factory.Create();
        var master = await db.Masters.FindAsync(id);
        if (master != null)
        {
            db.Masters.Remove(master);
            await db.SaveChangesAsync();
        }
    }

    public async Task<Master?> GetByUserIdAsync(int userId)
    {
        using var db = _factory.Create();
        return await db.Masters
            .Include(m => m.User)
            .Include(m => m.Qualification)
            .FirstOrDefaultAsync(m => m.UserId == userId);
    }
}
