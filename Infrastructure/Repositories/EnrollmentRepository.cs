using Application.DTOs.EnrollmentDTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class EnrollmentRepository(AppDbContext context) : IEnrollmentRepository
{
    public async Task<Student?> GetStudentByUserIdAsync(string userId)
    {
        return await context.Students
            .FirstOrDefaultAsync(s => s.UserId == userId);
    }

    public async Task<bool> ExistsAsync(Guid studentId, Guid courseId)
    {
        return await context.Enrollments
            .AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);
    }

    public async Task<Course?> GetCourseByIdAsync(Guid courseId)
    {
        return await context.Courses
            .FirstOrDefaultAsync(c => c.Id == courseId);
    }

    public async Task<Enrollment?> GetByIdAsync(Guid enrollmentId)
    {
        return await context.Enrollments
            .FirstOrDefaultAsync(e => e.Id == enrollmentId);
    }

    public async Task AddAsync(Enrollment enrollment)
    {
        await context.Enrollments.AddAsync(enrollment);
    }

    public void Remove(Enrollment enrollment)
    {
        context.Enrollments.Remove(enrollment);
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }

    public async Task<List<EnrollmentDto>> GetMyAsync(Guid studentId)
    {
        return await context.Enrollments
            .Where(e => e.StudentId == studentId)
            .OrderByDescending(e => e.EnrolledAt)
            .Select(e => new EnrollmentDto
            {
                Id = e.Id,
                CourseId = e.CourseId,
                CourseTitle = e.Course.Title,
                ProgressPercent = e.ProgressPercent,
                Status = e.Status,
                EnrolledAt = e.EnrolledAt
            })
            .ToListAsync();
    }
}