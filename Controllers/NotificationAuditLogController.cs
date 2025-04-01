namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class NotificationAuditLogController
    : BaseController<NotificationAuditLog, NotificationAuditLogForCreateDto, NotificationAuditLogForReadDto, NotificationAuditLogForUpdateDto>
    {
        private readonly INotificationAuditLogService _notificationAuditLogService;

        public NotificationAuditLogController(
            ILogger<BaseController<NotificationAuditLog, NotificationAuditLogForCreateDto, NotificationAuditLogForReadDto, NotificationAuditLogForUpdateDto>> logger,
            INotificationAuditLogService notificationAuditLogService,
            INotificationAuditLogUnitOfWork notificationAuditLogUnitOfWork,
            IGenericService genericService,
            ISieveProcessor sieveProcessor)
            : base(notificationAuditLogUnitOfWork, logger, genericService, sieveProcessor)
        {
            _notificationAuditLogService = notificationAuditLogService;
        }

        [HttpGet("GetAll")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = "SystemAdministrator")]
        public async Task<IActionResult> GetAllLogs([FromQuery] SieveModel sieveModel)
        {
            var logs = await _notificationAuditLogService.GetAllLogsAsync(sieveModel);
            return logs.IsT0 ? Ok(logs.AsT0) : NotFound(logs.AsT1);
        }


        /// <summary>
        /// Deletes a NotificationAuditLog by its ID.
        /// </summary>
        /// <param name="id">The ID of the Log to delete.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the Log is successfully deleted.
        /// Returns an HTTP 404 Not Found response if the Log with the specified ID is not found.
        /// </returns>
        [HttpDelete("DeleteNotificationAuditLog/{Id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = "SystemAdministrator")]
        public override async Task<IActionResult> Delete(Guid id)
        {
            var result = await _notificationAuditLogService.DeleteNotificationAuditLog(id);
            return result.Status == ResponseMessages.Success ? Ok(result) : result.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result);
        }
    }
} 

