namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize(Roles = "SystemAdministrator")]
    public class GlobalInfoController : BaseController<GlobalInfo, GlobalInfoCreateDto, GlobalInfoReadDto, GlobalInfoUpdateDto>
    {
        private readonly IGlobalInfoService _globalInfoService;

        public GlobalInfoController(IGlobalInfoService globalInfoService, IBaseUnitOfWork<GlobalInfo> unitOfWork, ILogger<BaseController<GlobalInfo, GlobalInfoCreateDto, GlobalInfoReadDto, GlobalInfoUpdateDto>> logger,
            IGenericService genericService, ISieveProcessor sieveProcessor) : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _globalInfoService = globalInfoService;
        }

        public override Task<IActionResult> Get(SieveModel sieveModel)
        {
            return base.Get(sieveModel);
        }

        [HttpGet("GetGlobalInfoDetails")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public Task<GlobalInfoReadDto> GetGlobalInfoDetails()
        {
            return _globalInfoService.GetGlobalInfoDetails();
        }

        [HttpPut]
        public async Task<GlobalInfoReadDto> Put([FromBody] GlobalInfoUpdateDto updateDto)
        {
            return await _globalInfoService.UpdateGlobalInfo(updateDto);
        }
        [NonAction]
        public override async Task<IActionResult> Post([FromBody] GlobalInfoCreateDto createDto)
        {
            return await base.Post(createDto);
        }
        [NonAction]
        public override Task<IActionResult> Put(Guid id, [FromBody] GlobalInfoUpdateDto updateDto)
        {
            return base.Put(id, updateDto);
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
    }
}
