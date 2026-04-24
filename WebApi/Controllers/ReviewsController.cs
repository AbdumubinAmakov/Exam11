using System.Security.Claims;
using Application.Common;
using Application.DTOs.ReviewDTOs;
using Application.Interfaces.Services;
using Domain.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/courses/{courseId:guid}/reviews")]
public class ReviewsController(IReviewService reviewService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetByCourse(Guid courseId)
    {
        var result = await reviewService.GetByCourseAsync(courseId);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Student)]
    public async Task<IActionResult> Create(Guid courseId, [FromBody] CreateReviewDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await reviewService.CreateAsync(courseId, dto, userId);
        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = UserRoles.Student)]
    public async Task<IActionResult> Update(Guid courseId, Guid id, [FromBody] UpdateReviewDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await reviewService.UpdateAsync(id, dto, userId);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = $"{UserRoles.Student},{UserRoles.Admin}")]
    public async Task<IActionResult> Delete(Guid courseId, Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var isAdmin = User.IsInRole(UserRoles.Admin);

        var result = await reviewService.DeleteAsync(id, userId, isAdmin);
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