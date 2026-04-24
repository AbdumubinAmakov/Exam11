using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.PassWordDto;

public class ResetPasswordDto
{
    public string Email { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string NewPassword { get; set; } = null!;

    [Compare("NewPassword", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmNewPassword { get; set; } = null!;
}
