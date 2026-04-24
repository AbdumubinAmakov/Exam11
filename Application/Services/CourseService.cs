using Application.Common;
using Application.DTOs.CourseDTOs;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace Application.Services;

public class CourseService(
    ICourseRepository courseRepository,
    IFileService fileService) : ICourseService
{
    public async Task<Result<PagedResult<CourseDto>>> GetAllAsync(CourseFilterDto filter)
    {
        filter.Page = filter.Page < 1 ? 1 : filter.Page;
        filter.PageSize = filter.PageSize < 1 ? 10 : filter.PageSize;
        filter.PageSize = filter.PageSize > 50 ? 50 : filter.PageSize;

        var query = courseRepository.GetQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();

            query = query.Where(c =>
                c.Title.ToLower().Contains(search) ||
                c.Description.ToLower().Contains(search));
        }

        if (filter.CategoryId.HasValue)
            query = query.Where(c => c.CategoryId == filter.CategoryId.Value);

        if (filter.Level.HasValue)
            query = query.Where(c => c.Level == filter.Level.Value);

        if (filter.MinPrice.HasValue)
            query = query.Where(c => c.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(c => c.Price <= filter.MaxPrice.Value);

        if (filter.IsPublished.HasValue)
            query = query.Where(c => c.IsPublished == filter.IsPublished.Value);

        query = filter.SortBy?.ToLower() switch
        {
            "price" => filter.SortDescending
                ? query.OrderByDescending(c => c.Price)
                : query.OrderBy(c => c.Price),

            "rating" => filter.SortDescending
                ? query.OrderByDescending(c => c.Reviews.Any()
                    ? c.Reviews.Average(r => r.Rating)
                    : 0)
                : query.OrderBy(c => c.Reviews.Any()
                    ? c.Reviews.Average(r => r.Rating)
                    : 0),

            "createdat" => filter.SortDescending
                ? query.OrderByDescending(c => c.CreatedAt)
                : query.OrderBy(c => c.CreatedAt),

            _ => query.OrderByDescending(c => c.CreatedAt)
        };

        var totalCount =  query.Count();

        var items =  query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(c => new CourseDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                ThumbnailPath = c.ThumbnailPath,
                Price = c.Price,
                Level = c.Level,
                IsPublished = c.IsPublished,
                CreatedAt = c.CreatedAt,
                CategoryId = c.CategoryId,
                CategoryName = c.Category.Name,
                InstructorId = c.InstructorId,
                InstructorName = c.Instructor.FirstName,
                LessonsCount = c.Lessons.Count,
                EnrollmentsCount = c.Enrollments.Count,
                ReviewsCount = c.Reviews.Count,
                AverageRating = c.Reviews.Any()
                    ? c.Reviews.Average(r => r.Rating)
                    : 0
            })
            .ToList();

        var result = new PagedResult<CourseDto>
        {
            Items = items,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };

        return Result<PagedResult<CourseDto>>.Success(result);
    }

    public async Task<Result<CourseDto>> GetByIdAsync(Guid id)
    {
        var course = await courseRepository.GetByIdWithDetailsAsync(id);

        if (course is null)
            return Result<CourseDto>.NotFound("Курс не найден.");

        return Result<CourseDto>.Success(MapToDto(course));
    }

    public async Task<Result<CourseDto>> CreateAsync(CreateCourseDto dto, string currentUserId)
    {
        var categoryExists = await courseRepository.CategoryExistsAsync(dto.CategoryId);

        if (!categoryExists)
            return Result<CourseDto>.Failure("Категория не найдена.", ErrorType.Validation);

        var course = new Course
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            Level = dto.Level,
            CategoryId = dto.CategoryId,
            InstructorId = currentUserId,
            IsPublished = false,
            CreatedAt = DateTime.UtcNow
        };

        await courseRepository.AddAsync(course);
        await courseRepository.SaveChangesAsync();

        var created = await courseRepository.GetByIdWithDetailsAsync(course.Id);

        if (created is null)
            return Result<CourseDto>.Failure("Ошибка при создании курса.", ErrorType.Failure);

        return Result<CourseDto>.Success(MapToDto(created));
    }

    public async Task<Result<CourseDto>> UpdateAsync(Guid id, UpdateCourseDto dto, string currentUserId, bool isAdmin)
    {
        var course = await courseRepository.GetByIdAsync(id);

        if (course is null)
            return Result<CourseDto>.NotFound("Курс не найден.");

        if (!isAdmin && course.InstructorId != currentUserId)
            return Result<CourseDto>.Forbidden("У вас нет доступа к изменению этого курса.");

        var categoryExists = await courseRepository.CategoryExistsAsync(dto.CategoryId);

        if (!categoryExists)
            return Result<CourseDto>.Failure("Категория не найдена.", ErrorType.Validation);

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.Price = dto.Price;
        course.Level = dto.Level;
        course.CategoryId = dto.CategoryId;
        course.IsPublished = dto.IsPublished;

        courseRepository.Update(course);
        await courseRepository.SaveChangesAsync();

        var updated = await courseRepository.GetByIdWithDetailsAsync(course.Id);

        if (updated is null)
            return Result<CourseDto>.Failure("Ошибка при обновлении курса.", ErrorType.Failure);

        return Result<CourseDto>.Success(MapToDto(updated));
    }

    public async Task<Result<string>> DeleteAsync(Guid id, string currentUserId, bool isAdmin)
    {
        var course = await courseRepository.GetByIdAsync(id);

        if (course is null)
            return Result<string>.NotFound("Курс не найден.");

        if (!isAdmin && course.InstructorId != currentUserId)
            return Result<string>.Forbidden("У вас нет доступа к удалению этого курса.");

        courseRepository.Delete(course);
        await courseRepository.SaveChangesAsync();

        return Result<string>.Success("Курс успешно удалён.");
    }

    public async Task<Result<string>> TogglePublishAsync(Guid id, string currentUserId)
    {
        var course = await courseRepository.GetByIdAsync(id);

        if (course is null)
            return Result<string>.NotFound("Курс не найден.");

        if (course.InstructorId != currentUserId)
            return Result<string>.Forbidden("Вы можете публиковать только свои курсы.");

        course.IsPublished = !course.IsPublished;

        courseRepository.Update(course);
        await courseRepository.SaveChangesAsync();

        return Result<string>.Success(course.IsPublished
            ? "Курс опубликован."
            : "Публикация курса снята.");
    }

    public async Task<Result<string>> UploadThumbnailAsync(Guid id, IFormFile file, string currentUserId)
    {
        var course = await courseRepository.GetByIdAsync(id);

        if (course is null)
            return Result<string>.NotFound("Курс не найден.");

        if (course.InstructorId != currentUserId)
            return Result<string>.Forbidden("Вы можете загружать обложку только для своего курса.");

        var path = await fileService.UploadAsync(file, "thumbnails");

        if (path is null)
            return Result<string>.Failure("Файл нодуруст аст. Танҳо JPEG/PNG то 5MB иҷозат аст.", ErrorType.Validation);

        if (!string.IsNullOrWhiteSpace(course.ThumbnailPath))
            await fileService.DeleteAsync(course.ThumbnailPath);

        course.ThumbnailPath = path;

        courseRepository.Update(course);
        await courseRepository.SaveChangesAsync();

        return Result<string>.Success(path);
    }

    private static CourseDto MapToDto(Course course)
    {
        return new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            ThumbnailPath = course.ThumbnailPath,
            Price = course.Price,
            Level = course.Level,
            IsPublished = course.IsPublished,
            CreatedAt = course.CreatedAt,
            CategoryId = course.CategoryId,
            CategoryName = course.Category.Name,
            InstructorId = course.InstructorId,
            InstructorName = course.Instructor.FirstName,
            LessonsCount = course.Lessons.Count,
            EnrollmentsCount = course.Enrollments.Count,
            ReviewsCount = course.Reviews.Count,
            AverageRating = course.Reviews.Any()
                ? course.Reviews.Average(r => r.Rating)
                : 0
        };
    }
}