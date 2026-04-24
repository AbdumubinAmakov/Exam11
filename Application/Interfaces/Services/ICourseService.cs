using Application.Common;
using Application.DTOs.CourseDTOs;
using Microsoft.AspNetCore.Http;

namespace Application.Interfaces.Services;

public interface ICourseService
{
    Task<Result<PagedResult<CourseDto>>> GetAllAsync(CourseFilterDto filter);
    Task<Result<CourseDto>> GetByIdAsync(Guid id);
    Task<Result<CourseDto>> CreateAsync(CreateCourseDto dto, string currentUserId);
    Task<Result<CourseDto>> UpdateAsync(Guid id, UpdateCourseDto dto, string currentUserId, bool isAdmin);
    Task<Result<string>> DeleteAsync(Guid id, string currentUserId, bool isAdmin);
    Task<Result<string>> TogglePublishAsync(Guid id, string currentUserId);
    Task<Result<string>> UploadThumbnailAsync(Guid id, IFormFile file, string currentUserId);
}