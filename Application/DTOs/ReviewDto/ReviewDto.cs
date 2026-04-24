namespace Application.DTOs.ReviewDTOs;

public class ReviewDto
{
    public Guid Id { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public Guid CourseId { get; set; }
    public string StudentId { get; set; } = string.Empty;
}