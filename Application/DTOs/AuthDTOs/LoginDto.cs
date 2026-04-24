using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.AuthDTOs;

public class LoginDto
{
    [Required] [MaxLength(50)] public string Email { get; set; } = null!;
    [Required] [MaxLength(50)] public string Password { get; set; } = null!;
}
