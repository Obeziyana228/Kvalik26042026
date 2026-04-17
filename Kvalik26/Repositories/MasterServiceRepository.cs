using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Kvalik26.Data;
using Kvalik26.Models;
using Kvalik26.Services;

namespace Kvalik26.Repositories;

public class MasterServiceRepository : IRepository<MasterService>
{
    private readonly AppDbContextFactory _factory;

    public MasterServiceRepository(AppDbContextFactory factory)
    {
        _factory = factory;
    }

    public async Task<MasterService?> GetByIdAsync(int id)
    {
        using var db = _factory.Create();
        return await db.MasterServices
            .Include(ms => ms.Master).ThenInclude(m => m!.User)
            .Include(ms => ms.Service)
            .FirstOrDefaultAsync(ms => ms.Id == id);
    }

    public async Task<IEnumerable<MasterService>> GetAllAsync()
    {
        using var db = _factory.Create();
        return await db.MasterServices
            .Include(ms => ms.Master).ThenInclude(m => m!.User)
            .Include(ms => ms.Service)
            .ToListAsync();
    }

    public async Task<MasterService> AddAsync(MasterService entity)
    {
        using var db = _factory.Create();
        db.MasterServices.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(MasterService entity)
    {
        using var db = _factory.Create();
        db.MasterServices.Update(entity);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var db = _factory.Create();
        var ms = await db.MasterServices.FindAsync(id);
        if (ms != null)
        {
            db.MasterServices.Remove(ms);
            await db.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<MasterService>> GetByMasterIdAsync(int masterId)
    {
        using var db = _factory.Create();
        return await db.MasterServices
            .Include(ms => ms.Service)
            .Where(ms => ms.MasterId == masterId)
            .ToListAsync();
    }
}
