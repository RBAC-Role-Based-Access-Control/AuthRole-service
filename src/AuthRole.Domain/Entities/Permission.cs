namespace AuthRole.Domain.Entities;

public sealed class Permission
{
    public long Id { get; set; }
    public string Code { get; set; } = null!;
    public string? Module { get; set; }
    public string? Description { get; set; }

    // Navigation Properties
    public ICollection<RolePermission> RolePermissions { get; set; } = [];
}
