using AuthRole.Application.DTOs.Requests;
using AuthRole.Application.DTOs.Responses;

namespace AuthRole.Application.Interfaces;

public interface IRoleService
{
    Task<IEnumerable<RoleResponse>> GetRolesAsync();
    Task<RoleResponse?> GetRoleByIdAsync(long id);
    Task<RoleResponse> CreateRoleAsync(CreateRoleRequest request);
    Task<bool> UpdateRoleAsync(long id, UpdateRoleRequest request);
    Task<bool> DeleteRoleAsync(long id);
    Task<IEnumerable<PermissionResponse>> GetPermissionsAsync();
}
