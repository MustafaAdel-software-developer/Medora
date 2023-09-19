namespace MedExchange.PL.Middlewares
{
    public class AuthorizedRoutesMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IWebHostEnvironment _env;

        public AuthorizedRoutesMiddleware(RequestDelegate next, IWebHostEnvironment env)
        {
            _next = next;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context, UserManager<ApplicationUser> userManager)
        {
            // Allow only in the Development environment
            if (_env.IsDevelopment())
            {
                // Check if the request path contains restricted folders
                if (
                    context.Request.Path.Value.ToLowerInvariant().Contains("swagger") ||
                    context.Request.Path.Value.ToLowerInvariant().Contains("hangfire") ||
                    context.Request.Path.Value.ToLowerInvariant().Contains("certificates") ||
                    context.Request.Path.Value.ToLowerInvariant().Contains("logs") ||
                    context.Request.Path.Value.ToLowerInvariant().Contains("protectionkeys")
                )
                {
                    string authHeader = context.Request.Headers["Authorization"];
                    if (authHeader != null && authHeader.StartsWith("Basic "))
                    {
                        // Get the credentials from request header
                        var header = AuthenticationHeaderValue.Parse(authHeader);
                        var inBytes = Convert.FromBase64String(header.Parameter);
                        var credentials = Encoding.UTF8.GetString(inBytes).Split(':');
                        var username = credentials[0];
                        var password = credentials[1];

                        // Validate credentials
                        if (username.Equals(Credentials.UserName) && password.Equals(Credentials.Password))
                        {
                            await _next.Invoke(context).ConfigureAwait(false);
                            return;
                        }
                    }

                    // Return Unauthorized for requests without valid credentials in Development
                    context.Response.Headers["WWW-Authenticate"] = "Basic";
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    return;
                }
            }
            else
            {
                // Block access to these paths in Testing, Staging, and Production environments
                if (
                    context.Request.Path.Value.ToLowerInvariant().Contains("swagger") ||
                    context.Request.Path.Value.ToLowerInvariant().Contains("hangfire") ||
                    context.Request.Path.Value.ToLowerInvariant().Contains("certificates") ||
                    context.Request.Path.Value.ToLowerInvariant().Contains("logs") ||
                    context.Request.Path.Value.ToLowerInvariant().Contains("protectionkeys")
                )
                {

                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    context.Response.Redirect("/404");

                    return;
                }
            }

            // Continue to the next middleware for other requests
            await _next.Invoke(context).ConfigureAwait(false);
        }
    }

}