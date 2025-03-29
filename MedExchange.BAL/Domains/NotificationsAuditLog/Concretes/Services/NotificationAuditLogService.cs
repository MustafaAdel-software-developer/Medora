namespace MedExchange.BAL.Domains.NotificationsAuditLog.Concretes.Services
{
    public class NotificationAuditLogService: INotificationAuditLogService
    {
        private readonly INotificationAuditLogUnitOfWork _notificationAuditLogUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly ICurrentUser _currentUser;
        public NotificationAuditLogService(INotificationAuditLogUnitOfWork notificationAuditLogUnitOfWork,
                                           IGenericService genericService,
                                           ICurrentUser currentUser)
        {
            _notificationAuditLogUnitOfWork = notificationAuditLogUnitOfWork;
            _genericService = genericService;
            _currentUser = currentUser;
        }

        public async Task<OneOf<List<NotificationAuditLogForReadDto>, Response>> GetAllLogsAsync(SieveModel sieveModel)
        {
            return await _notificationAuditLogUnitOfWork.GetAllNotificationLogsAsync(sieveModel);
        }

        public async Task<Response> DeleteNotificationAuditLog(Guid Id)
        {
            var log = await _notificationAuditLogUnitOfWork.ReadByIdAsync(Id);
            if (log is null)
                return await _genericService.CreateResponse(ResponseMessages.Error,
                    ResponseMessages.NotFound(ResponseMessages.NotificationAuditLog));

            await _notificationAuditLogUnitOfWork.DeleteAsync(Id);
            return await _genericService.CreateResponse(ResponseMessages.Success,
                ResponseMessages.Deleted(ResponseMessages.NotificationAuditLog));
        }

    }
}
