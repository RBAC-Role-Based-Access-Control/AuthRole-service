namespace AuthRole.Application.DTOs.Responses;

public sealed record PermissionResponse(
    long Id,
    string Code,
    string? Description,
    string? Module);
