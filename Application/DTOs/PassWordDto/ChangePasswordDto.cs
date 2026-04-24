using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.PassWordDto;

public class ChangePasswordDto
{
    [Required]
    [MaxLength(50)]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required] [MaxLength(50)] public string OldPassword { get; set; } = null!;
    [Required] [MaxLength(50)] public string NewPassword { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    [Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmNewPassword { get; set; } = null!;
}
