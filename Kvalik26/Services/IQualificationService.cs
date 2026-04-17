using Kvalik26.Models;

namespace Kvalik26.Services;

public interface IQualificationService
{
    Task<Result<QualificationRequest>> SubmitRequestAsync(int masterId);
    Task PromoteAsync(int masterId);
}
