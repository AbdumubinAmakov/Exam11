using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Common;
using Application.DTOs.AuthDTOs;
using Application.DTOs.PassWordDto;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Roles;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Service;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    IConfiguration configuration,
    IEmailService emailService,
    ILogger<AuthService> logger,
    AppDbContext context)
    : IAuthService
{
    public async Task<Result<string>> RegisterAsync(RegisterDto dto)
    {
        logger.LogInformation("Register attempt for email: {Email}", dto.Email);

        if (dto.Password != dto.ConfirmPassword)
            return Result<string>.ValidationFailure("Passwords do not match");

        if (dto.Role != UserRoles.Student && dto.Role != UserRoles.Instructor)
            return Result<string>.ValidationFailure("Role must be Student or Instructor");

        var existingUser = await userManager.FindByEmailAsync(dto.Email);

        if (existingUser is not null)
            return Result<string>.Conflict("Email already exists");

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await userManager.CreateAsync(user, dto.Password);

        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors.Select(e => e.Description).ToList();
            return Result<string>.Failure("Registration failed", ErrorType.Validation, errors);
        }

        var roleResult = await userManager.AddToRoleAsync(user, dto.Role);

        if (!roleResult.Succeeded)
        {
            var errors = roleResult.Errors.Select(e => e.Description).ToList();
            return Result<string>.Failure("Failed to assign role", ErrorType.Validation, errors);
        }

        if (dto.Role == UserRoles.Student)
        {
            var student = new Student
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Bio = null,
                AvatarUrl = null
            };

            await context.Students.AddAsync(student);
            await context.SaveChangesAsync();
        }

        logger.LogInformation("User registered successfully. Email: {Email}, Role: {Role}", dto.Email, dto.Role);

        return Result<string>.Success("Registration successful");
    }

    public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        logger.LogInformation("Login attempt for email: {Email}", dto.Email);

        var user = await userManager.FindByEmailAsync(dto.Email);

        if (user is null)
            return Result<AuthResponseDto>.Unauthorized("Invalid email or password");

        var passwordValid = await userManager.CheckPasswordAsync(user, dto.Password);

        if (!passwordValid)
            return Result<AuthResponseDto>.Unauthorized("Invalid email or password");

        var authResponse = await BuildAuthResponse(user);

        logger.LogInformation("Login successful for email: {Email}", dto.Email);

        return Result<AuthResponseDto>.Success(authResponse, "Login successful");
    }

    public async Task<Result<string>> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        logger.LogInformation("Forgot password requested for email: {Email}", dto.Email);

        var user = await userManager.FindByEmailAsync(dto.Email);

        if (user is null)
            return Result<string>.Success("If this email exists, a reset code has been sent");

        var code = new Random().Next(100000, 999999).ToString();

        user.ResetPasswordCode = code;
        user.ResetPasswordCodeExpiry = DateTime.UtcNow.AddMinutes(10);

        await userManager.UpdateAsync(user);

        var message = $"Сброс пароля. Ваш код: {code}";
        await emailService.SendEmailAsync(dto.Email, "Код подтверждения", message);

        return Result<string>.Success("If this email exists, a reset code has been sent");
    }

    public async Task<Result<string>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        logger.LogInformation("Reset password attempt for email: {Email}", dto.Email);

        if (dto.NewPassword != dto.ConfirmNewPassword)
            return Result<string>.ValidationFailure("Passwords do not match");

        var user = await userManager.FindByEmailAsync(dto.Email);

        if (user is null)
            return Result<string>.NotFound("User not found");

        if (string.IsNullOrWhiteSpace(user.ResetPasswordCode) || user.ResetPasswordCode != dto.Code)
            return Result<string>.ValidationFailure("Invalid confirmation code");

        if (user.ResetPasswordCodeExpiry is null || user.ResetPasswordCodeExpiry < DateTime.UtcNow)
            return Result<string>.ValidationFailure("Confirmation code expired");

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, dto.NewPassword);

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return Result<string>.Failure("Failed to reset password", ErrorType.Validation, errors);
        }

        user.ResetPasswordCode = null;
        user.ResetPasswordCodeExpiry = null;

        await userManager.UpdateAsync(user);

        return Result<string>.Success("Password reset successfully");
    }

    public async Task<Result<string>> ChangePasswordAsync(string userId, ChangePasswordDto dto)
    {
        logger.LogInformation("Change password attempt for userId: {UserId}", userId);

        var user = await userManager.FindByIdAsync(userId);

        if (user is null)
            return Result<string>.NotFound("User not found");

        if (dto.NewPassword != dto.ConfirmNewPassword)
            return Result<string>.ValidationFailure("Passwords do not match");

        var result = await userManager.ChangePasswordAsync(user, dto.OldPassword, dto.NewPassword);

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return Result<string>.Failure("Failed to change password", ErrorType.Validation, errors);
        }

        return Result<string>.Success("Password changed successfully");
    }

    public async Task<Result<string>> AssignRoleAsync(string email, string roleName)
    {
        logger.LogInformation("Assign role attempt. Email: {Email}, Role: {Role}", email, roleName);

        var allRoles = new[] { UserRoles.Admin, UserRoles.Instructor, UserRoles.Student };

        if (!allRoles.Contains(roleName))
            return Result<string>.ValidationFailure($"Role must be one of: {string.Join(", ", allRoles)}");

        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
            return Result<string>.NotFound("User not found");

        if (await userManager.IsInRoleAsync(user, roleName))
            return Result<string>.Conflict($"User already has role {roleName}");

        var result = await userManager.AddToRoleAsync(user, roleName);

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return Result<string>.Failure("Failed to assign role", ErrorType.Validation, errors);
        }

        if (roleName == UserRoles.Student && !context.Students.Any(s => s.UserId == user.Id))
        {
            await context.Students.AddAsync(new Student
            {
                Id = Guid.NewGuid(),
                UserId = user.Id
            });

            await context.SaveChangesAsync();
        }

        return Result<string>.Success($"Role '{roleName}' assigned successfully");
    }

    public async Task<Result<string>> RemoveRoleAsync(string email, string roleName)
    {
        logger.LogInformation("Remove role attempt. Email: {Email}, Role: {Role}", email, roleName);

        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
            return Result<string>.NotFound("User not found");

        var result = await userManager.RemoveFromRoleAsync(user, roleName);

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return Result<string>.Failure("Failed to remove role", ErrorType.Validation, errors);
        }

        return Result<string>.Success($"Role '{roleName}' removed successfully");
    }

    private async Task<AuthResponseDto> BuildAuthResponse(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var token = GenerateJwtToken(user, roles);

        return new AuthResponseDto
        {
            Token = token,
            Email = user.Email ?? string.Empty,
            FullName = $"{user.FirstName} {user.LastName}",
            Roles = roles
        };
    }

    private string GenerateJwtToken(ApplicationUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? string.Empty),
            new(ClaimTypes.Email, user.Email ?? string.Empty)
        };

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}