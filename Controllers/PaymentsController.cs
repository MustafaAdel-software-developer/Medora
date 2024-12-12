namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class PaymentsController : BaseController<StripeTransactions, StripeTransactionsForCreateDto, StripeTransactionsForUpdateLinkStatusDto, StripeTransactionsForUpdateDto>
    {
        private readonly IPaymentLinkService _paymentLinkService;
        private readonly IPaymentProcessingService _paymentProcessingService;
        private readonly IPaymentProcessingLogsService _paymentProcessingLogsService;
        private readonly IStripeTransactionsService _stripeTransactionsService;
        private readonly IPaymentMethodsService _paymentMethodsService;

        public PaymentsController(IPaymentLinkService paymentLinkService,
            IStripeTransactionsUnitOfWork stripeTransactionsUnitOfWork,
            ILogger<BaseController<StripeTransactions, StripeTransactionsForCreateDto, StripeTransactionsForUpdateLinkStatusDto, StripeTransactionsForUpdateDto>> logger,
            IPaymentProcessingService paymentProcessingService,
            IPaymentProcessingLogsService paymentProcessingLogsService,
            IGenericService genericService,
            ISieveProcessor sieveProcessor,
            IStripeTransactionsService stripeTransactionsService,
            IPaymentMethodsService paymentMethodsService) : base(stripeTransactionsUnitOfWork,
            logger,
            genericService,
            sieveProcessor)

        {
            _paymentLinkService = paymentLinkService;
            _paymentProcessingService = paymentProcessingService;
            _paymentProcessingLogsService = paymentProcessingLogsService;
            _stripeTransactionsService = stripeTransactionsService;
            _paymentMethodsService = paymentMethodsService;
        }

        /// <summary>
        /// Creates an internal payment.
        /// </summary>
        /// <param name="internalPaymentForCreateDto">The InternalPaymentForCreateDto containing the payment details.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>
        /// 200 OK with the created payment details if successful.
        /// 400 Bad Request if there was an issue creating the payment, along with the error message.
        /// </returns>
        //create internal payment
        [HttpPost("CreateInternalPayment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateInternalPayment(InternalPaymentForCreateDto internalPaymentForCreateDto, CancellationToken ct)
        {
            var result = await _paymentMethodsService.CreateInternalPaymentAsync(internalPaymentForCreateDto, ct);
            if (result.IsT0)
            {
                if (result.AsT0.Status is ResponseMessages.UnAuthorized)
                {
                    return Forbid();
                }

                return NotFound(result.AsT0);
            }
            return Ok(result.AsT1);
        }

        /// <summary>
        /// Creates a payment link.
        /// </summary>
        /// <param name="paymentLinkForCreate">The PaymentLinkForCreateDto containing the payment link details.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>
        /// 200 OK with the created payment link if successful.
        /// 400 Bad Request if there was an issue creating the payment link, along with the error message.
        /// </returns>
        //create payment link
        [ShortenUrls]
        [HttpPost("CreatePaymentLink")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreatePaymentLink(PaymentLinkForCreateDto paymentLinkForCreate,
            CancellationToken ct)
        {
            var result = await _paymentLinkService.CreatePaymentLink(paymentLinkForCreate, ct);
            if (result.IsT1)
            {
                if (result.AsT1.Status is ResponseMessages.UnAuthorized)
                {
                    return Forbid();
                }

                return NotFound(result.AsT1);
            }
            return Ok(result.AsT0);
        }

        /// <summary>
        /// Regenerates a payment link.
        /// </summary>
        /// <param name="intentForRegenerateLinkDto">The StripeTransactionsForUpdateLinkStatusDto containing the details of the payment link to regenerate.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>
        /// 200 OK with the regenerated payment link if successful.
        /// 400 Bad Request if there was an issue regenerating the payment link, along with the error message.
        /// </returns>
        //regenerate payment link
        [ShortenUrls]
        [HttpPost("RegeneratePaymentLink")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegeneratePaymentLink(StripeTransactionsForUpdateLinkStatusDto intentForRegenerateLinkDto, CancellationToken ct)
        {
            var result = await _paymentLinkService.RegeneratePaymentLink(intentForRegenerateLinkDto, ct);
            if (result.IsT1)
            {
                if (result.AsT1.Status is ResponseMessages.UnAuthorized)
                {
                    return Forbid();
                }

                return NotFound(result.AsT1);
            }
            return Ok(result.AsT0);
        }

        /// <summary>
        /// Sends a payment link.
        /// </summary>
        /// <param name="dto">The SendPaymentLinkDto containing the details of the payment link to send.</param>
        /// <returns>
        /// 200 OK if the payment link is sent successfully, along with the result details.
        /// 404 Not Found if the payment link is not found, along with the error message.
        /// </returns>
        [HttpPost("SendPaymentLink/{orderId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SendPaymentLink(Guid orderId, SendPaymentLinkDto dto)
        {
            var result = await _paymentLinkService.SendPaymentLink(orderId, dto);
            if (result.Status == ResponseMessages.UnAuthorized)
                return Forbid();

            if (result.Status == ResponseMessages.Success)
                return Ok(result);

            return NotFound(result);
        }

        /// <summary>
        /// Completes an order transaction.
        /// </summary>
        /// <param name="orderTransactionForCreateDto">The CompleteOrderTransactionForCreateDto containing the details of the order transaction to complete.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>
        /// 200 OK with the completed order transaction details if successful.
        /// 400 Bad Request if there was an issue completing the order transaction, along with the error message.
        /// </returns>
        //complete order transaction
        [HttpPost("CompleteOrderTransaction"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CompleteOrderTransaction(
            CompleteOrderTransactionForCreateDto orderTransactionForCreateDto, CancellationToken ct)
        {
            var result = await _paymentProcessingService.CompleteOrderTransactionAsync(orderTransactionForCreateDto);
            //return ternary one of type
            return result.Status == ResponseMessages.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Retrieves all order transactions.
        /// </summary>
        /// <param name="model">The SieveModel for pagination and filtering.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>
        /// 200 OK with the list of order transactions if successful.
        /// 400 Bad Request if there was an issue retrieving the order transactions, along with the error message.
        /// </returns>
        //return all orders
        [HttpGet("GetAllOrdersTransactions"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllOrders([FromQuery] SieveModel model, CancellationToken ct)
        {
            var result = await _paymentProcessingService.GetAllOrders(model);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves payment processing logs for a specific order transaction.
        /// </summary>
        /// <param name="orderId">The ID of the order transaction to retrieve logs for.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>
        /// 200 OK with the payment processing logs if successful.
        /// 400 Bad Request if there was an issue retrieving the logs, along with the error message.
        /// </returns>
        [HttpGet("GetOrderTransaction"), Authorize(Roles = "SystemAdministrator")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPaymentProcessingLogsByOrderId(Guid orderId, CancellationToken ct)
        {
            var result = await _paymentProcessingLogsService.GetPaymentProcessingLogsByOrderId(orderId);

            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        /// <summary>
        /// Endpoint to handle webhook events from Stripe for successful transactions.
        /// </summary>
        /// <remarks>
        /// This endpoint is not exposed in API documentation (Swagger) and does not require authentication.
        /// </remarks>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>200 OK if the webhook is successfully processed.</returns>
        //stripe webhook for payment intent
        [AllowAnonymous, ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost("Webhook")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> webhook(CancellationToken ct)
        {
            await _stripeTransactionsService.HandleStripeTransactionsSucceededEvent(ct);
            return Ok();
        }

        [AllowAnonymous]
        [HttpGet("checkout/{id}")]
        public async Task<IActionResult> Checkout(Guid id)
        {
            var result = await _paymentLinkService.Checkout(id);
            if (result.IsT1)
            {
                return NotFound(result.AsT1);
            }

            return Ok(result.AsT0);
        }

        [AllowAnonymous]
        [HttpGet("GetReceipt/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetReceipt(Guid id)
        {
            var result = await _paymentLinkService.GetReceiptTask(id);
            if (result.IsT0)
            {
                return BadRequest(result.AsT0);
            }

            return Ok(result.AsT1);
        }

        //get session status
        [AllowAnonymous]
        [HttpGet("session-status")]
        public async Task<IActionResult> SessionStatus([FromQuery] string sessionId, CancellationToken ct)

        {
            var result = await _paymentLinkService.GetPaymentLinkData(sessionId, ct);
            if (result.IsT1)
            {
                return NotFound(result.AsT1);
            }

            return Ok(result.AsT0);
        }

        [NonAction]
        //capture payment intent
        [HttpPost("Capture")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CapturePaymentIntent(StripeTransactionsForUpdateLinkStatusDto intentForUpdateLinkStatusDto,
            CancellationToken ct)
        {
            var result = await _stripeTransactionsService.CaptureStripeTransactions(intentForUpdateLinkStatusDto, ct);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        [NonAction]
        //cancel payment intent
        [HttpPost("Cancel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CancelPaymentIntent(StripeTransactionsForUpdateLinkStatusDto intentForUpdateLinkStatusDto,
            CancellationToken ct)
        {
            var result = await _stripeTransactionsService.CancelStripeTransactions(intentForUpdateLinkStatusDto, ct);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        [NonAction]
        //refund payment intent
        [HttpPost("Refund")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RefundPaymentIntent(
            StripeTransactionsForUpdateLinkStatusDto intentForUpdateLinkStatusDto,
            CancellationToken ct)
        {
            var result = await _stripeTransactionsService.RefundStripeTransactions(intentForUpdateLinkStatusDto, null, ct);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        #region Non Action

        /// <summary>
        /// Deletes a Invitation account based on their unique identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the Invitation to be deleted.</param>
        /// <returns>
        /// If the Invitation is successfully deleted, returns an HTTP 200 OK response.
        /// </returns>
        [NonAction]
        public override Task<IActionResult> Delete(Guid id)
        {
            return base.Delete(id);
        }

        /// <summary>
        /// Retrieves a list of all Invitations from the system.
        /// </summary>
        /// /// <returns>
        /// If the Invitations are found, an HTTP 200 OK response with the retrieved Invitations is returned.
        /// </returns>
        [NonAction]
        public override Task<IActionResult> Get([FromQuery] SieveModel sieveModel)
        {
            return base.Get(sieveModel);
        }

        /// <summary>
        /// Retrieves a Invitation's information by their unique identifier.
        /// </summary>
        /// <param name="Id">The unique Identifier of the Invitation.</param>
        /// <returns>
        /// If the Invitation is found, returns an HTTP 200 OK response with the Invitation's information.
        /// If the Invitation is not found or an error occurs, returns an HTTP 400 Bad Request with an error message.
        /// </returns>
        [NonAction]
        public override Task<IActionResult> Get(Guid id)
        {
            return base.Get(id);
        }

        [NonAction]
        public override Task<IActionResult> Post([FromBody] StripeTransactionsForCreateDto entityDto)
        {
            return base.Post(entityDto);
        }

        [NonAction]
        public override Task<IActionResult> Put(Guid id, [FromBody] StripeTransactionsForUpdateDto entityDto)
        {
            return base.Put(id, entityDto);
        }

        #endregion Non Action
    }
}