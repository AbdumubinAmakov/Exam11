using Application.Common;
using Application.DTOs.ReviewDTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services;

public class ReviewService(IReviewRepository reviewRepository) : IReviewService
{
    public async Task<Result<List<ReviewDto>>> GetByCourseAsync(Guid courseId)
    {
        var course = await reviewRepository.GetCourseByIdAsync(courseId);

        if (course is null)
            return Result<List<ReviewDto>>.NotFound("Курс не найден");

        var reviews = await reviewRepository.GetByCourseAsync(courseId);

        return Result<List<ReviewDto>>.Success(reviews);
    }

    public async Task<Result<ReviewDto>> CreateAsync(Guid courseId, CreateReviewDto dto, string userId)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            return Result<ReviewDto>.ValidationFailure("Рейтинг должен быть от 1 до 5");

        if (string.IsNullOrWhiteSpace(dto.Comment))
            return Result<ReviewDto>.ValidationFailure("Комментарий обязателен");

        var course = await reviewRepository.GetCourseByIdAsync(courseId);

        if (course is null)
            return Result<ReviewDto>.NotFound("Курс не найден");

        var hasEnrollment = await reviewRepository.HasActiveEnrollmentAsync(courseId, userId);

        if (!hasEnrollment)
            return Result<ReviewDto>.Forbidden("Вы не записаны на этот курс");

        var alreadyExists = await reviewRepository.ExistsByStudentAsync(courseId, userId);

        if (alreadyExists)
            return Result<ReviewDto>.Conflict("Вы уже оставили отзыв на этот курс");

        var review = new Review
        {
            Id = Guid.NewGuid(),
            Rating = dto.Rating,
            Comment = dto.Comment.Trim(),
            CreatedAt = DateTime.UtcNow,
            CourseId = courseId,
            StudentId = userId
        };

        await reviewRepository.AddAsync(review);
        await reviewRepository.SaveChangesAsync();

        return Result<ReviewDto>.Success(MapToDto(review));
    }

    public async Task<Result<ReviewDto>> UpdateAsync(Guid reviewId, UpdateReviewDto dto, string userId)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            return Result<ReviewDto>.ValidationFailure("Рейтинг должен быть от 1 до 5");

        if (string.IsNullOrWhiteSpace(dto.Comment))
            return Result<ReviewDto>.ValidationFailure("Комментарий обязателен");

        var review = await reviewRepository.GetByIdAsync(reviewId);

        if (review is null)
            return Result<ReviewDto>.NotFound("Отзыв не найден");

        if (review.StudentId != userId)
            return Result<ReviewDto>.Forbidden("Нет доступа");

        review.Rating = dto.Rating;
        review.Comment = dto.Comment.Trim();

        reviewRepository.Update(review);
        await reviewRepository.SaveChangesAsync();

        return Result<ReviewDto>.Success(MapToDto(review));
    }

    public async Task<Result<string>> DeleteAsync(Guid reviewId, string userId, bool isAdmin)
    {
        var review = await reviewRepository.GetByIdAsync(reviewId);

        if (review is null)
            return Result<string>.NotFound("Отзыв не найден");

        if (!isAdmin && review.StudentId != userId)
            return Result<string>.Forbidden("Нет доступа");

        reviewRepository.Delete(review);
        await reviewRepository.SaveChangesAsync();

        return Result<string>.Success("Отзыв удалён");
    }

    private static ReviewDto MapToDto(Review review)
    {
        return new ReviewDto
        {
            Id = review.Id,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt,
            CourseId = review.CourseId,
            StudentId = review.StudentId
        };
    }
}