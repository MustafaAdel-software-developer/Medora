namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HoursOfOperationController : ControllerBase
    {
        private readonly IHoursOfOperationService _hoursOfOperationService;
        public HoursOfOperationController(IHoursOfOperationService hoursOfOperationService)
        {
            _hoursOfOperationService = hoursOfOperationService;
        }


        /// <summary>
        /// Creates a new hours of operation record for a location under the specified entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to which the location belongs.</param>
        /// <param name="hoursDto">The hours of operation data to be created.</param>
        /// <returns>
        /// Returns:
        /// - 200 OK if the record is created successfully.
        /// - 403 Forbidden if the user is not authorized.
        /// - 404 Not Found if the location doesn't belong to the entity or entity not found.
        /// - 400 Bad Request if there is a time overlap or other validation error.
        /// </returns>
        [HttpPost("AddHours/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> AddHours(Guid entityId, [FromBody] HoursOfOperationForCreateDto hoursDto)
        {
            var result = hoursDto.DayOfWork > DaysOfWork.AllWeekDays? await _hoursOfOperationService.AddHoursAsync(entityId, hoursDto)
                                                                    : await _hoursOfOperationService.AddBulkOfHoursAsync(entityId, hoursDto);

            if (result.Status != ResponseMessages.Success)
            {
                return result.Status switch
                {
                    ResponseMessages.UnAuthorized => Forbid(),
                    ResponseMessages.LocationDoesNotBelongToYourEntity => NotFound(result),
                    ResponseMessages.TimeOverlap => BadRequest(result),
                    _ => BadRequest(result)
                };
            }

            return Ok(result);
        }

        /// <summary>
        /// Updates an existing hours of operation record for a location under the specified entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity that owns the location.</param>
        /// <param name="dto">The updated hours of operation data.</param>
        /// <returns>
        /// Returns:
        /// - 200 OK: If the update is successful.
        /// - 403 Forbidden: If the user is not authorized to update the record.
        /// - 404 Not Found: If the location does not belong to the specified entity.
        /// - 400 Bad Request: If the update violates business rules (e.g. overlapping times).
        /// </returns>
        [HttpPut("EditHours/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> EditHours(Guid entityId, [FromBody] HoursOfOperationForUpdateDto dto)
        {
            var result = await _hoursOfOperationService.EditHoursAsync(entityId, dto);

            return result.Status switch
            {
                ResponseMessages.Success => Ok(result),
                ResponseMessages.UnAuthorized => Forbid(),
                ResponseMessages.LocationDoesNotBelongToYourEntity => NotFound(result),
                ResponseMessages.TimeOverlap => BadRequest(result),
                _ => BadRequest(result)
            };
        }


        /// <summary>
        /// Soft-deletes a specific hours of operation by its ID.
        /// </summary>
        /// <param name="hoursId">The ID of the hours of operation record.</param>
        /// <returns>
        /// - 200 OK: Deleted successfully.  
        /// - 403 Forbidden: Unauthorized access.  
        /// - 404 Not Found: Record not found.  
        /// - 400 Bad Request: Validation or internal error.
        /// </returns>
        [HttpDelete("DeleteHours/{hoursId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteHours(Guid hoursId)
        {
            var result = await _hoursOfOperationService.DeleteHoursAsync(hoursId);
            return result.Status == ResponseMessages.Success ? Ok(result) : result.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result);
        }

        // <summary>
        /// Retrieves the structured hours of operation grouped by day and time type for a given location.
        /// </summary>
        /// <param name="locationId">The ID of the location to fetch hours for.</param>
        /// <returns>
        /// - 200 OK: Returns structured hours of operation.  
        /// - 404 Not Found: If no records are found for the location.
        /// </returns>
        [HttpGet("StructuredByLocation/{locationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStructuredByLocation(Guid locationId)
        {
            var data = await _hoursOfOperationService.GetStructuredHoursByLocationAsync(locationId);

            if (data == null || !data.Any())
                return NotFound(ResponseMessages.NoHoursOfOperationSet);

            return Ok(data);
        }

    }
}
