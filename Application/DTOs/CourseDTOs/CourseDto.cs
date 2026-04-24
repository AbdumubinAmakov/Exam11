using Domain.Enums;

namespace Application.DTOs.CourseDTOs;

public class CourseDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ThumbnailPath { get; set; }
    public decimal Price { get; set; }
    public CourseLevel Level { get; set; }
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }

    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    public string InstructorId { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;

    public int LessonsCount { get; set; }
    public int EnrollmentsCount { get; set; }
    public int ReviewsCount { get; set; }
    public double AverageRating { get; set; }
}