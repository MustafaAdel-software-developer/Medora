namespace MedxEntity.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class EntitiesController : BaseController<Entity, EntityForCreateDto, EntityForReadDto, EntityForUpdateDto>
    {
        private readonly IEntityService _entityService;
        private readonly IEntityUserService _entityUserService;
        private readonly IPaymentProcessingService _paymentProcessingService;
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWork;

        public EntitiesController(IEntityUnitOfWork entityUnitOfWork,

            ILogger<BaseController<Entity, EntityForCreateDto, EntityForReadDto, EntityForUpdateDto>> logger,
            IGenericService genericService,
            IEntityService entityService,
            ISieveProcessor sieveProcessor,
            IEntityUserService entityUserService,
            IPaymentProcessingService paymentProcessingService,
            IEntityUserUnitOfWorks entityUserUnitOfWork)
            : base(entityUnitOfWork, logger, genericService, sieveProcessor)
        {
            _entityService = entityService;
            _entityUserService = entityUserService;
            _paymentProcessingService = paymentProcessingService;
            _entityUserUnitOfWork = entityUserUnitOfWork;
        }

        /// <summary>
        /// Retrieves an entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the entity to retrieve.</param>
        /// <returns>
        /// If the entity is found, an HTTP 200 OK response with the retrieved entity is returned.
        /// If the entity is not found, an HTTP 404 Not Found response with an appropriate error message is returned.
        /// </returns>
        [HttpGet("{entityId}"), AuthorizeEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEntityById(Guid entityId)
        {
            var result = await _entityService.GetEntityByIdAsync(entityId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves dashboard cards for a specific entity within a specified number of days.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve dashboard cards for.</param>
        /// <param name="days">The number of days for which to retrieve dashboard cards.</param>
        /// <returns>
        /// 200 OK if the dashboard cards are found, along with the list of cards.
        /// 404 Not Found if the entity or any dashboard cards are not found, along with the error message.
        /// </returns>
        [HttpGet("GetDashboardCards/{entityId}"), AuthorizeEntityData, AuthorizeNotOrderingOnlyStaff]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEntityDashboardCards(Guid entityId, int days)
        {
            var result = await _entityService.GetEntityDashboardCards(entityId, days);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves the best-selling services for a specific entity within a specified number of days.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve best-selling services for.</param>
        /// <param name="days">The number of days for which to retrieve best-selling services.</param>
        /// <returns>
        /// 200 OK if the best-selling services are found, along with the list of services.
        /// 404 Not Found if the entity or any best-selling services are not found, along with the error message.
        /// </returns>
        [HttpGet("GetBestSellingServices/{entityId}"), AuthorizeEntityData, AuthorizeNotOrderingOnlyStaff]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBestSellingServices(Guid entityId, int days)
        {
            var result = await _entityService.GetBestSellingServices(entityId, days);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves the top ordering providers for a specific entity within a specified number of days.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve top ordering providers for.</param>
        /// <param name="days">The number of days for which to retrieve top ordering providers.</param>
        /// <returns>
        /// 200 OK if the top ordering providers are found, along with the list of providers.
        /// 404 Not Found if the entity or any top ordering providers are not found, along with the error message.
        /// </returns>
        [HttpGet("GetTopOrderingProviders/{entityId}"), AuthorizeEntityData, AuthorizeNotOrderingOnlyStaff]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTopOrderingProviders(Guid entityId, int days)
        {
            var result = await _entityService.GetTopOrderingProviders(entityId, days);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        [Authorize]
        [HttpGet("GetEntityTechnicalData/{serviceId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEntityTechnicalDataByServiceIdTask(Guid serviceId)
        {
            var result = await _entityService.GetEntityTechnicalDataFromServiceIdTask(serviceId);
            return result.IsT1 ? Ok(result.AsT1) : NotFound(result.AsT0);
        }

        [NonAction]
        public override Task<IActionResult> Get([FromQuery] SieveModel sieveModel)
        {
            return base.Get(sieveModel);
        }

        [NonAction]
        public override Task<IActionResult> Get(Guid id)
        {
            return base.Get(id);
        }

        /// <summary>
        /// Deletes an entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the entity to delete.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the entity is successfully deleted.
        /// Returns an HTTP 404 Not Found response if the entity with the specified ID is not found.
        /// </returns>

        [NonAction]
        public override Task<IActionResult> Delete(Guid id)
        {
            return base.Delete(id);
        }

        [NonAction]
        public override Task<IActionResult> Post([FromBody] EntityForCreateDto entityDto)
        {
            return base.Post(entityDto);
        }

        /// <summary>
        /// Updates an entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the entity to update.</param>
        /// <param name="entityDto">The data transfer object containing the updated entity information.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the entity is successfully updated.
        /// Returns an HTTP 404 Not Found response if the entity with the specified ID is not found.
        /// </returns>

        [AuthorizeEntityData]
        public override Task<IActionResult> Put(Guid entityId, [FromBody] EntityForUpdateDto entityDto)
        {
            return base.Put(entityId, entityDto);
        }

        /// <summary>
        /// Invites staff to an entity.
        /// </summary>
        /// <param name="dto">The data transfer object containing the invitation details.</param>
        /// <param name="entityId">The ID of the entity to invite staff to.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the staff is successfully invited.
        /// Returns an HTTP 400 Bad Request response if the staff invitation failed.
        /// /// </returns>

        [HttpPost("InviteStaff/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> InviteStaff([FromBody] InvitationDataDto invitations, Guid entityId)
        {
            var result = await _entityService.InviteStaff(invitations, entityId);
            return result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Resends a staff invitation with the specified invitation ID.
        /// </summary>
        /// <param name="invitationId">The ID of the invitation to resend.</param>
        /// <returns>
        /// 200 OK if the invitation is successfully resent, along with the updated invitation details.
        /// 400 Bad Request if the invitation resend fails, along with the error message.
        /// </returns>
        [HttpPost("ResendStaffInvitation/{invitationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResendStaffInvitation(Guid invitationId)
        {
            var result = await _entityService.ResendStaffInvitation(invitationId, false);
            return result.Status switch
            {
                ResponseMessages.Success => Ok(result),
                ResponseMessages.UnAuthorized => Forbid(),
                _ => BadRequest(result)
            };
        }

        /// <summary>
        /// Updates the status of an invitation for a specific entity.
        /// </summary>
        /// <param name="invitationUpdate">The InvitationUpdateRequest containing the invitation update details.</param>
        /// <returns>
        /// 200 OK if the invitation status is successfully updated, along with the updated invitation details.
        /// 400 Bad Request if the invitation status update fails, along with the error message.
        /// </returns>
        [HttpPost("UpdateInvitationStatus/{entityId}")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateInvitationStatus([FromQuery] InvitationUpdateRequest invitationUpdate)
        {
            var result = await _entityService.UpdateInvitationStatus(invitationUpdate);
            if (result.IsT0)
            {
                if (result.AsT0.Status == ResponseMessages.Success)
                    return Ok(result.AsT0);
                else
                    return BadRequest(result.AsT0);
            }
            else if (result.IsT1)
                return Ok(result.AsT1);
            else return Ok(result.AsT2);
        }

        /// <summary>
        /// Retrieves technical support information for an entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the entity to retrieve technical support information for.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if technical support information of the entity is found.
        /// Returns an HTTP 404 Not Found response if the entity doesnot have a technical support information.
        /// </returns>
        [HttpGet("GetTechnicalSupportInfo/{entityId}"), AuthorizeEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTechnicalSupportInfoByEntityId(Guid entityId)
        {
            var result = await _entityService.GetTechnicalSupportInfoByEntityIdAsync(entityId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves all entities to be joined.
        /// </summary>
        /// <returns>
        /// Returns an HTTP 200 OK response with the list of all the entities to be joined .
        /// </returns>
        [HttpGet("GetAllEntitiesToBeJoined/{userId}"), AuthorizeUserData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllEntitiesToBeJoined(string userId)
        {
            var result = await _entityService.GetAllEntitiesToBeJoined(userId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves the staff members of entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the entity.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with staff members of the found entity.
        /// Returns an HTTP 404 Not Found response if the entity is not found.
        /// </returns>
        [HttpGet("GetEntityStaff/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> GetEntityStaff(Guid entityId, [FromQuery] SieveModel sieveModel)
        {
            var result = await _entityUserService.GetEntityUsers(entityId, sieveModel);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves providers associated with a specified entity based on the provided entity identifier.
        /// </summary>
        /// <param name="entityId">The unique identifier of the entity.</param>
        /// <returns>
        ///   <para>Returns a 200 OK response with the providers if the entity is valid and associated providers are found.</para>
        ///   <para>Returns a 404 Not Found response if the entity with the specified entityId is not found.</para>
        /// </returns>
        [HttpGet("GetEntityProviders/{entityId}"), AuthorizeEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEntityProviders(Guid entityId)
        {
            var result = await _entityService.GetEntityUsersProviders(entityId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves Transactions associated with a specified entity based on the entity identifier.
        /// </summary>
        /// <param name="entityId">The unique identifier of the entity.</param>
        /// <returns>
        ///   <para>Returns a 200 OK response with the Transactions if the entity is valid and associated Transactions are found.</para>
        ///   <para>Returns a 404 Not Found response if the entity with the specified entityId is not found.</para>
        /// </returns>
        [HttpGet("GetEntityTransactions/{entityId}"), AuthorizeAdminEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEntityTransactions(Guid entityId, [FromQuery] SieveModel sieveModel)
        {
            var result = await _paymentProcessingService.GetEntityTransactionsAsync(entityId, sieveModel);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Adds a practice to the user's list of favorite practices based on the provided data transfer object (DTO).
        /// </summary>
        /// <param name="dto">The data transfer object (DTO) containing information for adding the practice to favorites.</param>
        /// <returns>
        ///   <para>Returns a 200 OK response if the practice is successfully added to the user's favorite practices.</para>
        ///   <para>Returns a 400 Bad Request response if the operation fails, providing details in the response body.</para>
        /// </returns>
        [HttpPost("AddFavouritePractice")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddFavouritePractice([FromBody] EntityFavouritePracticeForCreateDto dto)
        {
            var result = await _entityService.AddFavouritePractice(dto);
            if (result.IsT0)
                return Ok(result.AsT0);
            if (result.AsT1.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            return NotFound(result.AsT1);
        }

        /// <summary>
        /// Removes a practice from the user's list of favorite practices based on the provided entity and favorite practice identifiers.
        /// </summary>
        /// <param name="entityId">The unique identifier of the user or entity.</param>
        /// <param name="favouritePracticeId">The unique identifier of the practice to be removed from favorites.</param>
        /// <returns>
        ///   <para>Returns a 200 OK response if the practice is successfully removed from the user's favorite practices.</para>
        ///   <para>Returns a 404 Not Found response if the operation fails or the specified practice is not found.</para>
        /// </returns>
        [HttpDelete("RemoveFavouritePractice/{entityId}/{favouritePracticeId}"), AuthorizeEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveFavouritePractice(Guid entityId, Guid favouritePracticeId)
        {
            var result = await _entityService.RemoveFavouritePractice(entityId, favouritePracticeId);
            return result.Status == ResponseMessages.Error ? NotFound(result) : Ok(result);
        }

        /// <summary>
        /// Retrieves the list of favorite practices associated with a specified user or entity based on the provided entity identifier.
        /// </summary>
        /// <param name="entityId">The unique identifier of the user or entity.</param>
        /// <returns>
        ///   <para>Returns a 200 OK response with the list of favorite practices if the user or entity is valid and favorites are found.</para>
        ///   <para>Returns a 404 Not Found response if the user or entity with the specified entityId is not found.</para>
        /// </returns>
        [HttpGet("EntityFavouritePractices/{entityId}"), AuthorizeEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EntityFavouritePractices(Guid entityId)
        {
            var result = await _entityService.EntityFavouritePractices(entityId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves the practice profile information for a specified practice ID.
        /// </summary>
        /// <param name="practiceId">The unique identifier of the practice.</param>
        /// <returns>
        ///   <para>Returns a 200 OK response with the practice profile information if found.</para>
        ///   <para>Returns a 404 Not Found response if the practice profile for the given ID is not found.</para>
        /// </returns>
        [HttpGet("GetPracticeProfile/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPracticeProfile(Guid entityId)
        {
            var result = await _entityService.GetPracticeProfile(entityId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves all practices for a specific entity except the logged-in practice.
        /// </summary>
        /// <param name="entityId">The unique identifier of the entity.</param>
        /// <param name="sieveModel">The Sieve model for filtering and pagination.</param>
        /// <param name="searchState">The search state to filter practices.</param>
        /// <returns>
        /// Returns 200 OK with the list of practices if successful.
        /// Returns 404 Not Found if the entity or practices are not found.
        /// </returns>
        [HttpGet("GetPractices/{entityId}"), AuthorizeEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPractices(Guid entityId, [FromQuery] SieveModel sieveModel, string searchState)
        {
            var result = await _entityService.GetAllPracticesExceptLoggedInPractice(entityId, sieveModel, searchState);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves the list of remits for work.
        /// </summary>
        /// <returns>The list of remits for work.</returns>
        [HttpGet("GetRemitsWorkList"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRemitsWorkList()
        {
            var result = await _entityService.GetEntitiesRemitsWorkList();
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the resulted orders for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity.</param>
        /// <returns>
        /// If the entity has resulted orders, returns the list of resulted orders; otherwise, returns a 404 Not Found response.
        /// </returns>
        [HttpGet("EntityResultedOrders/{entityId}"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> EntityResultedOrders(Guid entityId)
        {
            var result = await _entityService.EntityResultedOrders(entityId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves services related to the specified entity based on the provided entityId and optional filtering parameters.
        /// </summary>
        /// <param name="entityId">Identifier for the entity.</param>
        /// <param name="sieveModel">Optional parameter for advanced filtering using SieveModel.</param>
        /// <returns>
        /// 200 OK if services are successfully retrieved with the requested entity services,
        /// 404 Not Found if the entity with the specified ID is not found.
        /// </returns>
        [HttpGet("GetEntityServices/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> GetEntityServices(Guid entityId, [FromQuery] SieveModel sieveModel)
        {
            var result = await _entityService.GetEntityServices(entityId, sieveModel);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves all system practices.
        /// </summary>
        /// <param name="sieveModel">Optional parameter for advanced filtering using SieveModel.</param>
        /// <returns>
        /// 200 OK if practices are successfully retrieved.
        /// </returns>
        [HttpGet("GetAllPracticesForAdmin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = "SystemAdministrator")]
        public async Task<IActionResult> GetAllPracticesForAdmin([FromQuery] SieveModel sieveModel)
        {
            var result = await _entityService.GetAllPracticesForAdmin(sieveModel);
            return Ok(result);
        }

        /// <summary>
        /// Allows a system administrator to impersonate a specific user associated with the specified practice.
        /// </summary>
        /// <param name="practiceId">The unique identifier of the practice.</param>
        /// <param name="dto">The data transfer object containing details of the user to be impersonated.</param>
        /// <returns>
        /// An IActionResult containing:
        /// - A 200 OK status if impersonation is successful.
        /// - A 400 Bad Request status if the request is invalid.
        /// - A 404 Not Found status if the user or practice cannot be found.
        /// - A 403 Forbidden status if the user does not have permission to impersonate the specified practice user.
        /// </returns>
        [HttpPost("ImpersonatePracticeUser/{practiceId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "SystemAdministrator")]
        public async Task<IActionResult> ImpersonateEntityOwner(Guid practiceId, ImpersonatePracticeUserDto dto)
        {
            var result = await _entityService.ImpersonatePracticeUser(practiceId, dto);
            return result.IsT0 ? Ok(result.AsT0) : (result.IsT1 ? BadRequest(result.AsT1) : NotFound(result.AsT2));
        }

        /// <summary>
        /// Ends the impersonation of an entity by an admin.
        /// </summary>
        /// <param name="adminId">The ID of the admin ending the impersonation.</param>
        /// <returns>
        /// 200 OK if the impersonation is successfully ended.
        /// 404 Not Found if the admin or entity being impersonated is not found.
        /// 400 Bad Request if there is an error ending the impersonation.
        /// </returns>
        [HttpPost("EndEntityImpersonation")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> EndEntityImpersonation(ExistImpersonateUserInPracticeDto dto)
        {
            var result = await _entityService.EndEntityImpersonation(dto);
            if (result.IsT0)
            {
                if (result.AsT0.Status == ResponseMessages.Error)
                    return BadRequest(result.AsT0);
            }
            if (result.IsT1) return NotFound(result.AsT1);
            else return Ok(result.AsT0);
        }

        /// <summary>
        /// Updates practices for a System Administrator.
        /// </summary>
        /// <param name="dtos">The AllPracticesForAdminUpdateAllDto containing the practice update details.</param>
        /// <returns>
        /// 200 OK if the practices are successfully updated.
        /// 404 Not Found if the practices or the System Administrator are not found.
        /// </returns>
        [HttpPut("UpdatePracticesForAdmin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "SystemAdministrator")]
        public async Task<IActionResult> UpdatePracticesForAdmin([FromBody] AllPracticesForAdminUpdateAllDto dtos)
        {
            var result = await _entityService.UpdatePracticeForAdmin(dtos);
            return result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Updates the fees and maximum charge practice settings for an admin.
        /// </summary>
        /// <param name="dtos">The data transfer object containing the updated fees and maximum charge settings.</param>
        /// <returns>
        /// A status indicating the outcome of the operation:
        /// - 200 OK if the update is successful.
        /// - 400 Bad Request if the update fails.
        /// </returns>
        /// <response code="200">Fees and maximum charge settings were updated successfully.</response>
        /// <response code="400">Bad request. The update operation failed.</response>
        [HttpPut("UpdateFessAndMaxChargePracticeForAdmin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "SystemAdministrator")]
        public async Task<IActionResult> UpdateFessAndMaxChargePracticeForAdmin([FromBody] EditFessAndMaxChargeForAllPracticesAllDto dtos)
        {
            var result = await _entityService.UpdateFessAndMaxChargePracticeForAdmin(dtos);
            return result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Set orders settings for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to set orders settings for.</param>
        /// <param name="dto">The EntityOrdersSettingsDto containing the orders settings.</param>
        /// <returns>
        /// 200 OK if the orders settings are successfully set.
        /// 404 Not Found if the entity is not found.
        /// </returns>
        [HttpPut("SetOrdersSettings/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> SetOrdersSettings(Guid entityId, [FromBody] EntityOrdersSettingsDto dto)
        {
            var result = await _entityService.SetOrdersSettings(entityId, dto);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Sets Global Practice Limit for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to set General Settings for.</param>
        /// <param name="dto">The EntitySettingsForCreateOrUpdateDto containing the key and value for setting.</param>
        /// <returns>
        /// 200 OK if the General Settings are successfully set.
        /// 404 Not Found if the entity is not found.
        /// </returns>
        [HttpPut("SetGlobalPracticeLimit/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> SetGlobalPracticeLimit(Guid entityId, [FromBody] GlobalPracticeLimitForCreateOrUpdateDto dto)
        {
            var result = await _entityService.ChangeEntitySettings(dto, entityId);
            return result.Status == ResponseMessages.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>
        /// Sets General Settings for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to set General Settings for.</param>
        /// <param name="dto">The EntitySettingsForCreateOrUpdateDto containing the key and value for setting.</param>
        /// <returns>
        /// 200 OK if the General Settings are successfully set.
        /// 404 Not Found if the entity is not found.
        /// </returns>
        [HttpPut("ChangeGeneralSettings/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> ChangeGeneralSettings(Guid entityId, [FromBody] GeneralSettingsForCreateOrUpdateDto dto)
        {
            var result = await _entityService.ChangeEntitySettings(dto, entityId);
            return result.Status == ResponseMessages.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>
        /// Get the General Settings for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to get settings for.</param>
        /// <returns>
        /// 200 OK if the settings are successfully returned.
        /// 404 Not Found if the entity is not found.
        /// </returns>

        [HttpGet("GetEntityGeneralSettings/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> GetEntityGeneralSettings(Guid entityId)
        {
            var result = await _entityService.GetGeneralSettings(entityId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Gets General Settings for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to General Settings for.</param>
        /// <returns>
        /// 200 OK if the General Settings are successfully set.
        /// 404 Not Found if the entity is not found.
        /// </returns>
        [HttpGet("GetGlobalPracticeLimit/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> GetGlobalPracticeLimit(Guid entityId)
        {
            var result = await _entityService.GetGlobalPracticeLimit(entityId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves the names of all practices for the System Administrator.
        /// </summary>
        /// <returns>
        /// 200 OK with the list of practice names.
        /// </returns>
        [HttpGet("GetAllPracticesName"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllPracticesName()
        {
            var result = await _entityService.GetAllPracticesName();
            return Ok(result);
        }

        /// <summary>
        /// Retrieves the names of all practices for the System Administrator, except for a specific entity ID.
        /// </summary>
        /// <param name="entityId">The ID of the entity to exclude from the list of practices.</param>
        /// <returns>
        /// 200 OK with the list of practice names.
        /// </returns>
        ///
        [NonAction]
        [HttpGet("GetAllPracticesNameExceptEntityId/{entityId}"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllPracticesNameExceptEntityId(Guid entityId)
        {
            var result = await _entityService.GetAllPracticesNameExceptEntityId(entityId);
            return Ok(result);
        }

        /// <summary>
        /// Enables or disables the rendering view for an entity with the specified entityId.
        /// </summary>
        /// <param name="entityId">The unique identifier of the entity.</param>
        /// <param name="isRenderingEnabled">A boolean value indicating whether rendering is enabled or disabled for the entity.</param>
        /// <returns>
        /// 200 OK if the rendering view was enabled or disabled successfully.
        /// 404 Not Found if the specified entity was not found.
        /// </returns>
        [HttpPut("EnableOrDisableRenderView/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> EnableOrDisableRenderView(Guid entityId, bool isRenderingEnabled)
        {
            var result = await _entityService.EnableOrDisableRenderView(entityId, isRenderingEnabled);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Retrieves the checklist for a practice associated with a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve the practice checklist for.</param>
        /// <returns>
        /// 200 OK if the practice checklist is retrieved successfully, along with the checklist details.
        /// 400 Bad Request if there is an error retrieving the practice checklist, along with the error message.
        /// </returns>
        [HttpGet("GetPracticeCheckList/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AuthorizeEntityData]
        public async Task<IActionResult> GetPracticeCheckList(Guid entityId)
        {
            var result = await _entityService.GetPracticeCheckList(entityId);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }


        /// <summary>
        /// Retrieves invited users as a provider for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve invited users for.</param>
        /// <returns>
        /// 200 OK with the list of invited users as providers.
        /// 400 Bad Request if there is an error retrieving the invited users, along with the error message.
        /// </returns>
        [HttpGet("GetInvitedUsersAsAProvider/{entityId}"), AuthorizeAdminEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetInvitedUsersAsAProviderByEntityId(Guid entityId)
        {
            var result = await _entityUserService.GetInvitedUsersAsAProviderByEntityId(entityId);
            return result.IsT1 ? BadRequest(result.AsT1) : Ok(result.AsT0);
        }

        /// <summary>
        /// Retrieves a list of users associated with the specified practice that can be impersonated.
        /// </summary>
        /// <param name="practiceId">The unique identifier of the practice.</param>
        /// <returns>
        /// An IActionResult containing:
        /// - A 200 OK status with a list of users that can be impersonated if successful.
        /// - A 400 Bad Request status with an error message if the request fails.
        /// </returns>

        [HttpGet("GetPracticeUsersToImpersonate/{practiceId}"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPracticeUsersToImpersonate(Guid practiceId)
        {
            var result = await _entityService.GetPracticeUsersToImpersonate(practiceId);
            return result.IsT1 ? BadRequest(result.AsT1) : Ok(result.AsT0);
        }
    }
}