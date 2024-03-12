namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class InvitationsController : BaseController<Invitations, InvitationsForCreateDto, InvitationsForReadDto, InvitationsForUpdateDto>
    {
        private readonly IInvitationUnitOfWork _invitationUnitOfWork;
        private readonly IInvitationService _invitationsService;
        private readonly ICurrentUser _currentUser;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IEntityService _entityService;
        public InvitationsController(IInvitationUnitOfWork invitationUnitOfWork,
            ILogger<BaseController<Invitations, InvitationsForCreateDto, InvitationsForReadDto, InvitationsForUpdateDto>> logger,
            IGenericService genericService,
            ISieveProcessor sieveProcessor,
            IInvitationService invitationsService,
            ICurrentUser currentUser,
            IWebHostEnvironment webHostEnvironment,
            IEntityService entityService)
            : base(invitationUnitOfWork, logger, genericService, sieveProcessor)
        {
            _invitationsService = invitationsService;
            _invitationUnitOfWork = invitationUnitOfWork;
            _currentUser = currentUser;
            _webHostEnvironment = webHostEnvironment;
            _entityService = entityService;
        }
        /// <summary>
        /// Retrieves invitation requests for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve invitation requests for.</param>
        /// <returns>
        /// 200 OK with the list of invitation requests.
        /// 400 Bad Request if there is an error retrieving the invitation requests, along with the error message.
        /// </returns>
        [HttpGet("GetInvitationRequestsByEntityId/{entityId}"), AuthorizeAdminEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetInvitationRequestsByEntityId(Guid entityId)
        {
            var result = await _invitationsService.GetInvitationRequestsByEntityIdAsync(entityId);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Deletes a Invitation account based on their unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the Invitation to be deleted.</param>
        /// <returns>
        /// If the Invitation is successfully deleted, returns an HTTP 200 OK response.
        /// </returns>
        [Authorize(Roles = "Admin,SystemAdministrator")]
        public override async Task<IActionResult> Delete(Guid id)
        {
            var entityIdSecurityCheck = await _invitationUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == id, i => i.EntityId);
            if (entityIdSecurityCheck != Guid.Empty && entityIdSecurityCheck != Guid.Parse(_currentUser.GetEntityId()))
                return Unauthorized();

            return await base.Delete(id);
        }

        [HttpGet("GetInvitationData/{invitationId}"), AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetInvitationData(Guid invitationId)
        {
            var result = await _invitationsService.GetInvitationData(invitationId);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        [HttpGet("RedirectViewInvitation/{invitationId}"), AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RedirectViewInvitation(Guid invitationId)
        {
            var result = await _invitationUnitOfWork.ReadByIdAsync(invitationId);
            if (result is not null)
            {
                var checkExpiredToken = DateTime.UtcNow - result.InvitationDate;
                if (checkExpiredToken.TotalDays >= 2 || result.Status == Status.Declined || (result.Status == Status.Approved && result.ApplicationUserId is not null))
                    return Redirect(Routes.ExpiredLink(_webHostEnvironment));
                return Redirect($"{Routes.ViewSystemAdminInvitation(_webHostEnvironment)}?I={invitationId}");
            }
            return Redirect(Routes.ExpiredLink(_webHostEnvironment));
        }

        [HttpGet("GetSystemAdminInvitations"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSystemAdminInvitations()
        {
            var result = await _invitationUnitOfWork.GetSystemAdminInvitation();
            return Ok(result);
        }

        /// <summary>
        /// Resends a staff invitation with the specified invitation ID.
        /// </summary>
        /// <param name="invitationId">The ID of the invitation to resend.</param>
        /// <returns>
        /// 200 OK if the invitation is successfully resent, along with the updated invitation details.
        /// 400 Bad Request if the invitation resend fails, along with the error message.
        /// </returns>
        [HttpPost("ResendSystemAdminInvitation/{invitationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "SystemAdministrator")]
        public async Task<IActionResult> ResendSystemAdminInvitation(Guid invitationId)
        {
            var result = await _entityService.ResendStaffInvitation(invitationId,true);
            return result.Status switch
            {
                ResponseMessages.Success => Ok(result),
                ResponseMessages.UnAuthorized => Unauthorized(result),
                _ => BadRequest(result)
            };
        }
        #region Non Action

        /// <summary>
        /// Retrieves a list of all Invitations from the system.
        /// </summary>
        /// /// <returns>
        /// If the Invitations are found, an HTTP 200 OK response with the retrieved Invitations is returned.
        /// </returns>
        [NonAction]
        public override Task<IActionResult> Get([FromQuery] SieveModel sieveModel)
        {
            return base.Get(sieveModel);
        }

        /// <summary>
        /// Retrieves a Invitation's information by their unique identifier.
        /// </summary>
        /// <param name="Id">The unique Identifier of the Invitation.</param>
        /// <returns>
        /// If the Invitation is found, returns an HTTP 200 OK response with the Invitation's information.
        /// If the Invitation is not found or an error occurs, returns an HTTP 400 Bad Request with an error message.
        /// </returns>
        [NonAction]
        public override Task<IActionResult> Get(Guid id)
        {
            return base.Get(id);
        }

        [NonAction]
        public override Task<IActionResult> Post([FromBody] InvitationsForCreateDto entityDto)
        {
            return base.Post(entityDto);
        }

        [NonAction]
        public override Task<IActionResult> Put(Guid id, [FromBody] InvitationsForUpdateDto entityDto)
        {
            return base.Put(id, entityDto);
        }

        #endregion Non Action
    }
}