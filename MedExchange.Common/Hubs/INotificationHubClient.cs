namespace MedExchange.Common.Hubs;
public interface INotificationHubClient
{
    Task NotifyOrderTracking(Notification notification);
    Task NotifyUserTracking(UserTrackingNotification notification);
    Task NotifyDueDiligenceTracking(DueDiligenceTrackingNotification notification);
    Task NotifyDisablePractice(DisablePracticeNotification notification);
    Task NotifyEnableOrDisableRenderViewNotification(EnableOrDisableRenderViewNotification notification);
    Task NotifyProviderTracking(ProviderTrackingNotification notification);
    Task NotifyTeamTracking(UserTeamsProviderNotification notification);
}
