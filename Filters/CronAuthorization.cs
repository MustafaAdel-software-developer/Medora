namespace MedExchange.PL.Middlewares
{
    public class CronAuthorization : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Retrieve allowed IPs and secure key from configuration
            if (context.HttpContext.RequestServices.GetService(typeof(IConfiguration)) is IConfiguration configuration)
            {
                var allowedIPs = configuration.GetSection("CronSettings:CronExecuteIPs").Get<string[]>();
                var validKey = configuration["CronSettings:SecureKey"];
                var callerIp = context.HttpContext.Connection.RemoteIpAddress?.ToString();
                string secureKey = context.HttpContext.Request.Query["secureKey"];

                // Validate IP Address
                if (!allowedIPs.Contains(callerIp))
                {
                    context.Result = new UnauthorizedObjectResult(new
                    {
                        Error = "Not Authorized",
                        CallerIP = callerIp,
                        Description = "Invalid Caller Address"
                    });
                    return;
                }

                // Validate Security Key
                if (string.IsNullOrEmpty(secureKey) || secureKey != validKey)
                {
                    context.Result = new UnauthorizedObjectResult(new
                    {
                        Error = "Not Authorized",
                        CallerIP = callerIp,
                        Description = "Invalid or Missing Security Key"
                    });
                    return;
                }
            }

            // If both the IP and key are valid, proceed with the action
            await next();
        }
    }
}