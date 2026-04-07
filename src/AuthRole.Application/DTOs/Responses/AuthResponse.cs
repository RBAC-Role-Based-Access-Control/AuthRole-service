namespace AuthRole.Application.DTOs.Responses;

public sealed record AuthResponse(string Token, string RefreshToken, DateTime Expiration);
