namespace Application.DTOs.LessonDTOs;

public class CreateLessonDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? VideoUrl { get; set; }
    public int Order { get; set; }
}
