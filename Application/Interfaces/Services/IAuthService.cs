using Application.Common;
using Application.DTOs.AuthDTOs;
using Application.DTOs.PassWordDto;

namespace Application.Interfaces.Services;

public interface IAuthService
{
    Task<Result<string>> RegisterAsync(RegisterDto dto);
    Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto);
    Task<Result<string>> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<Result<string>> ResetPasswordAsync(ResetPasswordDto dto);
    Task<Result<string>> ChangePasswordAsync(string userId, ChangePasswordDto dto);
    Task<Result<string>> AssignRoleAsync(string email, string roleName);
    Task<Result<string>> RemoveRoleAsync(string email, string roleName);
}