namespace MedExchange.PL.Filters;
public class AuthorizeNotOrderingOnlyStaffAttribute : Attribute, IAsyncActionFilter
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
        var dbContext = context.HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
        var currentUser = context.HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
        var roleManager = context.HttpContext.RequestServices.GetRequiredService<RoleManager<ApplicationRole>>();
        var entityIdFromToken = currentUser.GetEntityId();
        var roleFromToken = currentUser.GetUserEntityRole();
        var roleSystemAdmin = Enum.GetName(typeof(Roles), 2);
        if (entityIdFromToken == entityId.ToString())
        {
            var userRoleInEntity = await dbContext.UserRoles
            .Where(ur => ur.UserId == currentUser.GetUserId() && ur.EntityId == entityId)
            .Select(ur => ur.RoleId)
            .FirstOrDefaultAsync();
            var userRole = await roleManager.FindByIdAsync(userRoleInEntity);
            var userRoleName = userRole.Name;
            var roleOrderingOnlyStaff = Enum.GetName(typeof(Roles), 5);
            if (userRoleName != roleOrderingOnlyStaff)
                await next();
            else
                context.Result = new ForbidResult();
        }
        else if (roleFromToken == roleSystemAdmin)
            await next();
        else
            context.Result = new ForbidResult();
    }
}