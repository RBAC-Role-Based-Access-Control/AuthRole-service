using AuthRole.Application.DTOs.Requests;
using AuthRole.Application.DTOs.Responses;
using AuthRole.Application.Interfaces;
using AuthRole.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthRole.Application.Services;

public sealed class UserService(IApplicationDbContext context, IPermissionService permissionService) : IUserService
{
    public async Task<IEnumerable<UserResponse>> GetUsersAsync()
    {
        var users = await context.Users
            .Include(u => u.Profile)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .ToListAsync();

        return users.Select(MapToResponse);
    }

    public async Task<UserResponse?> GetUserByIdAsync(Guid id)
    {
        var user = await context.Users
            .Include(u => u.Profile)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id);

        return user != null ? MapToResponse(user) : null;
    }

    public async Task<bool> UpdateUserAsync(Guid id, UpdateUserRequest request)
    {
        var user = await context.Users
            .Include(u => u.Profile)
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null) return false;

        // Update profile
        if (user.Profile != null)
        {
            user.Profile.FirstName = request.FirstName;
            user.Profile.LastName = request.LastName;
            user.Profile.UpdatedAt = DateTimeOffset.UtcNow;
        }

        user.IsActive = request.IsActive;

        // Update roles
        user.UserRoles.Clear();
        var roles = await context.Roles
            .Where(r => request.Roles.Contains(r.Name))
            .ToListAsync();

        foreach (var role in roles)
        {
            user.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
        }

        await context.SaveChangesAsync();
        
        // Invalidate permissions cache as roles might have changed
        await permissionService.InvalidateUserPermissionsAsync(id);

        return true;
    }

    public async Task<bool> DeleteUserAsync(Guid id)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return false;

        user.DeletedAt = DateTimeOffset.UtcNow;
        await context.SaveChangesAsync();

        return true;
    }

    private static UserResponse MapToResponse(User user) => new(
        user.Id,
        user.Email,
        user.Profile?.FirstName ?? string.Empty,
        user.Profile?.LastName ?? string.Empty,
        user.IsActive,
        user.CreatedAt,
        user.UserRoles.Select(ur => ur.Role.Name));
}
