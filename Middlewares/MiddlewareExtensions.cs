public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseTokenValidationMiddleware(this IApplicationBuilder builder) => builder.UseMiddleware<TokenValidationMiddleware>();

    public static IApplicationBuilder UseGlobalExceptionHandlingMiddleware(this IApplicationBuilder builder) => builder.UseMiddleware<GlobalExceptionHandlingMiddleware>();

    public static IApplicationBuilder UseAuthorizedRoutes(this IApplicationBuilder builder) => builder.UseMiddleware<AuthorizedRoutesMiddleware>();
}