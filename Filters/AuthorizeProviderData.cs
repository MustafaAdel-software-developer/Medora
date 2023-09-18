namespace MedExchange.PL.Filters
{
    //public class AuthorizeProviderData : Attribute, IAsyncActionFilter
    //{
    //    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    //    {
    //        var identifierIdForEdit = Guid.Empty;
    //        if (context.ActionArguments.TryGetValue("identifierId", out var identifierIdFromRoute))
    //        {
    //            if (identifierIdFromRoute is Guid guididentifierId)
    //            {
    //                identifierIdForEdit = guididentifierId;
    //            }
    //            else if (Guid.TryParse(identifierIdFromRoute?.ToString(), out var parsedGuid))
    //            {
    //                identifierIdForEdit = parsedGuid;
    //            }
    //        }
    //        var identifierIdForGet= Guid.Empty;
    //        if (context.ActionArguments.TryGetValue("id", out var identifierIdForGetData))
    //        {
    //            if (identifierIdForGetData is Guid guididentifierId)
    //            {
    //                identifierIdForGet = guididentifierId;
    //            }
    //            else if (Guid.TryParse(identifierIdForGetData?.ToString(), out var parsedGuid))
    //            {
    //                identifierIdForGet = parsedGuid;
    //            }
    //        }

    //        var userId = string.Empty;
    //        if (context.ActionArguments.TryGetValue("id", out var userIdFromRoute))
    //        {
    //            if (userIdFromRoute is string stringUserId)
    //                userId = stringUserId;
    //        }

    //        var dbContext = context.HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
    //        var entityUser = context.HttpContext.RequestServices.GetRequiredService<IEntityUserUnitOfWorks>();
    //        var currentUser = context.HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
    //        var roleManager = context.HttpContext.RequestServices.GetRequiredService<RoleManager<ApplicationRole>>();
    //        var entityIdFromToken = currentUser.GetEntityId();
    //        var userIdFromToken = currentUser.GetUserId();
    //        var roleFromToken = currentUser.GetUserEntityRole();
    //        var roleSystemAdmin = Enum.GetName(typeof(Roles), 2);


    //    }
    //}
}
