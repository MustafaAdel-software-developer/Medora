
namespace MedExchange.Common.Hubs;
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class NotificationHub : Hub<INotificationHubClient>
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        var userManager = Context.GetHttpContext().RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByIdAsync(userId);
        user.ConnectionId = Context.ConnectionId;
        await userManager.UpdateAsync(user);
        await base.OnConnectedAsync();
    }
}
