using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace AuthRole.Api.Extensions;

public static class AuthenticationServiceExtensions
{
    public static IServiceCollection AddAuthenticationServices(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection("Jwt");
        var secretKey = jwtSettings["Key"] ?? throw new InvalidOperationException("JWT Secret Key is missing");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ClockSkew = TimeSpan.Zero
            };
        });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));

            // User Management Policies
            options.AddPolicy("RequireUserView", policy => policy.RequireClaim("permission", "USER_VIEW"));
            options.AddPolicy("RequireUserCreate", policy => policy.RequireClaim("permission", "USER_CREATE"));
            options.AddPolicy("RequireUserUpdate", policy => policy.RequireClaim("permission", "USER_UPDATE"));
            options.AddPolicy("RequireUserDelete", policy => policy.RequireClaim("permission", "USER_DELETE"));
            
            // Role Management Policies
            options.AddPolicy("RequireRoleView", policy => policy.RequireClaim("permission", "ROLE_VIEW"));
            options.AddPolicy("RequireRoleManage", policy => policy.RequireClaim("permission", "ROLE_MANAGE"));
        });

        return services;
    }
}
