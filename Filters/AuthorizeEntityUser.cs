namespace MedExchange.PL.Filters;
public class AuthorizeEntityUserAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var entityId = Guid.Empty;
        if (context.ActionArguments.TryGetValue("entityId", out var entityIdFromRoute))
        {
            if (entityIdFromRoute is Guid guidEntityId)
            {
                entityId = guidEntityId;
            }
            else if (Guid.TryParse(entityIdFromRoute?.ToString(), out var parsedGuid))
            {
                entityId = parsedGuid;
            }
        }
        if (entityId != Guid.Empty)
        {
            var currentUser = context.HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
            var entityIdFromToken = currentUser.GetEntityId();
            if (entityIdFromToken == entityId.ToString())
            {
                var entityUserUnitOfWork = context.HttpContext.RequestServices.GetRequiredService<IEntityUserUnitOfWorks>();
                var entityUserRecord = await entityUserUnitOfWork
                    .ReadRecordByExpressionAsync(eu => eu.ApplicationUserId == currentUser.GetUserId()
                    && eu.EntityId == entityId && eu.IsEnabled == true);
                if (entityUserRecord is not null)
                    await next();
                else
                    context.Result = new ForbidResult();
            }
            else
                context.Result = new ForbidResult();
        }
        else
            await next();
    }
}