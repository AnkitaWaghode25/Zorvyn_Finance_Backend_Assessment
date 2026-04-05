namespace FinanceService.DTOs;

public record CreateRecordDto(decimal Amount, string Type, string Category, DateTime Date, string? Notes);

public record UpdateRecordDto(decimal? Amount, string? Type, string? Category, DateTime? Date, string? Notes);

public record FilterRecordDto
{
    public string? Type { get; init; }
    public string? Category { get; init; }
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public string? Search { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

public record RecordResponseDto(Guid Id, decimal Amount, string Type, string Category,
    DateTime Date, string? Notes, Guid CreatedBy, DateTime CreatedAt);

public record PagedResponseDto<T>(IEnumerable<T> Data, int TotalCount, int Page, int PageSize, int TotalPages);
