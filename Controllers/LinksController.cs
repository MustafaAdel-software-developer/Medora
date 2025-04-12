namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class LinksController : BaseController<SmsLinks, SmsLinksForCreateDto, SmsLinksForReadDto, SmsLinksForUpdateDto>
    {
        private readonly ISmsLinksService _smsLinksService;

        public LinksController(IBaseUnitOfWork<SmsLinks> unitOfWork,
            ILogger<BaseController<SmsLinks,
                SmsLinksForCreateDto,
                SmsLinksForReadDto,
                SmsLinksForUpdateDto>>
                logger,
            IGenericService genericService,
            ISieveProcessor sieveProcessor, ISmsLinksService smsLinksService) : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _smsLinksService = smsLinksService;
        }

        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpGet("short/{linkId}")]
        [HttpGet("/ls/{linkId}")]
        public async Task<IActionResult> RedirectFromShortLinkToOriginalLink(string linkId)
        {
            var originalId = await _smsLinksService.GetBaseUrlFromShortId(linkId);
            return originalId.IsT0 ? Redirect(originalId.AsT0) : BadRequest(originalId.AsT1);
        }
    }
}