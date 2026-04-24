using System.ComponentModel.DataAnnotations;
using Domain.Enums;

namespace Application.DTOs.CourseDTOs;

public class UpdateCourseDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 1000000)]
    public decimal Price { get; set; }

    [Required]
    public CourseLevel Level { get; set; }

    [Required]
    public Guid CategoryId { get; set; }

    public bool IsPublished { get; set; }
}