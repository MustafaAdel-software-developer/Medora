namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CardInfosController : BaseController<CardInfos, CardInfosForCreateDto, CardInfosForReadDto, CardInfosForUpdateDto>
    {
        private readonly ICardInfosService _cardInfosService;
        private readonly ICardInfosUnitOfWork _cardInfosUnitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly IGenericService _genericService;

        public CardInfosController(ICardInfosUnitOfWork cardInfosUnitOfWork,

            ILogger<BaseController<CardInfos, CardInfosForCreateDto, CardInfosForReadDto, CardInfosForUpdateDto>> logger,
            IGenericService genericService,
            ISieveProcessor sieveProcessor,
            ICardInfosService cardInfosService,
            ICurrentUser currentUser)
            : base(cardInfosUnitOfWork, logger, genericService, sieveProcessor)
        {
            _cardInfosService = cardInfosService;
            _cardInfosUnitOfWork = cardInfosUnitOfWork;
            _currentUser = currentUser;
            _genericService = genericService;
        }
        /// <summary>
        /// Retrieves cards associated with a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve cards for.</param>
        /// <returns>
        /// 200 OK if the cards are found, along with the list of cards.
        /// 404 Not Found if the entity or any cards are not found, along with the error message.
        /// </returns>
        [HttpGet("GetCards/{entityId}"),AuthorizeAdminEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCardsAsync(Guid entityId)
        {
            var result = await _cardInfosService.GetCardsAsync(entityId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Creates a new card for a specific entity asynchronously.
        /// </summary>
        /// <param name="entityId">The ID of the entity for which to create the card.</param>
        /// <param name="dto">The CardInfosForCreateDto containing the details of the new card.</param>
        /// <returns>
        /// 200 OK if the card is created successfully, along with the created card details.
        /// 400 Bad Request if the creation fails, along with the error message.
        /// </returns>
        [HttpPost("CreateCardAsync/{entityId}"), Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateCardAsync(Guid entityId, CardInfosForCreateDto dto)
        {
            var result = await _cardInfosService.CreateCardAsync(entityId, dto);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Updates an card by its ID.
        /// </summary>
        /// <param name="id">The ID of the entity to update.</param>
        /// <param name="cardDto">The data transfer object containing the updated card information.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the card is successfully updated.
        /// Returns an HTTP 404 Not Found response if the card with the specified ID is not found.
        /// </returns>
        [Authorize(Roles = "Admin")]
        public override async Task<IActionResult> Put(Guid id, [FromBody] CardInfosForUpdateDto cardDto)
        {
            var authResult = await CheckAuthorizedCardData(id);
            if (authResult.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            return await base.Put(id, cardDto);
        }

        /// <summary>
        /// Deletes an card by its ID.
        /// </summary>
        /// <param name="id">The ID of the card to delete.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the card is successfully deleted.
        /// Returns an HTTP 404 Not Found response if the card with the specified ID is not found.
        /// </returns>
        [Authorize(Roles = "Admin")]
        public override async Task<IActionResult> Delete(Guid id)
        {
            var authResult = await CheckAuthorizedCardData(id);
            if (authResult.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            return await base.Delete(id);
        }

        private async Task<Response> CheckAuthorizedCardData(Guid id)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());

            var checkRec = await _cardInfosUnitOfWork
                .IsRecordExistByExpressionAsync(c => c.Id == id && c.EntityId == tokenEntityId);
            if (!checkRec)
             return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            else
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Success);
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
        public override Task<IActionResult> Post([FromBody] CardInfosForCreateDto cardDto)
        {
            return base.Post(cardDto);
        }

        #endregion NonAction
    }
}