using Application.DTOs.DashboardDTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IDashboardRepository
{
    Task<int> GetTotalCoursesAsync();
    Task<int> GetPublishedCoursesAsync();

    Task<int> GetTotalEnrollmentsAsync();
    Task<int> GetActiveEnrollmentsAsync();
    Task<int> GetCompletedEnrollmentsAsync();
    Task<decimal> GetTotalRevenueAsync();

    Task<int> GetTotalReviewsAsync();
    Task<double> GetAveragePlatformRatingAsync();

    Task<List<TopCourseDto>> GetTopCoursesAsync(int count = 10);
    Task<List<MonthlyEnrollmentDto>> GetEnrollmentsByMonthAsync(int months = 12);
    Task<List<CategoryRevenueDto>> GetRevenueByCategoryAsync();
    Task<List<CompletionRateDto>> GetCompletionRateAsync();

    Task<ApplicationUser?> GetInstructorByIdAsync(string instructorId);
    Task<List<TopCourseDto>> GetInstructorTopCoursesAsync(string instructorId, int count = 3);
    Task<List<MonthlyEnrollmentDto>> GetInstructorEnrollmentTrendAsync(string instructorId, int months = 6);
    Task<InstructorStatsDto?> GetInstructorSummaryAsync(string instructorId);

    Task<List<StudentProgressDto>> GetTopActiveStudentsAsync(List<string> studentIds, int count = 5);
    Task<int> GetStudentsWithActiveEnrollmentAsync(List<string> studentIds);
    Task<int> GetStudentsCompletedAtLeastOneAsync(List<string> studentIds);
    Task<int> GetStudentsStartedCountAsync(List<string> studentIds);
    Task<int> GetTotalStudentEnrollmentsCountAsync(List<string> studentIds);

    Task<RatingsDistributionDto> GetRatingsDistributionAsync();
}