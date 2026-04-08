namespace AuthRole.Application.DTOs.Requests;

public sealed record UpdateRoleRequest(
    string Name,
    string? Description,
    IEnumerable<long> PermissionIds);
