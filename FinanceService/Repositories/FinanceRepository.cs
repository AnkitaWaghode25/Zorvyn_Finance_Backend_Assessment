using FinanceService.Data;
using FinanceService.DTOs;
using FinanceService.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceService.Repositories;

public class FinanceRepository(FinanceDbContext db) : IFinanceRepository
{
    public async Task<FinancialRecord?> GetByIdAsync(Guid id) =>
        await db.FinancialRecords.FindAsync(id);

    public async Task<(IEnumerable<FinancialRecord> Records, int Total)> GetPagedAsync(FilterRecordDto filter)
    {
        var query = db.FinancialRecords.AsQueryable();

        if (!string.IsNullOrEmpty(filter.Type))
            query = query.Where(r => r.Type == filter.Type);

        if (!string.IsNullOrEmpty(filter.Category))
            query = query.Where(r => r.Category.ToLower().Contains(filter.Category.ToLower()));

        if (filter.StartDate.HasValue)
            query = query.Where(r => r.Date >= filter.StartDate.Value);

        if (filter.EndDate.HasValue)
            query = query.Where(r => r.Date <= filter.EndDate.Value);

        if (!string.IsNullOrEmpty(filter.Search))
            query = query.Where(r =>
                (r.Notes != null && r.Notes.ToLower().Contains(filter.Search.ToLower())) ||
                r.Category.ToLower().Contains(filter.Search.ToLower()));

        var total = await query.CountAsync();
        var records = await query
            .OrderByDescending(r => r.Date)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (records, total);
    }

    public async Task AddAsync(FinancialRecord entity) => await db.FinancialRecords.AddAsync(entity);

    public async Task SaveChangesAsync() => await db.SaveChangesAsync();
}
