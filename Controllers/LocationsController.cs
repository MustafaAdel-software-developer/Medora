namespace MedExchange.PL.Controllers
{
    /// <summary>
    /// Controller managing operations related to location entities.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
        private readonly ILocationService _locationService;
        private readonly IServiceLocationsService _serviceLocationsService;

        public LocationsController(ILocationsUnitOfWork unitOfWork, ILocationService locationService, IServiceLocationsService serviceLocationsService)
        {
            _locationService = locationService;
            _serviceLocationsService = serviceLocationsService;
        }

        /// <summary>
        /// Retrieves locations by entity ID.
        /// </summary>
        /// <param name="entityId">Unique identifier for the entity.</param>
        /// <returns>
        /// If the entity is found, returns an HTTP 200 OK response with the created entity location's informations.
        /// If the entityId cannot be found, returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [HttpGet("GetLocationsByEntityId/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeEntityData]
        public async Task<IActionResult> GetLocationsByEntityId(Guid entityId, Guid? serviceId)
        {
            var result = await _locationService.GetLocationsByEntityId(entityId,serviceId,false);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status==ResponseMessages.UnAuthorized? Forbid(): NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves details for multiple locations based on their IDs.
        /// </summary>
        /// <param name="itemsIds">The list of IDs of locations to retrieve details for.</param>
        /// <returns>
        /// 200 OK along with the details of the requested locations if found.
        /// 404 Not Found if any of the locations with the provided IDs are not found.
        /// </returns>
        [HttpPut("GetLocationsByIds")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetLocationsDetailsByIds([FromBody] List<Guid> itemsIds)
        {
            var result = await _locationService.GetLocationsDetailsByIds(itemsIds);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }
        /// <summary>
        /// Retrieves locations enabled for a specific service.
        /// </summary>
        /// <param name="ids">The list of IDs to filter locations.</param>
        /// <param name="serviceId">Unique identifier for the service.</param>
        /// <returns>
        /// If locations are found, returns an HTTP 200 OK response with the enabled locations.
        /// If no locations are found, returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [HttpPut("GetServiceEnabledLocations/{serviceId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetServiceEnabledLocations([FromBody] List<Guid> ids, Guid serviceId)
        {
            var result = await _locationService.GetServiceEnabledLocations(ids, serviceId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }
        /// <summary>
        /// Retrieves all locations associated with a specific service.
        /// </summary>
        /// <param name="ids">The list of IDs to filter locations.</param>
        /// <param name="serviceId">Unique identifier for the service.</param>
        /// <returns>
        /// If locations are found, returns an HTTP 200 OK response with the locations.
        /// If no locations are found, returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [HttpPut("GetAllServiceLocations/{serviceId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAllServiceLocations([FromBody] List<Guid> ids, Guid serviceId)
        {
            var result = await _locationService.GetAllServiceLocations(ids,serviceId);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status==ResponseMessages.UnAuthorized? Forbid(): NotFound(result.AsT1);
        }
        /// <summary>
        /// Updates the details of a location within a service.
        /// </summary>
        /// <param name="dto">Data for updating the location in the service.</param>
        /// <returns>
        /// If the update is successful, returns an HTTP 200 OK response.
        /// If the update fails, returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [HttpPut("UpdateLocationInService")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Admin, SystemAdministrator")]
        public async Task<IActionResult> UpdateLocationInService(ServiceLocationUpdateDto dto)
        {
            var result = await _serviceLocationsService.UpdateLocationInService(dto);
            return result.Status == ResponseMessages.Error ? NotFound(result) : result.Status == ResponseMessages.UnAuthorized ? Forbid() : Ok(result);
        }

        /// <summary>
        /// Creates a new location for an entity.
        /// </summary>
        /// <param name="locationDto">Data for creating the location.</param>
        /// <returns>
        /// If the entity is found, returns an HTTP 200 OK response with the created entity location's informations.
        /// If there is a validation error or an error occurs during the creation process, returns an HTTP 400 Bad Request with an error message.
        /// If the EntityId cannot be found, returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [HttpPost("CreateEntityLocation/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> CreateEntityLocation(Guid entityId, [FromBody] LocationForCreateDto locationDto)
        {
            var result = await _locationService.CreateEntityLocation(entityId, locationDto);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        /// <summary>
        /// Deletes a location for a specific entity.
        /// </summary>
        /// <param name="locationId">Unique identifier for the location.</param>
        /// <returns>
        /// If the entity is found, returns an HTTP 200 OK response.
        /// If the locationId cannot be found, returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [HttpDelete("DeleteEntityLocation/{locationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteEntityLocation(Guid locationId)
        {
            var result = await _locationService.DeleteEntityLocation(locationId);
            if (result.IsT0)
            {
                var res = result.AsT0;
                return res.Status == ResponseMessages.Error ? NotFound(res) : res.Status == ResponseMessages.UnAuthorized ? Forbid() : Ok(res);
            }
            return BadRequest(new
            {
                Message = ResponseMessages.LocationInServices,
                LocationInServices = result.AsT1
            }
            );
        }
        /// <summary>
        /// Retrieves services associated with a specific location.
        /// </summary>
        /// <param name="locationId">Unique identifier for the location.</param>
        /// <returns>
        /// If services are found, returns an HTTP 200 OK response with the services.
        /// If no services are found, returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [HttpGet("GetLocationServices/{locationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetLocationServices(Guid locationId)
        {
            var result = await _locationService.GetLocationServices(locationId);
            if (result.IsT1)
            {
                var res = result.AsT1;
                return res.Status == ResponseMessages.Error ? NotFound(res) : Forbid();
            }
            return Ok(new
            {
                Message = ResponseMessages.LocationInServices,
                LocationInServices = result.AsT0
            }
            );
        }

        /// <summary>
        /// Updates an existing location for a specific entity.
        /// </summary>
        /// <param name="locationId">Unique identifier for the location.</param>
        /// <param name="dto">Data for updating the location.</param>
        /// <returns>
        /// If the location is found, returns an HTTP 200 OK response with the updated entity location's informations.
        /// If there is a validation error or an error occurs during the creation process, returns an HTTP 400 Bad Request with an error message.
        /// If the locationId cannot be found, returns an HTTP 404 Not Found with an error message.
        /// </returns>
        [HttpPut("UpdateEntityLocation/{locationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateEntityLocation(Guid locationId, [FromBody] LocationForUpdateDto dto)
        {
            var result = await _locationService.UpdateEntityLocation(locationId, dto);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }
        /// <summary>
        /// Updates the enabled status of a location for a specific entity.
        /// </summary>
        /// <param name="locationId">Unique identifier for the location.</param>
        /// <param name="isForced">Indicates whether the update is forced.</param>
        /// <returns>
        /// If the update is successful, returns an HTTP 200 OK response.
        /// If the location is currently in use or not found, returns an appropriate error response.
        /// </returns>
        [HttpPut("UpdateEnableOfEntityLocation/{locationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateEnableOfEntityLocation(Guid locationId, bool isForced)
        {
            var result = await _locationService.UpdateEnableOfEntityLocation(locationId, isForced);

            if (result.IsT1) return BadRequest(new
            {
                Message = ResponseMessages.DisableLocationUsedInServices,
                LocationInServices = result.AsT1
            }
            );
            return result.AsT0.Status == ResponseMessages.UnAuthorized ? Forbid() : result.AsT0.Status == ResponseMessages.Success ? Ok(result.AsT0) : NotFound(result.AsT0);
        }
    }
}