namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class JoiningRequestsController : BaseController<JoiningRequests, JoiningRequestsForCreateDto, JoiningRequestsForReadDto, JoiningRequestsForUpdateDto>
    {
        private readonly IJoiningRequestsService _joiningRequestsService;

        public JoiningRequestsController(IJoiningRequestsUnitOfWork unitOfWork, IJoiningRequestsService joiningRequestsService,

        ILogger<BaseController<JoiningRequests, JoiningRequestsForCreateDto, JoiningRequestsForReadDto, JoiningRequestsForUpdateDto>> logger,
            IGenericService genericService, ISieveProcessor sieveProcessor)
            : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _joiningRequestsService = joiningRequestsService;
        }

        #region NonAction

        [NonAction]
        public override Task<IActionResult> Get([FromQuery] SieveModel sieveModel)
        {
            return base.Get(sieveModel);
        }

        [NonAction]
        public override Task<IActionResult> Post([FromBody] JoiningRequestsForCreateDto dto)
        {
            return base.Post(dto);
        }

        [NonAction]
        public override Task<IActionResult> Put(Guid id, [FromBody] JoiningRequestsForUpdateDto dto)
        {
            return base.Put(id, dto);
        }

        #endregion NonAction

        /// <summary>
        /// Retrieves a Joining Request's information by their unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the Joining Request.</param>
        /// <returns>
        /// If the Joining Request is found, returns an HTTP 200 OK response with the Joining Request's information.
        /// If the Joining Request is not found or an error occurs, returns an HTTP 400 Bad Request with an error message.
        /// </returns>
        [NonAction]
        public override Task<IActionResult> Get(Guid id)
        {
            return base.Get(id);
        }

        /// <summary>
        /// Deletes a Joining Request based on their unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the Joining Request to be deleted.</param>
        /// <returns>
        /// If the Joining Request account is successfully deleted, returns an HTTP 200 OK response.
        /// </returns>
        [NonAction]
        public override Task<IActionResult> Delete(Guid id)
        {
            return base.Delete(id);
        }

        /// <summary>
        /// Adds a join request to a group.
        /// </summary>
        /// <param name="JoiningRequestsForCreateDto">The data necessary to add a join request.</param>
        /// <returns>
        /// If the join request is successfully added, returns an HTTP 200 OK response with a success message.
        /// If there is a validation error or an error occurs during the addition process, returns an HTTP 400 Bad Request with an error message.
        /// If the UserId, EntityId are not found or an error occurs, returns an HTTP 400 Bad Request with an error message.
        /// /// </returns>
        ///
        [HttpPost("AddJoinRequest")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddJoinRequest([FromBody] JoiningRequestsForCreateDto dto)
        {
            var result = await _joiningRequestsService.AddJoiningRequests(dto);
            if (result.IsT0)
                return Ok(result.AsT0);
            if (result.AsT1.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            return BadRequest(result.AsT1);
        }

        /// <summary>
        /// Retrieves joining requests for an entity by its unique identifier.
        /// </summary>
        /// <param name="entityId">The unique identifier of the entity for which joining requests are requested.</param>
        /// <returns>
        /// If joining requests are found for the entity, returns an HTTP 200 OK response with the list of joining requests.
        /// If no joining requests are found or an error occurs, returns an HTTP 400 Bad Request with an error message.
        /// If EntityId is not found or an error occurs, returns an HTTP 400 Bad Request with an error message.
        /// </returns>
        [HttpGet("GetJoiningRequestsByEntityId/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> GetJoiningRequestsByEntityId(Guid entityId)
        {
            var result = await _joiningRequestsService.GetJoiningRequestsByEntityIdAsync(entityId);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Updates the status of a joining request by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the joining request to be updated.</param>
        /// <param name="status">The new status to assign to the joining request.</param>
        /// <returns>
        /// If the joining request status is successfully updated, returns an HTTP 200 OK response with a success message.
        /// If the joining request cannot be found, returns an HTTP 404 Not Found with an error message.
        /// If there is a validation error or an error occurs during the update process, returns an HTTP 400 Bad Request with an error message.
        /// </returns>
        [HttpPut("UpdateJoiningRequestStatus/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateJoiningRequestStatus(Guid id, JoiningRequestsForUpdateDto dto)
        {
            var result = await _joiningRequestsService.UpdateJoiningRequest(id, dto);
            var res = result.AsT1;
            return res.Status switch
            {
                ResponseMessages.Success => Ok(res),
                ResponseMessages.UnAuthorized => Forbid(),
                _ => BadRequest(res)
            };
        }
    }
}