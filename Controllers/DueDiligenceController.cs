namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class DueDiligenceController : BaseController<DueDiligenceVerificationQueues, DueDiligenceForCreateDto, DueDiligenceForReadDto, DueDiligenceForUpdateDto>
    {
        private readonly IDueDiligenceService _dueDiligenceService;
        private readonly IGenericService _genericService;
        public DueDiligenceController(IDueDiligenceUnitOfWork unitOfWork,

            ILogger<BaseController<DueDiligenceVerificationQueues, DueDiligenceForCreateDto, DueDiligenceForReadDto, DueDiligenceForUpdateDto>> logger,
            IGenericService genericService,
            ISieveProcessor sieveProcessor,
            IDueDiligenceService dueDiligenceService)
            : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _dueDiligenceService = dueDiligenceService;
            _genericService = genericService;
        }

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

        /// <summary>
        /// Deletes the due diligence with the specified ID.
        /// </summary>
        /// <param name="id">The unique identifier of the due diligence to delete.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the due diligence is successfully deleted.
        /// Returns an HTTP 404 Not Found response if the due diligence with the specified ID is not found.
        /// </returns>
        [NonAction]
        public override Task<IActionResult> Delete(Guid id)
        {
            return base.Delete(id);
        }

        [NonAction]
        public override Task<IActionResult> Post([FromBody] DueDiligenceForCreateDto dueDiligenceDto)
        {
            return base.Post(dueDiligenceDto);
        }

        /// <summary>
        /// Updates the due diligence with the specified ID using the provided data.
        /// </summary>
        /// <param name="id">The unique identifier of the due diligence to update.</param>
        /// <param name="dueDiligenceDto">The data to update the due diligence with.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the due diligence is successfully updated.
        /// Returns an HTTP 404 Not Found response if the due diligence with the specified ID is not found.
        /// </returns>
        
        //[Authorize(Roles = "SystemAdministrator")]
        //public override async Task<IActionResult> Put(Guid id, [FromBody] DueDiligenceForUpdateDto dueDiligenceDto)
        //{
        //    var result  = await _dueDiligenceService.UpdateDueDiligence(id, dueDiligenceDto);
        //    if (result is not null)
        //        return BadRequest(result);
        //    await base.Put(id, dueDiligenceDto);
        //    await NotifyPracticesAndIndividualsAboutDueDiligenceTracking(id,dueDiligenceDto);
        //    await _dueDiligenceService.EntityUsersProvider(id);
        //    return await base.Put(id, dueDiligenceDto);
        //}
        [Authorize(Roles = "SystemAdministrator")]
        public override async Task<IActionResult> Put(Guid id, [FromBody] DueDiligenceForUpdateDto dueDiligenceDto)
        {
            var result  = await _dueDiligenceService.UpdateDueDiligence(id, dueDiligenceDto);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }


        /// <summary>
        /// Retrieves all due diligence queue information.
        /// </summary>
        /// <returns>
        /// If the information is found, an HTTP 200 OK response with the retrieved information is returned.
        /// </returns>
        [HttpGet("GetAllDueDiligenceQueue"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllDueDiligenceQueue([FromQuery] SieveModel sieveModel)
        {
            var info = await _dueDiligenceService.GetVerificationQueues(sieveModel);
            var response =  await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.DueDiligence));
            return info is null ? NotFound(response) : Ok(info);
        }

        /// <summary>
        /// Retrieves a due diligence entity by its ID.
        /// </summary>
        /// <param name="id">The ID of the due diligence entity to retrieve.</param>
        /// <returns>
        /// If the due diligence is found, an HTTP 200 OK response with the retrieved entity is returned.
        /// If the due diligence is not found, an HTTP 404 Not Found response with an appropriate error message is returned.
        /// </returns>
        [HttpGet("GetDueDiligenceById/{id}"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDueDiligenceById(Guid id)
        {
            var  result = await _dueDiligenceService.GetVerificationQueuesById(id);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        } 
    }
}