using System.Security.Claims;
using Application.Common;
using Application.Interfaces.Services;
using Domain.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = UserRoles.Admin)]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await dashboardService.GetSummaryAsync();
        return HandleResult(result);
    }

    [HttpGet("top-courses")]
    public async Task<IActionResult> GetTopCourses()
    {
        var result = await dashboardService.GetTopCoursesAsync();
        return HandleResult(result);
    }

    [HttpGet("enrollments-by-month")]
    public async Task<IActionResult> GetEnrollmentsByMonth()
    {
        var result = await dashboardService.GetEnrollmentsByMonthAsync();
        return HandleResult(result);
    }

    [HttpGet("revenue-by-category")]
    public async Task<IActionResult> GetRevenueByCategory()
    {
        var result = await dashboardService.GetRevenueByCategoryAsync();
        return HandleResult(result);
    }

    [HttpGet("completion-rate")]
    public async Task<IActionResult> GetCompletionRate()
    {
        var result = await dashboardService.GetCompletionRateAsync();
        return HandleResult(result);
    }

    [HttpGet("instructor/{instructorId}")]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Instructor}")]
    public async Task<IActionResult> GetInstructorStats(string instructorId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(currentUserId))
            return Unauthorized();

        var isAdmin = User.IsInRole(UserRoles.Admin);

        var result = await dashboardService.GetInstructorStatsAsync(instructorId, currentUserId, isAdmin);
        return HandleResult(result);
    }

    [HttpGet("students-progress")]
    public async Task<IActionResult> GetStudentsProgress()
    {
        var result = await dashboardService.GetStudentsProgressAsync();
        return HandleResult(result);
    }

    [HttpGet("ratings-distribution")]
    public async Task<IActionResult> GetRatingsDistribution()
    {
        var result = await dashboardService.GetRatingsDistributionAsync();
        return HandleResult(result);
    }

    private IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(result);

        return result.ErrorType switch
        {
            ErrorType.NotFound => NotFound(result),
            ErrorType.Unauthorized => Unauthorized(result),
            ErrorType.Forbidden => StatusCode(StatusCodes.Status403Forbidden, result),
            ErrorType.Conflict => Conflict(result),
            ErrorType.Validation => BadRequest(result),
            ErrorType.Failure => BadRequest(result),
            _ => BadRequest(result)
        };
    }
}