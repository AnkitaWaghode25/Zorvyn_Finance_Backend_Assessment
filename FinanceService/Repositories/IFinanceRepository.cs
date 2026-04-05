using FinanceService.DTOs;
using FinanceService.Models;

namespace FinanceService.Repositories;

public interface IFinanceRepository : IRepository<FinancialRecord>
{
    Task<(IEnumerable<FinancialRecord> Records, int Total)> GetPagedAsync(FilterRecordDto filter);
}
