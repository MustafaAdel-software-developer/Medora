namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CategoriesController : BaseController<Categories, CategoriesForCreateDto, CategoriesForReadDto,
        CategoriesForUpdateDto>
    {
        private readonly ICategoriesUnitOfWork _categoriesUnitOfWork;
        private readonly ICategoriesService _categoriesService;

        public CategoriesController(
            ICategoriesUnitOfWork categoriesUnitOfWork,
            ILogger<BaseController<Categories, CategoriesForCreateDto, CategoriesForReadDto, CategoriesForUpdateDto>>
                logger,
            IGenericService genericService,
            ISieveProcessor sieveProcessor, ICategoriesService categoriesService)
            : base(categoriesUnitOfWork, logger, genericService, sieveProcessor)
        {
            _categoriesUnitOfWork = categoriesUnitOfWork;
            _categoriesService = categoriesService;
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
        public override Task<IActionResult> Post([FromBody] CategoriesForCreateDto entityDto)
        {
            return base.Post(entityDto);
        }

        [NonAction]
        public override Task<IActionResult> Put(Guid id, [FromBody] CategoriesForUpdateDto entityDto)
        {
            return base.Put(id, entityDto);
        }

        #endregion NonAction

        /// <summary>
        /// Retrieves a list of all Categories from the system.
        /// </summary>
        /// <returns>
        /// Returns an HTTP 200 OK response containing a list of Categories information if the operation is successful.
        /// </returns>
        [HttpGet("GetCategories")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCategories()
        {
            return Ok(await _categoriesUnitOfWork.GetAllCategories());
        }

        /// <summary>
        /// Retrieves all categories items for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve Categories for.</param>
        /// <param name="serviceId">The ID of the service to retrieve Categories for.</param>
        /// <returns>
        /// 200 OK if the Categories are found, along with the list of items.
        /// 404 Not Found if the entity or any Categories are not found, along with the error message.
        /// </returns>
        [HttpGet("GetCategoriesByIds/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> GetCategoriesByIds(Guid entityId, Guid serviceId)
        {
            var result = await _categoriesService.GetServiceCategoriesByServiceId(entityId, serviceId);
            return result.IsT0 ? Ok(result.AsT0) :
                result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves all categories items for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve Categories for.</param>
        /// <returns>
        /// 200 OK if the Categories are found, along with the list of items.
        /// 404 Not Found if the entity or any Categories are not found, along with the error message.
        /// </returns>
        [HttpGet("GetExistsCategoriesInSystem/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetExistsCategoriesInSystem(Guid entityId)
        {
            var result = await _categoriesService.GetServicesCategories(entityId);
            return result.IsT0 ? Ok(result.AsT0) :
                result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }
    }
}