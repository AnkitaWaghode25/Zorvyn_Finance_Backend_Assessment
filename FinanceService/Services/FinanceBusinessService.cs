using FinanceService.DTOs;
using FinanceService.Models;
using FinanceService.Repositories;

namespace FinanceService.Services;

public class FinanceBusinessService(IFinanceRepository financeRepository, ILogger<FinanceBusinessService> logger)
{
    public async Task<PagedResponseDto<RecordResponseDto>> GetAllAsync(FilterRecordDto filter)
    {
        var (records, total) = await financeRepository.GetPagedAsync(filter);
        return new PagedResponseDto<RecordResponseDto>(
            records.Select(ToDto),
            total, filter.Page, filter.PageSize,
            (int)Math.Ceiling(total / (double)filter.PageSize));
    }

    public async Task<RecordResponseDto> GetByIdAsync(Guid id)
    {
        var record = await financeRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Record {id} not found.");
        return ToDto(record);
    }

    public async Task<RecordResponseDto> CreateAsync(CreateRecordDto dto, Guid userId)
    {
        var record = new FinancialRecord
        {
            Amount = dto.Amount,
            Type = dto.Type,
            Category = dto.Category,
            Date = dto.Date,
            Notes = dto.Notes,
            CreatedBy = userId
        };

        await financeRepository.AddAsync(record);
        await financeRepository.SaveChangesAsync();
        logger.LogInformation("Record created: {Id} by user {UserId}", record.Id, userId);
        return ToDto(record);
    }

    public async Task<RecordResponseDto> UpdateAsync(Guid id, UpdateRecordDto dto)
    {
        var record = await financeRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Record {id} not found.");

        if (dto.Amount.HasValue) record.Amount = dto.Amount.Value;
        if (dto.Type != null) record.Type = dto.Type;
        if (dto.Category != null) record.Category = dto.Category;
        if (dto.Date.HasValue) record.Date = dto.Date.Value;
        if (dto.Notes != null) record.Notes = dto.Notes;
        record.UpdatedAt = DateTime.UtcNow;

        await financeRepository.SaveChangesAsync();
        logger.LogInformation("Record updated: {Id}", id);
        return ToDto(record);
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        var record = await financeRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Record {id} not found.");
        record.IsDeleted = true;
        record.UpdatedAt = DateTime.UtcNow;
        await financeRepository.SaveChangesAsync();
        logger.LogInformation("Record soft-deleted: {Id}", id);
    }

    private static RecordResponseDto ToDto(FinancialRecord r) =>
        new(r.Id, r.Amount, r.Type, r.Category, r.Date, r.Notes, r.CreatedBy, r.CreatedAt);
}
