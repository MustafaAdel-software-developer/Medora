namespace MedExchange.PL.Filters
{
    public class AuthorizeDueDiligenceDataAttribute : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var identifierId = Guid.Empty;
            if (context.ActionArguments.TryGetValue("identifierId", out var identifierIdFromRoute))
            {
                if (identifierIdFromRoute is Guid guidEntityId)
                {
                    identifierId = guidEntityId;
                }
                else if (Guid.TryParse(identifierIdFromRoute?.ToString(), out var parsedGuid))
                {
                    identifierId = parsedGuid;
                }
            }

            var currentUser = context.HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
            var identification = context.HttpContext.RequestServices.GetRequiredService<IIdentificationUnitOfWork>();
            var IdentifierIdFromToken = currentUser.GetIdentifierId();
            var userEntityRoleFromToken = currentUser.GetUserEntityRole();
            var roleAdmin = Enum.GetName(typeof(Roles), 3);
            var identifierIdForUser = await identification
                .GetSelectedColumnsByCondition(i => i.ModelType == EntityType.Individual && i.ModelId == currentUser.GetUserId()
            , i => i.Id);
            if (IdentifierIdFromToken == identifierId.ToString() && userEntityRoleFromToken == roleAdmin)
                await next();
            else if(identifierIdForUser.ToString() == identifierId.ToString())
                await next();
            else
                context.Result = new ForbidResult();
        }
    }
}
