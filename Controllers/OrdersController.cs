namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class OrdersController : BaseController<Orders, OrdersForCreateDto, OrdersForReadDto, OrdersForUpdateDto>
    {
        private readonly IOrdersService _ordersService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IEntityDocumentsService _entityDocumentsService;
        private readonly IOrdersUnitOfWork _ordersUnitOfWork;
        private readonly IPaymentLinkService _paymentLinkService;
        private readonly IExternalProvidersUnitOfWork _externalProvidersUnitOfWork;
        private readonly IExternalProvidersService _externalProvidersService;

        public OrdersController(IOrdersUnitOfWork ordersUnitOfWork,
            ILogger<BaseController<Orders, OrdersForCreateDto, OrdersForReadDto, OrdersForUpdateDto>> logger,
            IGenericService genericService,
            IOrdersService ordersService,
            ISieveProcessor sieveProcessor,
            IWebHostEnvironment webHostEnvironment,
            IEntityDocumentsService entityDocumentsService,
            IPaymentLinkService paymentLinkService,
            IExternalProvidersUnitOfWork externalProvidersUnitOfWork, IExternalProvidersService externalProvidersService)
            : base(ordersUnitOfWork, logger, genericService, sieveProcessor)
        {
            _ordersService = ordersService;
            _webHostEnvironment = webHostEnvironment;
            _entityDocumentsService = entityDocumentsService;
            _paymentLinkService = paymentLinkService;
            _ordersUnitOfWork = ordersUnitOfWork;
            _externalProvidersUnitOfWork = externalProvidersUnitOfWork;
            _externalProvidersService = externalProvidersService;
        }

        /// <summary>
        /// Get All rendering orders by entity Id.
        /// </summary>
        /// <param name="entityId">The ID of the entity.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the Orders of this entity.
        /// Returns an HTTP 404 Not Found response if the entity with the specified ID is not found.
        /// </returns>
        [HttpGet("GetOrders/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeEntityData]
        public async Task<IActionResult> GetOrdersAsync(Guid entityId, [FromQuery] SieveModel sieveModel)
        {
            var result = await _ordersService.GetOrders(entityId, sieveModel);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Get all external providers by entity Id.
        /// </summary>
        /// <param name="entityId">The ID of the entity.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the external providers of this entity.
        /// Returns an HTTP 403 Forbidden response if the user is not authorized to access the entity's data.
        /// </returns>
        [HttpGet("GetExternalProviders/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [AuthorizeEntityData]
        public async Task<IActionResult> GetExternalProviders(Guid entityId)
        {
            var result = await _externalProvidersService.GetProvidersForInternalEmrOrders(entityId);
            return Ok(result);
        }

        /// <summary>
        /// Create a new external provider for the specified entity.
        /// </summary>
        /// <param name="providerDto">The data transfer object containing the provider's details.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the external provider is successfully created.
        /// Returns an HTTP 403 Forbidden response if the user is not authorized to create providers for the entity.
        /// </returns>
        [HttpPost("CreateExternalProvider/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AuthorizeEntityData]
        public async Task<IActionResult> CreateExternalProvider(ExternalProvidersCreateDto providerDto, Guid entityId)
        {
            var result = await _externalProvidersService.CreateExternalProvider(providerDto);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Retrieves the details of an order for ordering view based on the provided order ID.
        /// </summary>
        /// <param name="orderId">The unique identifier of the order.</param>
        /// <returns>
        /// Returns a 200 OK response with the order details if the order is found.
        /// If the order is not found, returns a 404 Not Found response.
        /// </returns>
        [HttpGet("GetOrderDetailsForOrdering/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderDetailsForOrdering(Guid orderId)
        {
            var result = await _ordersService.GetOrderDetails(orderId, DashboardView.Ordering);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves the details of an order for rendering view based on the provided order ID.
        /// </summary>
        /// <param name="orderId">The unique identifier of the order.</param>
        /// <returns>
        /// Returns a 200 OK response with the order details if the order is found.
        /// If the order is not found, returns a 404 Not Found response.
        /// </returns>
        [HttpGet("GetOrderDetailsForRendering/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderDetailsForRendering(Guid orderId)
        {
            var result = await _ordersService.GetOrderDetails(orderId, DashboardView.Rendering);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves the details of an order billable items for ordering view based on the provided order ID.
        /// </summary>
        /// <param name="orderId">The unique identifier of the order.</param>
        /// <returns>
        /// Returns a 200 OK response with the order details if the order is found.
        /// If the order is not found, returns a 404 Not Found response.
        /// </returns>
        [HttpGet("GetOrderBillableItemsDetailsForOrdering/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderBillableItemsDetailsForOrdering(Guid orderId)
        {
            var result = await _ordersService.GetOrderBillableItemsDetails(orderId, DashboardView.Ordering);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves the details of an order billable items for rendering view based on the provided order ID.
        /// </summary>
        /// <param name="orderId">The unique identifier of the order.</param>
        /// <returns>
        /// Returns a 200 OK response with the order details if the order is found.
        /// If the order is not found, returns a 404 Not Found response.
        /// </returns>
        [HttpGet("GetOrderBillableItemsDetailsForRendering/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderBillableItemsDetailsForRendering(Guid orderId)
        {
            var result = await _ordersService.GetOrderBillableItemsDetails(orderId, DashboardView.Rendering);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        [HttpGet("GetOrderScheduledDetails/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderScheduledDetails(Guid orderId)
        {
            var result = await _ordersService.GetOrderScheduledDetails(orderId);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        /// <summary>
        /// Get All ordering orders by entity Id.
        /// </summary>
        /// <param name="entityId">The ID of the entity.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the Orders of this entity.
        /// Returns an HTTP 404 Not Found response if the entity with the specified ID is not found.
        /// </returns>
        [HttpGet("GetOrderingPracticeOrders/{entityId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AuthorizeEntityData]
        public async Task<IActionResult> GetOrderingPracticeOrders(Guid entityId, [FromQuery] SieveModel sieveModel)
        {
            var result = await _ordersService.GetOrderingPracticeOrders(entityId, sieveModel);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves the result files for a specific order.
        /// </summary>
        /// <param name="orderId">The ID of the order to retrieve result files for.</param>
        /// <returns>
        /// 200 OK with the result files if found.
        /// 404 Not Found if the order or result files are not found, along with the error message.
        /// </returns>
        [HttpGet("GetOrderResultFiles/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderResultFiles(Guid orderId)
        {
            var result = await _ordersService.GetOrderUploadedResultFiles(orderId);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        /// <summary>
        /// Downloads the order result file for a specific order and entity.
        /// </summary>
        /// <param name="id">The ID of the result file to download.</param>
        /// <returns>
        /// 200 OK with the order result file if found.
        /// 404 Not Found if the order result file or associated entities are not found, along with the error message.
        /// </returns>
        [HttpGet("DownloadResultFileById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadResultFileById(Guid id)
        {
            var result = await _ordersService.DownloadResultFileById(id);
            if (result.IsT0)
            {
                var fileResult = result.AsT0;
                return File(fileResult.FileStream, fileResult.ContentType, fileResult.FileDownloadName);
            }
            else
                return result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Retrieves details for multiple Documents based on their orderId.
        /// </summary>
        /// <param name="orderId">The Order Id to retrieve details for.</param>
        /// <returns>
        /// 200 OK along with the details of the requested Documents if found.
        /// 404 Not Found if any of the Documents with the provided order id are not found.
        /// </returns>
        [HttpGet("GetOrderDocumentsDetails/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderDocumentsDetails(Guid orderId)
        {
            var result = await _entityDocumentsService.GetOrderDocumentsDetails(orderId);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        /// <summary>
        /// Creates a new order for a specific service.
        /// </summary>
        /// <param name="serviceId">The ID of the service to create the order for.</param>
        /// <param name="ordersDto">The OrdersForCreateDto containing the order details.</param>
        /// <returns>
        /// 200 OK if the order is created successfully, along with the order details.
        /// 404 Not Found if the service is not found, along with the error message.
        /// </returns>
        [HttpPost("CreateOrder/{serviceId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CreateOrderAsync(Guid serviceId, [FromForm] OrdersForCreateDto ordersDto)
        {
            var result = await _ordersService.CreateOrderAsync(serviceId, ordersDto);
            if (result.IsT1)
            {
                if (result.AsT1.Status == ResponseMessages.UnAuthorized)
                    return Forbid();
                else
                    return NotFound(result.AsT1);
            }
            return Ok(result.AsT0);
        }

        /// <summary>
        /// Calculate billable items fee.
        /// </summary>
        /// <param name="serviceId">The ID of the service to create the order for.</param>
        /// <param name="billableItemsDto">The CalculateBillableItemsFeeDto containing the billable items details.</param>
        /// <returns>
        /// 200 OK 
        /// 404 Not Found
        /// </returns>
        [HttpPost("CalculateBillableItemsFee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CalculateBillableItemsFee([FromBody] CalculateBillableItemsFeeDto billableItemsDto)
        {
            var result = await _ordersService.BillableItemsFeeCalculation(billableItemsDto);
            if (result.IsT1)
            {
                if (result.AsT1.Status == ResponseMessages.UnAuthorized)
                    return Forbid();
                else
                    return NotFound(result.AsT1);
            }
            return Ok(result.AsT0);
        }

        [HttpPost("SendOrderDocumentsToEmail/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SendOrderDocumentsToEmail(Guid orderId,[FromBody] OrderDocumentsDto orderDocumentsDto)
        {
            var result = await _entityDocumentsService.SendOrderDocuments(orderId, orderDocumentsDto.email);
            return result.Status == ResponseMessages.UnAuthorized ? Forbid() : result.Status == ResponseMessages.Error ? BadRequest(result) : Ok(result);
        }

        [HttpPost("SendOrderDocumentsToPatient/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SendOrderDocumentsToPatient(Guid orderId)
        {
            var result = await _entityDocumentsService.SendOrderDocuments(orderId,null);
            return result.Status == ResponseMessages.UnAuthorized ? Forbid() : result.Status == ResponseMessages.Error ? BadRequest(result) : Ok(result);
        }

        /// <summary>
        /// Downloads documents for a specific service.
        /// </summary>
        /// <param name="orderId">The ID of the order to download documents for.</param>
        /// <returns>
        /// 200 OK with the zip file containing the service documents.
        /// 404 Not Found if the service or documents are not found, along with the error message.
        /// </returns>
        [HttpGet("DownloadOrderDocuments/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadOrderDocuments(Guid orderId)
        {
            var result = await _entityDocumentsService.DownloadOrderDocuments(orderId);
            var serviceDetails = new { ServiceName = string.Empty, EntityName = string.Empty };
            if (result.IsT0)
                serviceDetails = await _ordersUnitOfWork.GetSelectedColumnsByCondition(s => s.Id == orderId, s => new { ServiceName = s.Service.Name, EntityName = s.Service.Entity.Name });
            return result.IsT0 ? File(await result.AsT0.StreamContent.ReadAsStreamAsync(), result.AsT0.StreamContent.Headers.ContentType.ToString(), $"{serviceDetails.ServiceName} documents for {serviceDetails.EntityName} practice.zip")
                : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        /// <summary>
        /// Downloads documents for a specific order.
        /// </summary>
        /// <param name="orderId">The ID of the order to download documents for.</param>
        /// <returns>
        /// 200 OK with the zip file containing the service documents.
        /// 404 Not Found if the service or documents are not found, along with the error message.
        /// </returns>
        [HttpGet("PatientDownloadOrderDocuments/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [AllowAnonymous]
        public async Task<IActionResult> PatientDownloadOrderDocuments(Guid orderId)
        {
            var result = await _entityDocumentsService.PatientDownloadOrderDocuments(orderId);
            var serviceDetails = new { ServiceName = string.Empty, EntityName = string.Empty };
            if (result.IsT0)
                serviceDetails = await _ordersUnitOfWork.GetSelectedColumnsByCondition(s => s.Id == orderId, s => new { ServiceName = s.Service.Name, EntityName = s.Service.Entity.Name });
            return result.IsT0 ? File(await result.AsT0.StreamContent.ReadAsStreamAsync(), result.AsT0.StreamContent.Headers.ContentType.ToString(), $"{serviceDetails.ServiceName} documents for {serviceDetails.EntityName} practice.zip")
                : NotFound(result.AsT1);
        }

        /// <summary>
        /// Archive Order by it's Id.
        /// </summary>
        /// <param name="orderId">The ID of the Order.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the archived Order.
        /// Returns an HTTP 400 Bad Request response if the user is not authorized.
        /// Returns an HTTP 404 Not Found response if the Order with the specified ID is not found.
        /// </returns>
        [HttpPut("ArchieveOrder/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ArchieveOrder(Guid orderId)
        {
            var result = await _ordersService.ArchieveOrder(orderId);
            return result.IsT0 ? Ok(result.AsT0) : (result.IsT1 ? BadRequest(result.AsT1) : result.AsT2.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT2));
        }

        /// <summary>
        /// Deletes a result uploaded file by its ID.
        /// </summary>
        /// <param name="orderResultId">The ID of the result uploaded file to delete.</param>
        /// <returns>
        /// 200 OK if the file is deleted successfully.
        /// 404 Not Found if the file is not found, along with the error message.
        /// </returns>
        [HttpDelete("DeleteResultUploadedFile/{orderResultId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteResultUploadedFile(Guid orderResultId)
        {
            var result = await _ordersService.DeleteResultUploadedFile(orderResultId);
            return result.Status == ResponseMessages.Error ? NotFound(result) : result.Status == ResponseMessages.UnAuthorized ? Forbid() : Ok(result);
        }

        /// <summary>
        /// Get All Notes by Order Id.
        /// </summary>
        /// <param name="orderId">The ID of the Order.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the Notes of this Order.
        /// Returns an HTTP 404 Not Found response if the Order with the specified ID is not found.
        /// </returns>
        [HttpGet("GetNotesByOrderId/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetNotesByOrderId(Guid orderId)
        {
            var result = await _ordersService.GetNotesByOrderId(orderId);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        /// <summary>
        /// Gets the payment link data for the specified Order.
        /// </summary>
        /// <param name="orderId">The ID of the Order.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the payment link data.
        /// Returns an HTTP 400 Bad Request response if the user is not authorized.
        /// </returns>
        [ShortenUrls]
        [HttpGet("GetOrderPaymentLink/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetOrderPaymentLink(Guid orderId)
        {
            var result = await _paymentLinkService.GetOrderPaymentLinkData(orderId);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Gets the payment link data for the specified Order.
        /// </summary>
        /// <param name="orderId">The ID of the Order.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the payment link data.
        /// Returns an HTTP 400 Bad Request response if the user is not authorized.
        /// </returns>
        [HttpGet("GetPayNowLink/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPayNowLink(Guid orderId)
        {
            var result = await _paymentLinkService.GetOrderPaymentLinkData(orderId);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(result.AsT1);
        }
        /// <summary>
        /// UnArchive Order by it's Id.
        /// </summary>
        /// <param name="orderId">The ID of the Order.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the unarchived Order.
        /// Returns an HTTP 400 Bad Request response if the user is not authorized.
        /// Returns an HTTP 404 Not Found response if the Order with the specified ID is not found.
        /// </returns>
        [HttpPut("UnArchieveOrder/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UnArchieveOrder(Guid orderId)
        {
            var result = await _ordersService.UnArchieveOrder(orderId);
            return result.IsT0 ? Ok(result.AsT0) : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        /// <summary>
        /// Update Order by it's Id.
        /// </summary>
        /// <param name="orderId">The ID of the Order.</param>
        /// <param name="orderDto">The data of the Order to be updated.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the archived Order.
        /// Returns an HTTP 400 Bad Request response if the user is not authorized or there is a validation error.
        /// Returns an HTTP 404 Not Found response if the Order with the specified ID is not found.
        /// </returns>
        [HttpPut("UpdateOrder/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateOrderAsync(Guid orderId, [FromForm] OrdersForUpdateDto orderDto, CancellationToken ct)
        {
            var result = await _ordersService.UpdateOrderAsync(orderId, orderDto, ct);
            return result.IsT0 ? Ok(result.AsT0) : (result.IsT1 ? BadRequest(result.AsT1) : result.AsT2.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT2));
        }

        /// <summary>
        /// Accepts or denies an order based on the provided order ID and provider action.
        /// </summary>
        /// <param name="model">
        /// An object containing:
        /// - <c>orderId</c>: The ID of the order to accept or deny.
        /// - <c>providerAction</c>: The action to take (Accept or Deny).
        /// - <c>linkId</c>: The link ID to invalidate the link after first use.
        /// </param>
        /// <returns>
        /// 200 OK and redirects to an email order update page if the operation is successful.
        /// Otherwise, redirects to a page indicating something went wrong.
        /// </returns>
        [HttpPost("AcceptOrDenyTheOrder"), AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> AcceptOrDenyTheOrder([FromBody] AcceptOrDenyOrderDto acceptOrDenyOrder)
        {
            var result = await _ordersService.AcceptOrDenyTheOrder(acceptOrDenyOrder);

            if (result.IsT0)
            {
                var res = result.AsT0;
                return (res == (int)OrderStatus.PendingPayment || res == (int)OrderStatus.PendingRenderApproval || res == (int)OrderStatus.Ordered) ? 
                    Ok(Routes.AcceptOrderPage(_webHostEnvironment)) : 
                    Ok(Routes.DeniedOrderPage(_webHostEnvironment));
            }

            var error = result.AsT1;

            if (error.Message == "No pin code for this user" || error.Message == "Invalid Pin Code, please try again")
                return BadRequest(error);

            return (error.Message == "PendingPayment" || error.Message == "PendingRenderApproval" || error.Message == "Ordered") ? 
                Ok(Routes.AlreadyAcceptOrderPage(_webHostEnvironment)) : 
                Ok(Routes.AlreadyDeniedOrderPage(_webHostEnvironment));
        }

        /// <summary>
        /// Check the provider Pin code existance by order ID.
        /// </summary>
        /// <param name="orderId">The ID of the order to accept or deny.</param>
        /// <returns>
        /// 200 OK if pin was found.
        /// 404 Not Found if the provider didn't set his pin code yet.
        /// </returns>
        [AllowAnonymous]
        [HttpGet("CheckProviderPinCodeExistence/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CheckProviderPinCodeExistanceByOrderId(Guid orderId)
        {
            var result = await _ordersService.CheckProviderPinCodeExistenceByOrderId(orderId);

            if (result.Status == ResponseMessages.Success)
                return Ok(result);
            
            return BadRequest(result);
        }

        /// <summary>
        /// Update Order by it's Id.
        /// </summary>
        /// <param name="orderId">The ID of the Order.</param>
        /// <param name="orderDto">The data of the Order to be updated.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the archived Order.
        /// Returns an HTTP 400 Bad Request response if the user is not authorized or there is a validation error.
        /// Returns an HTTP 404 Not Found response if the Order with the specified ID is not found.
        /// </returns>
        [HttpPut("UpdateOrderAsyncOrderingProvider/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateOrderAsyncOrderingProvider(Guid orderId, OrderingOrderForUpdateDto orderDto, CancellationToken ct)
        {
            var result = await _ordersService.UpdateOrderOrderingProviderAsync(orderId, orderDto, ct);
            return result.Status == ResponseMessages.Success ? Ok(result) : result.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(result);
        }

        /// <summary>
        /// Add Note to specific Order Id.
        /// </summary>
        /// <param name="orderId">The ID of the Order.</param>
        /// <param name="noteDto">The data of the Notes to be added.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response with the Added Note.
        /// Returns an HTTP 400 Bad Request response if order is not found or there is a validation error.
        /// Returns an HTTP 404 Not Found response if the Order with the specified ID is not found.
        /// </returns>
        [HttpPost("AddNoteToOrder/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddNoteToOrder(Guid orderId, [FromBody] NotesForCreateDto noteDto)
        {
            var result = await _ordersService.AddNoteToOrder(orderId, noteDto);
            return result.IsT0 ? Ok(result.AsT0) : (result.IsT1 ? BadRequest(result.AsT1) : result.AsT2.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT2));
        }

        /// <summary>
        /// Deletes an Orders by its ID.
        /// </summary>
        /// <param name="id">The ID of the Orders to delete.</param>
        /// <returns>
        /// Returns an HTTP 200 OK response if the Orders is successfully deleted.
        /// Returns an HTTP 404 Not Found response if the Orders with the specified ID is not found.
        /// </returns>
        public override async Task<IActionResult> Delete(Guid id)
        {
            var result = await _ordersService.DeleteOrder(id);
            return result.Status == ResponseMessages.Success ? Ok(result) : result.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result);
        }

        /// <summary>
        /// Downloads the result files for an order by its ID.
        /// </summary>
        /// <param name="orderId">The ID of the order to download result files for.</param>
        /// <returns>
        /// 200 OK with the zip file containing the result files if found.
        /// 404 Not Found if the order or result files are not found, along with the error message.
        /// </returns>
        [HttpGet("DownloadOrderResultByOrderId/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadOrderResultByOrderId(Guid orderId)
        {
            var orderNumber = await _ordersService.GetOrderNumber(orderId);
            var result = await _ordersService.DownloadOrderFilesByOrderId(orderId, true);
            return result.IsT0 ? File(await result.AsT0.StreamContent.ReadAsStreamAsync(), result.AsT0.StreamContent.Headers.ContentType.ToString(), $"Result files for order number {orderNumber}.zip") : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        /// <summary>
        /// Downloads the patient attachment files for an order by its ID.
        /// </summary>
        /// <param name="orderId">The ID of the order to download patient attachment files for.</param>
        /// <returns>
        /// 200 OK with the zip file containing the patient attachment files if found.
        /// 404 Not Found if the order or patient attachment files are not found, along with the error message.
        /// </returns>
        [HttpGet("DownloadPatientAttachmentsByOrderId/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadPatientAttachmentsByOrderId(Guid orderId)
        {
            var orderNumber = await _ordersService.GetOrderNumber(orderId);
            var result = await _ordersService.DownloadOrderFilesByOrderId(orderId, false);
            return result.IsT0 ? File(await result.AsT0.StreamContent.ReadAsStreamAsync(), result.AsT0.StreamContent.Headers.ContentType.ToString(), $"Patient Attachment files for order number {orderNumber}.zip") : result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves the count of orders that are currently on hold for a specific entity.
        /// </summary>
        /// <param name="entityId">The unique identifier of the entity.</param>
        /// <returns>
        /// Returns a 200 OK response along with the count of holded orders if they exist for the entity.
        /// If no holded orders are found for the entity, a 404 Not Found response is returned.
        /// </returns>
        [HttpGet("GetHoldedOrdersCount/{entityId}"), AuthorizeEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetHoldedOrdersCount(Guid entityId)
        {
            var result = await _ordersService.GetHoldedOrdersCountByEntityId(entityId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Retrieves notifications for orders related to a specific entity.
        /// </summary>
        /// <param name="entityId">The unique identifier of the entity.</param>
        /// <returns>
        /// Returns a 200 OK response if notifications are found for the entity,
        /// along with the notifications data. Returns a 404 Not Found response
        /// if no notifications are found for the entity.
        /// </returns>
        [HttpGet("GetOrdersNotifications/{entityId}"), AuthorizeEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrdersNotifications(Guid entityId)
        {
            var result = await _ordersService.GetOrdersNotificationsByEntityId(entityId);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Downloads the order summary for a specific order and entity.
        /// </summary>
        /// <param name="orderId">The ID of the order for which to download the summary.</param>
        /// <param name="entityId">The ID of the entity associated with the order.</param>
        /// <returns>
        /// 200 OK with the order summary file if found.
        /// 404 Not Found if the order summary or associated entities are not found, along with the error message.
        /// </returns>
        [HttpGet("DownloadOrderSummary/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadOrderSummary(Guid orderId)
        {
            var result = await _ordersService.DownloadOrderSummary(orderId);
            if (result.IsT0)
            {
                var fileResult = result.AsT0;
                return File(fileResult.FileStream, fileResult.ContentType, fileResult.FileDownloadName);
            }
            else
                return result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Retrieves order data associated with a specific link ID.
        /// </summary>
        /// <param name="linkId">The unique identifier of the link associated with the order data.</param>
        /// <returns>
        /// Returns the order data if the link is valid and not expired.
        /// - Returns a 200 OK status with the order data if the request is successful.
        /// - Returns a 400 Bad Request status if the link is invalid, expired, or unauthorized.
        /// </returns>
        [AllowAnonymous]
        [HttpGet("GetOrderData/{linkId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetOrderDataSms(Guid linkId)
        {
            var result = await _ordersService.GetOrderData(linkId);
            if (result.IsT0) return Ok(result.AsT0);
            return result.AsT1.Message switch
            {
                ResponseMessages.UnAuthorized => Forbid(),
                _ => BadRequest(result.AsT1)
            };
        }

        /// <summary>
        /// Check the pinCode of the provider in order to approve or deny order.
        /// </summary>
        /// <param name="checkPinCodeDto">the data of the pinCode to be checked .</param>
        /// <returns>
        /// Returns a 200 OK response if the pinCode check passed,
        /// Returns a 400 if he check didn't pass
        /// Returns a 401 if the user is not authorized
        /// </returns>
        [HttpPost("CheckPinCode")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CheckPinCode([FromBody] CheckPinCodeDto checkPinCodeDto)
        {
            var result = await _ordersService.CheckUserPinCode(checkPinCodeDto);
            if (result.Status == ResponseMessages.Success)
                return Ok(result);
            else if (result.Status == ResponseMessages.UnAuthorized)
                return Unauthorized(result);
            return BadRequest(result);
        }

        [HttpPost("ResendProviderApprovalRequest/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ResendProviderApprovalRequest(Guid orderId)
        {
            var result = await _ordersService.ResendProviderApproval(orderId);
            if (result.Status == ResponseMessages.Success)
                return Ok(result);
            else if (result.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            return BadRequest(result);
        }

        /// <summary>
        /// Downloads the rendering receipt summary for a specific order.
        /// </summary>
        /// <param name="orderId">The unique identifier of the order for which the receipt summary is being requested.</param>
        /// <returns>
        /// Returns a file containing the receipt summary if the order exists and is accessible.
        /// - Returns a 200 OK status with the file if successful.
        /// - Returns a 400 Bad Request status if the request is malformed or the order is invalid.
        /// - Returns a 401 Unauthorized status if the user is not authenticated.
        /// - Returns a 403 Forbidden status if the user is authenticated but not authorized to access the receipt summary.
        /// </returns>
        [HttpGet("DownloadRendringRecieptSummary/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DownloadRecieptSummary(Guid orderId)
        {
            var result = await _ordersService.DownloadRendringRecieptSummary(orderId);
            if (result.IsT0)
            {
                var fileResult = result.AsT0;
                return File(fileResult.FileStream, fileResult.ContentType, fileResult.FileDownloadName);
            }
            else
                return result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Downloads the patient receipt summary for a specific order.
        /// </summary>
        /// <param name="orderId">The unique identifier of the order for which the receipt summary is being requested.</param>
        /// <returns>
        /// Returns a file containing the receipt summary if the order exists and is accessible.
        /// - Returns a 200 OK status with the file if successful.
        /// - Returns a 400 Bad Request status if the request is malformed or the order is invalid.
        /// - Returns a 401 Unauthorized status if the user is not authenticated.
        /// - Returns a 403 Forbidden status if the user is authenticated but not authorized to access the receipt summary.
        /// </returns>
        [HttpGet("DownloadPatientRecieptSummary/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DownloadPatientRecieptSummary(Guid orderId)
        {
            var result = await _ordersService.DownloadPatientRecieptSummary(orderId);
            if (result.IsT0)
            {
                var fileResult = result.AsT0;
                return File(fileResult.FileStream, fileResult.ContentType, fileResult.FileDownloadName);
            }
            else
                return result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Resend the order receipt to the patient.
        /// </summary>
        /// <param name="orderId">The unique identifier of the order for which the receipt summary is being requested.</param>
        /// <returns>
        /// - Returns a 200 OK status if the receipt sent successfully.
        /// - Returns a 400 Bad Request status if the request is malformed or the order is invalid.
        /// - Returns a 401 Unauthorized status if the user is not authenticated.
        /// - Returns a 403 Forbidden status if the user is authenticated but not authorized to access the receipt summary.
        /// </returns>
        [HttpPost("ResendOrderReceiptToPatient/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> ResendOrderReceiptToPatient(Guid orderId)
        {
            var result = await _ordersService.ResendOrderReceiptToPatient(orderId);
            if (result.Status == ResponseMessages.Success)
                return Ok(result);
            else if (result.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            return BadRequest(result);
        }

        /// <summary>
        /// Downloads the check in pass for a specific order.
        /// </summary>
        /// <param name="orderId">The unique identifier of the order for which the check in pass is being requested.</param>
        /// <returns>
        /// Returns a file containing the check in pass if the order exists and is accessible.
        /// - Returns a 200 OK status with the file if successful.
        /// - Returns a 400 Bad Request status if the request is malformed or the order is invalid.
        /// - Returns a 401 Unauthorized status if the user is not authenticated.
        /// - Returns a 403 Forbidden status if the user is authenticated but not authorized to access the check in pass.
        /// </returns>
        [HttpGet("DownloadOrderCheckInPass/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DownloadOrderCheckInPass(Guid orderId)
        {
            var result = await _ordersService.DownloadOrderCheckInPass(orderId);
            if (result.IsT0)
            {
                var fileResult = result.AsT0;
                return File(fileResult.FileStream, fileResult.ContentType, fileResult.FileDownloadName);
            }
            else
                return result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(result.AsT1);
        }

        [HttpGet("DownloadRemittanceAdviceDocument/{orderNo}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DownloadRemittanceAdviceDocumentByOrderId(long orderNo)
        {
            var result = await _ordersService.DownloadRemittanceAdviceDocumentByOrderNo(orderNo);

            if (result.IsT0)
            {
                var fileResult = result.AsT0;
                return File(fileResult.FileStream, fileResult.ContentType, fileResult.FileDownloadName);
            }
            else return result.AsT1.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(result.AsT1);
        }


        #region NoAction

        [NonAction]
        public override Task<IActionResult> Put(Guid id, [FromBody] OrdersForUpdateDto OrdersDto)
        {
            return base.Put(id, OrdersDto);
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
        public override Task<IActionResult> Post([FromBody] OrdersForCreateDto ordersDto)
        {
            return base.Post(ordersDto);
        }

        #endregion NoAction
    }
}