using AuthRole.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace AuthRole.Api.Middlewares;

public sealed class ClientInfoMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IUserContext userContext)
    {
        userContext.IpAddress = context.Connection.RemoteIpAddress?.ToString();
        userContext.UserAgent = context.Request.Headers.UserAgent.ToString();

        await next(context);
    }
}
