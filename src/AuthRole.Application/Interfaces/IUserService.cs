using AuthRole.Application.DTOs.Requests;
using AuthRole.Application.DTOs.Responses;

namespace AuthRole.Application.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserResponse>> GetUsersAsync();
    Task<UserResponse?> GetUserByIdAsync(Guid id);
    Task<bool> UpdateUserAsync(Guid id, UpdateUserRequest request);
    Task<bool> DeleteUserAsync(Guid id);
}
