using AuthRole.Application.DTOs.Requests;
using AuthRole.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace AuthRole.Api;

public static class AdminSeeder
{
    public static async Task SeedAdminAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
        
        Console.WriteLine("--- Seeding Admin User ---");
        var request = new RegisterRequest("admin@authrole.com", "Admin123!", "System", "Admin");
        var response = await authService.RegisterAsync(request);
        
        if (response != null)
        {
            Console.WriteLine("Admin user created successfully!");
            Console.WriteLine("ACCESS TOKEN:");
            Console.WriteLine(response.Token);
            Console.WriteLine("--------------------------");
        }
        else
        {
            Console.WriteLine("Admin user already exists or seeding failed.");
            // Try login to get token if exists
            var loginResponse = await authService.LoginAsync(new LoginRequest("admin@authrole.com", "Admin123!"));
            if (loginResponse != null)
            {
                Console.WriteLine("Logged in as Admin:");
                Console.WriteLine("ACCESS TOKEN:");
                Console.WriteLine(loginResponse.Token);
                Console.WriteLine("--------------------------");
            }
        }
    }
}
