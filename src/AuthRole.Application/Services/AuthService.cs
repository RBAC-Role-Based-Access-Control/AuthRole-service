using AuthRole.Application.DTOs.Requests;
using AuthRole.Application.DTOs.Responses;
using AuthRole.Application.Interfaces;
using AuthRole.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AuthRole.Application.Services;

public sealed class AuthService(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher,
    IJwtProvider jwtProvider,
    IConfiguration configuration) : IAuthService
{
    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        if (await context.Users.AnyAsync(u => u.Email == request.Email))
        {
            return null;
        }

        var userRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "User")
            ?? throw new InvalidOperationException("Default 'User' role not found.");

        var user = new User
        {
            Email = request.Email,
            PasswordHash = passwordHasher.Hash(request.Password),
            IsActive = true, // Set to true for now to allow immediate login
            CreatedAt = DateTimeOffset.UtcNow,
            Profile = new UserProfile
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                UpdatedAt = DateTimeOffset.UtcNow
            }
        };

        user.UserRoles.Add(new UserRole { RoleId = userRole.Id });

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return null;
        }

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponse?> RefreshTokenAsync(RefreshTokenRequest request)
    {
        var refreshToken = await context.RefreshTokens
            .Include(rt => rt.User)
                .ThenInclude(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);

        if (refreshToken == null || refreshToken.RevokedAt != null || refreshToken.ExpiresAt < DateTimeOffset.UtcNow)
        {
            return null;
        }

        // Refresh Token Rotation
        var newRefreshToken = jwtProvider.GenerateRefreshToken();
        
        var rotatedToken = new RefreshToken
        {
            UserId = refreshToken.UserId,
            Token = newRefreshToken,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(double.Parse(configuration["Jwt:RefreshTokenExpirationDays"] ?? "7")),
            CreatedAt = DateTimeOffset.UtcNow
        };

        // Revoke the old token
        refreshToken.RevokedAt = DateTimeOffset.UtcNow;
        refreshToken.ReplacedByToken = newRefreshToken;

        context.RefreshTokens.Add(rotatedToken);
        await context.SaveChangesAsync();

        var roles = refreshToken.User.UserRoles.Select(ur => ur.Role.Name);
        var permissions = refreshToken.User.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.Code);

        var accessToken = jwtProvider.GenerateAccessToken(refreshToken.User, roles, permissions);

        return new AuthResponse(accessToken, newRefreshToken, rotatedToken.ExpiresAt.UtcDateTime);
    }

    public async Task<bool> RevokeTokenAsync(RevokeTokenRequest request)
    {
        var refreshToken = await context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);

        if (refreshToken == null || refreshToken.RevokedAt != null)
        {
            return false;
        }

        refreshToken.RevokedAt = DateTimeOffset.UtcNow;
        await context.SaveChangesAsync();

        return true;
    }

    private async Task<AuthResponse> GenerateAuthResponseAsync(User user)
    {
        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var permissions = user.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.Code)
            .ToList();

        var accessToken = jwtProvider.GenerateAccessToken(user, roles, permissions);
        var refreshTokenValue = jwtProvider.GenerateRefreshToken();
        
        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshTokenValue,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(double.Parse(configuration["Jwt:RefreshTokenExpirationDays"] ?? "7")),
            CreatedAt = DateTimeOffset.UtcNow
        };

        context.RefreshTokens.Add(refreshToken);
        await context.SaveChangesAsync();

        return new AuthResponse(accessToken, refreshTokenValue, refreshToken.ExpiresAt.UtcDateTime);
    }
}
