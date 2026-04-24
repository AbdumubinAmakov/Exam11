using Application.DTOs.DashboardDTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardRepository(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public Task<int> GetTotalCoursesAsync()
        => _context.Courses.CountAsync();

    public Task<int> GetPublishedCoursesAsync()
        => _context.Courses.CountAsync(c => c.IsPublished);

    public Task<int> GetTotalEnrollmentsAsync()
        => _context.Enrollments.CountAsync();

    public Task<int> GetActiveEnrollmentsAsync()
        => _context.Enrollments.CountAsync(e => e.Status == EnrollmentStatus.Active);

    public Task<int> GetCompletedEnrollmentsAsync()
        => _context.Enrollments.CountAsync(e => e.Status == EnrollmentStatus.Completed);

    public async Task<decimal> GetTotalRevenueAsync()
    {
        return await _context.Enrollments
            .Where(e => e.Status == EnrollmentStatus.Active || e.Status == EnrollmentStatus.Completed)
            .Select(e => (decimal?)e.Course.Price)
            .SumAsync() ?? 0;
    }

    public Task<int> GetTotalReviewsAsync()
        => _context.Reviews.CountAsync();

    public async Task<double> GetAveragePlatformRatingAsync()
    {
        var hasReviews = await _context.Reviews.AnyAsync();
        if (!hasReviews) return 0;

        return await _context.Reviews.AverageAsync(r => (double)r.Rating);
    }

    public async Task<List<TopCourseDto>> GetTopCoursesAsync(int count = 10)
    {
        return await _context.Courses
            .Select(c => new TopCourseDto
            {
                CourseId = c.Id,
                Title = c.Title,
                InstructorName = c.Instructor.FirstName,
                EnrollmentCount = c.Enrollments.Count(),
                CompletedCount = c.Enrollments.Count(e => e.Status == EnrollmentStatus.Completed),
                CompletionRate = c.Enrollments.Count() == 0
                    ? 0
                    : (double)c.Enrollments.Count(e => e.Status == EnrollmentStatus.Completed) * 100.0 / c.Enrollments.Count(),
                AverageRating = c.Reviews.Count() == 0
                    ? 0
                    : c.Reviews.Average(r => (double)r.Rating),
                Revenue = c.Enrollments.Count() * c.Price
            })
            .OrderByDescending(x => x.EnrollmentCount)
            .ThenByDescending(x => x.Revenue)
            .Take(count)
            .ToListAsync();
    }

    public async Task<List<MonthlyEnrollmentDto>> GetEnrollmentsByMonthAsync(int months = 12)
    {
        var fromDate = DateTime.UtcNow.AddMonths(-months);

        var data = await _context.Enrollments
            .Where(e => e.EnrolledAt >= fromDate)
            .GroupBy(e => new { e.EnrolledAt.Year, e.EnrolledAt.Month })
            .Select(g => new MonthlyEnrollmentDto
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                MonthName = string.Empty,
                NewEnrollments = g.Count(),
                Completions = g.Count(e => e.Status == EnrollmentStatus.Completed),
                Revenue = g.Sum(e => (decimal?)e.Course.Price) ?? 0
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync();

        foreach (var item in data)
        {
            item.MonthName = new DateTime(item.Year, item.Month, 1).ToString("MMMM");
        }

        return data;
    }

    public async Task<List<CategoryRevenueDto>> GetRevenueByCategoryAsync()
    {
        return await _context.Categories
            .Select(cat => new CategoryRevenueDto
            {
                CategoryId = cat.Id,
                CategoryName = cat.Name,
                CourseCount = cat.Courses.Count(),
                TotalStudents = cat.Courses.SelectMany(c => c.Enrollments).Count(),
                TotalRevenue = cat.Courses
                    .SelectMany(c => c.Enrollments)
                    .Sum(e => (decimal?)e.Course.Price) ?? 0,
                AverageRating = cat.Courses.SelectMany(c => c.Reviews).Count() == 0
                    ? 0
                    : cat.Courses.SelectMany(c => c.Reviews).Average(r => (double)r.Rating)
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ToListAsync();
    }

    public async Task<List<CompletionRateDto>> GetCompletionRateAsync()
    {
        return await _context.Courses
            .Select(c => new CompletionRateDto
            {
                CourseId = c.Id,
                Title = c.Title,
                TotalEnrolled = c.Enrollments.Count(),
                TotalCompleted = c.Enrollments.Count(e => e.Status == EnrollmentStatus.Completed),
                CompletionRatePercent = c.Enrollments.Count() == 0
                    ? 0
                    : (double)c.Enrollments.Count(e => e.Status == EnrollmentStatus.Completed) * 100.0 / c.Enrollments.Count(),
                AverageProgressPercent = c.Enrollments.Count() == 0
                    ? 0
                    : c.Enrollments.Average(e => (double)e.ProgressPercent)
            })
            .Where(x => x.TotalEnrolled >= 5)
            .OrderByDescending(x => x.CompletionRatePercent)
            .ToListAsync();
    }

    public Task<ApplicationUser?> GetInstructorByIdAsync(string instructorId)
        => _userManager.Users.FirstOrDefaultAsync(u => u.Id == instructorId);

    public async Task<InstructorStatsDto?> GetInstructorSummaryAsync(string instructorId)
    {
        var instructor = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == instructorId);
        if (instructor is null) return null;

        var courses = await _context.Courses
            .Where(c => c.InstructorId == instructorId)
            .Include(c => c.Enrollments)
            .Include(c => c.Reviews)
            .ToListAsync();

        return new InstructorStatsDto
        {
            InstructorName = instructor.FirstName,
            CourseCount = courses.Count,
            PublishedCourseCount = courses.Count(c => c.IsPublished),
            TotalStudents = courses.SelectMany(c => c.Enrollments).Count(),
            TotalReviews = courses.SelectMany(c => c.Reviews).Count(),
            AverageRating = courses.SelectMany(c => c.Reviews).Any()
                ? courses.SelectMany(c => c.Reviews).Average(r => (double)r.Rating)
                : 0,
            TotalRevenue = courses.SelectMany(c => c.Enrollments).Sum(e => e.Course.Price)
        };
    }

    public async Task<List<TopCourseDto>> GetInstructorTopCoursesAsync(string instructorId, int count = 3)
    {
        var instructor = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == instructorId);
        if (instructor is null) return new List<TopCourseDto>();

        return await _context.Courses
            .Where(c => c.InstructorId == instructorId)
            .Select(c => new TopCourseDto
            {
                CourseId = c.Id,
                Title = c.Title,
                InstructorName = instructor.FirstName,
                EnrollmentCount = c.Enrollments.Count(),
                CompletedCount = c.Enrollments.Count(e => e.Status == EnrollmentStatus.Completed),
                CompletionRate = c.Enrollments.Count() == 0
                    ? 0
                    : (double)c.Enrollments.Count(e => e.Status == EnrollmentStatus.Completed) * 100.0 / c.Enrollments.Count(),
                AverageRating = c.Reviews.Count() == 0
                    ? 0
                    : c.Reviews.Average(r => (double)r.Rating),
                Revenue = c.Enrollments.Count() * c.Price
            })
            .OrderByDescending(x => x.EnrollmentCount)
            .Take(count)
            .ToListAsync();
    }

    public async Task<List<MonthlyEnrollmentDto>> GetInstructorEnrollmentTrendAsync(string instructorId, int months = 6)
    {
        var fromDate = DateTime.UtcNow.AddMonths(-months);

        var data = await _context.Enrollments
            .Where(e => e.Course.InstructorId == instructorId && e.EnrolledAt >= fromDate)
            .GroupBy(e => new { e.EnrolledAt.Year, e.EnrolledAt.Month })
            .Select(g => new MonthlyEnrollmentDto
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                MonthName = string.Empty,
                NewEnrollments = g.Count(),
                Completions = g.Count(e => e.Status == EnrollmentStatus.Completed),
                Revenue = g.Sum(e => (decimal?)e.Course.Price) ?? 0
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync();

        foreach (var item in data)
        {
            item.MonthName = new DateTime(item.Year, item.Month, 1).ToString("MMMM");
        }

        return data;
    }

    public Task<int> GetStudentsWithActiveEnrollmentAsync(List<string> studentIds)
{
    return _context.Enrollments
        .Where(e => studentIds.Contains(e.Student.UserId) && e.Status == EnrollmentStatus.Active)
        .Select(e => e.Student.UserId)
        .Distinct()
        .CountAsync();
}

public Task<int> GetStudentsCompletedAtLeastOneAsync(List<string> studentIds)
{
    return _context.Enrollments
        .Where(e => studentIds.Contains(e.Student.UserId) && e.Status == EnrollmentStatus.Completed)
        .Select(e => e.Student.UserId)
        .Distinct()
        .CountAsync();
}

public Task<int> GetStudentsStartedCountAsync(List<string> studentIds)
{
    return _context.Enrollments
        .Where(e => studentIds.Contains(e.Student.UserId))
        .Select(e => e.Student.UserId)
        .Distinct()
        .CountAsync();
}

public Task<int> GetTotalStudentEnrollmentsCountAsync(List<string> studentIds)
{
    return _context.Enrollments
        .Where(e => studentIds.Contains(e.Student.UserId))
        .CountAsync();
}

public async Task<List<StudentProgressDto>> GetTopActiveStudentsAsync(List<string> studentIds, int count = 5)
{
    return await _context.Enrollments
        .Where(e => studentIds.Contains(e.Student.UserId))
        .GroupBy(e => new
        {
            e.Student.UserId,
            e.Student.User.FirstName
        })
        .Select(g => new StudentProgressDto
        {
            StudentId = g.Key.UserId,
            FirstName = g.Key.FirstName,
            CompletedCourses = g.Count(x => x.Status == EnrollmentStatus.Completed),
            ActiveEnrollments = g.Count(x => x.Status == EnrollmentStatus.Active),
            AverageProgress = g.Average(x => (double)x.ProgressPercent)
        })
        .OrderByDescending(x => x.CompletedCourses)
        .ThenByDescending(x => x.AverageProgress)
        .Take(count)
        .ToListAsync();
}

    public async Task<RatingsDistributionDto> GetRatingsDistributionAsync()
    {
        var distribution = await _context.Reviews
            .GroupBy(r => r.Rating)
            .Select(g => new { Rating = g.Key, Count = g.Count() })
            .ToListAsync();

        var totalReviews = distribution.Sum(x => x.Count);

        return new RatingsDistributionDto
        {
            OneStar = distribution.FirstOrDefault(x => x.Rating == 1)?.Count ?? 0,
            TwoStars = distribution.FirstOrDefault(x => x.Rating == 2)?.Count ?? 0,
            ThreeStars = distribution.FirstOrDefault(x => x.Rating == 3)?.Count ?? 0,
            FourStars = distribution.FirstOrDefault(x => x.Rating == 4)?.Count ?? 0,
            FiveStars = distribution.FirstOrDefault(x => x.Rating == 5)?.Count ?? 0,
            AverageRating = totalReviews == 0
                ? 0
                : await _context.Reviews.AverageAsync(r => (double)r.Rating),
            TotalReviews = totalReviews
        };
    }
}