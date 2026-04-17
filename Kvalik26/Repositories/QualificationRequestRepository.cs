using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Kvalik26.Data;
using Kvalik26.Models;
using Kvalik26.Services;

namespace Kvalik26.Repositories;

public class QualificationRequestRepository : IRepository<QualificationRequest>
{
    private readonly AppDbContextFactory _factory;

    public QualificationRequestRepository(AppDbContextFactory factory)
    {
        _factory = factory;
    }

    public async Task<QualificationRequest?> GetByIdAsync(int id)
    {
        using var db = _factory.Create();
        return await db.QualificationRequests
            .Include(q => q.Master).ThenInclude(m => m!.User)
            .Include(q => q.Master).ThenInclude(m => m!.Qualification)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<IEnumerable<QualificationRequest>> GetAllAsync()
    {
        using var db = _factory.Create();
        return await db.QualificationRequests
            .Include(q => q.Master).ThenInclude(m => m!.User)
            .Include(q => q.Master).ThenInclude(m => m!.Qualification)
            .ToListAsync();
    }

    public async Task<QualificationRequest> AddAsync(QualificationRequest entity)
    {
        using var db = _factory.Create();
        db.QualificationRequests.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(QualificationRequest entity)
    {
        using var db = _factory.Create();
        db.QualificationRequests.Update(entity);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var db = _factory.Create();
        var req = await db.QualificationRequests.FindAsync(id);
        if (req != null)
        {
            db.QualificationRequests.Remove(req);
            await db.SaveChangesAsync();
        }
    }

    public async Task<bool> HasPendingRequestAsync(int masterId)
    {
        using var db = _factory.Create();
        return await db.QualificationRequests
            .AnyAsync(q => q.MasterId == masterId && q.Status == "pending");
    }
}
