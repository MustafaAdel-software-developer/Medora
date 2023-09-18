namespace MedExchange.PL.Filters
{
    public class AuthorizeBankAccountData : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var recordId = Guid.Empty;
            if (context.ActionArguments.TryGetValue("id", out var recordIdFromRoute))
            {
                if (recordIdFromRoute is Guid guidRecordId)
                {
                    recordId = guidRecordId;
                }
                else if (Guid.TryParse(recordIdFromRoute?.ToString(), out var parsedGuid))
                {
                    recordId = parsedGuid;
                }
            }

            var currentUser = context.HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
            var bankAccounts = context.HttpContext.RequestServices.GetRequiredService<IBankAccountInfosUnitOfWork>();
            var checkRecordInEntityId = await bankAccounts.
                IsRecordExistByExpressionAsync(b => b.Id == recordId && b.EntityId == Guid.Parse(currentUser.GetEntityId()));
            if (checkRecordInEntityId) 
            {
                await next();
            }
            context.Result = new ForbidResult();
        }
    }
}
