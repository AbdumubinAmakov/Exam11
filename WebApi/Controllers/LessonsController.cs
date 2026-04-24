using System.Security.Claims;
using Application.Common;
using Application.DTOs.LessonDTOs;
using Application.Interfaces.Services;
using Domain.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/courses/{courseId:guid}/lessons")]
public class LessonsController(ILessonService service) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Get(Guid courseId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var isAdmin = User.IsInRole(UserRoles.Admin);

        var result = await service.GetByCourseAsync(courseId, userId, isAdmin);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> GetById(Guid courseId, Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var isAdmin = User.IsInRole(UserRoles.Admin);

        var result = await service.GetByIdAsync(id, userId, isAdmin);
        return HandleResult(result);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Instructor)]
    public async Task<IActionResult> Create(Guid courseId, [FromBody] CreateLessonDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await service.CreateAsync(courseId, dto, userId);
        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = UserRoles.Instructor)]
    public async Task<IActionResult> Update(Guid courseId, Guid id, [FromBody] CreateLessonDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await service.UpdateAsync(id, dto, userId);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = $"{UserRoles.Instructor},{UserRoles.Admin}")]
    public async Task<IActionResult> Delete(Guid courseId, Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var isAdmin = User.IsInRole(UserRoles.Admin);

        var result = await service.DeleteAsync(id, userId, isAdmin);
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