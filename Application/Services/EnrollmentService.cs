using Application.Common;
using Application.DTOs.EnrollmentDTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class EnrollmentService(IEnrollmentRepository enrollmentRepository) : IEnrollmentService
{
    public async Task<Result<string>> EnrollAsync(string userId, Guid courseId)
    {
        var student = await enrollmentRepository.GetStudentByUserIdAsync(userId);

        if (student is null)
            return Result<string>.Forbidden("Student profile ёфт нашуд.");

        var course = await enrollmentRepository.GetCourseByIdAsync(courseId);

        if (course is null)
            return Result<string>.NotFound("Курс ёфт нашуд.");

        var alreadyExists = await enrollmentRepository.ExistsAsync(student.Id, courseId);

        if (alreadyExists)
            return Result<string>.Conflict("Шумо аллакай ба ин курс сабт шудаед.");

        var enrollment = new Enrollment
        {
            Id = Guid.NewGuid(),
            CourseId = courseId,
            StudentId = student.Id,
            EnrolledAt = DateTime.UtcNow,
            Status = EnrollmentStatus.Active,
            ProgressPercent = 0
        };

        await enrollmentRepository.AddAsync(enrollment);
        await enrollmentRepository.SaveChangesAsync();

        return Result<string>.Success("Шумо ба курс сабт шудед.");
    }

    public async Task<Result<string>> CancelAsync(Guid enrollmentId, string userId)
    {
        var student = await enrollmentRepository.GetStudentByUserIdAsync(userId);

        if (student is null)
            return Result<string>.Forbidden("Student profile ёфт нашуд.");

        var enrollment = await enrollmentRepository.GetByIdAsync(enrollmentId);

        if (enrollment is null)
            return Result<string>.NotFound("Сабти ном ёфт нашуд.");

        if (enrollment.StudentId != student.Id)
            return Result<string>.Forbidden("Ин сабти ном аз шумо нест.");

        enrollment.Status = EnrollmentStatus.Cancelled;

        await enrollmentRepository.SaveChangesAsync();

        return Result<string>.Success("Сабти ном бекор карда шуд.");
    }

    public async Task<Result<string>> UpdateProgressAsync(Guid enrollmentId, int progress, string userId)
    {
        if (progress < 0 || progress > 100)
            return Result<string>.Failure("Прогресс бояд аз 0 то 100 бошад.", ErrorType.Validation);

        var student = await enrollmentRepository.GetStudentByUserIdAsync(userId);

        if (student is null)
            return Result<string>.Forbidden("Student profile ёфт нашуд.");

        var enrollment = await enrollmentRepository.GetByIdAsync(enrollmentId);

        if (enrollment is null)
            return Result<string>.NotFound("Сабти ном ёфт нашуд.");

        if (enrollment.StudentId != student.Id)
            return Result<string>.Forbidden("Ин сабти ном аз шумо нест.");

        enrollment.ProgressPercent = progress;

        if (progress == 100)
        {
            enrollment.Status = EnrollmentStatus.Completed;
            enrollment.CompletedAt = DateTime.UtcNow;
        }
        else
        {
            enrollment.Status = EnrollmentStatus.Active;
            enrollment.CompletedAt = null;
        }

        await enrollmentRepository.SaveChangesAsync();

        return Result<string>.Success("Прогресс нав шуд.");
    }

    public async Task<Result<List<EnrollmentDto>>> GetMyAsync(string userId)
    {
        var student = await enrollmentRepository.GetStudentByUserIdAsync(userId);

        if (student is null)
            return Result<List<EnrollmentDto>>.Forbidden("Student profile ёфт нашуд.");

        var enrollments = await enrollmentRepository.GetMyAsync(student.Id);

        return Result<List<EnrollmentDto>>.Success(enrollments);
    }
}