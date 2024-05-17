namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ServicesController : BaseController<Services, ServicesForCreateDto, ServicesForReadDto, ServicesForUpdateDto>
    {
        private readonly IServicesUnitOfWork _unitOfWork;
        private readonly IServiceService _serviceService;
        private readonly IGenericService _genericService;
        private readonly ICurrentUser _currentUser;
        private readonly ILogger<ServicesController> _iLogger;

        public ServicesController(IServicesUnitOfWork unitOfWork,

            ILogger<BaseController<Services, ServicesForCreateDto, ServicesForReadDto, ServicesForUpdateDto>> logger,
            IGenericService genericService,
            ISieveProcessor sieveProcessor,
            IServiceService serviceService,
            ICurrentUser currentUser,
            ILogger<ServicesController> iLogger)
            : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _unitOfWork = unitOfWork;
            _serviceService = serviceService;
            _genericService = genericService;
            _currentUser = currentUser;
            _iLogger = iLogger;
        }

        #region NoAction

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

        [NonAction]
        public override Task<IActionResult> Post([FromBody] ServicesForCreateDto entityDto)
        {
            return base.Post(entityDto);
        }

        #endregion NoAction

        /// <summary>
        /// Deletes a service with the specified ID.
        /// </summary>
        /// <param name="id">The ID of the service to delete.</param>
        /// <returns>
        /// 200 OK if the record is successfully deleted.
        /// 404 Not Found if the service with the specified ID is not found.
        /// </returns>
        [Authorize(Roles = "Admin")]
        public override async Task<IActionResult> Delete(Guid id)
        {
            var result = await _serviceService.CheckServiceAttachedToOrders(id);
            if (result.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            else if (result.Status == ResponseMessages.Error)
                return BadRequest(result);
            return await base.Delete(id);
        }

        /// <summary>
        /// Retrieves the service wizard details for the specified service ID.
        /// </summary>
        /// <param name="serviceId">The unique identifier of the service.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the service wizard details if found,
        /// or a bad request response if an error occurs.
        /// </returns>
        /// <response code="200">Returns the service wizard details.</response>
        /// <response code="400">If the service ID is invalid or an error occurs.</response>
        [HttpGet("GetServiceWizard/{serviceId}")]
        public async Task<IActionResult> GetServiceWizard(Guid serviceId)
        {
            var result = await _serviceService.GetServiceWizard(serviceId);
            return result.IsT1 ? BadRequest(result.AsT1) : Ok(result.AsT0);
        }

        /// <summary>
        /// Creates a new service using a wizard-based process.
        /// </summary>
        /// <param name="entityDto">The data transfer object (DTO) containing information for creating the service.</param>
        /// <returns>
        ///   <para>Returns a 200 OK response with the created service if the operation is successful.</para>
        ///   <para>Returns a 404 Not Found response if the operation fails, providing details in the response body.</para>
        /// </returns>
        [HttpPost("CreateServiceWizard/{entityId}"), AuthorizeAdminEntityData]
        public async Task<IActionResult> CreateServiceWizard(Guid entityId, [FromBody] ServicesForCreateDto entityDto)
        {
            var result = await _serviceService.CreateServiceWizard(entityId, entityDto);
            return result.IsT0 ? BadRequest(result.AsT0) : Ok(result.AsT1);
        }

        [HttpPut("EditEnableService/{serviceId}"), Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EditEnableService(Guid serviceId, bool isEnabled)
        {
            var entityIdSecurityCheck = await _unitOfWork.GetSelectedColumnsByCondition(i => i.Id == serviceId, i => i.EntityId);
            if (entityIdSecurityCheck != Guid.Parse(_currentUser.GetEntityId()))
                return Forbid();

            var result = await _serviceService.EditEnableService(serviceId, isEnabled);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Bulk update servies.
        /// </summary>
        /// <param name="dto">The data transfer object (DTO) containing information for update the services.</param>
        /// <returns>
        ///   <para>Returns a 200 OK response with the created service if the operation is successful.</para>
        ///   <para>Returns a 404 Not Found response if the operation fails, providing details in the response body.</para>
        /// </returns>
        [HttpPut("Bulkupdate"), Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Bulkupdate([Required] BulkUpdateServicesDto dto)
        {
            foreach (var id in dto.ServicesIds)
            {
                var entityIdSecurityCheck = await _unitOfWork.GetSelectedColumnsByCondition(i => i.Id == id, i => i.EntityId);
                if (entityIdSecurityCheck != Guid.Parse(_currentUser.GetEntityId()))
                    return Forbid();
            }
            var result = await _serviceService.BulkUpdateServicesAsync(dto);
            return result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Deletes multiple items in bulk based on their IDs.
        /// </summary>
        /// <param name="ids">The list of IDs of items to delete.</param>
        /// <returns>
        /// 200 OK if the items are deleted successfully.
        /// 404 Not Found if the deletion operation fails, along with the error message.
        /// </returns>
        ///
        [NonAction]
        [HttpDelete("BulkDeleteAsync"), Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> BulkDeleteAsync([Required] List<Guid> ids)
        {
            var result = await _serviceService.BulkDeleteServicesAsync(ids);
            return result.Status == "Success" ? Ok(result) : NotFound(result);
        }

        /// <summary>
        /// Updates the wizard settings for a service.
        /// </summary>
        /// <param name="serviceId">The ID of the service to update.</param>
        /// <param name="entityDto">The ServiceWizardUpdateDto containing the updated wizard settings.</param>
        /// <returns>
        /// 200 OK if the wizard settings are updated successfully, along with the updated service details.
        /// 400 Bad Request if there was an issue updating the wizard settings, along with the error message.
        /// </returns>
        [HttpPut("UpdateServiceWizard/{serviceId}"), Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateServiceWizard(Guid serviceId, [FromBody] ServiceWizardUpdateDto entityDto)
        {
            var entityIdSecurityCheck = await _unitOfWork.GetSelectedColumnsByCondition(i => i.Id == serviceId, i => i.EntityId);
            if (entityIdSecurityCheck != Guid.Parse(_currentUser.GetEntityId()))
                return Forbid();

            var result = await _serviceService.UpdateServiceWizard(serviceId, entityDto);
            return result.Status == ResponseMessages.Error ? BadRequest(result) : Ok(result);
        }

        /// <summary>
        /// Publishes or unpublishes a service based on the provided service ID.
        /// </summary>
        /// <param name="serviceId">The ID of the service to publish or unpublish.</param>
        /// <param name="entityDto">The ServicesForUpdateDto containing the updated service details.</param>
        /// <returns>
        /// 400 Bad Request if the service cannot be published due to specific conditions, along with an error message.
        /// Otherwise, returns the result of the update operation (200 OK for successful update).
        /// </returns>
        [HttpPut("PublishOrUnPublish/{serviceId}"), Authorize(Roles = "Admin")]
        public override async Task<IActionResult> Put(Guid serviceId, [FromBody] ServicesForUpdateDto entityDto)
        {
            var entityIdSecurityCheck = await _unitOfWork.GetSelectedColumnsByCondition(i => i.Id == serviceId, i => i.EntityId);
            if (entityIdSecurityCheck != Guid.Parse(_currentUser.GetEntityId()))
                return Forbid();

            var serviceResult = await _genericService.CheckRecordExist(_unitOfWork, s => s.Id == serviceId && !s.Entity.IsHidden && s.Entity.IsApproved, null, false);
            var response = await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.CannotPublishTheService);
            if (serviceResult is not null)
                return BadRequest(response);
            return await base.Put(serviceId, entityDto);
        }

        /// <summary>
        /// Retrieves the locations associated with a specified service based on the provided service identifier.
        /// </summary>
        /// <param name="serviceId">The unique identifier of the service.</param>
        /// <returns>
        ///   <para>Returns a 200 OK response with the service locations if the service is found.</para>
        ///   <para>Returns a 404 Not Found response if the service with the specified serviceId is not found.</para>
        /// </returns>
        [HttpGet("GetServiceLocations/{serviceId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetServiceLocations(Guid serviceId)
        {
            var result = await _serviceService.GetServiceLocations(serviceId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Finds all system services  without a specified entity services based on the provided entity identifier,
        /// optional SieveModel for pagination and sorting, and an optional search state.
        /// </summary>
        /// <param name="entityId">The unique identifier of the entity.</param>
        /// <param name="sieveModel">Optional SieveModel for pagination and sorting of the result set.</param>
        /// <param name="searchState">Optional search state to filter the services.</param>
        /// <param name="categoriesKeys"></param>Optional categories keys to filter the services.
        /// <returns>
        ///   <para>Returns a 200 OK response with the found services if the entity is valid and services are found.</para>
        ///   <para>Returns a 404 Not Found response if the entity with the specified entityId is not found.</para>
        /// </returns>
        [HttpGet("FindServices")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> FindServices([FromQuery] SieveModel sieveModel, [FromQuery] FiltersForReadDto filtersForReadDto)
        {
            var result = await _serviceService.GetAllServices(sieveModel, filtersForReadDto);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Finds all system services  without a specified entity services based on the provided entity identifier,
        /// optional SieveModel for pagination and sorting, and an optional search state.
        /// </summary>
        /// <param name="entityId">The unique identifier of the entity.</param>
        /// <param name="sieveModel">Optional SieveModel for pagination and sorting of the result set.</param>
        /// <param name="searchState">Optional search state to filter the services.</param>
        /// <returns>
        ///   <para>Returns a 200 OK response with the found services if the entity is valid and services are found.</para>
        ///   <para>Returns a 404 Not Found response if the entity with the specified entityId is not found.</para>
        /// </returns>
        [HttpGet("LandingPageServices")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [AllowAnonymous]
        public async Task<IActionResult> LandingPageServices([FromQuery] SieveModel sieveModel, [FromQuery] string searchState)
        {
            var result = await _serviceService.GetLandingPageServices(sieveModel, searchState);
            return Ok(result);
        }

        /// <summary>
        /// Saves a new service based on the provided data transfer object (DTO).
        /// </summary>
        /// <param name="dto">The data transfer object (DTO) containing information for creating or updating the service.</param>
        /// <returns>
        ///   <para>Returns a 200 OK response with the saved service if the operation is successful.</para>
        /// </returns>
        [HttpPost("SaveService")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> SaveService([FromBody] EntitySavedServicesForCreateDto dto)
        {
            if (dto.EntityId != Guid.Parse(_currentUser.GetEntityId()))
                return Forbid();
            var result = await _serviceService.SaveService(dto);
            return Ok(result);
        }

        /// <summary>
        /// Removes a service from the list of saved services associated with a specified user or entity
        /// based on the provided entity and service identifiers.
        /// </summary>
        /// <param name="entityId">The unique identifier of the user or entity.</param>
        /// <param name="serviceId">The unique identifier of the service to be removed from saved services.</param>
        /// <returns>
        ///   <para>Returns a 200 OK response if the service is successfully removed from the user's saved services.</para>
        ///   <para>Returns a 404 Not Found response if the operation fails or the specified service is not found.</para>
        /// </returns>
        [HttpDelete("UnSaveService/{entityId}/{serviceId}"), AuthorizeEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UnSaveService(Guid entityId, Guid serviceId)
        {
            var result = await _serviceService.UnSaveService(entityId, serviceId);
            return result.Status == ResponseMessages.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>
        /// Retrieves saved services associated with a specified entity based on the provided entity identifier,
        /// optional SieveModel for pagination and sorting, and an optional search state.
        /// </summary>
        /// <param name="entityId">The unique identifier of the entity.</param>
        /// <param name="sieveModel">Optional SieveModel for pagination and sorting of the result set.</param>
        /// <param name="filtersForReadDto">Optional filters for reading the saved services.</param>
        /// <returns>
        ///   <para>Returns a 200 OK response with the found saved services if the entity is valid and saved services are found.</para>
        ///   <para>Returns a 404 Not Found response if the entity with the specified entityId is not found.</para>
        /// </returns>
        [HttpGet("GetEntitySavedServices/{entityId}"), AuthorizeEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetEntitySavedServices(Guid entityId, [FromQuery] SieveModel sieveModel, [FromQuery] FiltersForReadDto filtersForReadDto)
        {
            var result = await _serviceService.GetEntitySavedServices(entityId, sieveModel, filtersForReadDto);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }
    }
}