namespace Application.Services;

using Application.Common;
using Application.DTOs.LessonDTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;

public class LessonService(ILessonRepository _lessonRepo, ICourseRepository _courseRepo) : ILessonService
{
    public async Task<Result<List<LessonDto>>> GetByCourseAsync(Guid courseId, string userId, bool isAdmin)
    {
        var course = await _courseRepo.GetByIdWithDetailsAsync(courseId);

        if (course is null)
            return Result<List<LessonDto>>.NotFound("Курс не найден");

        var isInstructor = course.InstructorId == userId;

        var isEnrolled = course.Enrollments
            .Any(e => e.Student.UserId == userId && e.Status == EnrollmentStatus.Active);

        if (!isAdmin && !isInstructor && !isEnrolled)
            return Result<List<LessonDto>>.Forbidden("Вы не записаны на этот курс");

        var lessons = course.Lessons
            .OrderBy(l => l.Order)
            .Select(l => new LessonDto
            {
                Id = l.Id,
                Title = l.Title,
                Description = l.Description,
                VideoUrl = l.VideoUrl,
                Order = l.Order
            })
            .ToList();

        return Result<List<LessonDto>>.Success(lessons);
    }

    public async Task<Result<LessonDto>> CreateAsync(Guid courseId, CreateLessonDto dto, string userId)
    {
        var course = await _courseRepo.GetByIdAsync(courseId);

        if (course is null)
            return Result<LessonDto>.NotFound("Курс не найден");

        if (course.InstructorId != userId)
            return Result<LessonDto>.Forbidden("Нет доступа");

        var lesson = new Lesson
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            VideoUrl = dto.VideoUrl,
            Order = dto.Order,
            CourseId = courseId,
            CreatedAt = DateTime.UtcNow
        };

        await _lessonRepo.AddAsync(lesson);
        await _lessonRepo.SaveChangesAsync();

        return Result<LessonDto>.Success(new LessonDto
        {
            Id = lesson.Id,
            Title = lesson.Title,
            Description = lesson.Description,
            VideoUrl = lesson.VideoUrl,
            Order = lesson.Order
        });
    }

    public async Task<Result<LessonDto>> UpdateAsync(Guid id, CreateLessonDto dto, string userId)
    {
        var lesson = await _lessonRepo.GetByIdAsync(id);

        if (lesson is null)
            return Result<LessonDto>.NotFound("Урок не найден");

        var course = await _courseRepo.GetByIdAsync(lesson.CourseId);

        if (course is null)
            return Result<LessonDto>.NotFound("Курс не найден");

        if (course.InstructorId != userId)
            return Result<LessonDto>.Forbidden("Нет доступа");

        lesson.Title = dto.Title;
        lesson.Description = dto.Description;
        lesson.VideoUrl = dto.VideoUrl;
        lesson.Order = dto.Order;

        _lessonRepo.Update(lesson);
        await _lessonRepo.SaveChangesAsync();

        return Result<LessonDto>.Success(new LessonDto
        {
            Id = lesson.Id,
            Title = lesson.Title,
            Description = lesson.Description,
            VideoUrl = lesson.VideoUrl,
            Order = lesson.Order
        });
    }

    public async Task<Result<LessonDto>> GetByIdAsync(Guid id, string userId, bool isAdmin)
    {
        var lesson = await _lessonRepo.GetByIdAsync(id);

        if (lesson is null)
            return Result<LessonDto>.NotFound("Урок не найден");

        var course = await _courseRepo.GetByIdWithDetailsAsync(lesson.CourseId);

        if (course is null)
            return Result<LessonDto>.NotFound("Курс не найден");

        var isInstructor = course.InstructorId == userId;

        var isEnrolled = course.Enrollments
            .Any(e => e.Student.UserId == userId && e.Status == EnrollmentStatus.Active);

        if (!isAdmin && !isInstructor && !isEnrolled)
            return Result<LessonDto>.Forbidden("Нет доступа");

        return Result<LessonDto>.Success(new LessonDto
        {
            Id = lesson.Id,
            Title = lesson.Title,
            Description = lesson.Description,
            VideoUrl = lesson.VideoUrl,
            Order = lesson.Order
        });
    }

    public async Task<Result<string>> DeleteAsync(Guid id, string userId, bool isAdmin)
    {
        var lesson = await _lessonRepo.GetByIdAsync(id);

        if (lesson is null)
            return Result<string>.NotFound("Урок не найден");

        var course = await _courseRepo.GetByIdAsync(lesson.CourseId);

        if (course is null)
            return Result<string>.NotFound("Курс не найден");

        if (!isAdmin && course.InstructorId != userId)
            return Result<string>.Forbidden("Нет доступа");

        _lessonRepo.Delete(lesson);
        await _lessonRepo.SaveChangesAsync();

        return Result<string>.Success("Удалено");
    }
}