namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TaxonomiesController : BaseController<Taxonomies, TaxonomiesForCreateDto, TaxonomiesForReadDto, TaxonomiesForUpdateDto>
    {
        private readonly ITaxonomiesUnitOfWork _unitOfWork;

        public TaxonomiesController(ITaxonomiesUnitOfWork unitOfWork,

            ILogger<BaseController<Taxonomies, TaxonomiesForCreateDto, TaxonomiesForReadDto, TaxonomiesForUpdateDto>> logger,
            IGenericService genericService,
            ISieveProcessor sieveProcessor)
            : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _unitOfWork = unitOfWork;
        }

        #region NonAction

        [NonAction]
        [HttpGet("GetTaxonomyById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTaxonomyById(int id)
        {
            return Ok(await _unitOfWork.GetTaxonomyByIdAsync(id));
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

        [NonAction]
        public override Task<IActionResult> Delete(Guid id)
        {
            return base.Delete(id);
        }

        [NonAction]
        public override Task<IActionResult> Post([FromBody] TaxonomiesForCreateDto entityDto)
        {
            return base.Post(entityDto);
        }

        [NonAction]
        public override Task<IActionResult> Put(Guid id, [FromBody] TaxonomiesForUpdateDto entityDto)
        {
            return base.Put(id, entityDto);
        }

        #endregion NonAction

        /// <summary>
        /// Retrieves a list of all Taxonomies from the system.
        /// </summary>
        /// <returns>
        /// Returns an HTTP 200 OK response containing a list of Taxonomies information if the operation is successful.
        /// </returns>
        [HttpGet("GetTaxonomies")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTaxonomies()
        {
            return Ok(await _unitOfWork.GetTaxonomiesAsync());
        }
    }
}