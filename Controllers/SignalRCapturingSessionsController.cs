namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SignalRCapturingSessionsController : BaseController<Links, CaptureSessionViaMobileLinkForCreateDto, CaptureSessionViaMobileLinkForReadDto, CaptureSessionViaMobileLinkForUpdateDto>
    {
        private readonly ISignalRCapturingSessionsService _signalRCapturingSessionsService;
        public SignalRCapturingSessionsController(
                                    IBaseUnitOfWork<Links> unitOfWork,
                                    ILogger<BaseController<Links, CaptureSessionViaMobileLinkForCreateDto, CaptureSessionViaMobileLinkForReadDto, CaptureSessionViaMobileLinkForUpdateDto>> logger,
                                    IGenericService genericService,
                                    ISieveProcessor sieveProcessor,
                                    ISignalRCapturingSessionsService signalRCapturingSessionsService
                                ) : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _signalRCapturingSessionsService = signalRCapturingSessionsService;
        }

        [ShortenUrls]
        [HttpPost("GenerateCaptureSessionViaMobileLink")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GenerateCaptureSessionViaMobileLink([FromBody] CaptureViaMobileDto dto)
        {
            var result = await _signalRCapturingSessionsService.GenerateCaptureSessionViaMobileLink(dto);
            return result.IsT1 ? BadRequest(result.AsT1) : Ok(result.AsT0);
        }
        
        [HttpPut("SendCapturedImage/{sessionId}"), AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SendCapturedImage(Guid sessionId, [FromBody] PushCaptureImageDto imageDto)
        {
            var result = await _signalRCapturingSessionsService.SendCapturedImage(sessionId, imageDto);
            return result.Status == ResponseMessages.Error ? BadRequest(result) : Ok(result);
        }

        [HttpPost("SendCaptureViaMobileLink")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SendCaptureViaMobileLink([FromBody] SendCaptureViaMobileLinkDto dto)
        {
            var result = await _signalRCapturingSessionsService.SendCaptureViaMobileLink(dto);
            return result.Status == ResponseMessages.Error ? BadRequest(result) : Ok(result);
        }

        [HttpGet("GetCaptureViaMobileSession/{sessionId}"), AllowAnonymous]
        [ProducesResponseType(typeof(Response), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCaptureViaMobileSession(Guid sessionId)
        {
            var result = await _signalRCapturingSessionsService.GetCaptureViaMobileSession(sessionId);
            return result.IsT1 ? BadRequest(result.AsT1) : Ok(result.AsT0);
        }

        [HttpPut("ExpireCaptureViaMobileSession/{sessionId}"), AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ExpireCaptureViaMobileSession(Guid sessionId)
        {
            var result = await _signalRCapturingSessionsService.ExpireCaptureViaMobileSession(sessionId);
            return result.Status == ResponseMessages.Error ? BadRequest(result) : (result.Status == ResponseMessages.Success ? Ok(result) : Forbid());
        }
    }
}