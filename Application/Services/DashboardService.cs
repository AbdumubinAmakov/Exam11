using Application.Common;
using Application.DTOs.DashboardDTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Roles;
using Microsoft.AspNetCore.Identity;

namespace Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardService(
        IDashboardRepository dashboardRepository,
        UserManager<ApplicationUser> userManager)
    {
        _dashboardRepository = dashboardRepository;
        _userManager = userManager;
    }

    public async Task<Result<DashboardSummaryDto>> GetSummaryAsync()
    {
        var totalCourses = await _dashboardRepository.GetTotalCoursesAsync();
        var publishedCourses = await _dashboardRepository.GetPublishedCoursesAsync();

        var users =  _userManager.Users.ToList();

        var totalStudents = 0;
        var totalInstructors = 0;

        foreach (var user in users)
        {
            if (await _userManager.IsInRoleAsync(user, UserRoles.Student))
                totalStudents++;

            if (await _userManager.IsInRoleAsync(user, UserRoles.Instructor))
                totalInstructors++;
        }

        var result = new DashboardSummaryDto
        {
            TotalCourses = totalCourses,
            PublishedCourses = publishedCourses,
            TotalStudents = totalStudents,
            TotalInstructors = totalInstructors,
            TotalEnrollments = await _dashboardRepository.GetTotalEnrollmentsAsync(),
            ActiveEnrollments = await _dashboardRepository.GetActiveEnrollmentsAsync(),
            CompletedEnrollments = await _dashboardRepository.GetCompletedEnrollmentsAsync(),
            TotalRevenue = await _dashboardRepository.GetTotalRevenueAsync(),
            AveragePlatformRating = await _dashboardRepository.GetAveragePlatformRatingAsync(),
            TotalReviews = await _dashboardRepository.GetTotalReviewsAsync()
        };

        return Result<DashboardSummaryDto>.Success(result);
    }

    public async Task<Result<List<TopCourseDto>>> GetTopCoursesAsync()
    {
        var data = await _dashboardRepository.GetTopCoursesAsync(10);
        return Result<List<TopCourseDto>>.Success(data);
    }

    public async Task<Result<List<MonthlyEnrollmentDto>>> GetEnrollmentsByMonthAsync()
    {
        var data = await _dashboardRepository.GetEnrollmentsByMonthAsync(12);
        return Result<List<MonthlyEnrollmentDto>>.Success(data);
    }

    public async Task<Result<List<CategoryRevenueDto>>> GetRevenueByCategoryAsync()
    {
        var data = await _dashboardRepository.GetRevenueByCategoryAsync();
        return Result<List<CategoryRevenueDto>>.Success(data);
    }

    public async Task<Result<List<CompletionRateDto>>> GetCompletionRateAsync()
    {
        var data = await _dashboardRepository.GetCompletionRateAsync();
        return Result<List<CompletionRateDto>>.Success(data);
    }

    public async Task<Result<InstructorStatsDto>> GetInstructorStatsAsync(string instructorId, string currentUserId, bool isAdmin)
    {
        if (!isAdmin && instructorId != currentUserId)
            return Result<InstructorStatsDto>.Forbidden("Нет доступа");

        var instructor = await _dashboardRepository.GetInstructorByIdAsync(instructorId);
        if (instructor is null)
            return Result<InstructorStatsDto>.NotFound("Инструктор не найден");

        var summary = await _dashboardRepository.GetInstructorSummaryAsync(instructorId);
        if (summary is null)
            return Result<InstructorStatsDto>.NotFound("Инструктор не найден");

        summary.TopCourses = await _dashboardRepository.GetInstructorTopCoursesAsync(instructorId, 3);
        summary.EnrollmentTrend = await _dashboardRepository.GetInstructorEnrollmentTrendAsync(instructorId, 6);

        return Result<InstructorStatsDto>.Success(summary);
    }

    public async Task<Result<StudentsProgressSummaryDto>> GetStudentsProgressAsync()
    {
        var users =  _userManager.Users.ToList();

        var studentIds = new List<string>();
        foreach (var user in users)
        {
            if (await _userManager.IsInRoleAsync(user, UserRoles.Student))
                studentIds.Add(user.Id);
        }

        var totalStudents = studentIds.Count;
        var startedCount = await _dashboardRepository.GetStudentsStartedCountAsync(studentIds);

        var result = new StudentsProgressSummaryDto
        {
            TotalStudents = totalStudents,
            StudentsWithActiveEnrollment = await _dashboardRepository.GetStudentsWithActiveEnrollmentAsync(studentIds),
            StudentsCompletedAtLeastOne = await _dashboardRepository.GetStudentsCompletedAtLeastOneAsync(studentIds),
            StudentsNeverStarted = totalStudents - startedCount,
            AverageCoursesPerStudent = totalStudents == 0
                ? 0
                : (double)await _dashboardRepository.GetTotalStudentEnrollmentsCountAsync(studentIds) / totalStudents,
            TopActiveStudents = await _dashboardRepository.GetTopActiveStudentsAsync(studentIds, 5)
        };

        return Result<StudentsProgressSummaryDto>.Success(result);
    }

    public async Task<Result<RatingsDistributionDto>> GetRatingsDistributionAsync()
    {
        var result = await _dashboardRepository.GetRatingsDistributionAsync();
        return Result<RatingsDistributionDto>.Success(result);
    }
}