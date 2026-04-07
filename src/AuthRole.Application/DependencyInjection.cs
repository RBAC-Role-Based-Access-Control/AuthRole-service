using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace AuthRole.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddValidatorsFromAssembly(assembly);
        services.AddAutoMapper(assembly);

        services.AddScoped<IAuthService, Services.AuthService>();
        services.AddScoped<IPermissionService, Services.PermissionService>();
        services.AddScoped<IUserContext, Services.UserContext>();
        services.AddHttpContextAccessor();

        return services;
    }
}
