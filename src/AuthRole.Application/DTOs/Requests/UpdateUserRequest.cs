namespace AuthRole.Application.DTOs.Requests;

public sealed record UpdateUserRequest(
    string FirstName,
    string LastName,
    bool IsActive,
    IEnumerable<string> Roles);
