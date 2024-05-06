namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TeamsController : BaseController<Teams, TeamsForCreateDto, TeamsForReadDto, TeamsForUpdateDto>
    {
        private readonly ITeamsService _teamsService;

        public TeamsController(IBaseUnitOfWork<Teams> unitOfWork
            , ILogger<BaseController<Teams, TeamsForCreateDto, TeamsForReadDto, TeamsForUpdateDto>> logger,
            IGenericService genericService, ISieveProcessor sieveProcessor, ITeamsService teamsService) : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _teamsService = teamsService;
        }
        /// <summary>
        /// Retrieves the list of entity users currently assigned to the specified team.
        /// </summary>
        /// <param name="teamId">The ID of the team whose members are being retrieved.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the list of users assigned to the team.
        /// Returns an HTTP 404 Not Found response if the team with the specified ID is not found.
        /// </returns>
        [HttpGet("GetTeamData/{teamId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetTeamData(Guid teamId)
        {
            var result = await _teamsService.GetTeamData(teamId);
            return result.IsT0 ? Ok(result.AsT0) : Forbid();
        }

        /// <summary>
        /// Retrieves the list of entity users eligible to join the specified team.
        /// </summary>
        /// <param name="entityId">The ID of the entity.</param>
        /// <param name="teamId">The ID of the team to which users will be added.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the list of eligible users for the team.
        /// Returns an HTTP 404 Not Found response if the entity with the specified ID is not found.
        /// </returns>
        [HttpGet("GetEntityUsersToJoinTeam/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> GetEntityUsersToJoinTeam(Guid entityId)
        {
            var result = await _teamsService.GetEntityUsersToJoinTeam(entityId);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status==ResponseMessages.UnAuthorized? Forbid() : NotFound(result.AsT1);
        }
        /// <summary>
        /// Retrieves all teams associated with a specified entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve teams for.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the list of teams associated with the specified entity.
        /// Returns an HTTP 403 Forbidden response if the user is not authorized to access this resource.
        /// </returns>
        [HttpGet("GetEntityTeams/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> GetEntityTeams(Guid entityId)
        {
            var result = await _teamsService.GetEntityTeams(entityId);
            return Ok(result);
        }

        /// <summary>
        /// Updates the details of a specific team within an entity.
        /// </summary>
        /// <param name="teamId">The ID of the team to update.</param>
        /// <param name="teamsForUpdateDto">The data transfer object containing the new details for the team.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the team is successfully updated.
        /// Returns an HTTP 403 Forbidden response if the user is not authorized to perform the update.
        /// Returns an HTTP 400 BadRequest response if the request contains invalid data.
        /// </returns>
        [HttpPut("UpdateEntityTeam/{teamId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateEntityTeam(Guid teamId, TeamsForUpdateDto teamsForUpdateDto)
        {
            var result = await _teamsService.UpdateEntityTeam(teamId, teamsForUpdateDto);
            return result.Status == ResponseMessages.UnAuthorized ? Forbid() : result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Deletes specified entity users from a team.
        /// </summary>
        /// <param name="teamId">The ID of the team from which users will be removed.</param>
        /// <param name="entityUsersIds">The list of IDs of the entity users to remove from the team.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the users are successfully removed from the team.
        /// Returns an HTTP 403 Forbidden response if the user is not authorized to perform the deletion.
        /// Returns an HTTP 400 BadRequest response if the request contains invalid data.
        /// </returns>
        [NonAction]
        [HttpDelete("DeleteTeamEntityUsers/{teamId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTeamEntityUsers(Guid teamId, List<Guid> entityUsersIds)
        {
            var result = await _teamsService.DeleteTeamEntityUsers(teamId, entityUsersIds);
            return result.Status == ResponseMessages.UnAuthorized ? Forbid() : result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }
        /// <summary>
        /// Deletes specified entity team.
        /// </summary>
        /// <param name="teamId">The ID of the team will be removed.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the team is successfully removed from the entity.
        /// Returns an HTTP 403 Forbidden response if the user is not authorized to perform the deletion.
        /// </returns>
        [HttpDelete("DeleteEntityTeam/{teamId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteEntityTeam(Guid teamId)
        {
            var result = await _teamsService.DeleteEntityTeam(teamId);
            return result.Status == ResponseMessages.UnAuthorized ? Forbid() : Ok(result);
        }


        /// <summary>
        /// Creates a new team for the specified entity with the given details.
        /// </summary>
        /// <param name="entityId">The ID of the entity for which the team is being created.</param>
        /// <param name="teamsForCreateDto">The data transfer object containing the team's details.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the team is successfully created.
        /// Returns an HTTP 403 Forbidden response if the user is not authorized to create a team for the entity.
        /// Returns an HTTP 400 Bad Request response if the input data is invalid.
        /// </returns>
        [HttpPost("CreateEntityTeam/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> CreateEntityTeam(Guid entityId, TeamsForCreateDto teamsForCreateDto)
        {
            var result = await _teamsService.CreateEntityTeam(entityId, teamsForCreateDto);
            return result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        #region NonAction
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
        public override Task<IActionResult> Delete(Guid id)
        {
            return base.Delete(id);
        }

        [NonAction]
        public override Task<IActionResult> Post([FromBody] TeamsForCreateDto entityDto)
        {
            return base.Post(entityDto);
        }

        [NonAction]
        public override Task<IActionResult> Put(Guid id, [FromBody] TeamsForUpdateDto entityDto)
        {
            return base.Put(id, entityDto);
        }

        #endregion NonAction
    }
}
