namespace DashboardService.DTOs;

public record SummaryResponseDto(decimal TotalIncome, decimal TotalExpense, decimal NetBalance,
    int RecordCount, DateTime? PeriodFrom, DateTime? PeriodTo);

public record CategoryTotalDto(string Category, decimal Total, string Type, decimal Percentage);

public record TrendDto(string Period, decimal TotalIncome, decimal TotalExpense, decimal NetBalance);

public record RecentActivityDto(Guid Id, decimal Amount, string Type, string Category,
    DateTime Date, string? Notes);

// Internal record used to call FinanceService
public record FinanceRecordDto(Guid Id, decimal Amount, string Type, string Category,
    DateTime Date, string? Notes, Guid CreatedBy, DateTime CreatedAt);

public record PagedResponseDto<T>(IEnumerable<T> Data, int TotalCount, int Page, int PageSize, int TotalPages);
