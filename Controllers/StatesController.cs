namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class StatesController : BaseController<States, StatesForCreateDto, StatesForReadDto, StatesForUpdateDto>
    {
        private readonly IStatesUnitOfWork _statesUnitOfWork;
        public StatesController(IStatesUnitOfWork unitOfWork,

            ILogger<BaseController<States, StatesForCreateDto, StatesForReadDto, StatesForUpdateDto>> logger,
            IGenericService genericService,
            ISieveProcessor sieveProcessor,
            IStatesUnitOfWork statesUnitOfWork)
            : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _statesUnitOfWork = statesUnitOfWork;
        }

        #region NonAction

        [NonAction]
        public override Task<IActionResult> Delete(Guid id)
        {
            return base.Delete(id);
        }

        [NonAction]
        public override Task<IActionResult> Post([FromBody] StatesForCreateDto entityDto)
        {
            return base.Post(entityDto);
        }

        [NonAction]
        public override Task<IActionResult> Put(Guid id, [FromBody] StatesForUpdateDto entityDto)
        {
            return base.Put(id, entityDto);
        }

        #endregion NonAction

        /// <summary>
        /// Retrieves a list of all States from the system.
        /// </summary>
        /// <returns>
        /// If the State is found, returns an HTTP 200 OK response with the State's information.
        /// </returns>
        public override Task<IActionResult> Get([FromQuery] SieveModel sieveModel)
        {
            sieveModel.Sorts = "Name";
            return base.Get(sieveModel);
        }
        /// <summary>
        /// Retrieves a list of states.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> containing the list of states.</returns>
        [HttpGet("GetStates"),AllowAnonymous]
        public async Task<IActionResult> GetStates()
        {
            return Ok(await _statesUnitOfWork.GetStates());
        }

        /// <summary>
        /// Retrieves a State's information by their unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the State.</param>
        /// <returns>
        /// If the State is found, returns an HTTP 200 OK response with the State's information.
        /// If the State is not found or an error occurs, returns an HTTP 400 Bad Request with an error message.
        /// </returns>
        public override Task<IActionResult> Get(Guid id)
        {
            return base.Get(id);
        }
    }
}