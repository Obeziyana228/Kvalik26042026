using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Kvalik26.Data;
using Kvalik26.Models;
using Kvalik26.Repositories;

namespace Kvalik26.Services;

public class QualificationService : IQualificationService
{
    private readonly QualificationRequestRepository _requestRepo;
    private readonly MasterRepository _masterRepo;
    private readonly AppDbContextFactory _factory;

    public QualificationService(
        QualificationRequestRepository requestRepo,
        MasterRepository masterRepo,
        AppDbContextFactory factory)
    {
        _requestRepo = requestRepo;
        _masterRepo = masterRepo;
        _factory = factory;
    }

    public async Task<Result<QualificationRequest>> SubmitRequestAsync(int masterId)
    {
        var hasPending = await _requestRepo.HasPendingRequestAsync(masterId);
        if (hasPending)
            return Result<QualificationRequest>.Fail("Заявка уже подана");

        var request = new QualificationRequest
        {
            MasterId = masterId,
            Status = "pending",
            CreatedAt = DateTime.UtcNow
        };

        var created = await _requestRepo.AddAsync(request);
        return Result<QualificationRequest>.Ok(created);
    }

    public async Task PromoteAsync(int masterId)
    {
        using var db = _factory.Create();

        var master = await db.Masters
            .Include(m => m.Qualification)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == masterId)
            ?? throw new InvalidOperationException($"Мастер с id={masterId} не найден");

        var currentLevel = master.Qualification?.Level ?? 1;
        var nextQualification = await db.Qualifications
            .AsNoTracking()
            .Where(q => q.Level == currentLevel + 1)
            .FirstOrDefaultAsync();

        if (nextQualification == null)
            throw new InvalidOperationException($"Нет квалификации выше уровня {currentLevel}. Мастер уже на максимуме.");

        await db.Database.ExecuteSqlRawAsync(
            @"UPDATE ""Masters"" SET ""QualificationId"" = {0} WHERE ""Id"" = {1}",
            nextQualification.Id, masterId);
    }
}
