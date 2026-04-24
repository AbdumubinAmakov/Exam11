using Application.DTOs.ReviewDTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ReviewRepository(AppDbContext context) : IReviewRepository
{
    public async Task<Course?> GetCourseByIdAsync(Guid courseId)
    {
        return await context.Courses
            .FirstOrDefaultAsync(c => c.Id == courseId);
    }

    public async Task<List<ReviewDto>> GetByCourseAsync(Guid courseId)
    {
        return await context.Reviews
            .Where(r => r.CourseId == courseId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                CourseId = r.CourseId,
                StudentId = r.StudentId
            })
            .ToListAsync();
    }

    public async Task<bool> HasActiveEnrollmentAsync(Guid courseId, string userId)
    {
        return await context.Enrollments.AnyAsync(e =>
            e.CourseId == courseId &&
            e.Student.UserId == userId &&
            e.Status == EnrollmentStatus.Active);
    }

    public async Task<bool> ExistsByStudentAsync(Guid courseId, string userId)
    {
        return await context.Reviews.AnyAsync(r =>
            r.CourseId == courseId &&
            r.StudentId == userId);
    }

    public async Task<Review?> GetByIdAsync(Guid reviewId)
    {
        return await context.Reviews
            .FirstOrDefaultAsync(r => r.Id == reviewId);
    }

    public async Task AddAsync(Review review)
    {
        await context.Reviews.AddAsync(review);
    }

    public void Update(Review review)
    {
        context.Reviews.Update(review);
    }

    public void Delete(Review review)
    {
        context.Reviews.Remove(review);
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}