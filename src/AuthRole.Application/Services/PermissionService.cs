using AuthRole.Application.Interfaces;
using AuthRole.Domain.Entities;
using AuthRole.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AuthRole.Application.Services;

public sealed class PermissionService(
    ICacheService cache,
    ApplicationDbContext context) : IPermissionService
{
    private const string CacheKeyPrefix = "user:{0}:permissions";

    public async Task<HashSet<string>> GetUserPermissionsAsync(Guid userId)
    {
        string cacheKey = string.Format(CacheKeyPrefix, userId);
        
        // 1. Check Cache
        var cachedPermissions = await cache.GetAsync<HashSet<string>>(cacheKey);
        if (cachedPermissions != null)
        {
            return cachedPermissions;
        }

        // 2. Cache Miss: Query DB (Join Users -> UserRoles -> Roles -> RolePermissions -> Permissions)
        var permissions = await context.Users
            .Where(u => u.Id == userId)
            .SelectMany(u => u.UserRoles)
            .Select(ur => ur.Role)
            .SelectMany(r => r.RolePermissions)
            .Select(rp => rp.Permission.Code)
            .ToHashSetAsync();

        // 3. Save to Cache (Absolute Expiration of 1 hour)
        await cache.SetAsync(cacheKey, permissions, TimeSpan.FromHours(1));

        return permissions;
    }

    public async Task InvalidateUserPermissionsAsync(Guid userId)
    {
        string cacheKey = string.Format(CacheKeyPrefix, userId);
        await cache.RemoveAsync(cacheKey);
    }
}
