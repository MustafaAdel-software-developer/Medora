namespace MedExchange.PL.Controllers;
[Route("[controller]")]
[ApiController]
public class BellNotificationsController : BaseController<BellNotifications, BellNotificationsForCreateDto, BellNotificationsForReadDto, BellNotificationsForUpdateDto>
{
    private readonly IBaseUnitOfWork<BellNotifications> _notificationUnitOfWork;
    private readonly ICurrentUser _currentUser;
    public BellNotificationsController(IBaseUnitOfWork<BellNotifications> notificationUnitOfWork,
        ILogger<BaseController<BellNotifications,
            BellNotificationsForCreateDto,
            BellNotificationsForReadDto,
            BellNotificationsForUpdateDto>> logger,
        IGenericService genericService,
        ISieveProcessor sieveProcessor,
        ICurrentUser currentUser) : base(notificationUnitOfWork, logger, genericService, sieveProcessor)
    {
        _notificationUnitOfWork = notificationUnitOfWork;
        _currentUser = currentUser;
    }
    /// <summary>
    /// Updates a notification  with the  ID.
    /// </summary>
    /// <param name="id">The ID of the notification entity to update.</param>
    /// <param name="entityDto">The BellNotificationsForUpdateDto containing the updated notification details.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the action result.</returns>
    public override async Task<IActionResult> Put(Guid id, [FromBody] BellNotificationsForUpdateDto entityDto)
    {
        var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
        var authRec =
            await _notificationUnitOfWork
            .IsRecordExistByExpressionAsync(n => n.Id == id && n.Order.OrderedEntityId == tokenEntityId);
        if (!authRec)
            return Forbid();
        return await base.Put(id, entityDto);
    }
    #region NoAction
    [NonAction]
    public override Task<IActionResult> Delete(Guid id)
    {
        return base.Delete(id);
    }
    [NonAction]

    public override Task<IActionResult> Post([FromBody] BellNotificationsForCreateDto entityDto)
    {
        return base.Post(entityDto);
    }
    [NonAction]

    public override Task<IActionResult> Get(Guid id)
    {
        return base.Get(id);
    }
    [NonAction]

    public override Task<IActionResult> Get([FromQuery] SieveModel sieveModel)
    {
        return base.Get(sieveModel);
    }
    #endregion NoAction
}
