namespace MedExchange.PL.Filters
{
    public class AuthorizeUserDataAttribute : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var userId = string.Empty;
            if (context.ActionArguments.TryGetValue("userId", out var userIdFromRoute))
            {
                if (userIdFromRoute is string stringUserId)
                    userId = stringUserId;
            }

            var currentUser = context.HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
            var userIdFromToken = currentUser.GetUserId();
            if (userId == userIdFromToken)
                await next();
            else
                context.Result = new ForbidResult();
        }
    }
}
