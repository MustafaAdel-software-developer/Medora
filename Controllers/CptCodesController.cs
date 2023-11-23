namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CptCodesController : BaseController<CptCodes, CptCodesForCreateDto, CptCodesForReadDto, CptCodesForUpdateDto>
    {
        private readonly ICptCodesUnitOfWork _unitOfWork;
        private readonly ICptCodesService _cptCodesService;
        public CptCodesController(ICptCodesUnitOfWork unitOfWork,
            ILogger<BaseController<CptCodes, CptCodesForCreateDto, CptCodesForReadDto, CptCodesForUpdateDto>> logger,
             IGenericService genericService,
            ISieveProcessor sieveProcessor,
            ICptCodesService cptCodesService)
            : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _unitOfWork = unitOfWork;
            _cptCodesService = cptCodesService;
        }

        /// <summary>
        /// Retrieves all cpt codes.
        /// </summary>
        /// <returns>
        ///  returns an HTTP 200 OK response with all cpt codes.
        /// </returns>

        [Authorize(Roles = "Admin")]
        public override async Task<IActionResult> Get(SieveModel sieveModel)
        {
            var result = await _cptCodesService.GetCptCodes(sieveModel);
            return Ok(result);
        }
        #region NonAction

        [NonAction]
        public override Task<IActionResult> Put(Guid id, [FromBody] CptCodesForUpdateDto OrdersDto)
        {
            return base.Put(id, OrdersDto);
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
        public override Task<IActionResult> Post([FromBody] CptCodesForCreateDto CptDto)
        {
            return base.Post(CptDto);
        }

        #endregion NonAction
    }
}