using AuthRole.Application;
using AuthRole.Infrastructure;
using AuthRole.Api.Middlewares;
using AuthRole.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Register Clean Architecture layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Setup Authentication and Authorization
builder.Services.AddAuthenticationServices(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Global Middlewares
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<ClientInfoMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

try 
{
    await AuthRole.Api.SeedTestToken.GetAdminTokenAsync(app.Services);
}
catch (Exception ex)
{
    Console.WriteLine($"TOKEN FETCH ERROR: {ex.Message}");
    if (ex.InnerException != null) Console.WriteLine($"INNER: {ex.InnerException.Message}");
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
