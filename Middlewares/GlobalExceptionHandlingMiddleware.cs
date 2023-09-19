namespace MedExchange.PL.Middlewares
{
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;

        public GlobalExceptionHandlingMiddleware(RequestDelegate next, IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _next = next;
            _serviceProvider = serviceProvider;
            _configuration = configuration;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception error)
            {
                var response = context.Response;
                response.ContentType = "application/json";

                response.StatusCode = error switch
                {
                    ValidationException => (int)HttpStatusCode.BadRequest,
                    NotFoundException => (int)HttpStatusCode.NotFound,
                    _ => (int)HttpStatusCode.InternalServerError,
                };
                using var scope = _serviceProvider.CreateScope();
                var globalInfoUnitOfWork = scope.ServiceProvider.GetRequiredService<IBaseUnitOfWork<GlobalInfo>>();
                var supportInfo = await globalInfoUnitOfWork.GetSelectedColumnsByCondition(
                    g => g.CreatedAt < DateTime.UtcNow,
                    g => new { g.SupportEmail, MedExchangeCorporateAddress = g.MedExchangeCorporateAddress }
                );
                var standardResponse = new Response
                {
                    Status = error switch
                    {
                        ValidationException => "ValidationError",
                        NotFoundException => "NotFound",
                        _ => "Error"
                    },
                    Message = string.Format(ResponseMessages.SomethingWrongCallSupport, supportInfo.SupportEmail, supportInfo.MedExchangeCorporateAddress.ToString())
                };

                if (_configuration.GetValue<bool>("ErrorHandling:EnableErrorNotifications"))
                {
                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                    var currentUser = scope.ServiceProvider.GetRequiredService<ICurrentUser>();
                    var request = context.Request;
                    var userId = (currentUser.GetUserId() ?? "Not Available").Replace("{", "{{").Replace("}", "}}");
                    var statusCode = response.StatusCode.ToString();
                    var errorMessage = (error.Message ?? "No error message available").Replace("{", "{{").Replace("}", "}}");
                    var innerException = (error.InnerException?.Message ?? "No inner exception").Replace("{", "{{").Replace("}", "}}");
                    var stackTrace = (error.StackTrace ?? "No stack trace available").Replace("{", "{{").Replace("}", "}}");
                    var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
                    var requestPath = (request.Path.ToString() ?? "/").Replace("{", "{{").Replace("}", "}}");
                    var httpMethod = (request.Method ?? "UNKNOWN").Replace("{", "{{").Replace("}", "}}");
                    var queryParams = (request.QueryString.HasValue ? request.QueryString.Value : "None").Replace("{", "{{").Replace("}", "}}");
                    var fullRoute = $"{request.Scheme}://{request.Host}{request.Path}{request.QueryString}";
                    var emailMessage = new EmailSender(
                        to: _configuration.GetSection("ErrorHandling:NotificationRecipients").Get<List<string>>() ?? new List<string>(),
                        subject: "Unhandled Exception Notification",
                        content: string.Format(
                            CultureInfo.InvariantCulture,
                            ResponseMessages.ErrorReportingEmail,
                            userId,
                            statusCode,
                            errorMessage,
                            innerException,
                            stackTrace,
                            $"{timestamp} UTC",
                            requestPath,
                            httpMethod,
                            queryParams,
                            fullRoute
                        ),
                        nameOfVariable: "ExceptionDetails"
                    );
                    await emailService.SendEmail(emailMessage, ToType.SystemAdmin);
                }

                await response.WriteAsJsonAsync(standardResponse);
            }
        }
    }
}