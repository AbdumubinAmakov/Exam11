using Application.Common;
using Application.DTOs.ReviewDTOs;

namespace Application.Interfaces.Services;

public interface IReviewService
{
    Task<Result<List<ReviewDto>>> GetByCourseAsync(Guid courseId);
    Task<Result<ReviewDto>> CreateAsync(Guid courseId, CreateReviewDto dto, string userId);
    Task<Result<ReviewDto>> UpdateAsync(Guid reviewId, UpdateReviewDto dto, string userId);
    Task<Result<string>> DeleteAsync(Guid reviewId, string userId, bool isAdmin);
}