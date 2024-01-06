namespace MedxEntityUser.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class EntityUserController : BaseController<EntityUsers, EntityUserForCreateDto, EntityUserForReadDto, EntityUserForUpdateDto>
    {
        private readonly IEntityUserService _entityUserService;
        private readonly IEntityUserNotificationsService _entityUserNotificationsService;

        public EntityUserController(IEntityUserUnitOfWorks unitOfWork,

            ILogger<BaseController<EntityUsers, EntityUserForCreateDto, EntityUserForReadDto, EntityUserForUpdateDto>> logger,
            IGenericService genericService, ISieveProcessor sieveProcessor, IEntityUserService entityUserService, IEntityUserNotificationsService entityUserNotificationsService)
            : base(unitOfWork, logger, genericService, sieveProcessor)

        {
            _entityUserService = entityUserService;
            _entityUserNotificationsService = entityUserNotificationsService;
        }
        [NonAction]
        /// <summary>
        /// Retrieves all entity users.
        /// </summary>
        /// <returns>
        /// An HTTP 200 OK response with a collection of entity users.
        /// </returns>
        public override Task<IActionResult> Get([FromQuery] SieveModel sieveModel)
        {
            return base.Get(sieveModel);
        }
        [NonAction]

        /// <summary>
        /// Retrieves an entity user by its ID.
        /// </summary>
        /// <param name="id">The ID of the entity user to retrieve.</param>
        /// <returns>
        /// If the entity user is found, an HTTP 200 OK response with the retrieved entity user is returned.
        /// If the entity user is not found, an HTTP 404 Not Found response with an appropriate error message is returned.
        /// </returns>
        public override Task<IActionResult> Get(Guid id)
        {
            return base.Get(id);
        }

        /// <summary>
        /// Deletes an entity user by its ID.
        /// </summary>
        /// <param name="id">The ID of the entity user to delete.</param>
        /// <returns>
        /// If the entity user is deleted successfully, an HTTP 200 is returned.
        /// If the entity user is not found, an HTTP 404 Not Found response with an appropriate error message is returned.
        /// </returns>
        [Authorize(Roles = "Admin")]
        public override async Task<IActionResult> Delete(Guid id)
        {
            var result = await _entityUserService.RemoveStaff(id);
            if (result.Status == ResponseMessages.Error)
                return BadRequest(result);
            if (result.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            await base.Delete(id);
            return Ok(ResponseMessages.Deleted(ResponseMessages.User));
        }

        [NonAction]
        public override Task<IActionResult> Post([FromBody] EntityUserForCreateDto entityDto)
        {
            entityDto.BaseId = Guid.NewGuid();
            return base.Post(entityDto);
        }

        /// <summary>
        /// Updates an entity user by its ID.
        /// </summary>
        /// <param name="id">The ID of the entity user to update.</param>
        /// <param name="entityUserDto">The DTO representing the updated entity user.</param>
        /// <returns>
        /// If the entity user is updated successfully, an HTTP 200 OK response with the updated entity user is returned.
        /// If the entity user is not found, an HTTP 404 Not Found response with an appropriate error message is returned.
        /// </returns>
        [Authorize(Roles = "Admin")]
        public override async Task<IActionResult> Put(Guid id, [FromBody] EntityUserForUpdateDto entityUserDto)
        {
            var result = await _entityUserService.UpdateStaff(id, entityUserDto);
            if (result is not null)
            {
                if (result.Status == ResponseMessages.Error)
                    return BadRequest(result);
                if (result.Status == ResponseMessages.UnAuthorized)
                    return Forbid();
            }
            await base.Put(id, entityUserDto);
            return Ok(ResponseMessages.Updated($"{ResponseMessages.User} {ResponseMessages.Status}"));
        }
        /// <summary>
        /// Updates the role of an entity user.
        /// </summary>
        /// <param name="dto">The DTO containing information for updating the user role.</param>
        /// <returns>
        /// If successful, returns a 200 OK status with a success message.
        /// If an error occurs, returns a 404 Not Found status with an error message.
        /// </returns>
        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateEntityUserRole")]
        public async Task<IActionResult> UpdateEntityUserRole([FromBody] EntityUserRoleForUpdateDto dto)
        {
            var result = await _entityUserService.UpdateEntityUserRole(dto);
            return result.Status switch
            {
                ResponseMessages.Success => Ok(result),
                ResponseMessages.UnAuthorized => Forbid(),
                _ => BadRequest(result)
            };
        }

        /// <summary>
        /// Retrieves the practice notifications for a specific entity user.
        /// </summary>
        /// <param name="entityUserId">The unique identifier of the entity user whose notifications are to be retrieved.</param>
        /// <returns>
        /// An asynchronous operation that returns an <see cref="IActionResult"/> indicating the result of the retrieval operation.
        /// </returns>
        /// <response code="200">Returns OK with the notifications if the retrieval operation is successful.</response>
        /// <response code="400">Returns BadRequest if the retrieval operation fails or if the input is invalid.</response>
        /// <response code="401">Returns Unauthorized if the user is not authenticated.</response>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("GetUserPracticeNotifications/{entityUserId}")]
        public async Task<IActionResult> GetUserPracticeNotifications(Guid entityUserId)
        {
           var result = await _entityUserNotificationsService
                .GetEntityUserNotification(entityUserId);
            return result.IsT0 
                    ? Ok(result.AsT0) 
                    : result.AsT1.Status == ResponseMessages.Error 
                    ? BadRequest(result.AsT1) 
                    : Forbid(); 
        }
        /// <summary>
        /// Updates the practice notifications for a specific entity user.
        /// </summary>
        /// <param name="entityUserId">The unique identifier of the entity user whose notifications are to be updated.</param>
        /// <param name="dto">The data transfer object containing the updated notification information.</param>
        /// <returns>
        /// An asynchronous operation that returns an <see cref="IActionResult"/> indicating the result of the update operation.
        /// </returns>
        /// <response code="200">Returns OK if the update operation is successful.</response>
        /// <response code="400">Returns BadRequest if the update operation fails or if the input is invalid.</response>
        /// <response code="401">Returns Unauthorized if the user is not authenticated.</response>

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpPut("UpdateUserPracticeNotifications/{entityUserId}")]
        public async Task<IActionResult> UpdateUserPracticeNotifications(Guid entityUserId, EntityUserNotificationsForUpdateDto dto)
        {
            var result = await _entityUserNotificationsService
                 .UpdateEntityUserNotification(entityUserId, dto);
            return result.Status == ResponseMessages.Success
                    ? Ok(result)
                    : result.Status == ResponseMessages.Error
                    ? BadRequest(result)
                    : Forbid();
        }


    }
}