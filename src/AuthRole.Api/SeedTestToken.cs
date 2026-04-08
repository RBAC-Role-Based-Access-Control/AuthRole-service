using AuthRole.Application.DTOs.Requests;
using AuthRole.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace AuthRole.Api;

public static class SeedTestToken
{
    public static async Task GetAdminTokenAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
        
        Console.WriteLine("--- Fetching Admin Token ---");
        var loginResponse = await authService.LoginAsync(new LoginRequest("admin@authrole.com", "Admin123!"));
        
        if (loginResponse != null)
        {
            Console.WriteLine("SUCCESS: Admin logged in!");
            Console.WriteLine("TOKEN_START:" + loginResponse.Token + ":TOKEN_END");
        }
        else
        {
            Console.WriteLine("ERROR: Could not log in. Check password hash or database mapping.");
        }
        Console.WriteLine("--------------------------");
    }
}
