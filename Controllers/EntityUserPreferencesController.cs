using MedExchange.BAL.Domains.EntityUserPreferences.Contracts.Services;
using MedExchange.BAL.Domains.EntityUserPreferences.Dtos;

namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class EntityUserPreferencesController : ControllerBase
    {
        private readonly IEntityUserPreferencesService _entityUserPreferencesService;
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWork;

        public EntityUserPreferencesController(IEntityUserPreferencesService entityUserPreferencesService, IEntityUserUnitOfWorks entityUserUnitOfWork)
        {
            _entityUserPreferencesService = entityUserPreferencesService;
            _entityUserUnitOfWork = entityUserUnitOfWork;
        }

        /// <summary>
        /// Marks the practice checklist as closed for the current user.
        /// </summary>
        /// <returns>200 OK when the checklist is marked as closed.</returns>
        [HttpPut("MarkPracticeChecklistAsClosed")]
        public async Task<IActionResult> MarkPracticeChecklistAsClosed()
        {
            await _entityUserPreferencesService.MarkPracticeChecklistAsClosed();
            return Ok();
        }

        /// <summary>
        /// Marks the banner as read for the current user.
        /// </summary>
        /// <returns>200 OK when the banner is marked as read.</returns>
        [HttpPut("MarkBannerAsRead")]
        public async Task<IActionResult> MarkBannerAsRead()
        {
            await _entityUserPreferencesService.MarkBannerAsRead();
            return Ok();
        }

        /// <summary>
        /// Sets the default practice for a user.
        /// </summary>
        /// <param name="entityId">The ID of the practice to set as the default.</param>
        /// <returns>
        /// 200 OK if the default practice is set successfully.
        /// 404 Not Found if the user or practice is not found.
        /// </returns>
        [HttpPut("SetDefaultPractice/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeEntityUser]
        public async Task<IActionResult> SetDefaultPractice(Guid entityId, UpdateDefaultPracticeDto updateDefaultPracticeDto)
        {
            var result = await _entityUserPreferencesService.SetDefaultPractice(entityId, updateDefaultPracticeDto.IsDefaultPractice);
            return result.Status == ResponseMessages.Success ? Ok(result) : NotFound(result);
        }
    }
}
