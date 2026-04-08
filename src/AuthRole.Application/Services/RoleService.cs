using AuthRole.Application.DTOs.Requests;
using AuthRole.Application.DTOs.Responses;
using AuthRole.Application.Interfaces;
using AuthRole.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthRole.Application.Services;

public sealed class RoleService(IApplicationDbContext context, IPermissionService permissionService) : IRoleService
{
    public async Task<IEnumerable<RoleResponse>> GetRolesAsync()
    {
        var roles = await context.Roles
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .ToListAsync();

        return roles.Select(MapToResponse);
    }

    public async Task<RoleResponse?> GetRoleByIdAsync(long id)
    {
        var role = await context.Roles
            .Include(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Id == id);

        return role != null ? MapToResponse(role) : null;
    }

    public async Task<RoleResponse> CreateRoleAsync(CreateRoleRequest request)
    {
        var role = new Role
        {
            Name = request.Name,
            Description = request.Description
        };

        foreach (var permissionId in request.PermissionIds)
        {
            role.RolePermissions.Add(new RolePermission { PermissionId = permissionId });
        }

        context.Roles.Add(role);
        await context.SaveChangesAsync();

        return MapToResponse(role);
    }

    public async Task<bool> UpdateRoleAsync(long id, UpdateRoleRequest request)
    {
        var role = await context.Roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (role == null) return false;

        role.Name = request.Name;
        role.Description = request.Description;

        // Update permissions
        role.RolePermissions.Clear();
        foreach (var permissionId in request.PermissionIds)
        {
            role.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = permissionId });
        }

        await context.SaveChangesAsync();

        // Invalidate all users' permissions cache who have this role
        var affectedUserIds = await context.UserRoles
            .Where(ur => ur.RoleId == id)
            .Select(ur => ur.UserId)
            .ToListAsync();

        foreach (var userId in affectedUserIds)
        {
            await permissionService.InvalidateUserPermissionsAsync(userId);
        }

        return true;
    }

    public async Task<bool> DeleteRoleAsync(long id)
    {
        var role = await context.Roles.FirstOrDefaultAsync(r => r.Id == id);
        if (role == null) return false;

        context.Roles.Remove(role);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<PermissionResponse>> GetPermissionsAsync()
    {
        var permissions = await context.Permissions.ToListAsync();
        return permissions.Select(p => new PermissionResponse(p.Id, p.Code, p.Description, p.Module));
    }

    private static RoleResponse MapToResponse(Role role) => new(
        role.Id,
        role.Name,
        role.Description,
        role.RolePermissions.Select(rp => new PermissionResponse(
            rp.Permission.Id, 
            rp.Permission.Code, 
            rp.Permission.Description, 
            rp.Permission.Module)));
}
