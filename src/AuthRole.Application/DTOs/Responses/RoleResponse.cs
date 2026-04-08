namespace AuthRole.Application.DTOs.Responses;

public sealed record RoleResponse(
    long Id,
    string Name,
    string? Description,
    IEnumerable<PermissionResponse> Permissions);
