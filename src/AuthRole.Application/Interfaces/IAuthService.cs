using AuthRole.Application.DTOs.Requests;
using AuthRole.Application.DTOs.Responses;

namespace AuthRole.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse?> RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    Task<AuthResponse?> RefreshTokenAsync(RefreshTokenRequest request);
    Task<bool> RevokeTokenAsync(RevokeTokenRequest request);
}
