using System.Net.Http.Headers;
using System.Text.Json;
using DashboardService.DTOs;
using Microsoft.AspNetCore.Http;

namespace DashboardService.Services;

public class DashboardBusinessService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor,
    IConfiguration config, ILogger<DashboardBusinessService> logger)
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    private async Task<List<FinanceRecordDto>> FetchAllRecordsAsync()
    {
        var token = httpContextAccessor.HttpContext?.Request.Headers["Authorization"]
            .ToString().Replace("Bearer ", "");
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var financeUrl = config["Services:FinanceService"];
        var allRecords = new List<FinanceRecordDto>();
        int page = 1;

        while (true)
        {
            var response = await httpClient.GetAsync($"{financeUrl}/api/finance?page={page}&pageSize=100");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var paged = JsonSerializer.Deserialize<PagedResponseDto<FinanceRecordDto>>(content, JsonOpts);

            if (paged?.Data == null || !paged.Data.Any()) break;
            allRecords.AddRange(paged.Data);
            if (allRecords.Count >= paged.TotalCount) break;
            page++;
        }

        logger.LogInformation("Fetched {Count} records from FinanceService", allRecords.Count);
        return allRecords;
    }

    public async Task<SummaryResponseDto> GetSummaryAsync(DateTime? from, DateTime? to)
    {
        var records = await FetchAllRecordsAsync();

        if (from.HasValue) records = records.Where(r => r.Date >= from.Value).ToList();
        if (to.HasValue) records = records.Where(r => r.Date <= to.Value).ToList();

        var income = records.Where(r => r.Type == "income").Sum(r => r.Amount);
        var expense = records.Where(r => r.Type == "expense").Sum(r => r.Amount);

        return new SummaryResponseDto(income, expense, income - expense, records.Count, from, to);
    }

    public async Task<List<CategoryTotalDto>> GetCategoryTotalsAsync(DateTime? from, DateTime? to)
    {
        var records = await FetchAllRecordsAsync();

        if (from.HasValue) records = records.Where(r => r.Date >= from.Value).ToList();
        if (to.HasValue) records = records.Where(r => r.Date <= to.Value).ToList();

        var grandTotal = records.Sum(r => r.Amount);

        return records
            .GroupBy(r => new { r.Category, r.Type })
            .Select(g => new CategoryTotalDto(
                g.Key.Category,
                g.Sum(r => r.Amount),
                g.Key.Type,
                grandTotal > 0 ? Math.Round(g.Sum(r => r.Amount) / grandTotal * 100, 2) : 0))
            .OrderByDescending(c => c.Total)
            .ToList();
    }

    public async Task<List<TrendDto>> GetTrendsAsync(string period)
    {
        var records = await FetchAllRecordsAsync();

        if (period == "weekly")
        {
            return records
                .GroupBy(r => $"{r.Date.Year}-W{System.Globalization.ISOWeek.GetWeekOfYear(r.Date):D2}")
                .OrderBy(g => g.Key)
                .Select(g => new TrendDto(
                    g.Key,
                    g.Where(r => r.Type == "income").Sum(r => r.Amount),
                    g.Where(r => r.Type == "expense").Sum(r => r.Amount),
                    g.Where(r => r.Type == "income").Sum(r => r.Amount) -
                    g.Where(r => r.Type == "expense").Sum(r => r.Amount)))
                .ToList();
        }

        return records
            .GroupBy(r => r.Date.ToString("yyyy-MM"))
            .OrderBy(g => g.Key)
            .Select(g => new TrendDto(
                g.Key,
                g.Where(r => r.Type == "income").Sum(r => r.Amount),
                g.Where(r => r.Type == "expense").Sum(r => r.Amount),
                g.Where(r => r.Type == "income").Sum(r => r.Amount) -
                g.Where(r => r.Type == "expense").Sum(r => r.Amount)))
            .ToList();
    }

    public async Task<List<RecentActivityDto>> GetRecentActivityAsync(int count)
    {
        var records = await FetchAllRecordsAsync();
        return records
            .OrderByDescending(r => r.Date)
            .Take(count)
            .Select(r => new RecentActivityDto(r.Id, r.Amount, r.Type, r.Category, r.Date, r.Notes))
            .ToList();
    }
}
