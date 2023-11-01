namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class DiagnosisController : BaseController<Diagnosis, DiagnosisForCreateDto, DiagnosisForReadDto, DiagnosisForUpdateDto>
    {
        private readonly IDiagnosisUnitOfWork _diagnosisUnitOfWork;

        public DiagnosisController(IDiagnosisUnitOfWork diagnosisUnitOfWork,

            ILogger<BaseController<Diagnosis, DiagnosisForCreateDto, DiagnosisForReadDto, DiagnosisForUpdateDto>> logger,
            IGenericService genericService,
            ISieveProcessor sieveProcessor)
            : base(diagnosisUnitOfWork, logger, genericService, sieveProcessor)
        {
            _diagnosisUnitOfWork = diagnosisUnitOfWork;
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
        public override Task<IActionResult> Post([FromBody] DiagnosisForCreateDto entityDto)
        {
            return base.Post(entityDto);
        }

        [NonAction]
        public override Task<IActionResult> Put(Guid id, [FromBody] DiagnosisForUpdateDto entityDto)
        {
            return base.Put(id, entityDto);
        }

        #endregion NonAction

        /// <summary>
        /// Retrieves a list of all Diagnosis from the system.
        /// </summary>
        /// <returns>
        /// Returns an HTTP 200 OK response containing a list of Diagnosis information if the operation is successful.
        /// </returns>
        [HttpGet("GetDiagnosis")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDiagnosis([FromQuery]SieveModel sieveModel)
        {
            return Ok(await _diagnosisUnitOfWork.GetDiagnosisAsync(sieveModel));
        }
    }
}
