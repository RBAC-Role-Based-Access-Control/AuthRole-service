namespace AuthRole.Application.DTOs.Requests;

public sealed record CreateRoleRequest(
    string Name,
    string? Description,
    IEnumerable<long> PermissionIds);
