namespace MedExchange.PL.Middlewares
{
    public class TokenValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public TokenValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, UserManager<ApplicationUser> userManager)
        {
            if (!context.User.Identity?.IsAuthenticated ?? true)
            {
                await _next(context);
                return;
            }

            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await userManager.FindByIdAsync(userId);

            if (user is null)
            {
                context.Response.StatusCode = 401;
                return;
            }

            var issuedAtClaim = context.User.FindFirstValue(JwtRegisteredClaimNames.Iat);
            DateTime tokenIssuedAt = issuedAtClaim != null && long.TryParse(issuedAtClaim, out var iatValue)
                ? DateTimeOffset.FromUnixTimeSeconds(iatValue).UtcDateTime
                : DateTime.UtcNow;

            if (user.ExpiresAllTokensIssuedBefore >= tokenIssuedAt)
            {
                context.Response.StatusCode = 401;
                return;
            }

            await _next(context);
        }
    }
}