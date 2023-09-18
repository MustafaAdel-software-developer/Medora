namespace MedExchange.PL.Filters
{
    public class AuthorizeEntityToken : Attribute, IAsyncActionFilter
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
            var currentUser = context.HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
            var entityUser = context.HttpContext.RequestServices.GetRequiredService<IEntityUserUnitOfWorks>();
            var checkUserExistInEntity = await entityUser
                .IsRecordExistByExpressionAsync(eu => eu.ApplicationUserId == currentUser.GetUserId() && eu.EntityId == entityId );
            if (checkUserExistInEntity)
                await next();
            else
                context.Result = new ForbidResult();
        }
    }
}
