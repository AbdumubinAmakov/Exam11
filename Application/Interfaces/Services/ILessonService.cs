
using Application.Common;
using Application.DTOs.LessonDTOs;

namespace Application.Interfaces.Services;

public interface ILessonService
{
    Task<Result<List<LessonDto>>> GetByCourseAsync(Guid courseId, string userId, bool isAdmin);
    Task<Result<LessonDto>> CreateAsync(Guid courseId, CreateLessonDto dto, string userId);
    Task<Result<string>> DeleteAsync(Guid id, string userId, bool isAdmin);
    Task<Result<LessonDto>> UpdateAsync(Guid id, CreateLessonDto dto, string userId);
    Task<Result<LessonDto>> GetByIdAsync(Guid id, string userId, bool isAdmin);
}