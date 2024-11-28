namespace MedExchange.BAL.Domains.StripeTransactions.Concretes.Services
{
    /// <summary>
    /// Service for handling all Stripe transactions logic, including payment intent lifecycle,
    /// Stripe webhook events, order status updates, payment processing logs, and PDF signature workflows.
    /// </summary>
    public class StripeTransactionsService : IStripeTransactionsService
    {
        // ------------------------------
        // Fields & Constructor
        // ------------------------------

        #region Fields

        private readonly IStripeTransactionsUnitOfWork _unitOfWork;
        private readonly IPaymentLinksUnitOfWork _paymentLinksUnitOfWork;
        private readonly StripeSettings _stripeSettings;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWork;
        private readonly IEntityUserNotificationsUnitOfWork _entityUserNotificationsUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly IOrdersUnitOfWork _ordersUnitOfWork;
        private readonly IInternalPaymentAdp _intentPaymentAdp;
        private readonly ILinkPaymentAdp _linkPaymentAdp;
        private readonly IPaymentProcessingUnitOfWork _paymentProcessingUnitOfWork;
        private readonly IPaymentProcessingLogsService _paymentProcessingLogsService;
        private readonly IHubContext<NotificationHub, INotificationHubClient> _notify;
        private readonly IEntityUserService _entityUserService;
        private readonly IBaseUnitOfWork<OrderRefundDetails> _orderRefundDetailsUnitOfWork;
        private readonly IEmailService _emailService;
        private readonly RequestStateServiceDictionary _requestStateServiceDictionary;
        private readonly IBaseUnitOfWork<Links> _linksUnitOfWork;
        private readonly IIdentificationUnitOfWork _identificationUnitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEncryptionService _encryptionService;
        private readonly INPIsUnitOfWork _npiUnitOfWork;
        private readonly IBaseUnitOfWork<FileDetails> _fileDetailsUnitOfWork;
        private readonly IAuthService _authService;
        private readonly IBaseUnitOfWork<Signature> _signatureBaseUnitOfWork;
        private readonly IExternalProvidersUnitOfWork _externalProvidersUnitOfWork;
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1);
        private readonly ILogger<StripeTransactionsService> _logger;
        private readonly INotificationAuditLogUnitOfWork _notificationAuditLogUnitOfWork;
        private readonly IEntityDocumentsService _entityDocumentService;

        #endregion

        #region Constructor

        public StripeTransactionsService(IStripeTransactionsUnitOfWork unitOfWork,
            IPaymentLinksUnitOfWork paymentLinksUnitOfWork,
            IOptions<StripeSettings> stripeSettings,
            IHttpContextAccessor contextAccessor,
            IGenericService genericService,
            IOrdersUnitOfWork ordersUnitOfWork,
            IInternalPaymentAdp intentPaymentAdp,
            IPaymentProcessingUnitOfWork paymentProcessingUnitOfWork,
            IPaymentProcessingLogsService paymentProcessingLogsService,
            IHubContext<NotificationHub, INotificationHubClient> notify,
            IEntityUserService entityUserService,
            IBaseUnitOfWork<OrderRefundDetails> orderRefundDetailsUnitOfWork,
            IEmailService emailService,
            ILinkPaymentAdp linkPaymentAdp,
            RequestStateServiceDictionary requestStateServiceDictionary,
            IBaseUnitOfWork<Links> linksUnitOfWork,
            IIdentificationUnitOfWork identificationUnitOfWork,
            UserManager<ApplicationUser> userManager,
            IEncryptionService encryptionService,
            INPIsUnitOfWork npiUnitOfWork,
            IBaseUnitOfWork<FileDetails> fileDetailsUnitOfWork,
            IAuthService authService,
            IBaseUnitOfWork<Signature> signatureBaseUnitOfWork,
            IEntityUnitOfWork entityUnitOfWork,
            IEntityUserUnitOfWorks entityUserUnitOfWork,
            ILogger<StripeTransactionsService> logger,
            IExternalProvidersUnitOfWork externalProvidersUnitOfWork,
            IEntityUserNotificationsUnitOfWork entityUserNotificationsUnitOfWork,
            INotificationAuditLogUnitOfWork notificationAuditLogUnitOfWork,
            IEntityDocumentsService entityDocumentService)

        {
            _unitOfWork = unitOfWork;
            _paymentLinksUnitOfWork = paymentLinksUnitOfWork;
            _contextAccessor = contextAccessor;
            _genericService = genericService;
            _ordersUnitOfWork = ordersUnitOfWork;
            _intentPaymentAdp = intentPaymentAdp;
            _paymentProcessingUnitOfWork = paymentProcessingUnitOfWork;
            _paymentProcessingLogsService = paymentProcessingLogsService;
            _stripeSettings = stripeSettings.Value;
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            _notify = notify;
            _entityUserService = entityUserService;
            _orderRefundDetailsUnitOfWork = orderRefundDetailsUnitOfWork;
            _emailService = emailService;
            _linkPaymentAdp = linkPaymentAdp;
            _requestStateServiceDictionary = requestStateServiceDictionary;
            _linksUnitOfWork = linksUnitOfWork;
            _identificationUnitOfWork = identificationUnitOfWork;
            _userManager = userManager;
            _encryptionService = encryptionService;
            _npiUnitOfWork = npiUnitOfWork;
            _fileDetailsUnitOfWork = fileDetailsUnitOfWork;
            _authService = authService;
            _signatureBaseUnitOfWork = signatureBaseUnitOfWork;
            _entityUnitOfWork = entityUnitOfWork;
            _entityUserUnitOfWork = entityUserUnitOfWork;
            _externalProvidersUnitOfWork = externalProvidersUnitOfWork;
            _logger = logger;
            _entityUserNotificationsUnitOfWork = entityUserNotificationsUnitOfWork;
            _notificationAuditLogUnitOfWork = notificationAuditLogUnitOfWork;
            _entityDocumentService = entityDocumentService;
        }

        #endregion

        // ------------------------------
        // Stripe Transaction Operations
        // ------------------------------

        #region Create Stripe Transaction

        /// <summary>
        /// Creates a new StripeTransactions record and a related PaymentProcessing record in DB.
        /// </summary>
        public async Task<Common.Entities.StripeTransactions> CreateStripeTransactions(
            StripeTransactionsForCreateDto StripeTransactionsForCreateDto,
            CancellationToken ct)
        {
            // 1. Create payment processing record (Unpaid)
            var paymentProcessing = new Common.Entities.PaymentProcessing
            {
                Status = PaymentProcessingStatus.Unpaid,
                OrderId = StripeTransactionsForCreateDto.OrderId,
                Type = PaymentProcessingLogTypes.Unpaid
            };

            var createdPaymentProcessing = await _paymentProcessingUnitOfWork.CreateAsync(paymentProcessing);

            // 2. Create StripeTransactions record
            var StripeTransactions = new Common.Entities.StripeTransactions()
            {
                PaymentLinkId = StripeTransactionsForCreateDto.PaymentLinkId,
                PaymentProcessingId = createdPaymentProcessing.Id
            };

            var createdStripeTransactions = await _unitOfWork.CreateAsync(StripeTransactions);

            // 3. Add PaymentProcessing log
            await CreatePaymentProcessingLog(createdPaymentProcessing.Status, createdPaymentProcessing.Id, PaymentProcessingLogTypes.Unpaid, PaymentProcessingLogNotes.Unpaid);

            paymentProcessing = null;
            createdPaymentProcessing = null;

            return createdStripeTransactions;
        }

        #endregion

        #region Update PaymentIntentId in Payment Link

        /// <summary>
        /// Updates the payment intent id in the StripeTransactions table and updates related statuses/logs.
        /// </summary>
        public async Task<Common.Entities.StripeTransactions> UpdateStripeTransactionsIdInPaymentLink(
            StripeTransactionsForUpdateDto StripeTransactionsForUpdateDto,
            CancellationToken ct)
        {
            // 1. Get payment link by id
            var paymentLink = await _paymentLinksUnitOfWork.ReadRecordByExpressionAsync(pl =>
                pl.PaymentLinkId == StripeTransactionsForUpdateDto.PaymentLinkId);

            // 2. Get StripeTransactions by PaymentLink Id
            var StripeTransactions = await _unitOfWork.ReadRecordByExpressionAsync(pi => pi.PaymentLinkId == paymentLink.Id);

            // 3. Update PaymentIntentId if needed
            StripeTransactions.PaymentIntentId = StripeTransactionsForUpdateDto.PaymentIntentId != null
                ? StripeTransactionsForUpdateDto.PaymentIntentId
                : StripeTransactions.PaymentIntentId;

            // 4. Update payment processing status/type if not Hold
            var paymentProcessing = await _paymentProcessingUnitOfWork.ReadRecordByExpressionAsync(pp => pp.Id == StripeTransactions.PaymentProcessingId);
            if (paymentProcessing.Status != PaymentProcessingStatus.Hold)
                paymentProcessing.Status = StripeTransactionsForUpdateDto.Status;
            paymentProcessing.Type = StripeTransactionsForUpdateDto.Type;

            // 5. Save updates
            var paymentProcessingUpdate = await _paymentProcessingUnitOfWork.UpdateAsync(paymentProcessing);

            // 6. Log the change
            await CreatePaymentProcessingLog(paymentProcessingUpdate.Status, paymentProcessingUpdate.Id,
                StripeTransactionsForUpdateDto.Type, StripeTransactionsForUpdateDto.Notes);

            // 7. Update StripeTransactions in DB
            var updatedStripeTransactions = await _unitOfWork.UpdateAsync(StripeTransactions);

            // 8. Run follow-up actions (notifications, order status changes, etc.)
            await RunPostUpdateStripeTransactionsActions(
                StripeTransactionsForUpdateDto, paymentProcessingUpdate, ct);

            paymentLink = null;
            StripeTransactions = null;
            paymentProcessing = null;
            paymentProcessingUpdate = null;

            return updatedStripeTransactions;
        }

        #endregion

        #region Run Post Update Actions

        /// <summary>
        /// Internal: Perform business logic after payment processing status update.
        /// Handles order status, notifications, and messaging.
        /// </summary>
        private async Task RunPostUpdateStripeTransactionsActions(
            StripeTransactionsForUpdateDto StripeTransactionsForUpdateDto,
            Common.Entities.PaymentProcessing paymentProcessingUpdate,
            CancellationToken ct)
        {
            // Retrieve order and entity info
            var orderId = paymentProcessingUpdate.OrderId;
            var order = await _ordersUnitOfWork.ReadByIdAsync(orderId);
            var serviceDetails = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                o => o.Id == orderId,
                o => new { o.Service.EntityId , o.ServiceType});
            var serviceEntityId = serviceDetails.EntityId;
            var serviceType = serviceDetails.ServiceType;

            var paymentUpdatesToProviderDto = new OrderPaymentStatusUpateToProviderDto
            {
                OrderNumber = order.OrderTrackingNumber,
                OrderStatus = OrderStatus.PendingPayment,
                PaymentProcessingStatus = PaymentProcessingStatus.Hold,
                ProviderUserId = order.AssignedProviderId,
                OrderedByUserId = order.OrderedBy,
                OrderedEntityId = order.OrderedEntityId
            };

            // Handle Hold status changes
            if (StripeTransactionsForUpdateDto.Status == PaymentProcessingStatus.Hold)
            {
                if (order.Status == OrderStatus.PendingPayment)
                {
                    order.Status = OrderStatus.PendingRenderApproval;

                    if (order.OrderType == OrderType.Internal)
                    {
                        if (order.OrderedEntityId == serviceEntityId)
                        {
                            paymentUpdatesToProviderDto.OrderStatus = OrderStatus.PendingPayment;
                        }
                        else
                        {
                            paymentUpdatesToProviderDto.OrderStatus = OrderStatus.PendingRenderApproval;
                        }
                    }
                }
                else if (order.Status == OrderStatus.PendingProviderApproval && order.OrderType == OrderType.Internal)
                {
                    paymentUpdatesToProviderDto.OrderStatus = OrderStatus.PendingProviderApproval;
                }

                if (order.OrderType == OrderType.Internal)
                    await SendPaymentStatusUpdateToProviderAsync(paymentUpdatesToProviderDto);

                await _ordersUnitOfWork.UpdateAsync(order);
            }

            // Notification logic based on order/entity status
            if (order.Status == OrderStatus.PendingRenderApproval &&
                order.OrderedEntityId == serviceEntityId)
            {
                // Build & send async PUT request to update order status
                var url = $"{Routes.GetHostUrl()}Orders/UpdateOrder/{order.Id}";
                var formData = new MultipartFormDataContent
                {
                    { new StringContent(OrderStatus.Ordered.ToString()), nameof(OrdersForUpdateDto.Status) }
                };

                var user = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                    o => o.Id == orderId,
                    o => o.Service.Entity.EntityUsers.Where(eu => eu.IsOwner)
                    .Select(eu => eu.ApplicationUser).FirstOrDefault());

                var token = await _authService.GenerateJwtToken(
                    _authService.CreateTokenClaims, user, serviceEntityId,
                    false, true, null, false);

                _ = Task.Factory.StartNew(async () =>
                {
                    using (var httpClient = new HttpClient())
                    {
                        try
                        {
                            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);
                            await httpClient.PutAsync(url, formData, CancellationToken.None);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error in background task: {ex.Message}");
                            _logger.LogError($"Error in background task: {ex.Message}");
                        }
                    }
                }, TaskCreationOptions.LongRunning);

                return;
            }

            // Send notifications if order status and entity are different
            if (StripeTransactionsForUpdateDto.Status == PaymentProcessingStatus.Hold &&
                order.Status == OrderStatus.PendingRenderApproval &&
                order.OrderedEntityId != serviceEntityId)
            {
                var holdedOrdersCount = await _ordersUnitOfWork.GetHoldedOrdersCountByEntityId(serviceEntityId);
                var notification = new Notification
                {
                    NotifyTo = serviceEntityId.ToString(),
                    View = Constants.Rendering,
                    Count = holdedOrdersCount
                };

                var entityUsersConnectionsIds = await _entityUserService.GetEntityUsersConnectionIds(serviceEntityId);
                foreach (var connectionId in entityUsersConnectionsIds)
                    await _notify.Clients.Client(connectionId).NotifyOrderTracking(notification);

                var legalInfo = await _genericService.GetGlobalInfo();

                var orderedEntityName = await _entityUnitOfWork.GetSelectedColumnsByCondition(
                    e => e.Id == order.OrderedEntityId,
                    e => e.Name);

                var formattedEmailMessage = string.Format(ResponseMessages.RenderHasNewOrderRequestEmail,
                    order.OrderTrackingNumber, orderedEntityName, legalInfo.TechnicalSupportPhoneNumber, legalInfo.SupportEmail, legalInfo.MedExchangeCorporateAddress.ToString());

                await _entityUserService.SendEmailToPracticeStaff(serviceEntityId, ResponseMessages.RenderHasNewOrderRequest, formattedEmailMessage, nameof(ResponseMessages.RenderHasNewOrderRequestEmail), orderId, NotificationReason.InboundOrders, NotificationToRenderingOrOrderingEntityUsers.ToRendering);

                var serviceEntityName = await _entityUnitOfWork.GetSelectedColumnsByCondition(
                        e => e.Id == serviceEntityId,
                        e => e.Name);

                var formattedNewOrderSMS = string.Format(ResponseMessages.RenderingProviderNewOrderSms,
                            order.OrderTrackingNumber,
                            serviceEntityName);
                await _entityUserService.SendSMSNotificationToPracticeStaff(serviceEntityId, orderId, NotificationReason.InboundOrders, formattedNewOrderSMS, NotificationToRenderingOrOrderingEntityUsers.ToRendering);
            } 

            if (StripeTransactionsForUpdateDto.Status == PaymentProcessingStatus.Expired)
            {
                paymentUpdatesToProviderDto.PaymentProcessingStatus = PaymentProcessingStatus.Expired;
                paymentUpdatesToProviderDto.OrderStatus = OrderStatus.PendingPayment;
                
                if (order.OrderType == OrderType.Internal)
                    await SendPaymentStatusUpdateToProviderAsync(paymentUpdatesToProviderDto);
            }
        }

        #endregion

        /// <summary>
        /// Handles incoming Stripe webhook events, updates order/payment status, sends notifications, and logs events.
        /// All event types are handled within this method based on Stripe event type.
        /// </summary>
        public async Task<Response> HandleStripeTransactionsSucceededEvent(CancellationToken ct)
        {
            try
            {
                // Read the Stripe webhook request body
                using var reader = new StreamReader(_contextAccessor.HttpContext.Request.Body);
                var json = await reader.ReadToEndAsync();

                // Parse Stripe event using secret webhook key (for validation)
                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    _contextAccessor.HttpContext.Request.Headers["Stripe-Signature"],
                    _stripeSettings.WebHookKey,
                    throwOnApiVersionMismatch: false
                );

                // ----------------------------------------------
                // Handle async payment failure (checkout.session.async_payment_failed)
                // ----------------------------------------------
                if (stripeEvent.Type == "checkout.session.async_payment_failed")
                {
                    var checkoutSession = stripeEvent.Data.Object as Stripe.Checkout.Session;
                    var checkoutSessionId = checkoutSession.Id;

                    // Get link id from session id in payment link table
                    var paymentLinkId = await _paymentLinksUnitOfWork.GetSelectedColumnsByCondition(
                        pl => pl.PaymentLinkId == checkoutSessionId, pl => pl.Id
                    );

                    // Get payment processing id from link id in stripe transactions table
                    var paymentProcessing = await _unitOfWork.GetSelectedColumnsByCondition(
                        st => st.PaymentLinkId == paymentLinkId, st => st.PaymentProcessing
                    );

                    // Log the payment failure
                    var paymentFailedMessage = "Delayed payment method failed";
                    await CreatePaymentProcessingLog(PaymentProcessingStatus.Failed, paymentProcessing.Id, PaymentProcessingLogTypes.Failed, paymentFailedMessage);

                    // Cleanup
                    paymentProcessing = null;
                    checkoutSession = null;
                }

                // ----------------------------------------------
                // Handle payment_intent.payment_failed
                // ----------------------------------------------
                if (stripeEvent.Type == "payment_intent.payment_failed")
                {
                    var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
                    var paymentIntentId = paymentIntent.Id;

                    var paymentLinkAdb = new GetPaymentLink()
                    {
                        PaymentIntentId = paymentIntentId
                    };

                    var paymentFailedMessage = paymentIntent.LastPaymentError.Message;
                    // Retrieve session and payment link information
                    var session = await _linkPaymentAdp.GetPaymentLinkAdapter<PaymentLinkData>(paymentLinkAdb, ct);
                    var sessionId = session.Id;

                    var paymentLinkId = await _paymentLinksUnitOfWork.GetSelectedColumnsByCondition(
                        pl => pl.PaymentLinkId == sessionId, pl => pl.Id
                    );

                    var paymentProcessing = await _unitOfWork.GetSelectedColumnsByCondition(
                        st => st.PaymentLinkId == paymentLinkId, st => st.PaymentProcessing
                    );

                    // Update transaction record if exists
                    var stripeTransaction = await _unitOfWork.ReadRecordByExpressionAsync(
                        st => st.PaymentLinkId == paymentLinkId
                    );
                    if (stripeTransaction is not null)
                    {
                        stripeTransaction.PaymentIntentId = paymentIntentId;
                        await _unitOfWork.UpdateAsync(stripeTransaction);
                    }

                    // Log payment failure
                    await CreatePaymentProcessingLog(PaymentProcessingStatus.Failed, paymentProcessing.Id, PaymentProcessingLogTypes.Failed, paymentFailedMessage);

                    // Cleanup
                    paymentLinkAdb = null;
                    session = null;
                    paymentProcessing = null;
                    stripeTransaction = null;
                }

                // ----------------------------------------------
                // Handle charge.failed
                // ----------------------------------------------
                if (stripeEvent.Type == "charge.failed")
                {
                    var charge = stripeEvent.Data.Object as Charge;
                    var paymentIntentId = charge.PaymentIntentId;
                    var paymentLinkAdb = new GetPaymentLink()
                    {
                        PaymentIntentId = paymentIntentId
                    };

                    var order = await _unitOfWork.GetSelectedColumnsByCondition(
                        st => st.PaymentIntentId == paymentIntentId, st => st.PaymentProcessing.Order
                    );
                    var paymentUpdatesToProviderDto = new OrderPaymentStatusUpateToProviderDto
                    {
                        OrderNumber = order.OrderTrackingNumber,
                        OrderStatus = OrderStatus.Cancelled,
                        PaymentProcessingStatus = PaymentProcessingStatus.Failed,
                        ProviderUserId = order.AssignedProviderId,
                        OrderedByUserId = order.OrderedBy,
                        OrderedEntityId = order.OrderedEntityId
                    };
                    await SendPaymentStatusUpdateToProviderAsync(paymentUpdatesToProviderDto);

                    var session = await _linkPaymentAdp.GetPaymentLinkAdapter<PaymentLinkData>(paymentLinkAdb, ct);
                    var paymentFailedMessage = charge.FailureMessage;
                    var sessionId = session.Id;

                    var paymentLinkId = await _paymentLinksUnitOfWork.GetSelectedColumnsByCondition(
                        pl => pl.PaymentLinkId == sessionId, pl => pl.Id
                    );
                    var paymentProcessing = await _unitOfWork.GetSelectedColumnsByCondition(
                        st => st.PaymentLinkId == paymentLinkId, st => st.PaymentProcessing
                    );

                    // Log failure
                    await CreatePaymentProcessingLog(PaymentProcessingStatus.Failed, paymentProcessing.Id, PaymentProcessingLogTypes.Failed, paymentFailedMessage);

                    // Cleanup
                    charge = null;
                    paymentLinkAdb = null;
                    session = null;
                    paymentProcessing = null;
                }
                // ----------------------------------------------
                // Handle charge.expired
                // ----------------------------------------------
                else if (stripeEvent.Type == "charge.expired")
                {
                    var charge = stripeEvent.Data.Object as Charge;
                    var paymentIntentId = charge.PaymentIntentId;

                    // Change the order status to expired
                    var order = await _unitOfWork.GetSelectedColumnsByCondition(
                        st => st.PaymentIntentId == paymentIntentId, st => st.PaymentProcessing.Order
                    );

                    var serviceEntityId = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                        o => o.Id == order.Id, o => o.Service.EntityId
                    );

                    // Get application user id for cancellation
                    var applicationUserId = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(
                        e => e.EntityId == serviceEntityId && e.IsOwner == true, o => o.ApplicationUserId
                    );

                    var paymentUpdatesToProviderDto = new OrderPaymentStatusUpateToProviderDto
                    {
                        OrderNumber = order.OrderTrackingNumber,
                        OrderStatus = OrderStatus.PendingRenderApproval,
                        PaymentProcessingStatus = PaymentProcessingStatus.Expired,
                        ProviderUserId = order.AssignedProviderId,
                        OrderedByUserId = order.OrderedBy,
                        OrderedEntityId = order.OrderedEntityId
                    };

                    if (order.Status == OrderStatus.PendingRenderApproval)
                    {
                        paymentUpdatesToProviderDto.OrderStatus = OrderStatus.PendingRenderApproval;
                    } 
                    else if (order.Status == OrderStatus.PendingProviderApproval)
                    {
                        paymentUpdatesToProviderDto.OrderStatus = OrderStatus.PendingProviderApproval;
                    }

                    await SendPaymentStatusUpdateToProviderAsync(paymentUpdatesToProviderDto);
                    
                    // Update order status to CancelledHoldByRenderProvider
                    order.Status = OrderStatus.CancelledHoldByRenderProvider;
                    order.CancelledBy = applicationUserId;
                    var updatedOrder = await _ordersUnitOfWork.UpdateAsync(order);

                    // Update payment intent status to expired
                    var paymentProcessing = await _unitOfWork.GetSelectedColumnsByCondition(
                        st => st.PaymentIntentId == paymentIntentId, st => st.PaymentProcessing
                    );
                    paymentProcessing.Status = PaymentProcessingStatus.Expired;
                    paymentProcessing.Type = PaymentProcessingLogTypes.Expired;
                    var updatedPaymentProcessing = await _paymentProcessingUnitOfWork.UpdateAsync(paymentProcessing);
                    await CreatePaymentProcessingLog(updatedPaymentProcessing.Status, updatedPaymentProcessing.Id, PaymentProcessingLogTypes.Expired, PaymentProcessingLogNotes.Expired);

                    // Add log record
                    var paymentProcessingLog = new PaymentProcessingLogsForCreateDto
                    {
                        PaymentProcessingId = updatedPaymentProcessing.Id,
                        Status = updatedPaymentProcessing.Status,
                        Type = PaymentProcessingLogTypes.Expired,
                        Notes = PaymentProcessingLogNotes.Expired
                    };
                    await _paymentProcessingLogsService.InsertPaymentProcessingLogs(paymentProcessingLog);

                    // Cleanup
                    charge = null;
                    order = null;
                    updatedOrder = null;
                    paymentProcessing = null;
                    updatedPaymentProcessing = null;
                    paymentProcessingLog = null;
                }
                // ----------------------------------------------
                // Handle charge.succeeded
                // ----------------------------------------------
                else if (stripeEvent.Type == "charge.succeeded")
                {
                    var charge = stripeEvent.Data.Object as Charge;
                    var paymentIntentId = charge.PaymentIntentId;
                    var receiptUrl = charge.ReceiptUrl;
                    var userEmail = charge.BillingDetails.Email;
                    var userName = charge.BillingDetails.Name;
                    var orderDetails = new { Name = "", OrderTrackingNumber = 0L, Id = Guid.Empty };
                    var linkId = new Guid();

                    // Gather legal/branding info
                    var legalInfo = await _genericService.GetGlobalInfo();
                    var technicalSupportPhone = legalInfo.TechnicalSupportPhoneNumber;
                    var supportEmail = legalInfo.SupportEmail;
                    string MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

                    // Get session and order details
                    var session = await _linkPaymentAdp.GetPaymentLinkAdapter<PaymentLinkData>(
                        new GetPaymentLink { PaymentIntentId = paymentIntentId }, ct
                    );
                    var sessionId = session.Id;

                    var linkKey = await _paymentLinksUnitOfWork.GetSelectedColumnsByCondition(
                        pl => pl.PaymentLinkId == sessionId, pl => pl.PaymentLinkKey
                    );

                    orderDetails = await _unitOfWork.GetSelectedColumnsByCondition(
                        st => st.PaymentLink.PaymentLinkId == sessionId,
                        st => new
                        {
                            st.PaymentProcessing.Order.Service.Name,
                            st.PaymentProcessing.Order.OrderTrackingNumber,
                            st.PaymentProcessing.Order.Id
                        }
                    );

                    linkId = await _linksUnitOfWork.GetSelectedColumnsByCondition(
                        l => l.TokenOrLink == linkKey && l.LinkType == LinkType.Payment, l => l.Id
                    );

                    orderDetails = new
                    {
                        Name = orderDetails.Name,
                        OrderTrackingNumber = orderDetails.OrderTrackingNumber,
                        Id = orderDetails.Id
                    };

                    // Use email name if name not present
                    if (userName == null)
                        userName = userEmail.Substring(0, userEmail.IndexOf('@'));

                    // Format and send email receipt
                    var formattedEmailBody = string.Format(
                        ResponseMessages.OrderReceiptEmail,
                        userName,
                        orderDetails.OrderTrackingNumber,
                        orderDetails.Name,
                        receiptUrl,
                        technicalSupportPhone,
                        supportEmail,
                        MedExchangeCorporateAddress
                    );
                    var message = new EmailSender(
                        new string[] { userEmail! },
                        ResponseMessages.OrderReceipt,
                        formattedEmailBody,
                        nameof(ResponseMessages.OrderReceiptEmail)
                    );
                    var emailResult = await _emailService.SendEmail(message, ToType.Patient);

                    // Set Stripe transaction state for front-end polling (payment receipt info)
                    var requestKey = linkId.ToString();
                    var data = new StripeTransactionDataDto()
                    {
                        ReceiptUrl = charge.ReceiptUrl,
                        AmountPaid = charge.Amount,
                        Date = charge.Created,
                        Brand = charge.PaymentMethodDetails.Card != null ? charge.PaymentMethodDetails.Card.Brand : charge.PaymentMethodDetails.Type,
                        CardLast4 = charge.PaymentMethodDetails.Card?.Last4,
                        ServiceName = orderDetails.Name,
                        OrderTrackingNumber = orderDetails.OrderTrackingNumber,
                        ExpiresAt = DateTime.UtcNow.AddHours(1)
                    };
                    _requestStateServiceDictionary.SetState(requestKey, data);

                    // Cleanup
                    charge = null;
                    orderDetails = null;
                    data = null;
                }
                // ----------------------------------------------
                // Handle checkout.session.completed
                // ----------------------------------------------
                else if (stripeEvent.Type == "checkout.session.completed")
                {
                    var session = stripeEvent.Data.Object as Stripe.Checkout.Session;
                    var StripeTransactionsId = session.PaymentIntentId;
                    var paymentSesssionId = session.Id;

                    // Create DTO for updating transaction record to "Hold"
                    var StripeTransactionsObject = new StripeTransactionsForUpdateDto
                    {
                        PaymentIntentId = StripeTransactionsId,
                        PaymentLinkId = paymentSesssionId,
                        Status = PaymentProcessingStatus.Hold,
                        Type = PaymentProcessingLogTypes.Hold,
                        Notes = PaymentProcessingLogNotes.Hold
                    };

                    // Update the transaction/payment status
                    await UpdateStripeTransactionsIdInPaymentLink(StripeTransactionsObject, ct);

                    // Cleanup
                    session = null;
                    StripeTransactionsObject = null;
                }
                // ----------------------------------------------
                // Handle checkout.session.expired
                // ----------------------------------------------
                else if (stripeEvent.Type == "checkout.session.expired")
                {
                    var session = stripeEvent.Data.Object as Stripe.Checkout.Session;
                    var paymentSesssionId = session.Id;

                    // Create DTO for updating transaction record to "Expired"
                    var StripeTransactionsObject = new StripeTransactionsForUpdateDto
                    {
                        PaymentLinkId = paymentSesssionId,
                        Status = PaymentProcessingStatus.Expired,
                        Type = PaymentProcessingLogTypes.Expired,
                        Notes = PaymentProcessingLogNotes.Expired
                    };

                    // Update the transaction/payment status
                    await UpdateStripeTransactionsIdInPaymentLink(StripeTransactionsObject, ct);

                    // Cleanup
                    session = null;
                    StripeTransactionsObject = null;
                }
                // ----------------------------------------------
                // Handle charge.refund.updated
                // ----------------------------------------------
                else if (stripeEvent.Type == "charge.refund.updated")
                {
                    // Parse event data as JObject for extracting refund details
                    var jsonData = JsonConvert.DeserializeObject<JObject>(json);
                    var status = jsonData?["data"]?["object"]?["status"].ToString();
                    var reference = string.Empty;

                    if (status == "succeeded")
                    {
                        reference = jsonData?["data"]?["object"]?["destination_details"]?["card"]?["reference"]?.ToString();
                        var referenceType = jsonData?["data"]?["object"]?["destination_details"]?["card"]?["reference_type"]?.ToString();
                        var paymentIntentId = jsonData?["data"]?["object"]?["payment_intent"].ToString();

                        // Get order related to the refund
                        var order = await _unitOfWork.GetSelectedColumnsByCondition(
                            st => st.PaymentIntentId == paymentIntentId, st => st.PaymentProcessing.Order
                        );

                        // Add refund details to DB
                        var orderRefundDetails = new OrderRefundDetails
                        {
                            OrderId = order.Id,
                            Reference = reference,
                            ReferenceType = referenceType,
                        };
                        await _orderRefundDetailsUnitOfWork.CreateAsync(orderRefundDetails);

                        // Update payment processing status if applicable
                        if (order.Status >= OrderStatus.Ordered)
                        {
                            var paymentUpdatesToProviderDto = new OrderPaymentStatusUpateToProviderDto
                            {
                                OrderNumber = order.OrderTrackingNumber,
                                OrderStatus = order.Status,
                                PaymentProcessingStatus = PaymentProcessingStatus.Refunded,
                                ProviderUserId = order.AssignedProviderId,
                                OrderedByUserId = order.OrderedBy,
                                OrderedEntityId = order.OrderedEntityId
                            };

                            var paymentProcessing = await _unitOfWork.GetSelectedColumnsByCondition(
                                st => st.PaymentIntentId == paymentIntentId && st.PaymentProcessing.Status == PaymentProcessingStatus.PendingRefund,
                                st => st.PaymentProcessing
                            );
                            paymentProcessing.Status = PaymentProcessingStatus.Refunded;
                            paymentProcessing.Type = PaymentProcessingLogTypes.Refunded;
                            var updatedPaymentProcessing = await _paymentProcessingUnitOfWork.UpdateAsync(paymentProcessing);
                            await CreatePaymentProcessingLog(updatedPaymentProcessing.Status, updatedPaymentProcessing.Id, PaymentProcessingLogTypes.Refunded, PaymentProcessingLogNotes.Refunded);

                            await SendPaymentStatusUpdateToProviderAsync(paymentUpdatesToProviderDto);

                            // Cleanup
                            paymentProcessing = null;
                            updatedPaymentProcessing = null;
                        }

                        // Cleanup
                        order = null;
                        orderRefundDetails = null;
                    }

                    jsonData = null;
                    reference = null;
                }
                // ----------------------------------------------
                // Handle payment_intent.canceled
                // ----------------------------------------------
                else if (stripeEvent.Type == "payment_intent.canceled")
                {
                    var cancelObject = stripeEvent.Data.Object as PaymentIntent;
                    var status = cancelObject.Status;

                    if (status == "canceled")
                    {
                        var paymentIntentId = cancelObject.Id;
                        var paymentProcessing = await _unitOfWork.GetSelectedColumnsByCondition(
                            st => st.PaymentIntentId == paymentIntentId &&
                            (st.PaymentProcessing.Status == PaymentProcessingStatus.PendingCancellation ||
                             (st.PaymentProcessing.Status == PaymentProcessingStatus.Expired)),
                            st => st.PaymentProcessing
                        );

                        paymentProcessing.Status = PaymentProcessingStatus.Cancelled;
                        paymentProcessing.Type = PaymentProcessingLogTypes.Cancelled;
                        var updatedPaymentProcessing = await _paymentProcessingUnitOfWork.UpdateAsync(paymentProcessing);
                        await CreatePaymentProcessingLog(updatedPaymentProcessing.Status, updatedPaymentProcessing.Id, PaymentProcessingLogTypes.Cancelled, PaymentProcessingLogNotes.Cancelled);

                        // Cleanup
                        paymentProcessing = null;
                        updatedPaymentProcessing = null;
                    }

                    cancelObject = null;
                }

                // ----------------------------------------------
                // On success: respond with generic success message
                // ----------------------------------------------
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.OperationSucceeded);
            }
            catch (Exception ex)
            {
                // Log error and return error response
                _logger.LogError(ex, "Error processing Stripe webhook event");
                return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
            }
        }

        /// <summary>
        /// Sends payment status update notifications to the provider and ordered-by user, if enabled.
        /// </summary>
        private async Task SendPaymentStatusUpdateToProviderAsync(OrderPaymentStatusUpateToProviderDto dto)
        {
            // Helper function to fetch user, entityUserId, email enabled, and name
            async Task<(string Name, string Email, bool EmailConfirmed, bool IsNotificationEnabled)> GetUserInfoAsync(string userId)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) return (null, null, false, false);

                var name = new NamingFormatter
                {
                    FirstName = user.FirstName ?? "",
                    LastName = user.LastName ?? "",
                    NamingFormatterType = "FL"
                }.ToString();

                var entityUserId = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(
                    eu => eu.EntityId == dto.OrderedEntityId && eu.ApplicationUserId == userId,
                    eu => eu.Id);

                var notificationEnabled = await _entityUserNotificationsUnitOfWork
                    .IsEmailEnabled(entityUserId, NotificationReason.OrderPaymentStatusUpdated);

                return (name, user.Email, user.EmailConfirmed, notificationEnabled);
            }

            // Selects the correct template based on status (suggests switch or mapping for scalability)
            string SelectTemplate(OrderStatus orderStatus, PaymentProcessingStatus paymentStatus)
            {
                if (paymentStatus == PaymentProcessingStatus.Refunded)
                    return ResponseMessages.OrderPaymentStatusChanged_refunded;

                if (paymentStatus == PaymentProcessingStatus.Failed)
                    return ResponseMessages.OrderPaymentStatusChanged_failed;

                return (orderStatus, paymentStatus) switch
                {
                    (OrderStatus.PendingPayment, PaymentProcessingStatus.Hold) => ResponseMessages.OrderPaymentStatusChanged_completed,
                    (OrderStatus.PendingPayment, PaymentProcessingStatus.Expired) => ResponseMessages.OrderPaymentStatusChanged_expired_pendingPayment,
                    (OrderStatus.PendingProviderApproval, PaymentProcessingStatus.Hold) => ResponseMessages.OrderPaymentStatusChanged_completed_pendingOrdering,
                    (OrderStatus.PendingProviderApproval, PaymentProcessingStatus.Expired) => ResponseMessages.OrderPaymentStatusChanged_expired_pendingOrdering,
                    (OrderStatus.PendingRenderApproval, PaymentProcessingStatus.Hold) => ResponseMessages.OrderPaymentStatusChanged_completed_pendingRendering,
                    (OrderStatus.PendingRenderApproval, PaymentProcessingStatus.Expired) => ResponseMessages.OrderPaymentStatusChanged_expired_pendingRendering,
                    _ => string.Empty
                };
            }

            // Get provider info
            var (providerName, providerEmail, providerConfirmed, providerNotificationEnabled) = await GetUserInfoAsync(dto.ProviderUserId);

            // Get legal info
            var legalInfo = await _genericService.GetGlobalInfo();
            string MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

            // Select the right template/body
            string bodyTemplate = SelectTemplate(dto.OrderStatus, dto.PaymentProcessingStatus);
            string subject = ResponseMessages.OrderPaymentStatusChanged;

            // Send to provider
            if (!string.IsNullOrEmpty(bodyTemplate) && providerConfirmed && !string.IsNullOrWhiteSpace(providerEmail) && providerNotificationEnabled)
            {
                var providerEmailBody = string.Format(bodyTemplate, providerName, dto.OrderNumber, MedExchangeCorporateAddress);

                var message = new EmailSender(
                    new[] { providerEmail },
                    subject,
                    providerEmailBody,
                    nameof(ResponseMessages.OrderPaymentStatusChanged)
                );
                var emailResult = await _emailService.SendEmail(message, ToType.Provider);

            }

            // Send to ordered by user, if different
            if (!string.IsNullOrEmpty(dto.OrderedByUserId) && dto.ProviderUserId != dto.OrderedByUserId)
            {
                var (orderedByName, orderedByEmail, orderedByConfirmed, orderedByNotificationEnabled) = await GetUserInfoAsync(dto.OrderedByUserId);

                if (!string.IsNullOrEmpty(bodyTemplate) && orderedByConfirmed && !string.IsNullOrWhiteSpace(orderedByEmail) && orderedByNotificationEnabled)
                {
                    var staffEmailBody = string.Format(bodyTemplate, orderedByName, dto.OrderNumber, MedExchangeCorporateAddress);

                    var message = new EmailSender(
                        new[] { orderedByEmail },
                        subject,
                        staffEmailBody,
                        nameof(ResponseMessages.OrderPaymentStatusChanged)
                    );
                    var emailResult = await _emailService.SendEmail(message, ToType.OrderingPracticeStaff);
                }
            }
        }

        // ------------------------------
        // Payment Actions (Capture, Cancel, Refund)
        // ------------------------------

        #region Capture Payment

        /// <summary>
        /// Captures a Stripe payment intent and updates internal payment status.
        /// </summary>
        public async Task<OneOf<PaymentProcessingForReadDto, Response>> CaptureStripeTransactions(
            StripeTransactionsForUpdateLinkStatusDto intentForUpdateLinkStatusDto,
            CancellationToken ct)
        {
            // Retrieve payment by orderId & status
            var result =
                await GetStripeTransactionsByOrderId(intentForUpdateLinkStatusDto.OrderId, PaymentProcessingStatus.Hold);
            if (!result.IsT0) return result.AsT1;
            var stripePayment = result.AsT0;

            // Build update request, call Stripe capture, update statuses/logs
            var pay = new UpdatePaymentStatus
            {
                IntentId = stripePayment.IntnetId,
            };
            var stripeResponse = await _intentPaymentAdp.CapturePayment<StripeTransactionsForCaptureDto>(pay, ct);
            if (stripeResponse.Status != "succeeded")
                return await _genericService.CreateResponse(stripeResponse.Status, ResponseMessages.PaymentCaptureError);

            // Update status
            stripePayment.PaymentProcessing.Status = PaymentProcessingStatus.Captured;
            stripePayment.PaymentProcessing.Type = PaymentProcessingLogTypes.Capture;
            var updatedPaymentProcessing = await _paymentProcessingUnitOfWork.UpdateAsync(stripePayment.PaymentProcessing);
            await CreatePaymentProcessingLog(updatedPaymentProcessing.Status, updatedPaymentProcessing.Id, PaymentProcessingLogTypes.Capture, PaymentProcessingLogNotes.Captured);

            stripePayment = null;
            pay = null;
            stripeResponse = null;

            return updatedPaymentProcessing.Adapt<PaymentProcessingForReadDto>();
        }

        #endregion

        #region Cancel Payment

        /// <summary>
        /// Cancels a Stripe payment intent and updates internal payment status.
        /// </summary>
        public async Task<OneOf<PaymentProcessingForReadDto, Response>> CancelStripeTransactions(
            StripeTransactionsForUpdateLinkStatusDto intentForUpdateLinkStatusDto,
            CancellationToken ct)
        {
            var result =
                await GetStripeTransactionsByOrderId(intentForUpdateLinkStatusDto.OrderId, PaymentProcessingStatus.Hold);
            if (!result.IsT0) return result.AsT1;
            var stripePayment = result.AsT0;

            var pay = new UpdatePaymentStatus
            {
                IntentId = stripePayment.IntnetId,
            };
            var stripeResponse = await _intentPaymentAdp.CancelPayment<StripeTransactionsForCancelDto>(pay, ct);

            if (stripeResponse.Status != "canceled")
                return await _genericService.CreateResponse(stripeResponse.Status, ResponseMessages.PaymentCancelError);

            // Update status
            stripePayment.PaymentProcessing.Status = PaymentProcessingStatus.PendingCancellation;
            stripePayment.PaymentProcessing.Type = PaymentProcessingLogTypes.PendingCancellation;
            var updatedPaymentProcessing = await _paymentProcessingUnitOfWork.UpdateAsync(stripePayment.PaymentProcessing);
            await CreatePaymentProcessingLog(updatedPaymentProcessing.Status, updatedPaymentProcessing.Id, PaymentProcessingLogTypes.PendingCancellation, PaymentProcessingLogNotes.PendingCancellation);

            stripePayment = null;
            pay = null;
            stripeResponse = null;

            return updatedPaymentProcessing.Adapt<PaymentProcessingForReadDto>();
        }

        #endregion

        #region Refund Payment

        /// <summary>
        /// Refunds a Stripe payment intent and updates internal payment status.
        /// </summary>
        public async Task<OneOf<PaymentProcessingForReadDto, Response>> RefundStripeTransactions(
            StripeTransactionsForUpdateLinkStatusDto intentForUpdateLinkStatusDto,
            decimal? RefundAmount,
            CancellationToken ct)
        {
            var result =
                await GetStripeTransactionsByOrderId(intentForUpdateLinkStatusDto.OrderId, PaymentProcessingStatus.Captured);
            if (!result.IsT0) return result.AsT1;
            var stripePayment = result.AsT0;

            var pay = intentForUpdateLinkStatusDto.RefundPartial == true ? new UpdatePaymentStatus
            {
                IntentId = stripePayment.IntnetId,
                Amount = (long)(RefundAmount * 100)
            } : new UpdatePaymentStatus
            {
                IntentId = stripePayment.IntnetId
            };

            var stripeResponse = await _intentPaymentAdp.RefundPayment<StripeTransactionsForRefundDto>(pay, ct);
            if (stripeResponse.Status != "succeeded")
                return await _genericService.CreateResponse(stripeResponse.Status, ResponseMessages.PaymentRefundError);

            // Update status
            stripePayment.PaymentProcessing.Status = PaymentProcessingStatus.PendingRefund;
            stripePayment.PaymentProcessing.Type = PaymentProcessingLogTypes.PendingRefund;
            var updatedPaymentProcessing = await _paymentProcessingUnitOfWork.UpdateAsync(stripePayment.PaymentProcessing);
            await CreatePaymentProcessingLog(updatedPaymentProcessing.Status, updatedPaymentProcessing.Id, PaymentProcessingLogTypes.PendingRefund, PaymentProcessingLogNotes.PendingRefund);

            stripePayment = null;
            pay = null;
            stripeResponse = null;

            return updatedPaymentProcessing.Adapt<PaymentProcessingForReadDto>();
        }

        #endregion

        // ------------------------------
        // Payment & Transaction Utilities
        // ------------------------------

        #region Get Stripe Transaction by Order Id

        /// <summary>
        /// Retrieves payment link & intent by OrderId and status.
        /// </summary>
        public async Task<OneOf<PaymentProcessingForRetriveDto, Response>> GetStripeTransactionsByOrderId(Guid orderId, PaymentProcessingStatus intentStatus)
        {
            var ordeRecordExist = await _genericService.CheckRecordExist(_ordersUnitOfWork, e => e.Id == orderId, ResponseMessages.Order, false);
            if (ordeRecordExist is not null) return ordeRecordExist;

            var result = await _genericService.GetRecordExist(_paymentProcessingUnitOfWork, e => e.OrderId == orderId && e.Status == intentStatus);
            if (result.IsT1) return result.AsT1;

            var paymentProcessingExist = result.AsT0;

            var stripeTransactionsRecordExsist = await _genericService.CheckRecordExist(_unitOfWork, e => e.PaymentProcessingId == paymentProcessingExist.Id, ResponseMessages.StripeTransaction, false);
            if (stripeTransactionsRecordExsist is not null) return stripeTransactionsRecordExsist;

            var stripeTransaction = await _unitOfWork.ReadRecordByExpressionAsync(pi => pi.PaymentProcessingId == paymentProcessingExist.Id);
            return new PaymentProcessingForRetriveDto
            {
                PaymentProcessing = paymentProcessingExist,
                IntnetId = stripeTransaction.PaymentIntentId,
                PaymentLinkId = stripeTransaction.PaymentLinkId
            };
        }

        #endregion

        #region Create PaymentProcessingLog

        /// <summary>
        /// Utility: Create a payment processing log entry.
        /// </summary>
        public async Task<PaymentProcessingLogsForReadDto> CreatePaymentProcessingLog(PaymentProcessingStatus paymentProcessingStatus, Guid paymentProcessingId, string type, string notes)
        {
            var paymentProcessingLog = new PaymentProcessingLogsForCreateDto
            {
                PaymentProcessingId = paymentProcessingId,
                Status = paymentProcessingStatus,
                Type = type,
                Notes = notes
            };

            return await _paymentProcessingLogsService.InsertPaymentProcessingLogs(paymentProcessingLog);
        }

        #endregion

        // ------------------------------
        // Signature & PDF Utilities
        // ------------------------------

        #region Add PDF Signature

        /// <summary>
        /// Adds an electronic signature to the order PDF and stores it.
        /// </summary>
        private async Task<Response> AddSignature(AddSignatureToPdfDto addSignatureToPdfDto, Guid orderId)
        {
            var signatureBaseRecordExist = await _signatureBaseUnitOfWork.ReadRecordByExpressionAsync(s => s.OrderId == orderId);
            if (signatureBaseRecordExist is not null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SignatureExist);

            await _semaphore.WaitAsync();
            try
            {
                // Prepare paths
                var baseDir = Directory.GetCurrentDirectory();
                string tempOutputPath = Path.Combine(baseDir, $"Resources/temp_{addSignatureToPdfDto.OrderPdf}");
                string inputPath = Path.Combine(baseDir, $"Resources/{addSignatureToPdfDto.OrderPdf}");
                string fontPath = Path.Combine(baseDir, "wwwroot/AlexBrush-Regular.ttf");

                // Load fonts
                PdfFont customFont = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);
                PdfFont helveticaFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                // Load order metadata
                var orderData = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => new
                {
                    o.OrderType,
                    o.ExistingOrderDate,
                    o.ExistingOrderReferenceIdentifier,
                    o.OrderProviderTimeZone
                });

                // Open and prepare the PDF document
                using (PdfReader pdfReader = new PdfReader(inputPath))
                using (PdfWriter pdfWriter = new PdfWriter(tempOutputPath))
                using (PdfDocument pdfDoc = new PdfDocument(pdfReader, pdfWriter))
                {
                    Document document = new Document(pdfDoc);
                    int numberOfPages = pdfDoc.GetNumberOfPages();
                    PdfPage lastPage = pdfDoc.GetPage(numberOfPages);
                    Rectangle pageSize = lastPage.GetPageSize();
                    float pageWidth = pageSize.GetWidth();
                    Color color = new DeviceRgb(102, 102, 102);

                    float baseY = 215;
                    float lineSpacing = 20;
                    float signatureMarginTop = 20;

                    // Signature section based on order type
                    if (orderData.OrderType == OrderType.External)
                    {
                        Paragraph orderOnFileMedicalDetails = new Paragraph("INTERNAL PRACTICE ORDER ON FILE IN MEDICAL RECORD\n")
                            .SetFont(helveticaFont).SetFontSize(12).SetFontColor(color).SetTextAlignment(TextAlignment.CENTER);

                        if (!orderData.ExistingOrderReferenceIdentifier.IsNullOrEmpty())
                        {
                            orderOnFileMedicalDetails.Add(new Text($"Internal Order Reference Number: {addSignatureToPdfDto.ExistingOrderReferenceIdentifier}\n")
                                .SetFont(helveticaFont).SetFontSize(10));
                        }

                        orderOnFileMedicalDetails
                            .Add(new Text($"Internal Order Date: {orderData.ExistingOrderDate:MM/dd/yyyy}\n").SetFont(helveticaFont).SetFontSize(10))
                            .Add(new Text($"Internal Ordering Provider: {addSignatureToPdfDto.PrintedName}\t (NPI: {addSignatureToPdfDto.Npi})")
                                .SetFont(helveticaFont).SetFontSize(10));

                        document.ShowTextAligned(orderOnFileMedicalDetails, pageWidth / 2, baseY - 4.2f * lineSpacing,
                            numberOfPages, TextAlignment.CENTER, VerticalAlignment.BOTTOM, 0);
                    }
                    else
                    {
                        Paragraph electronicallySignedBy = new Paragraph("Electronically Signed By:")
                            .SetFont(helveticaFont).SetFontSize(12).SetFontColor(color).SetTextAlignment(TextAlignment.CENTER);

                        Paragraph signature = new Paragraph(addSignatureToPdfDto.SignatureText)
                            .SetFont(customFont).SetFontSize(22).SetFontColor(color).SetTextAlignment(TextAlignment.CENTER);

                        SolidLine solidLine = new SolidLine(1f);
                        solidLine.SetColor(color);
                        LineSeparator ls = new LineSeparator(solidLine).SetWidth(pageWidth * 0.8f).SetMarginTop(5).SetMarginBottom(5);

                        Paragraph authIdParagraph = new Paragraph($"Signature Authentication ID: {addSignatureToPdfDto.AuthId}\n")
                            .SetFont(helveticaFont).SetFontSize(10).SetFontColor(color).SetTextAlignment(TextAlignment.CENTER).SetMarginTop(15);

                        var approvedAt = DateTime.UtcNow;
                        TimeZoneInfo approvedAtTimeZone = TZConvert.GetTimeZoneInfo(orderData.OrderProviderTimeZone);
                        DateTime approvedAtDate = TimeZoneInfo.ConvertTimeFromUtc(approvedAt, approvedAtTimeZone);

                        Paragraph printedNameParagraph = new Paragraph(
                            $"Printed Name: {addSignatureToPdfDto.SignatureText} (NPI: {addSignatureToPdfDto.Npi}), \nOn: {approvedAtDate:MM/dd/yyyy, h:mm:ss tt} ({approvedAtTimeZone.StandardName})")
                            .SetFont(helveticaFont).SetFontSize(12).SetFontColor(color).SetTextAlignment(TextAlignment.CENTER);

                        // Electronically Signed By:
                        document.ShowTextAligned(electronicallySignedBy, pageWidth / 2, baseY, numberOfPages,
                            TextAlignment.CENTER, VerticalAlignment.BOTTOM, 0);

                        // Signature
                        document.ShowTextAligned(signature, pageWidth / 2, baseY - lineSpacing - signatureMarginTop,
                            numberOfPages, TextAlignment.CENTER, VerticalAlignment.BOTTOM, 0);

                        // Line Separator
                        document.ShowTextAligned(new Paragraph().Add(ls), pageWidth / 2, baseY - 1.8f * lineSpacing - signatureMarginTop,
                            numberOfPages, TextAlignment.CENTER, VerticalAlignment.BOTTOM, 0);

                        // Authentication ID
                        document.ShowTextAligned(printedNameParagraph, pageWidth / 2, baseY - 3.2f * lineSpacing - signatureMarginTop,
                            numberOfPages, TextAlignment.CENTER, VerticalAlignment.BOTTOM, 0);

                        // Printed Name
                        document.ShowTextAligned(authIdParagraph, pageWidth / 2, baseY - 4.3f * lineSpacing - signatureMarginTop,
                            numberOfPages, TextAlignment.CENTER, VerticalAlignment.BOTTOM, 0);

                        electronicallySignedBy = null;
                        signature = null;
                        authIdParagraph = null;
                        printedNameParagraph = null;
                    }

                    // Ordered by section
                    DateTime createdAtDate = addSignatureToPdfDto.CreatedAt;
                    var timeZone = "(UTC)";
                    if (!orderData.OrderProviderTimeZone.IsNullOrEmpty())
                    {
                        TimeZoneInfo orderProviderTimeZone = TZConvert.GetTimeZoneInfo(orderData.OrderProviderTimeZone);
                        createdAtDate = TimeZoneInfo.ConvertTimeFromUtc(createdAtDate, orderProviderTimeZone);
                        timeZone = $"({orderProviderTimeZone.StandardName})";
                    }
                    Paragraph orderedByParagraph = new Paragraph($"Ordered by: {addSignatureToPdfDto.OrderedBy},\nOn: {createdAtDate:MM/dd/yyyy, h:mm:ss tt} {timeZone}")
                        .SetFont(helveticaFont).SetFontSize(12).SetFontColor(color).SetTextAlignment(TextAlignment.CENTER);

                    document.ShowTextAligned(orderedByParagraph, pageWidth / 2, baseY - 5.9f * lineSpacing - signatureMarginTop,
                        numberOfPages, TextAlignment.CENTER, VerticalAlignment.BOTTOM, 0);

                    document.Close();

                    document = null;
                    lastPage = null;
                }

                // Replace original file with the signed version
                System.IO.File.Copy(tempOutputPath, inputPath, overwrite: true);
                System.IO.File.Delete(tempOutputPath);

                // Save signature to DB if internal order
                if (orderData.OrderType == OrderType.Internal)
                {
                    await _signatureBaseUnitOfWork.CreateAsync(new Signature()
                    {
                        OrderId = orderId,
                        AuthSignature = addSignatureToPdfDto.AuthId
                    });
                }

                orderData = null;
            }
            catch (Exception ex)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
            }
            finally
            {
                _semaphore.Release();
            }

            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.SignatureCreated);
        }

        /// <summary>
        /// Collects data needed for signing an order PDF.
        /// </summary>
        public async Task<Response> GetDataForSignature(Common.Entities.Orders order)
        {
            var orderId = order.Id;
            //get npi and authid from order
            var provider = order.AssignedProviderId;
            //get order pdf
            Guid decryptedOrderSummaryId;
            var entityCertificate = new X509Certificate2();
            try
            {
                var orderEntityId = order.OrderedEntityId;
                var encryptedOrderSummaryId = order.OrderSummaryId;

                entityCertificate = _encryptionService.ReadCertificate(orderEntityId.ToString());
                decryptedOrderSummaryId =
                    Guid.Parse(
                        _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), encryptedOrderSummaryId));
            }
            catch (Exception ex)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
            }

            var getOrderedUser = await _userManager.FindByIdAsync(order.OrderedBy);
            var userNameFormat = new NamingFormatter()
            {
                FirstName = getOrderedUser?.FirstName,
                LastName = getOrderedUser?.LastName,
                NamingFormatterType = "FL"
            };
            var orderedBy = userNameFormat.ToString();

            var file = await _fileDetailsUnitOfWork.GetSelectedColumnsByCondition(f => f.Id == decryptedOrderSummaryId, f => f.FilePath);
            //remove Resource\ from file path
            file = file.Replace("Resources\\", "");

            //get npi and for provider
            var providerIdentifications =
                await _identificationUnitOfWork.ReadRecordByExpressionAsync(i =>
                    i.ApplicationUserId == provider && i.ModelType == EntityType.Individual);

            //get npi from npi table
            var npi = await _npiUnitOfWork.GetSelectedColumnsByCondition(
                i => providerIdentifications != null && i.IdentifierId == providerIdentifications.Id, i => i.NpiNumber);

            //get provider name
            var getProvider = await _userManager.FindByIdAsync(provider);
            userNameFormat = new NamingFormatter()
            {
                FirstName = getProvider?.FirstName ?? "",
                LastName = getProvider?.LastName ?? "",
                NamingFormatterType = "FL"
            };
            var providerName = userNameFormat.ToString();

            var authId = _authService.GenerateAuthHash(orderId.ToString());

            if (order.OrderType == OrderType.External)
            {
                var existingOrderReferenceIdentifier = string.Empty;
                if (!order.ExistingOrderReferenceIdentifier.IsNullOrEmpty())
                    existingOrderReferenceIdentifier = _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.ExistingOrderReferenceIdentifier);
                var providerData = await _externalProvidersUnitOfWork.GetSelectedColumnsByCondition(ep => ep.Id == Guid.Parse(provider), ep => new
                {
                    ep.NPI,
                    FullName = new NamingFormatter()
                    {
                        FirstName = ep.FirstName,
                        LastName = ep.LastName,
                        NamingFormatterType = "FL"
                    }.ToString()
                });

                return await AddSignature(
                    new AddSignatureToPdfDto
                    {
                        OrderPdf = file,
                        Npi = providerData?.NPI ?? npi,
                        PrintedName = providerData?.FullName ?? providerName,
                        ExistingOrderReferenceIdentifier = existingOrderReferenceIdentifier,
                        CreatedAt = order.CreatedAt,
                        OrderedBy = orderedBy,
                    }, orderId);
            }

            var signature = new AddSignatureToPdfDto
            {
                Npi = npi,
                AuthId = authId,
                OrderPdf = file,
                OrderedBy = orderedBy,
                PrintedName = providerName,
                SignatureText = providerName,
                CreatedAt = order.CreatedAt
            };

            entityCertificate = null;
            providerIdentifications = null;

            return await AddSignature(signature, orderId);
        }

        #endregion
    }
}