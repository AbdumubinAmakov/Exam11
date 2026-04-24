using System.Security.Claims;
using Application.Common;
using Application.DTOs.EnrollmentDTOs;
using Application.Interfaces.Services;
using Domain.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/enrollments")]
public class EnrollmentsController(IEnrollmentService service) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = UserRoles.Student)]
    public async Task<IActionResult> Enroll([FromBody] EnrollDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await service.EnrollAsync(userId, dto.CourseId);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = UserRoles.Student)]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await service.CancelAsync(id, userId);
        return HandleResult(result);
    }

    [HttpPatch("{id:guid}/progress")]
    [Authorize(Roles = UserRoles.Student)]
    public async Task<IActionResult> UpdateProgress(Guid id, [FromBody] UpdateProgressDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await service.UpdateProgressAsync(id, dto.ProgressPercent, userId);
        return HandleResult(result);
    }

    [HttpGet("my")]
    [Authorize(Roles = UserRoles.Student)]
    public async Task<IActionResult> GetMy()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await service.GetMyAsync(userId);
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