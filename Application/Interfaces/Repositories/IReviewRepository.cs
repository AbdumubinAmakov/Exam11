using Application.DTOs.ReviewDTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IReviewRepository
{
    Task<Course?> GetCourseByIdAsync(Guid courseId);
    Task<List<ReviewDto>> GetByCourseAsync(Guid courseId);
    Task<bool> HasActiveEnrollmentAsync(Guid courseId, string studentId);
    Task<bool> ExistsByStudentAsync(Guid courseId, string studentId);
    Task<Review?> GetByIdAsync(Guid reviewId);
    Task AddAsync(Review review);
    void Update(Review review);
    void Delete(Review review);
    Task SaveChangesAsync();
}