using DashboardService.DTOs;
using DashboardService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DashboardService.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
[Produces("application/json")]
public class DashboardController(DashboardBusinessService dashboardService,
    ILogger<DashboardController> logger) : ControllerBase
{
    [HttpGet("summary")]
    [Authorize(Roles = "Analyst,Admin")]
    [ProducesResponseType(typeof(SummaryResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetSummary([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        logger.LogInformation("Dashboard summary requested");
        var result = await dashboardService.GetSummaryAsync(from, to);
        return Ok(result);
    }

    [HttpGet("category-totals")]
    [Authorize(Roles = "Analyst,Admin")]
    [ProducesResponseType(typeof(List<CategoryTotalDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetCategoryTotals([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        logger.LogInformation("Category totals requested");
        var result = await dashboardService.GetCategoryTotalsAsync(from, to);
        return Ok(result);
    }

    [HttpGet("trends")]
    [Authorize(Roles = "Analyst,Admin")]
    [ProducesResponseType(typeof(List<TrendDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetTrends([FromQuery] string period = "monthly")
    {
        if (period != "monthly" && period != "weekly")
            return BadRequest(new { Message = "Period must be 'monthly' or 'weekly'." });

        logger.LogInformation("Trends requested for period: {Period}", period);
        var result = await dashboardService.GetTrendsAsync(period);
        return Ok(result);
    }

    [HttpGet("recent")]
    [ProducesResponseType(typeof(List<RecentActivityDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetRecentActivity([FromQuery] int count = 10)
    {
        if (count < 1 || count > 50)
            return BadRequest(new { Message = "Count must be between 1 and 50." });

        logger.LogInformation("Recent activity requested. Count: {Count}", count);
        var result = await dashboardService.GetRecentActivityAsync(count);
        return Ok(result);
    }
}
