namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class LanguagesController : BaseController<SystemSupportedLanguages, SystemSupportedLanguagesForReadDto, SystemSupportedLanguagesForUpdateDto, SystemSupportedLanguagesForCreateDto>
    {
        private readonly ILanguagesUnitOfWork _languagesUnitOfWork;
        public LanguagesController(
            ILanguagesUnitOfWork unitOfWork,
            ILogger<BaseController<SystemSupportedLanguages,
                SystemSupportedLanguagesForReadDto,
                SystemSupportedLanguagesForUpdateDto,
                SystemSupportedLanguagesForCreateDto>> logger,
            IGenericService genericService,
            ISieveProcessor sieveProcessor)
            : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _languagesUnitOfWork = unitOfWork;
        }

        /// <summary>
        /// Retrieves a list of languages.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> containing the list of languages.</returns>
        [HttpGet("GetLanguages"), AllowAnonymous]
        public async Task<IActionResult> GetLanguages()
        {
            return Ok(await _languagesUnitOfWork.GetLanguages());
        }
    }
}