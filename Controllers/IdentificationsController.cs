namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class IdentificationsController : BaseController<Identifications, IdentificationForCreateDto, IdentificationForReadDto, IdentificationForUpdateDto>
    {
        private readonly IIdentificationService _identificationService;
        private readonly IBaseUnitOfWork<Links> _linksUnitOfWork;
        private readonly IBaseUnitOfWork<Identifications> _identificationsUnitOfWork;
        private readonly IInvitationService _invitationService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public IdentificationsController(IIdentificationService IdentificationService,
            ILogger<BaseController<Identifications, IdentificationForCreateDto, IdentificationForReadDto, IdentificationForUpdateDto>> logger,
        IGenericService genericService, IIdentificationUnitOfWork unitOfWork, ISieveProcessor sieveProcessor, IBaseUnitOfWork<Links> linksUnitOfWork, IInvitationService invitationService, UserManager<ApplicationUser> userManager, IWebHostEnvironment webHostEnvironment, IBaseUnitOfWork<Identifications> identificationsUnitOfWork)
            : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _identificationService = IdentificationService;
            _linksUnitOfWork = linksUnitOfWork;
            _invitationService = invitationService;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
            _identificationsUnitOfWork = identificationsUnitOfWork;
        }

        /// <summary>
        /// Retrieves a list of all Identifications from the system.
        /// </summary>
        /// <returns>
        /// If the Identifications are found, an HTTP 200 OK response with the retrieved Identifications is returned.
        /// </returns>
        [NonAction]
        public override Task<IActionResult> Get([FromQuery] SieveModel sieveModel)
        {
            return base.Get(sieveModel);
        }

        /// <summary>
        /// Retrieves a Identification's information by their unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the Identification.</param>
        /// <returns>
        /// If the Identification is found, returns an HTTP 200 OK response with the Identification's information.
        /// If the Identification is not found or an error occurs, returns an HTTP 400 Bad Request with an error message.
        /// </returns>
        [NonAction]
        public override Task<IActionResult> Get(Guid id)
        {
            return base.Get(id);
        }

        #region NonAction

        [NonAction]
        public override Task<IActionResult> Delete(Guid id)
        {
            return base.Delete(id);
        }

        [NonAction]
        public override Task<IActionResult> Post([FromBody] IdentificationForCreateDto entityDto)
        {
            return base.Post(entityDto);
        }

        [NonAction]
        public override Task<IActionResult> Put(Guid id, [FromBody] IdentificationForUpdateDto entityDto)
        {
            return base.Put(id, entityDto);
        }

        #endregion NonAction

        /// <summary>
        /// Creates an entity with identification information.
        /// </summary>
        /// <param name="IdentificationFlowForCreateDto">The data necessary to create the entity with identification.</param>
        /// <returns>
        /// If the entity is successfully created, returns an HTTP 200 OK response with the created entity's information.
        /// If there is a validation error or an error occurs during the creation process, returns an HTTP 400 Bad Request with an error message.
        /// If the UserId cannot be found, returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [HttpPost("CreateEntityWithIdentification")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateEntityWithIdentification([FromForm] IdentificationFlowForCreateDto allDto)
        {
            var result = await _identificationService.CreateEntityIdentificationFlow(allDto);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Assigns due diligence to an entity.
        /// </summary>
        /// <param name="AssignDueDiligenceForCreateDto">The data necessary to assign due diligence to the entity.</param>
        /// <returns>
        /// If due diligence is successfully assigned, returns an HTTP 200 OK response with a success message.
        /// If there is a validation error or an error occurs during the assignment process, returns an HTTP 400 Bad Request with an error message.
        /// If the StateId, TaxonomyId or identificationId cannot be found, returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [HttpPost("AssignDueDiligence")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AssignDueDiligence([FromBody] AssignDueDiligenceForCreateDto dto)
        {
            var result = await _identificationService.AssignDueDiligenceAsync(dto, true);
            if (result.IsT1)
            {
                if (result.AsT1.Status == ResponseMessages.UnAuthorized)
                    return Forbid();
            }
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Gets all Assigned due diligence data of user per entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>
        /// If the id is found , returns an HTTP 200 OK response with the Assigned due diligence data.
        /// If there is a validation error or an error occurs , returns an HTTP 400 Bad Request with an error message.
        /// If the entity Id cannot be found, returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [HttpGet("GetAssignedDueDiligenceDataByEntityId/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> GetAssignedDueDiligenceDataByEntityId(Guid entityId)
        {
            var result = await _identificationService.GetAssignedDueDiligenceDataByEntityId(entityId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Edit the profile of a group practice and verify provider.
        /// </summary>
        /// <param name="DueDiligenceDataForUpdateDto">The data necessary to update due diligence data to the group practice or to verify provider.</param>
        /// <returns>
        /// If the id is found , returns an HTTP 200 OK response with the updated due diligence data.
        /// If there is a validation error or an error occurs , returns an HTTP 400 Bad Request with an error message.
        /// If the identification Id cannot be found, returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [HttpPut("EditGroupPractice/{identifierId}"), AuthorizeDueDiligenceData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> EditGroupPractice(Guid identifierId, [FromForm] DueDiligenceDataForUpdateDto dto)
        {
            var result = await _identificationService.UpdateAssignedDueDiligenceByIdentifierId(identifierId, dto);
            return result.Status == ResponseMessages.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>
        /// Edits an individual's information based on the provided identifier ID.
        /// </summary>
        /// <param name="identifierId">The unique identifier of the individual.</param>
        /// <param name="dto">The data transfer object containing the updated information.</param>
        /// <returns>
        /// Returns 200 OK if the individual's information was successfully updated.
        /// Returns 404 Not Found if the individual with the specified identifier ID was not found.
        /// Returns 400 Bad Request if the request is malformed or contains invalid data.
        /// </returns>
        [HttpPut("EditIndividual/{identifierId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> EditIndividual(Guid identifierId, [FromForm] IndividualVerificationForUpdateDto dto)
        {
            var result = await _identificationService.EditIndividual(identifierId, dto);
                if (result.Status == ResponseMessages.UnAuthorized)
                    return Forbid();
            return result.Status == ResponseMessages.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>
        /// Verifies a provider using the specified user ID and due diligence data.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <param name="dto">The data required for updating due diligence information.</param>
        /// <returns>
        /// 200 OK with updated provider information if verification is successful.
        /// 400 Bad Request if there are validation errors in the provided data.
        /// 404 Not Found if the specified user ID does not correspond to any provider.
        /// </returns>
        [HttpPost("VerifyProvider/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VerifyProvider(string userId, [FromForm] IndividualVerificationForCreateDto dto)
        {
            var result = await _identificationService.VerifyProvider(userId, dto);
            if (result.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            return result.Status == ResponseMessages.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>
        /// Retrieves verification data for a provider based on the specified user ID.
        /// </summary>
        /// <param name="userId">The unique identifier of the user.</param>
        /// <returns>
        /// 200 OK with the provider's verification data if successful.
        /// 404 Not Found if the specified user ID does not correspond to any provider.
        /// </returns>
        [HttpGet("GetVerifyProviderData/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetProviderVerificationData(Guid id)
        {
            var result = await _identificationService.GetVerifyProviderData(id);
            if (result.IsT0)
                return Ok(result.AsT0);
            if (result.AsT1.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            return NotFound(result.AsT1);
        }

        /// <summary>
        /// Creates an individual practice for an existing provider identified by the specified userId.
        /// </summary>
        /// <param name="userId">The unique identifier of the existing provider.</param>
        /// <param name="technicalSupportCreateDto">Date of technical support </param>
        /// <returns>
        /// Returns a 200 OK status if the individual practice is created successfully,
        /// along with the created practice details.
        /// If the request is invalid or the creation fails, returns a 400 Bad Request status
        /// with an error message describing the issue.
        /// </returns>
        [HttpPost("CreateIndividualPractice/{userId}"), AuthorizeUserData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateIndividualPractice(string userId, TechnicalSupportCreateDto technicalSupportCreateDto)
        {
            var result = await _identificationService.CreateIndividualPracticeForExistingProvider(userId, technicalSupportCreateDto);
            return result.IsT1 ? BadRequest(result.AsT1) : Ok(result.AsT0);
        }

        /// <summary>
        /// Sends a complete provider identity link.
        /// </summary>
        /// <param name="dto">The data transfer object containing necessary information to send the identity link.</param>
        /// <returns>
        /// Returns an HTTP 200 OK status if the operation is successful,
        /// otherwise returns an HTTP 400 BadRequest status.
        /// </returns>
        /// <response code="200">Successfully sent the provider identity link.</response>
        /// <response code="400">Failed to send the provider identity link due to invalid data or other errors.</response>
        /// <response code="403">forbidden request.</response>
        [HttpPost("SendCompleteProviderIdentityLink")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> SendCompleteProviderIdentityLink([FromBody] SendIdentityDocumentsLinkDto dto)
        {
            var result = await _identificationService.SendCompleteProviderIdentityLink(dto);
            return result.Status == ResponseMessages.Error ? BadRequest(result) : (result.Status == ResponseMessages.Success ? Ok(result) : Forbid());
        }

        /// <summary>
        /// Redirects the user to the complete provider data page or appropriate page based on the link's status.
        /// </summary>
        /// <param name="linkId">The unique identifier for the link.</param>
        /// <param name="userId">The unique identifier for the user.</param>
        /// <returns>
        /// Redirects to the appropriate page based on the link's validity and user's identity status.
        /// Returns an HTTP 200 OK status if the operation is successful,
        /// or an HTTP 302 Found status if the link is expired or identity is already completed.
        /// </returns>
        /// <response code="200">Successfully redirected to the appropriate page.</response>
        /// <response code="302">Redirects to the expired link page or already completed identity page.</response>
        [HttpGet("RedirectCompleteProvider"), AllowAnonymous, ApiExplorerSettings(IgnoreApi = true)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status302Found)]
        public async Task<IActionResult> RedirectCompleteProvider(Guid linkId, string userId)
        {
            var linkRec = await _linksUnitOfWork
                .ReadRecordByExpressionAsync(l => l.Id == linkId);
            if (linkRec is not null)
            {
                var checkExpiredToken = DateTime.UtcNow - linkRec.CreatedAt;
                if (checkExpiredToken.TotalDays >= 2)
                    return Redirect(Routes.ExpiredLink(_webHostEnvironment));
                var user = await _userManager.FindByIdAsync(userId);
                var identifierId = await _linksUnitOfWork.GetSelectedColumnsByCondition(l => l.Id == linkId, l => l.TokenOrLink);
                var redirectLink = $"{Routes.CompleteProviderDataPage(_webHostEnvironment)}?lid={linkId}";
                await _invitationService.RegisteredUserCookies(user, Guid.Empty);
                return Redirect(redirectLink);
            }
            return Redirect(Routes.ExpiredLink(_webHostEnvironment));
        }

        /// <summary>
        /// Retrieves the identifier ID associated with the given link ID.
        /// </summary>
        /// <param name="linkId">The unique identifier of the link used to retrieve the identifier ID.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the identifier ID if successful (HTTP 200 OK),
        /// or a bad request response if the operation fails (HTTP 400 Bad Request).
        /// </returns>
        /// <remarks>
        /// This endpoint is protected and requires authorization.
        /// It attempts to retrieve the identifier ID linked to a complete identity link using the provided <paramref name="linkId"/>.
        /// </remarks>
        /// <response code="200">Returns the identifier ID associated with the link.</response>
        /// <response code="400">Returns an error if the operation fails or the link is invalid.</response>
        [HttpGet("GetIdentifierIdByLink/{linkId}"), Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetIdentifierIdByLink(Guid linkId)
        {
            var result = await _identificationService
                .GetIdentifierIdByCompleteIdentityLink(linkId);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Completes the provider identity data for an individual.
        /// </summary>
        /// <param name="dto">The data transfer object containing incomplete identification information.</param>
        /// <param name="identificationId">The unique identifier for the identification record.</param>
        /// <returns>
        /// Returns an HTTP 200 OK status if the operation is successful,
        /// an HTTP 400 BadRequest status if there is an error in the request,
        /// or an HTTP 403 forbidden status if the user is not authorized.
        /// </returns>
        /// <response code="200">Successfully completed the provider identity data.</response>
        /// <response code="400">Failed to complete the provider identity data due to invalid data or other errors.</response>
        /// <response code="403">forbidden request.</response>
        [HttpPut("CompleteProviderIdentityData/{linkId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> CompleteProviderIdentityData([FromForm] IncompleteIdentificationForCreateDto dto, Guid linkId)
        {
            var result = await _identificationService.SetupIncompleteIdentificationDataForIndividual(dto, linkId);
            return result.Status == ResponseMessages.Error ? BadRequest(result) : (result.Status == ResponseMessages.Success ? Ok(result) : Forbid());
        }

        /// <summary>
        /// Retrieves the selfie and identity data for an individual based on the provided identification ID.
        /// </summary>
        /// <param name="identificationId">The unique identifier for the identification record.</param>
        /// <returns>
        /// Returns an HTTP 200 OK status with the identity data if the operation is successful,
        /// an HTTP 400 BadRequest status if there is an error in the request,
        /// or an HTTP 403 forbidden status if the user is not authorized.
        /// </returns>
        /// <response code="200">Successfully retrieved the selfie and identity data.</response>
        /// <response code="400">Failed to retrieve the identity data due to invalid data or other errors.</response>
        /// <response code="403">forbidden request.</response>
        [HttpGet("GetIdentityData/{identificationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetSelfieAndIdentityDataForIndividual(Guid identificationId)
        {
            var result = await _identificationService.GetSelfieAndIdentityDataForIndividual(identificationId);
            if (result.IsT0)
                return Ok(result.AsT0);
            if (result.AsT1.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            return BadRequest(result.AsT1);
        }
    }
}