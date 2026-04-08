namespace AuthRole.Application.DTOs.Responses;

public sealed record UserResponse(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    bool IsActive,
    DateTimeOffset CreatedAt,
    IEnumerable<string> Roles);
