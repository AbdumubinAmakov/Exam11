using Microsoft.AspNetCore.Identity;

namespace Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public string? ResetPasswordCode { get; set; }
    public DateTime? ResetPasswordCodeExpiry { get; set; }

    public Student? StudentProfile { get; set; }
}