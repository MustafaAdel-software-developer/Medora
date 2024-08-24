namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class EntityDocumentsController : BaseController<EntityDocuments, EntityDocumentsForCreateDto, EntityDocumentsForReadDto, EntityDocumentsForUpdateDto>
    {
        private readonly IEntityDocumentsUnitOfWork _unitOfWork;
        private readonly IEntityDocumentsService _entityDocumentsService;

        public EntityDocumentsController(IEntityDocumentsUnitOfWork unitOfWork,
            ILogger<BaseController<EntityDocuments, EntityDocumentsForCreateDto, EntityDocumentsForReadDto, EntityDocumentsForUpdateDto>> logger,
             IGenericService genericService,
            ISieveProcessor sieveProcessor,
            IEntityDocumentsService EntityDocumentsService)
            : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _unitOfWork = unitOfWork;
            _entityDocumentsService = EntityDocumentsService;
        }

        /// <summary>
        /// Retrieves details for multiple Documents based on their IDs.
        /// </summary>
        /// <param name="itemsIds">The list of IDs of Documents to retrieve details for.</param>
        /// <returns>
        /// 200 OK along with the details of the requested Documents if found.
        /// 404 Not Found if any of the Documents with the provided IDs are not found.
        /// </returns>
        [HttpPut("GetDocumentsByIds")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDocumentsDetailsByIds([FromBody] List<Guid> itemsIds)
        {
            var result = await _entityDocumentsService.GetDocumentsDetailsByIds(itemsIds);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }
        /// <summary>
        /// Downloads the document for a specific entity.
        /// </summary>
        /// <param name="id">The ID of the document for which to download.</param>
        /// <returns>
        /// 200 OK with the document file if found.
        /// 404 Not Found if the document or associated entities are not found, along with the error message.
        /// </returns>
        /// 
        [AllowAnonymous]
        [HttpGet("DownloadDocumentById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadDocumentById(Guid id)
        {
            var result = await _entityDocumentsService.DownloadDocumentById(id);
            if (result.IsT0)
            {
                var fileResult = result.AsT0;
                return File(fileResult.FileStream, fileResult.ContentType, fileResult.FileDownloadName);
            }
            else
                return result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(result.AsT1);
        }
        /// <summary>
        /// Deletes an entity document by ID.
        /// </summary>
        /// <param name="id">The ID of the entity document to delete.</param>
        /// <returns>
        /// 400 Bad Request if the document is associated with services, along with the list of services.
        /// 200 OK if the document is deleted successfully.
        /// </returns>
        [Authorize(Roles = "Admin")]
        public override async Task<IActionResult> Delete(Guid id)
        {
            var result = await _entityDocumentsService.DeleteEntityDocuments(id);
            if (result.IsT0)
            {
                return BadRequest(new
                {
                    Message = ResponseMessages.DocumentsInServices,
                    DocumentsInServices = result.AsT0
                });
            }
            if (result.AsT1.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            return Ok(result.AsT1);
        }
        /// <summary>
        /// Retrieves all billable items with attached services.
        /// </summary>
        /// <param name="id">The ID the entity document to retrieve.</param>
        /// <returns>
        /// 200 OK if the document is found, along with the list of attached services.
        /// 200 OK empty array if the document, but no services are attached.
        /// </returns>
        [Authorize(Roles = "Admin")]
        [HttpGet("GetAttachedServices/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAttachedServices(Guid id)
        {
            var result = await _entityDocumentsService.RetrieveEntityServiceWithDocument(id);
            if (result.IsT1)
            {
                var checkAuthorizeRes = result.AsT1;
                if (checkAuthorizeRes.Status == ResponseMessages.UnAuthorized)
                    return Forbid();
            }
            else if (result.AsT0 is not null)
            {
                return Ok(result.AsT0);
            }

            return Ok(Array.Empty<string>());
        }
        /// <summary>
        /// Retrieves all documents for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve documents for.</param>
        /// <param name="sieveModel">The SieveModel for pagination and filtering.</param>
        /// <returns>
        /// 200 OK with the list of entity documents.
        /// 404 Not Found if the entity or any documents are not found, along with the error message.
        /// </returns>
        [HttpGet("GetAllEntityDocuments/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> GetAllEntityDocuments(Guid entityId, [FromQuery] SieveModel sieveModel)
        {
            var result = await _entityDocumentsService.GetAllEntityDocuments(entityId, sieveModel);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Creates a new entity document for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to create the document for.</param>
        /// <param name="dto">The EntityDocumentsForCreateDto containing the document details.</param>
        /// <returns>
        /// 200 OK if the document is created successfully, along with the document details.
        /// 400 Bad Request if there is an error creating the document, along with the error message.
        /// </returns>
        [HttpPost("CreateEntityDocumentAsync/{entityId}"), AuthorizeAdminEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateEntityDocumentsAsync(Guid entityId, [FromForm] EntityDocumentsForCreateDto dto)
        {
            var result = await _entityDocumentsService.CreateEntityDocumentsAsync(entityId, dto);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Edits an entity document by ID.
        /// </summary>
        /// <param name="id">The ID of the entity document to edit.</param>
        /// <param name="dto">The EntityDocumentsForUpdateDto containing the updated document details.</param>
        /// <returns>
        /// 200 OK if the document is edited successfully, along with the updated document details.
        /// 404 Not Found if the document is not found, along with the error message.
        /// </returns>
        [HttpPut("EditEntityDocument/{id}"), Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EditEntityDocuments(Guid id, [FromForm] EntityDocumentsForUpdateDto dto)
        {
            var result = await _entityDocumentsService.EditEntityDocuments(id, dto);
            if (result.IsT0)
                return Ok(result.AsT0);
            if (result.AsT1.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            return NotFound(result.AsT1);
        }       

        #region NonAction

        [NonAction]
        public override async Task<IActionResult> Put(Guid id, [FromBody] EntityDocumentsForUpdateDto dto)
        {
            return await base.Put(id, dto);
        }

        [NonAction]
        public override Task<IActionResult> Get(Guid id)
        {
            return base.Get(id);
        }

        [NonAction]
        public override Task<IActionResult> Post([FromBody] EntityDocumentsForCreateDto CptDto)
        {
            return base.Post(CptDto);
        }

        [NonAction]
        public override Task<IActionResult> Get(SieveModel sieveModel)
        {
            return base.Get(sieveModel);
        }

        #endregion NonAction
    }
}