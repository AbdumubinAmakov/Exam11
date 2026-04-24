namespace Domain.Entities;

public class Student
{
    public Guid Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}