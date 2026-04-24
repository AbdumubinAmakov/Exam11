using Application.DTOs.EnrollmentDTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IEnrollmentRepository
{
    Task<Student?> GetStudentByUserIdAsync(string userId);
    Task<bool> ExistsAsync(Guid studentId, Guid courseId);
    Task<Course?> GetCourseByIdAsync(Guid courseId);
    Task<Enrollment?> GetByIdAsync(Guid enrollmentId);
    Task AddAsync(Enrollment enrollment);
    void Remove(Enrollment enrollment);
    Task SaveChangesAsync();
    Task<List<EnrollmentDto>> GetMyAsync(Guid studentId);
}