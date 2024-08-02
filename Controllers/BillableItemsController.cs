namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BillableItemsController : BaseController<BillableItems, BillableItemsForCreateDto, BillableItemsForReadDto, BillableItemsForUpdateDto>
    {
        private readonly IBillableItemsService _billableItemsService;

        public BillableItemsController(IBaseUnitOfWork<BillableItems> unitOfWork
            , ILogger<BaseController<BillableItems, BillableItemsForCreateDto, BillableItemsForReadDto, BillableItemsForUpdateDto>> logger,
            IGenericService genericService, ISieveProcessor sieveProcessor, IBillableItemsService billableItemsService) : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _billableItemsService = billableItemsService;
        }

        [NonAction]
        public override Task<IActionResult> Get([FromQuery] SieveModel sieveModel)
        {
            return base.Get(sieveModel);
        }

        [NonAction]
        public override async Task<IActionResult> Get(Guid id)
        {
            return await base.Get(id);
        }

        /// <summary>
        /// Creates a new billable item.
        /// </summary>
        /// <param name="dto">The BillableItemsForCreateDto containing the details of the new billable item.</param>
        /// <returns>
        /// 200 OK if the billable item is created successfully, along with the created item.
        /// 400 Bad Request if the creation fails, along with the error message.
        /// </returns>
        [Authorize(Roles = "Admin")]
        public override async Task<IActionResult> Post([FromBody] BillableItemsForCreateDto dto)
        {
            var result = await _billableItemsService.CreateBillableItem(dto);
            if (result.IsT1)
            {
                var reponseResult = result.AsT1;
                return reponseResult.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(reponseResult);
            }
            return Ok(result.AsT0);
        }

        /// <summary>
        /// Updates the  billable item.
        /// </summary>
        /// <param name="id">The ID of the billable item to update.</param>
        /// <param name="dto">The BillableItemsForUpdateDto containing the updated values.</param>
        /// <returns>
        /// 404 Not Found if the billable item with the specified ID is not found.
        /// 200 OK if the update is successful.
        /// </returns>
        [Authorize(Roles = "Admin")]
        public override async Task<IActionResult> Put(Guid id, [FromBody] BillableItemsForUpdateDto dto)
        {
            var result = await _billableItemsService.UpdateServicesMinAndMaxValues(id, dto);
            return result.Status == ResponseMessages.UnAuthorized ? Forbid() : result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Deletes a billable item by its ID.
        /// </summary>
        /// <param name="id">The ID of the billable item to delete.</param>
        /// <returns>
        /// 400 Bad Request if the billable item is associated with services.
        /// 204 No Content if the deletion is successful.
        /// </returns>
        [Authorize(Roles = "Admin")]
        public override async Task<IActionResult> Delete(Guid id)
        {
            var result = await _billableItemsService.CheckServicesAttachedToBillableItemsTask(id);
            if (result.IsT1)
            {
                var checkAuthorizeRes = result.AsT1;
                if (checkAuthorizeRes.Status == ResponseMessages.UnAuthorized)
                    return Forbid();
            }
            else if (result.AsT0 is not null)
            {
                return BadRequest(new
                {
                    Message = ResponseMessages.BillableInServices,
                    BillableItemInServices = result.AsT0
                });
            }
            return await base.Delete(id);
        }

        /// <summary>
        /// Retrieves all billable items with attached services.
        /// </summary>
        /// <param name="id">The ID of the billable item to retrieve.</param>
        /// <returns>
        /// 200 OK if the billable item is found, along with the list of attached services.
        /// 200 OK empty array if the billable item is found, but no services are attached.
        /// </returns>
        [Authorize(Roles = "Admin")]
        [HttpGet("GetAttachedServices/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAttachedServices(Guid id)
        {
            var result = await _billableItemsService.CheckServicesAttachedToBillableItemsTask(id);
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
        /// Retrieves all billable items for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve billable items for.</param>
        /// <param name="sieveModel">The SieveModel for pagination, sorting, and filtering.</param>
        /// <returns>
        /// 200 OK if the billable items are found, along with the list of items.
        /// 404 Not Found if the entity or any billable items are not found, along with the error message.
        /// </returns>
        [HttpPut("GetAllBillableItems/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> GetAllBillableItems(Guid entityId, [FromQuery] SieveModel sieveModel, [FromBody] List<Guid>? idsToExcept)
        {
            var result = await _billableItemsService.GetAllBillableItems(entityId, sieveModel, idsToExcept, true);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }
        /// <summary>
        /// Retrieves all billable items for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve billable items for.</param>
        /// <param name="sieveModel">The SieveModel for pagination, sorting, and filtering.</param>
        /// <returns>
        /// 200 OK if the billable items are found, along with the list of items.
        /// 404 Not Found if the entity or any billable items are not found, along with the error message.
        /// </returns>
        [HttpGet("GetBillableItemsForOrderingProviders/{serviceId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBillableItemsForOrderingProviders(Guid serviceId)
        {
            var result = await _billableItemsService.GetBillableItemsForOrderingProviders(serviceId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves all billable items for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve billable items for.</param>
        /// <param name="sieveModel">The SieveModel for pagination, sorting, and filtering.</param>
        /// <returns>
        /// 200 OK if the billable items are found, along with the list of items.
        /// 404 Not Found if the entity or any billable items are not found, along with the error message.
        /// </returns>
        [HttpPut("GetBillableItemsByIds/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeAdminEntityData]
        public async Task<IActionResult> GetBillableItemsByIds(Guid entityId, [FromQuery] SieveModel sieveModel, [FromBody] List<Guid>? ids)
        {
            var result = await _billableItemsService.GetAllBillableItems(entityId, sieveModel, ids, false);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }
    }
}