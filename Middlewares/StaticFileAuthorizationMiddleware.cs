using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;

public class StaticFileAuthorizationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly Regex _resourcePathRegex =
        new Regex(@"^//Resources/.*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public StaticFileAuthorizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (_resourcePathRegex.IsMatch(context.Request.Path))
        {
            var authenticateResult = await context.AuthenticateAsync(JwtBearerDefaults.AuthenticationScheme);

            if (!authenticateResult.Succeeded)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Unauthorized");
                return;
            }
            //get name identifier from the token
            var userId = authenticateResult.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
            //get user from the database
            var user = await context.RequestServices.GetRequiredService<UserManager<ApplicationUser>>().FindByIdAsync(userId);
            if (!user.IsAdmin)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Unauthorized");
                return;
            }
            
        }

        await _next(context);
    }
}