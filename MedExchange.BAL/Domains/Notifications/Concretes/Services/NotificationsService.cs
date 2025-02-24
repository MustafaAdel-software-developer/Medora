namespace MedExchange.BAL.Domains.NPI.Concretes.Services
{
    public class NotificationsService : INotificationsService
    {
        private readonly INotificationsUnitOfWork _notificationUnitOfWork;
        private readonly IGenericService _genericService;
        public NotificationsService(INotificationsUnitOfWork notificationUnitOfWork, IGenericService genericService)
        {
            _notificationUnitOfWork = notificationUnitOfWork;
            _genericService = genericService;
        }

        public async Task<Response> HandleNotificationResponseAsync(Notifications notification, NotificationsForUpdateDto notify)
        {
            string responseMessage;

            if (notification.IsHighPriority && (!notify.Values.IsEmailEnabled && !notify.Values.IsSMSEnabled))
            {
                responseMessage = string.Format(ResponseMessages.HighPriorityNotification, notify.Key.ToString());
                return await _genericService.CreateResponse(ResponseMessages.Error, responseMessage);
            }

            if (!notification.HasEmail && notify.Values.IsEmailEnabled)
            {
                responseMessage = string.Format(ResponseMessages.NotSendEmailNotification, notify.Key.ToString());
                return await _genericService.CreateResponse(ResponseMessages.Error, responseMessage);
            }

            if (!notification.HasSMS && notify.Values.IsSMSEnabled)
            {
                responseMessage = string.Format(ResponseMessages.NotSendSmsNotification, notify.Key.ToString());
                return await _genericService.CreateResponse(ResponseMessages.Error, responseMessage);
            }

            return null;
        }

    }
}