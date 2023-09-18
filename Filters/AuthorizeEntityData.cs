namespace MedExchange.PL.Filters;

public class AuthorizeEntityDataAttribute : Attribute, IAsyncActionFilter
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
        if (entityIdFromToken == entityId.ToString())
        {
            var userRoleIdInEntity = await dbContext.UserRoles
            .Where(ur => ur.UserId == currentUser.GetUserId() && ur.EntityId == entityId)
            .Select(ur => ur.RoleId)
            .FirstOrDefaultAsync();

            var userRole = await roleManager.FindByIdAsync(userRoleIdInEntity);
            var userRoleName = userRole.Name;

            var allowedRoles = new[]
            {
        Enum.GetName(typeof(Roles), 3), // admin
        Enum.GetName(typeof(Roles), 4), // staff
        Enum.GetName(typeof(Roles), 5)  // ordering only staff
      };

            if (allowedRoles.Contains(userRoleName))
                await next();
            else
                context.Result = new ForbidResult();
        }
        else
            context.Result = new ForbidResult();
    }
}