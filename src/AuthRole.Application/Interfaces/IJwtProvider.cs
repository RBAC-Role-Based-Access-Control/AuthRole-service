using AuthRole.Domain.Entities;

namespace AuthRole.Application.Interfaces;

public interface IJwtProvider
{
    string GenerateAccessToken(User user, IEnumerable<string> roles, IEnumerable<string> permissions);
    string GenerateRefreshToken();
}
