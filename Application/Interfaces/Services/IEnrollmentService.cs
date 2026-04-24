using Application.Common;
using Application.DTOs.EnrollmentDTOs;

namespace Application.Interfaces.Services;

public interface IEnrollmentService
{
    Task<Result<string>> EnrollAsync(string userId, Guid courseId);
    Task<Result<string>> CancelAsync(Guid enrollmentId, string userId);
    Task<Result<string>> UpdateProgressAsync(Guid enrollmentId, int progress, string userId);
    Task<Result<List<EnrollmentDto>>> GetMyAsync(string userId);
}