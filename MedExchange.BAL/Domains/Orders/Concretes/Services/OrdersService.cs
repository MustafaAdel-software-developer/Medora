namespace MedExchange.BAL.Domains.Orders.Concretes.Services
{
    public class OrdersService : IOrdersService
    {
        private readonly IEmailService _emailService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IBaseUnitOfWork<OrderFiles> _orderFilesUnitOfWork;
        private readonly INotesUnitOfWork _notesUnitOfWork;
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly IServicesUnitOfWork _serviceUnitOfWork;
        private readonly IOrdersUnitOfWork _ordersUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly IFileService _fileService;
        private readonly ICurrentUser _currentUser;
        private readonly IHubContext<NotificationHub, INotificationHubClient> _notify;
        private readonly IPaymentProcessingUnitOfWork _paymentProcessingUnitOfWork;
        private readonly IStripeTransactionsService _stripeTransactionsService;
        private readonly IStripeTransactionsUnitOfWork _stripeTransactionsUnitOfWork;
        private readonly IBaseUnitOfWork<BellNotifications> _notificationsUnitOfWork;
        private readonly IBaseUnitOfWork<Links> _linksUnitOfWork;
        private readonly IBaseUnitOfWork<FileDetails> _fileDetailsUnitOfWork;
        private readonly IEntityUserService _entityUserService;
        private readonly IEntityUserUnitOfWorks _entityUserUnitOfWork;
        private readonly IOrderBillableItemsUnitOfWork _orderBillableItemsUnitOfWork;
        private readonly IBillableItemsUnitOfWork _billableItemsUnitOfWork;
        private readonly IBaseUnitOfWork<OrderRenderedLocations> _orderRenderedLocationsUnitOfWork;
        private readonly IBaseUnitOfWork<OrderRefundDetails> _orderRefundDetailsUnitOfWork;
        private readonly IAddressesUnitOfWork _addressesUnitOfWork;
        private readonly ILocationsUnitOfWork _locationsUnitOfWork;
        private readonly ILinkPaymentAdp _linkPaymentAdp;
        private readonly IEncryptionService _encryptionService;
        private readonly IUserService _userService;
        private readonly IUrlHelper _urlHelper;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ITwilioSmsService _twilioSmsService;
        private readonly IAuthService _authService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IBaseUnitOfWork<OrderDocuments> _orderDocumentsUnitOfWork;
        private readonly IPdfService _pdfService;
        private readonly IBaseUnitOfWork<GlobalInfo> _globalInfoUnitOfWork;
        private readonly IPatientsUnitOfWork _patientsUnitOfWork;
        private readonly IEntityUserNotificationsUnitOfWork _entityUserNotificationsUnitOfWork;
        private readonly IExternalProvidersUnitOfWork _externalProvidersUnitOfWork;
        private readonly IIdentificationUnitOfWork _identificationUnitOfWork;
        private readonly INPIsUnitOfWork _npIsUnitOfWork;
        private readonly IOrdersTrackingNumberUnitOfWork _ordersTrackingNumberUnitOfWork;
        private readonly ILogger<OrdersService> _logger;
        private readonly IEntitySettingsUnitOfWork _entitySettingsUnitOfWork;
        private readonly IBillableItemsHistoryUnitOfWork _billableItemsHistoryUnitOfWork;
        private readonly INotificationAuditLogUnitOfWork _notificationAuditLogUnitOfWork;
        private readonly IHoursOfOperationUnitOfWork _hoursOfOperationUnitOfWork;
        private readonly IEntityDocumentsService _entityDocumentService;
        private readonly IOrderFilesService _orderFilesService;

        public OrdersService(IGenericService genericService, IOrdersUnitOfWork unitOfWork, IBillableItemsHistoryUnitOfWork billableItemsHistoryUnitOfWork,
            IServicesUnitOfWork serviceUnitOfWork, ICurrentUser currentUser, INotesUnitOfWork notesUnitOfWork,
            IBaseUnitOfWork<OrderFiles> orderResultFilesUnitOfWork, IEntityUnitOfWork entityUnitOfWork,
            IFileService fileService, IHubContext<NotificationHub, INotificationHubClient> notify,
            IPaymentProcessingUnitOfWork paymentProcessingUnitOfWork, IStripeTransactionsService stripeTransactionsService,
            IBaseUnitOfWork<BellNotifications> notificationsUnitOfWork, IEntityUserService entityUserService,
            IEntityUserUnitOfWorks entityUserUnitOfWork, IOrderBillableItemsUnitOfWork orderBillableItemsUnitOfWork,
            IBaseUnitOfWork<OrderRenderedLocations> orderRenderedLocationsUnitOfWork,
            IBillableItemsUnitOfWork billableItemsUnitOfWork, IAddressesUnitOfWork addressesUnitOfWork,
            ILocationsUnitOfWork locationsUnitOfWork, IEmailService emailService, UserManager<ApplicationUser> userManager,
            IBaseUnitOfWork<OrderRefundDetails> orderRefundDetailsUnitOfWork, IStripeTransactionsUnitOfWork stripeTransactionsUnitOfWork,
            ILinkPaymentAdp linkPaymentAdp, IEncryptionService encryptionService, IUserService userService,
            IUrlHelper urlHelper, IHttpContextAccessor contextAccessor, ITwilioSmsService twilioSmsService,
            IAuthService authService, IWebHostEnvironment webHostEnvironment, IBaseUnitOfWork<Links> linksUnitOfWork,
            IBaseUnitOfWork<OrderDocuments> orderDocumentsUnitOfWork, IPdfService pdfService,
            IBaseUnitOfWork<GlobalInfo> globalInfoUnitOfWork, IPatientsUnitOfWork patientsUnitOfWork,
            IBaseUnitOfWork<FileDetails> fileDetailsUnitOfWork, IEntityUserNotificationsUnitOfWork entityUserNotificationsUnitOfWork,
            IExternalProvidersUnitOfWork externalProvidersUnitOfWork, INPIsUnitOfWork npIsUnitOfWork,
            IOrdersTrackingNumberUnitOfWork ordersTrackingNumberUnitOfWork, ILogger<OrdersService> logger,
            IEntitySettingsUnitOfWork entitySettingsUnitOfWork, IIdentificationUnitOfWork identificationUnitOfWork,
            INotificationAuditLogUnitOfWork notificationAuditLogUnitOfWork,
            IHoursOfOperationUnitOfWork hoursOfOperationUnitOfWork, IEntityDocumentsService entityDocumentService,
            IOrderFilesService orderFilesService)

        {
            _billableItemsHistoryUnitOfWork = billableItemsHistoryUnitOfWork;
            _genericService = genericService;
            _ordersUnitOfWork = unitOfWork;
            _serviceUnitOfWork = serviceUnitOfWork;
            _currentUser = currentUser;
            _notesUnitOfWork = notesUnitOfWork;
            _orderFilesUnitOfWork = orderResultFilesUnitOfWork;
            _entityUnitOfWork = entityUnitOfWork;
            _fileService = fileService;
            _notify = notify;
            _paymentProcessingUnitOfWork = paymentProcessingUnitOfWork;
            _stripeTransactionsService = stripeTransactionsService;
            _notificationsUnitOfWork = notificationsUnitOfWork;
            _entityUserService = entityUserService;
            _entityUserUnitOfWork = entityUserUnitOfWork;
            _orderBillableItemsUnitOfWork = orderBillableItemsUnitOfWork;
            _orderRenderedLocationsUnitOfWork = orderRenderedLocationsUnitOfWork;
            _billableItemsUnitOfWork = billableItemsUnitOfWork;
            _addressesUnitOfWork = addressesUnitOfWork;
            _locationsUnitOfWork = locationsUnitOfWork;
            _emailService = emailService;
            _userManager = userManager;
            _orderRefundDetailsUnitOfWork = orderRefundDetailsUnitOfWork;
            _stripeTransactionsUnitOfWork = stripeTransactionsUnitOfWork;
            _linkPaymentAdp = linkPaymentAdp;
            _encryptionService = encryptionService;
            _userService = userService;
            _urlHelper = urlHelper;
            _contextAccessor = contextAccessor;
            _twilioSmsService = twilioSmsService;
            _authService = authService;
            _webHostEnvironment = webHostEnvironment;
            _linksUnitOfWork = linksUnitOfWork;
            _orderDocumentsUnitOfWork = orderDocumentsUnitOfWork;
            _pdfService = pdfService;
            _globalInfoUnitOfWork = globalInfoUnitOfWork;
            _patientsUnitOfWork = patientsUnitOfWork;
            _fileDetailsUnitOfWork = fileDetailsUnitOfWork;
            _entityUserNotificationsUnitOfWork = entityUserNotificationsUnitOfWork;
            _externalProvidersUnitOfWork = externalProvidersUnitOfWork;
            _npIsUnitOfWork = npIsUnitOfWork;
            _ordersTrackingNumberUnitOfWork = ordersTrackingNumberUnitOfWork;
            _logger = logger;
            _entitySettingsUnitOfWork = entitySettingsUnitOfWork;
            _identificationUnitOfWork = identificationUnitOfWork;
            _notificationAuditLogUnitOfWork = notificationAuditLogUnitOfWork;
            _hoursOfOperationUnitOfWork = hoursOfOperationUnitOfWork;
            _entityDocumentService = entityDocumentService;
            _orderFilesService = orderFilesService;
        }

        /// <summary>
        /// Get orders for a Rendering Provider Entity
        /// </summary>
        public async Task<OneOf<List<OrdersForReadDto>, Response>> GetOrders(Guid entityId, SieveModel sieveModel)
        {
            // ----------------------------------------------
            // Step 1: Validate the entity exists
            // ----------------------------------------------
            var result = await _genericService.CheckRecordExist(
                _entityUnitOfWork,
                e => e.Id == entityId,
                ResponseMessages.Entity,
                false);

            if (result is not null)
                return result;

            // ----------------------------------------------
            // Step 2: Try to filter orders by patient name 
            // (if search keyword exists in sieveModel)
            // ----------------------------------------------
            if (string.IsNullOrWhiteSpace(sieveModel.Sorts))
            {
                sieveModel.Sorts = "-OrderTrackingNumber";
            }

            var patientNameOrdersResult = await FilterOrdersByPatientName(entityId, sieveModel, true);

            var ordersResult = new List<OrdersForReadDto>();

            if (patientNameOrdersResult?.Count == 0)
                return ordersResult;

            // ----------------------------------------------
            // Step 3: If no patient name filter applied,
            // fallback to fetching all orders from repo
            // ----------------------------------------------
            if (patientNameOrdersResult == null)
            {
                ordersResult = await _ordersUnitOfWork.GetOrders(entityId, sieveModel);

                if (ordersResult.Count > 0)
                {
                    // Get Service Entity ID for decryption
                    var serviceEntityId = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                        o => o.Id == ordersResult[0].Id,
                        o => o.Service.EntityId);

                    var entityCertificate = _encryptionService.ReadCertificate(serviceEntityId.ToString());

                    // Decrypt sensitive patient details
                    foreach (var order in ordersResult)
                    {
                        order.PatientName = order.PatientName != null
                            ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientName)
                            : null;

                        order.PatientPhoneNumber = order.PatientPhoneNumber != null
                            ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientPhoneNumber)
                            : null;

                        order.PatientEmail = order.PatientEmail != null
                            ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientEmail)
                            : null;
                    }
                }
            }

            // ----------------------------------------------
            // Step 4: Assign ordering provider image & name
            // ----------------------------------------------
            var ordersReadDtos = patientNameOrdersResult?.Count > 0
                ? await AssigningOrderingProviderImageAndName(patientNameOrdersResult, true)
                : await AssigningOrderingProviderImageAndName(ordersResult, true);

            if (ordersReadDtos.IsT1)
                return ordersReadDtos.AsT1;

            // ----------------------------------------------
            // Step 5: Setup filter/sort model for count queries
            // ----------------------------------------------
            var filteredModel = new SieveModel
            {
                Filters = sieveModel.Filters,
                Sorts = sieveModel.Sorts
            };

            // ----------------------------------------------
            // Step 6: Paginate manually if patient filter was used
            // else set total count and update payment statuses
            // ----------------------------------------------
            if (ordersReadDtos.AsT0.Count > 0)
            {
                if (patientNameOrdersResult?.Count > 0)
                {
                    return PaginateManualOrders(
                        ordersReadDtos.AsT0,
                        patientNameOrdersResult.Count,
                        sieveModel
                    );
                }
                else
                {
                    var count = await _ordersUnitOfWork.GetOrdersCountByEntityIdAndFilterQuery(
                        filteredModel,
                        entityId
                    );

                    ordersReadDtos.AsT0[0].Count = count;
                }
            }

            return ordersReadDtos;
        }


        public async Task<OneOf<OrderDetails, Response>> GetOrderDetails(Guid orderId, DashboardView dashboardView)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var isOrderingView = dashboardView == DashboardView.Ordering;
            var authRec = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(
                    o => o.Id == orderId && 
                    ((!isOrderingView && o.Service.EntityId == tokenEntityId) || (isOrderingView && o.OrderedEntityId == tokenEntityId))
                );
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);

            var result = await _genericService.CheckRecordExist(_ordersUnitOfWork, o => o.Id == orderId,
                ResponseMessages.Order, false);
            if (result is not null) return result;

            var orderDetails = new OrderDetails();
            var orderBillableItems = await _orderBillableItemsUnitOfWork.GetOrderBillableItemsData(orderId);
            var orderRenderData = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                 o => o.Id == orderId,
                 o => new
                 {
                     ServiceEntityId = o.Service.EntityId,
                     ServiceName = o.Service.Name,
                     o.ServiceType,
                     o.Entity.TechnicalSupportName,
                     o.Entity.TechnicalSupportPhoneNumber,
                     o.Entity.TechnicalSupportEmail,
                     o.ConfidentialInternalNote,
                     o.OrderNote,
                     o.OrderTrackingNumber,
                     o.ScheduledDate,
                     o.OrderedEntityId,
                     orderStatus = o.Status,
                     IsCheckInPassFileAvailable =
                        ((o.Status == OrderStatus.Ordered && o.ServiceType == ServiceType.WalkIn) ||
                         (o.Status == OrderStatus.Scheduled && o.ServiceType == ServiceType.Scheduled))
                        && o.Service.SendCheckInPass && tokenEntityId == o.OrderedEntityId,
                     o.HasNonRefundableItems,
                     o.OrderType,
                     o.CreatedAt,
                     o.OrderedBy,
                     o.OrderedDate,
                     o.ExistingOrderDate,
                     o.AssignedProviderId,
                     o.ProviderApprovalStatus,
                     o.SignedAt,
                     o.ArchievedAt,
                     hasAttachmentFiles = o.OrderFiles.Any(f => f.Type == OrderFilesTypes.Attachment),
                     o.PaymentProcessing.StripeTransactions.PaymentLink.PaymentLink, 
                     o.ServiceId

                 }
             );
            var isOrderDocumentsExist = await _orderDocumentsUnitOfWork
                .IsRecordExistByExpressionAsync(oDoc => oDoc.OrderId == orderId);
            if (isOrderDocumentsExist)
                orderDetails.hasServiceDocs = true;

            foreach (var item in orderBillableItems)
            {
                var billableDetails = await _billableItemsHistoryUnitOfWork.ReadByIdAsync(item.BillableItemHistoryId);

                var billableItemDto = billableDetails.Adapt<OrderBillableItemsForReadDto>();

                billableItemDto.Units = item.BillableItemUnits;
                billableItemDto.ChargeAmount = (dashboardView == DashboardView.Ordering)
                    ? item.UnitCharged : item.UnitPrice;
                billableItemDto.TotalCharge = item.BillableItemUnits * billableItemDto.ChargeAmount;

                orderDetails.OrderBillableItems.Add(billableItemDto);
            }

            var entityRenderCertificate = _encryptionService.ReadCertificate(orderRenderData.ServiceEntityId.ToString());
            orderDetails.ConfidentialInternalNote = orderRenderData.ConfidentialInternalNote != null
                ?
                _encryptionService.Decrypt(entityRenderCertificate.GetRSAPrivateKey(), orderRenderData.ConfidentialInternalNote)
                : null;
            orderDetails.OrderNote = orderRenderData.OrderNote != null
                ?
                _encryptionService.Decrypt(entityRenderCertificate.GetRSAPrivateKey(), orderRenderData.OrderNote)
            : null;

            var messagingNotesExist = await _notesUnitOfWork.IsRecordExistByExpressionAsync(n => n.OrderId == orderId);
            if (messagingNotesExist) orderDetails.HasMessagingNotes = true;

            orderDetails.OrderStatus = orderRenderData.orderStatus;
            orderDetails.IsCheckInPassFileAvailable = orderRenderData.IsCheckInPassFileAvailable;
            orderDetails.HasNonRefundableItems = orderRenderData.HasNonRefundableItems;

            //check if any location is selected by render provider
            var orderLocations = await _orderRenderedLocationsUnitOfWork
                .GetSelectedColumnsByConditionToListAsync(orl => orl.OrderId == orderId && ((orderRenderData.ScheduledDate != null && orderRenderData.ScheduledDate != DateTime.MinValue) ? orl.IsSelectedByRenderProvider : true),
                orl => new OrderRenderedLocationsReadDto
                {
                    LocationId = orl.LocationId,
                    Name = orl.Location.Name,
                    Address = new AddressesForReadDto
                    {
                        LineOne = orl.Location.Address.LineOne,
                        LineTwo = orl.Location.Address.LineTwo,
                        City = orl.Location.Address.City,
                        State = orl.Location.Address.State,
                        ZipCode = orl.Location.Address.ZipCode
                    },
                    IsPreferredByPatient = orl.IsPreferredByPatient
                });

            orderDetails.OrderLocations = orderLocations;
            orderDetails.OrderTrackingNumber = orderRenderData.OrderTrackingNumber;
            orderDetails.ServiceName = orderRenderData.ServiceName;
            orderDetails.TechnicalSupport.TechnicalSupportName = orderRenderData.TechnicalSupportName;
            orderDetails.TechnicalSupport.TechnicalSupportEmail = orderRenderData.TechnicalSupportEmail;
            orderDetails.TechnicalSupport.TechnicalSupportPhoneNumber = orderRenderData.TechnicalSupportPhoneNumber;
            orderDetails.ScheduledDate = orderRenderData.ScheduledDate != null ? DateTime.SpecifyKind(orderRenderData.ScheduledDate.Value, DateTimeKind.Utc) : null;
            orderDetails.ServiceType = orderRenderData.ServiceType;

            orderDetails.OrderType = orderRenderData.OrderType;
            orderDetails.CreatedAt = DateTime.SpecifyKind(orderRenderData.CreatedAt, DateTimeKind.Utc);
            orderDetails.ArchievedAt = orderRenderData.ArchievedAt != null ? DateTime.SpecifyKind(orderRenderData.ArchievedAt.Value, DateTimeKind.Utc) : null;

            orderDetails.OrderedBy = await _userService.GetUserName(orderRenderData.OrderedBy);

            orderDetails.ProviderApprovalStatus = orderRenderData.ProviderApprovalStatus;

            orderDetails.hasAttachmentFiles = orderRenderData.hasAttachmentFiles;

            orderDetails.PaymentLink = orderRenderData.PaymentLink;
            orderDetails.ServiceId = orderRenderData.ServiceId;

            var orderPaymentStatus = await _paymentProcessingUnitOfWork
                    .GetSelectedColumnsByCondition(pp => pp.OrderId == orderId, pp => pp.Status);

            if (orderPaymentStatus == PaymentProcessingStatus.Expired)
                orderDetails.IsExpired = true;

            if (orderPaymentStatus == PaymentProcessingStatus.Completed && dashboardView == DashboardView.Rendering)
                orderDetails.OrderStatus = OrderStatus.Completed;

            if (orderRenderData.OrderType == OrderType.External)
            {
                var orderData = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => new { o.ExistingOrderDate, o.ExistingOrderReferenceIdentifier, o.AssignedProviderId, o.OrderedEntityId });
                var entityCertificate = _encryptionService.ReadCertificate(orderData.OrderedEntityId.ToString());
                var externalProviderData = await _externalProvidersUnitOfWork.GetSelectedColumnsByCondition(
                    ep => ep.Id == Guid.Parse(orderData.AssignedProviderId), 
                    ep => new ExternalProvidersReadDto
                    {
                        Id = ep.Id.ToString().ToLower(),
                        NPI = ep.NPI,
                        FullName = new NamingFormatter()
                        {
                            FirstName = ep.FirstName,
                            LastName = ep.LastName,
                            MiddleName = ep.MiddleName,
                            NamingFormatterType = "FmL"
                        }.ToString(),
                });
                ProviderDataDto internalProviderData = null;
                if (externalProviderData == null)
                {
                    var identifierId = await _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id.ToString() == _currentUser.GetEntityId(),
                         e => e.Identifications.Id);
                    var npi = await _npIsUnitOfWork.GetSelectedColumnsByCondition(n => n.IdentifierId == identifierId, n => n.NpiNumber);
                    internalProviderData = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(
                        eu => eu.ApplicationUserId == orderData.AssignedProviderId,
                        eu => new ProviderDataDto
                        {
                            FirstName = eu.ApplicationUser.FirstName,
                            MiddleName = eu.ApplicationUser.MiddleName,
                            LastName = eu.ApplicationUser.LastName,
                            ProviderNpi = npi
                        });
                }
                //get internal provider npi and name
                orderDetails.ExistingOnFileData = new ExistingOnFileOrderData
                {
                    ExistingOrderDate = (DateTime)orderData.ExistingOrderDate,
                    ExistingOrderReferenceIdentifier = orderData.ExistingOrderReferenceIdentifier != null ?
                    _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), orderData.ExistingOrderReferenceIdentifier) : null,
                    Id = externalProviderData?.Id ?? orderData.AssignedProviderId,
                    NPI = externalProviderData?.NPI ?? internalProviderData?.ProviderNpi,
                    FullName = externalProviderData?.FullName ?? new NamingFormatter()
                    {
                        FirstName = internalProviderData?.FirstName,
                        LastName = internalProviderData?.LastName,
                        MiddleName = internalProviderData?.MiddleName,
                        NamingFormatterType = "FmL"
                    }.ToString(),
                };

                orderDetails.OrderingProvider = orderDetails.ExistingOnFileData.FullName;
            } 
            else
            {
                orderDetails.OrderingProvider = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(
                        eu => eu.ApplicationUserId == orderRenderData.AssignedProviderId,
                        eu =>
                        new NamingFormatter()
                        {
                            FirstName = eu.ApplicationUser.FirstName,
                            LastName = eu.ApplicationUser.LastName,
                            MiddleName = eu.ApplicationUser.MiddleName,
                            NamingFormatterType = "FmL"
                        }.ToString()
                        ); 
            }
            orderDetails.OrderedDate = orderRenderData.SignedAt != null ? DateTime.SpecifyKind((DateTime)orderRenderData.SignedAt, DateTimeKind.Utc) : null;

            // get patient MRN
            var mrnResult = await GetPatientMrnRecord(orderId);
            if (mrnResult.IsT0) { orderDetails.MedicalRecordNumber = mrnResult.AsT0; }
            else { orderDetails.MedicalRecordNumber = null; }

            return orderDetails;
        }

        public async Task<OneOf<OrderBillableItemsDetailsForReadDto, Response>> GetOrderBillableItemsDetails(Guid orderId, DashboardView dashboardView)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var isOrderingView = dashboardView == DashboardView.Ordering;
            var authRec = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(
                    o => o.Id == orderId &&
                    ((!isOrderingView && o.Service.EntityId == tokenEntityId) || (isOrderingView && o.OrderedEntityId == tokenEntityId))
                );
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);

            var result = await _genericService.CheckRecordExist(_ordersUnitOfWork, o => o.Id == orderId,
                ResponseMessages.Order, false);
            if (result is not null) return result;
            var orderBillableItemsDetailsDetails = new OrderBillableItemsDetailsForReadDto();
            var orderBillableItems = await _orderBillableItemsUnitOfWork.GetOrderBillableItemsData(orderId);
            var orderRenderData = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                 o => o.Id == orderId,
                 o => new
                 {
                     o.Entity.TechnicalSupportName,
                     o.Entity.TechnicalSupportPhoneNumber,
                     o.Entity.TechnicalSupportEmail,
                     o.OrderTrackingNumber,
                     o.HasNonRefundableItems
                 }
             );

            foreach (var item in orderBillableItems)
            {
                var billableDetails = await _billableItemsUnitOfWork.ReadByIdAsync(item.BillableItemHistoryId);

                var billableItemDto = billableDetails.Adapt<OrderBillableItemsForReadDto>();

                billableItemDto.Units = item.BillableItemUnits;
                billableItemDto.ChargeAmount = (dashboardView == DashboardView.Ordering)
                    ? item.UnitCharged : item.UnitPrice;
                billableItemDto.TotalCharge = item.BillableItemUnits * billableItemDto.ChargeAmount;

                orderBillableItemsDetailsDetails.OrderBillableItems.Add(billableItemDto);
            }

            orderBillableItemsDetailsDetails.HasNonRefundableItems = orderRenderData.HasNonRefundableItems;

            orderBillableItemsDetailsDetails.OrderTrackingNumber = orderRenderData.OrderTrackingNumber;

            orderBillableItemsDetailsDetails.TechnicalSupport.TechnicalSupportName = orderRenderData.TechnicalSupportName;
            orderBillableItemsDetailsDetails.TechnicalSupport.TechnicalSupportEmail = orderRenderData.TechnicalSupportEmail;
            orderBillableItemsDetailsDetails.TechnicalSupport.TechnicalSupportPhoneNumber = orderRenderData.TechnicalSupportPhoneNumber;
            
            return orderBillableItemsDetailsDetails;
        }

        public async Task<OneOf<OrderScheduledDetailsForReadDto, Response>> GetOrderScheduledDetails(Guid orderId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.Service.EntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);
            var result = await _genericService.CheckRecordExist(_ordersUnitOfWork, o => o.Id == orderId,
                ResponseMessages.Order, false);
            var patientMrn = await GetPatientMrnRecord(orderId);
            if (patientMrn.IsT1)
                return patientMrn.AsT1;

            var locations = await _orderRenderedLocationsUnitOfWork
                .GetSelectedColumnsByConditionToListAsync(orl => orl.OrderId == orderId,

                    orl => new OrderRenderedLocationsReadDto
                    {
                        LocationId = orl.LocationId,
                        IsSelectedByRenderProvider = orl.IsSelectedByRenderProvider,
                        Name = orl.Location.Name,
                        Address = new AddressesForReadDto
                        {
                            LineOne = orl.Location.Address.LineOne,
                            LineTwo = orl.Location.Address.LineTwo,
                            City = orl.Location.Address.City,
                            State = orl.Location.Address.State,
                            ZipCode = orl.Location.Address.ZipCode
                        },
                        IsPreferredByPatient = orl.IsPreferredByPatient
                    });

            if (result is not null) return result;

            return new OrderScheduledDetailsForReadDto()
            {
                MedicalRecordNumber = patientMrn.AsT0,
                OrderRenderedLocations = locations
            };
        }

        public async Task<OneOf<string, Response>> GetPatientMrnRecord(Guid orderId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.Service.EntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);
            var result = await _genericService.CheckRecordExist(_ordersUnitOfWork, o => o.Id == orderId,
                ResponseMessages.Order, false);
            if (result is not null) return result;
            var encryptedPhoneNumber = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.PatientPhoneNumber);
            string decryptedPatientMrn = null;
            if (encryptedPhoneNumber is null) return decryptedPatientMrn;
            //decrypt phone number
            var entityCertificate = _encryptionService.ReadCertificate(tokenEntityId.ToString());
            var decryptedPhoneNumber = _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), encryptedPhoneNumber);
            var isPhoneExistsInPatients = await _genericService.CompareInitialValueWithTableHashedValue(decryptedPhoneNumber);
            if (!isPhoneExistsInPatients) return decryptedPatientMrn;
            var patient = await _patientsUnitOfWork.GetSelectedColumnsByCondition(p => p.PhoneNumber == _genericService.HashMd5Value(decryptedPhoneNumber).Result, p => p.MedicalRecordNumber);
            if (patient.IsNullOrEmpty())
            {
                return decryptedPatientMrn;
            }
            decryptedPatientMrn = _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), patient);
            return decryptedPatientMrn;
        }

        private async Task<OneOf<string, Response>> GetOrderAccountEncounterIdentifierRecord(Guid orderId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.Service.EntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);
            var result = await _genericService.CheckRecordExist(_ordersUnitOfWork, o => o.Id == orderId,
                ResponseMessages.Order, false);
            if (result is not null) return result;
            var encryptedAccountEncounterIdentifier = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.AccountEncounterIdentifier);
            if (string.IsNullOrEmpty(encryptedAccountEncounterIdentifier))
            {
                return encryptedAccountEncounterIdentifier;
            }

            //decrypt AccountEncounterIdentifier
            var entityCertificate = _encryptionService.ReadCertificate(tokenEntityId.ToString());
            var decryptedAccountEncounterIdentifier = _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), encryptedAccountEncounterIdentifier);
            return decryptedAccountEncounterIdentifier;
        }

        // Entry point for creating an order
        // ... [existing CreateOrderAsync and all other helpers remain unchanged here] ...

        // Retrieves ordering practice orders with optional filtering and refund handling
        public async Task<OneOf<List<OrdersForReadDto>, Response>> GetOrderingPracticeOrders(Guid entityId, SieveModel sieveModel)
        {
            // Step 1: Validate entity existence
            var validationResult = await _genericService.CheckRecordExist(
                _entityUnitOfWork,
                e => e.Id == entityId,
                ResponseMessages.Entity,
                false);
            if (validationResult is not null)
                return validationResult;

            if (string.IsNullOrWhiteSpace(sieveModel.Sorts))
            {
                sieveModel.Sorts = "-OrderTrackingNumber";
            }

            // Step 2: Try filtering by patient name
            var patientNameResults = await FilterOrdersByPatientName(entityId, sieveModel, false);
            List<OrdersForReadDto> orders;

            if (patientNameResults?.Count == 0) return new List<OrdersForReadDto>();

            if (patientNameResults?.Count > 0)
            {
                orders = patientNameResults;
            }
            else
            {
                // Step 3: Fallback to getting all ordering practice orders
                orders = await _ordersUnitOfWork.GetOrderingPracticeOrders(entityId, sieveModel);

                if (orders.Count > 0)
                {
                    // Step 4: Fetch all service entity IDs in batch
                    var orderIds = orders.Select(o => o.Id).ToList();
                    var serviceEntityMap = await _ordersUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                        o => orderIds.Contains(o.Id),
                        o => new { o.Id, ServiceEntityId = o.Service.EntityId });

                    var serviceEntityDict = serviceEntityMap.ToDictionary(x => x.Id, x => x.ServiceEntityId);

                    // Step 5: Decrypt patient names using cached certificates
                    var certificateCache = new Dictionary<Guid, X509Certificate2>();

                    foreach (var order in orders)
                    {
                        if (order.PatientName == null) continue;

                        if (serviceEntityDict.TryGetValue(order.Id, out var serviceEntityId))
                        {
                            if (!certificateCache.TryGetValue(serviceEntityId, out var cert))
                            {
                                cert = _encryptionService.ReadCertificate(serviceEntityId.ToString());
                                certificateCache[serviceEntityId] = cert;
                            }

                            order.PatientName = _encryptionService.Decrypt(cert.GetRSAPrivateKey(), order.PatientName);
                        }
                    }
                }
            }

            // Step 6: Attach refund data
            await HandleOrderRefundDetails(orders);

            // Step 7: Attach ordering provider metadata (image, name, etc.)
            var ordersReadDtos = await AssigningOrderingProviderImageAndName(orders);

            if (ordersReadDtos.IsT1) return ordersReadDtos.AsT1;

            if (ordersReadDtos.AsT0.Count == 0) return ordersReadDtos;

            // Step 8: Prepare and apply filtering for count
            var filteredModel = new SieveModel
            {
                Filters = sieveModel.Filters,
                Sorts = sieveModel.Sorts
            };

            if (patientNameResults?.Count > 0)
            {
                return PaginateManualOrders(ordersReadDtos.AsT0, patientNameResults.Count, sieveModel);
            }

            var count = await _ordersUnitOfWork.GetOrderingPracticeOrdersCountByEntityIdAndFilterQuery(filteredModel, entityId);
            ordersReadDtos.AsT0[0].Count = count;

            return ordersReadDtos;
        }

        public async Task<OneOf<FileDownloadDto, Response>> DownloadResultFileById(Guid id)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _orderFilesUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == id && o.Type == OrderFilesTypes.Result && (o.Order.Service.EntityId == tokenEntityId || o.Order.OrderedEntityId == tokenEntityId));
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            var documentsFileId = await _orderFilesUnitOfWork.GetSelectedColumnsByCondition(ed => ed.Id == id, ed => ed.FileId);

            if (!documentsFileId.IsNullOrEmpty())
            {
                var orderedEntityId =
                await _orderFilesUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == id, o => o.Order.OrderedEntityId);
                var entityCertificate = _encryptionService.ReadCertificate(orderedEntityId.ToString());
                var decryptedResultFileId =
                        Guid.Parse(_encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), documentsFileId));
                var resultFile = await _fileService.DownloadFileById(decryptedResultFileId);
                if (resultFile.IsT1)
                    return resultFile.AsT1;

                return resultFile.AsT0;
            }
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ThereIsNoOrderDocuments);
        }

        public async Task<OneOf<UploadFileResultDataForReadDto, Response>> GetOrderUploadedResultFiles(Guid orderId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.Service.EntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);
            var result = await _genericService.CheckRecordExist(_ordersUnitOfWork, e => e.Id == orderId,
                ResponseMessages.Order, false);
            if (result is not null) return result;

            var orderResultFiles =
                await _orderFilesUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                    orf => orf.OrderId == orderId && orf.Type == OrderFilesTypes.Result, orf => orf.Id);

            List<FileForReadDto> uploadedResultFiles = new List<FileForReadDto>();
            var orderedEntityId =
                await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.OrderedEntityId);
            var entityCertificate = _encryptionService.ReadCertificate(orderedEntityId.ToString());
            if (orderResultFiles is not null)
            {
                for (int i = 0; i < orderResultFiles.Count; i++)
                {
                    var orderResultFile = orderResultFiles[i];
                    var encryptedFileId = await _orderFilesUnitOfWork.GetSelectedColumnsByCondition(
                        orf => orf.Id == orderResultFile && orf.Type == OrderFilesTypes.Result, orf => orf.FileId);
                    var decryptedResultFile =
                        Guid.Parse(_encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), encryptedFileId));
                    var fileDetailresult = await _fileService.GetFileDetails(decryptedResultFile);

                    if (fileDetailresult.IsT1)
                        return fileDetailresult.AsT1;
                    var fileDetail = fileDetailresult.AsT0;
                    fileDetail.OrderResultId = orderResultFile;
                    uploadedResultFiles.Add(fileDetail);
                }
            }
            var mrnRecord = await GetPatientMrnRecord(orderId);
            var accountEncounterIdentifierRecord = await GetOrderAccountEncounterIdentifierRecord(orderId);
            var uploadFileResultData = new UploadFileResultDataForReadDto
            {
                Files = uploadedResultFiles,
                MedicalRecordNumber = mrnRecord.AsT0,
                AccountEncounterIdentifierRecord = accountEncounterIdentifierRecord.AsT0
            };

            return uploadFileResultData;
        }

        public async Task<Response> DeleteResultUploadedFile(Guid orderResultId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _orderFilesUnitOfWork
                .IsRecordExistByExpressionAsync(o =>
                    o.Id == orderResultId && o.Order.Service.EntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);
            var fileResult = await _orderFilesUnitOfWork.ReadRecordByExpressionAsync(or => or.Id == orderResultId);
            if (fileResult is not null)
            {
                var orderedEntityId =
                    await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == fileResult.OrderId,
                        o => o.OrderedEntityId);
                var entityCertificate = _encryptionService.ReadCertificate(orderedEntityId.ToString());
                var decryptedResultFile =
                    Guid.Parse(_encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), fileResult.FileId));
                var result = await _fileService.DeleteFileById(decryptedResultFile);
                if (result.Status == ResponseMessages.Error) return result;
                fileResult.IsDeleted = true;
                await _orderFilesUnitOfWork.UpdateAsync(fileResult);
                return await _genericService.CreateResponse(ResponseMessages.Success,
                    ResponseMessages.Deleted(ResponseMessages.File));
            }

            return await _genericService.CreateResponse(ResponseMessages.Error,
                ResponseMessages.NotFound(ResponseMessages.File));
        }

        public async Task<OneOf<OrdersForReadDto, AuthResponse, Response>> ArchieveOrder(Guid orderId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.Service.EntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);
            var result = await _genericService.GetRecordExist(_ordersUnitOfWork, e => e.Id == orderId);
            if (result.IsT1) return result.AsT1;

            var order = result.AsT0;
            var userId = _currentUser.GetUserId();

            if (userId is not null)
            {
                order.ArchievedBy = userId;
                order.ArchievedAt = DateTime.UtcNow;
                var updatedOrder = await _ordersUnitOfWork.UpdateAsync(order);
                return updatedOrder.Adapt<OrdersForReadDto>();
            }

            return new AuthResponse
            {
                Status = ResponseMessages.Error,
                Message = ResponseMessages.AuthenticationRequired,
                IsAuthenticated = false
            };
        }

        public async Task<OneOf<OrdersForReadDto, Response>> UnArchieveOrder(Guid orderId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.Service.EntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);
            var result = await _genericService.GetRecordExist(_ordersUnitOfWork, e => e.Id == orderId);
            if (result.IsT1) return result.AsT1;

            var order = result.AsT0;
            order.ArchievedAt = null;
            order.ArchievedBy = null;
            var updatedOrder = await _ordersUnitOfWork.UpdateAsync(order);
            return updatedOrder.Adapt<OrdersForReadDto>();
        }

        public async Task<OneOf<OrdersForReadDto, AuthResponse, Response>> UpdateOrderAsync(Guid orderId,
            OrdersForUpdateDto orderDto, CancellationToken ct)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.Service.EntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);
            var availableRenderStatus = new List<int> { 7, 8, 9, 11, 12 };
            if (!availableRenderStatus.Contains((int)orderDto.Status))
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.SomethingWrong);

            var userId = _currentUser.GetUserId();
            if (userId is null)
                return new AuthResponse
                {
                    Status = ResponseMessages.Error,
                    Message = ResponseMessages.AuthenticationRequired,
                    IsAuthenticated = false
                };

            var result = await _genericService.GetRecordExist(_ordersUnitOfWork, e => e.Id == orderId);
            if (result.IsT1) return result.AsT1;
            var order = result.AsT0;
            var existingOrderId = order.Id;
            var checkStatusResult = await OrderStatusChecks(order, orderDto.Status);
            if (checkStatusResult is not null)
                return checkStatusResult;

            var serviceName = await _serviceUnitOfWork.GetSelectedColumnsByCondition(
                service => service.Id == result.AsT0.ServiceId,
                service => service.Name);

            var uploadFilesResult = await HandleOrderStatus(orderDto, existingOrderId, order, ct);
            if (uploadFilesResult.IsT1) return uploadFilesResult.AsT1;

            var createdOrderResultFiles = uploadFilesResult.AsT0;

            var orderReadDto = await AdaptAndUpdateOrder(orderDto, existingOrderId, order);
            orderReadDto.ServiceName = serviceName;

            await ProcessOrderCancellation(existingOrderId);

            return orderReadDto;
        }

        private async Task ProcessOrderCancellation(Guid existingOrderId)
        {
            var entitiesIds = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                o => o.Id == existingOrderId,
                o => new { o.Service.EntityId, o.OrderedEntityId }
            );

            var orderedEntity = await _entityUnitOfWork.ReadByIdAsync(entitiesIds.OrderedEntityId);
            var serviceEntity = await _entityUnitOfWork.ReadByIdAsync(entitiesIds.EntityId);

            await HandleCancellationForEntity(orderedEntity, entitiesIds.OrderedEntityId);
            await HandleCancellationForEntity(serviceEntity, entitiesIds.EntityId);
        }

        private async Task HandleCancellationForEntity(Entity entity, Guid entityId)
        {
            var inProgressOrders = await GetInProgressOrders(entityId);

            if (inProgressOrders is null && entity.IsHidden && entity.IsEnabled)
            {
                entity.IsEnabled = false;
                await _entityUnitOfWork.UpdateAsync(entity);
                var notification = new DisablePracticeNotification
                {
                    NotifyTo = entityId.ToString(),
                    Action = Constants.LogOut
                };
                var entityUsersConnectionIds = await _entityUserService.GetEntityUsersConnectionIds(entityId);
                foreach (var connectionId in entityUsersConnectionIds)
                    await _notify.Clients.Client(connectionId).NotifyDisablePractice(notification);
            }
        }

        private async Task<Common.Entities.Orders> GetInProgressOrders(Guid entityId)
        {
            return await _ordersUnitOfWork.ReadRecordByExpressionAsync(
                o => ((o.OrderedEntityId == entityId && o.Entity.IsHidden) ||
                      (o.Service.EntityId == entityId && o.Service.Entity.IsHidden)) &&
                     (o.Status == OrderStatus.Scheduled || o.Status == OrderStatus.Ordered)
            );
        }

        private async Task HandleOrderRefundDetails(List<OrdersForReadDto> ordersResult)
        {
            // Refund status values to include
            var refundStatusSet = new HashSet<int> { 6, 7, 10, 11 };

            // Get all relevant order IDs at once
            var eligibleOrderIds = ordersResult
                .Where(o => refundStatusSet.Contains((int)o.Status))
                .Select(o => o.Id)
                .ToList();

            if (!eligibleOrderIds.Any()) return;

            // Fetch all refund references in one query
            var refundReferences = await _orderRefundDetailsUnitOfWork
                .GetSelectedColumnsByConditionToListAsync(
                    or => eligibleOrderIds.Contains(or.OrderId),
                    or => new { or.OrderId, or.Reference }
                );

            var refundMap = refundReferences.ToDictionary(r => r.OrderId, r => r.Reference);

            // Assign the reference values to the corresponding orders
            foreach (var order in ordersResult)
            {
                if (refundMap.TryGetValue(order.Id, out var reference))
                {
                    order.Reference = reference;
                }
            }
        }

        public async Task<Response> UpdateOrderOrderingProviderAsync(Guid orderId, OrderingOrderForUpdateDto orderDto, CancellationToken ct)
        {
            // Step 1: Authorization check
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.OrderedEntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            var userId = _currentUser.GetUserId();

            // Step 2: Fetch order record
            var result = await _genericService.GetRecordExist(_ordersUnitOfWork, e => e.Id == orderId);
            if (result.IsT1) return result.AsT1;
            var order = result.AsT0;

            var stripeOrderId = new StripeTransactionsForUpdateLinkStatusDto()
            {
                OrderId = orderId
            };

            // Step 3: Retrieve order and entity metadata
            var orderedEntityName = await _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id == order.OrderedEntityId, e => e.Name);
            var existingOrderId = order.Id;
            var checkStatusResult = await OrderStatusChecks(order, orderDto.Status);
            if (checkStatusResult is not null) return checkStatusResult;

            var serviceName = await _serviceUnitOfWork.GetSelectedColumnsByCondition(service => service.Id == result.AsT0.ServiceId, service => service.Name);
            var paymentProcessing = await _paymentProcessingUnitOfWork.ReadRecordByExpressionAsync(p => p.OrderId == existingOrderId);
            var serviceEntityId = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.Service.EntityId);
            var serviceEntityName = await _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id == serviceEntityId, e => e.Name);

            var formattedEmailContent = string.Empty;
            var pinCode = new Response();

            var legalInfo = await _genericService.GetGlobalInfo();
            var technicalSupportPhone = legalInfo.TechnicalSupportPhoneNumber;
            var supportEmail = legalInfo.SupportEmail;
            string MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

            var patientInfo = await GetPatientInfo(order);
            var formattedEmailContentForPatient = string.Format(ResponseMessages.CanceledOrderContentForPatient, patientInfo.Name, order.OrderTrackingNumber, orderDto.CancelationResone, technicalSupportPhone, supportEmail, MedExchangeCorporateAddress);

            // Step 4: Process order status transitions
            switch (orderDto.Status)
            {
                case OrderStatus.Denied:
                    var checkPinCodeDtoDeny = new CheckPinCodeDto { OrderId = orderId, PinCode = orderDto.PinCode };
                    pinCode = await CheckUserPinCode(checkPinCodeDtoDeny);
                    if (pinCode.Status == ResponseMessages.Error) return pinCode;

                    if (paymentProcessing is not null && paymentProcessing.Status == PaymentProcessingStatus.Hold)
                    {
                        await _stripeTransactionsService.CancelStripeTransactions(stripeOrderId, ct);
                    }
                    else if (paymentProcessing is not null && paymentProcessing.Status == PaymentProcessingStatus.Unpaid)
                    {
                        var paymentLinkId = await _stripeTransactionsUnitOfWork.GetSelectedColumnsByCondition(
                            st => st.PaymentProcessingId == paymentProcessing.Id, st => st.PaymentLink.PaymentLinkId);

                        var linkInputDto = new GetPaymentLink { PaymentLinkId = paymentLinkId };
                        await _linkPaymentAdp.ExpirePaymentLink<PaymentLinkDataForAdapter>(linkInputDto, ct);
                    }

                    order.Status = OrderStatus.Denied;

                    order.ProviderApprovalStatus = ProviderApprovalStatus.Denied;
                    order.SignedAt = DateTime.UtcNow;

                    break;

                case OrderStatus.PendingPayment:
                    var checkPinCodeDtoApproved = new CheckPinCodeDto { OrderId = orderId, PinCode = orderDto.PinCode };
                    pinCode = await CheckUserPinCode(checkPinCodeDtoApproved);
                    if (pinCode.Status == ResponseMessages.Error) return pinCode;

                    await _stripeTransactionsService.GetDataForSignature(order);

                    if (paymentProcessing is not null && paymentProcessing.Status == PaymentProcessingStatus.Hold)
                    {
                        order.Status = OrderStatus.PendingRenderApproval;

                        if (order.OrderedEntityId != serviceEntityId)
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
                        }
                    }
                    else
                    {
                        order.Status = OrderStatus.PendingPayment;
                    }

                        order.ProviderApprovalStatus = ProviderApprovalStatus.Approved;
                        order.SignedAt = DateTime.UtcNow;
                    
                    break;

                case OrderStatus.CancelledByOrderingProvider:
                    order.CancelledBy = userId;
                    order.Status = OrderStatus.CancelledByOrderingProvider;

                    if (paymentProcessing is not null && paymentProcessing.Status == PaymentProcessingStatus.Unpaid)
                    {
                        var paymentLinkId = await _stripeTransactionsUnitOfWork.GetSelectedColumnsByCondition(
                            st => st.PaymentProcessingId == paymentProcessing.Id, st => st.PaymentLink.PaymentLinkId);

                        var linkInputDto = new GetPaymentLink { PaymentLinkId = paymentLinkId };
                        await _linkPaymentAdp.ExpirePaymentLink<PaymentLinkDataForAdapter>(linkInputDto, ct);
                    }
                    break;

                case OrderStatus.CancelledHoldByOrderProvider:
                    order.CancelledBy = userId;
                    order.Status = OrderStatus.CancelledHoldByOrderProvider;
                    order.CancelationResone = orderDto.CancelationResone;

                    if (paymentProcessing is not null && paymentProcessing.Status == PaymentProcessingStatus.Hold)
                        await _stripeTransactionsService.CancelStripeTransactions(stripeOrderId, ct);

                    formattedEmailContent = string.Format(ResponseMessages.CanceledOrderContent, orderedEntityName, order.OrderTrackingNumber, orderDto.CancelationResone, MedExchangeCorporateAddress);
                    await _entityUserService.SendEmailToPracticeStaff(serviceEntityId, ResponseMessages.CanceledOrder, formattedEmailContent, nameof(ResponseMessages.CanceledOrderContent), orderId, NotificationReason.OrderCancellation, NotificationToRenderingOrOrderingEntityUsers.ToRendering);
                    await SendEmailToPatient(patientInfo.Email, ResponseMessages.CanceledOrder, formattedEmailContentForPatient, nameof(ResponseMessages.CanceledOrderContentForPatient));

                    var formattedCancelledOrderSMS = string.Format(ResponseMessages.RenderingProviderOrderRecalledOrCancelledSms, order.OrderTrackingNumber, serviceEntityName);
                    await _entityUserService.SendSMSNotificationToPracticeStaff(serviceEntityId, orderId, NotificationReason.OrderCancellation, formattedCancelledOrderSMS, NotificationToRenderingOrOrderingEntityUsers.ToRendering);
                    break;

                case OrderStatus.Recalled:
                    var orderBillableItems = await _orderBillableItemsUnitOfWork.GetOrderBillableItemsData(orderId);

                    var orderRefundableAmount = order.HasNonRefundableItems == true ? order.Charge - orderBillableItems.Where(
                        obi => obi.BillableItemHistory.Classification == Classification.NonRefundableSupplyBillableItem
                    ).Sum(
                        ob => ob.UnitCharged * ob.BillableItemUnits
                    ) : 0;

                    stripeOrderId.RefundPartial = order.HasNonRefundableItems;

                    await _stripeTransactionsService.RefundStripeTransactions(stripeOrderId, orderRefundableAmount, ct);
                    formattedEmailContent = string.Format(ResponseMessages.CanceledOrderContent, orderedEntityName, order.OrderTrackingNumber, orderDto.CancelationResone, MedExchangeCorporateAddress);
                    var entityServiceId = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == order.Id, o => o.Service.EntityId);

                    await _entityUserService.SendEmailToPracticeStaff(entityServiceId, ResponseMessages.CanceledOrder, formattedEmailContent, nameof(ResponseMessages.CanceledOrderContent), orderId, NotificationReason.OrderCancellation, NotificationToRenderingOrOrderingEntityUsers.ToRendering);
                    if (order.Status == OrderStatus.Scheduled)
                    {
                        await SendEmailToPatient(patientInfo.Email, ResponseMessages.CanceledOrder, formattedEmailContentForPatient, nameof(ResponseMessages.CanceledOrderContentForPatient));
                    }

                    var formattedRecalledOrderSMS = string.Format(ResponseMessages.RenderingProviderOrderRecalledOrCancelledSms, order.OrderTrackingNumber, serviceEntityName);
                    await _entityUserService.SendSMSNotificationToPracticeStaff(entityServiceId, orderId, NotificationReason.OrderCancellation, formattedRecalledOrderSMS, NotificationToRenderingOrOrderingEntityUsers.ToRendering);

                    order.Status = OrderStatus.Recalled;
                    order.CancelationResone = orderDto.CancelationResone;
                    break;
            }

            // Step 5: Update order and handle additional notifications
            var updatedOrder = await _ordersUnitOfWork.UpdateAsync(order);

            if (order.OrderedEntityId == serviceEntityId && updatedOrder.Status == OrderStatus.PendingRenderApproval)
            {
                var orderTest = await UpdateOrderAsync(orderId, new OrdersForUpdateDto { Status = OrderStatus.Ordered }, ct);
                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Order));
            }

            if (updatedOrder.Status == OrderStatus.PendingRenderApproval)
            {
                var entityUsersEmails = await _entityUserUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                    eu => eu.EntityId == serviceEntityId && eu.IsCertified && eu.IsEnabled && eu.ApplicationUser.EmailConfirmed,
                    eu => eu.ApplicationUser.Email
                );

                if (entityUsersEmails != null && entityUsersEmails.Count > 0)
                {
                    var formattedEmailMessage = string.Format(ResponseMessages.RenderHasNewOrderRequestEmail, updatedOrder.OrderTrackingNumber, orderedEntityName, technicalSupportPhone, supportEmail, MedExchangeCorporateAddress);
                    var emailAddresses = entityUsersEmails.ToArray();
                    var message = new EmailSender(emailAddresses, ResponseMessages.RenderHasNewOrderRequest, formattedEmailMessage, nameof(ResponseMessages.RenderHasNewOrderRequestEmail));
                    var emailResult = await _emailService.SendEmail(message, ToType.RenderingPracticeStaff);
                }

                var formattedNewOrderSMS = string.Format(ResponseMessages.RenderingProviderNewOrderSms, order.OrderTrackingNumber, serviceEntityName);
                await _entityUserService.SendSMSNotificationToPracticeStaff(serviceEntityId, orderId, NotificationReason.InboundOrders, formattedNewOrderSMS, NotificationToRenderingOrOrderingEntityUsers.ToRendering);
            }

            if (updatedOrder.Status == OrderStatus.Recalled)
            {
                var inProgressOrdersCount = await _ordersUnitOfWork.GetInProgressOrdersCountByEntityId(serviceEntityId);
                var entity = await _entityUnitOfWork.ReadByIdAsync(serviceEntityId);
                if (inProgressOrdersCount < entity.MaxOrdersQuantity)
                    entity.IsMaxOrdersExceeded = false;
                await _entityUnitOfWork.UpdateAsync(entity);
            }

            // Final Response
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.Order));
        }

        public async Task<OneOf<NotesForReadDto, AuthResponse, Response>> AddNoteToOrder(Guid orderId,
            NotesForCreateDto notesCreateDto)
        {
            var legalInfo = await _genericService.GetGlobalInfo();
            var MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRecForEntityService = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.Service.EntityId == tokenEntityId);
            var authRecForEntityOrder = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.OrderedEntityId == tokenEntityId);
            if (!authRecForEntityService && !authRecForEntityOrder)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);
            var result = await _genericService.CheckRecordExist(_ordersUnitOfWork, e => e.Id == orderId,
                ResponseMessages.Order, false);
            if (result is not null) return result;

            var userId = _currentUser.GetUserId();

            var oderData = await _ordersUnitOfWork
                .GetSelectedColumnsByCondition(o => o.Id == orderId, o => new
                {
                    orderingEntityId = o.OrderedEntityId,
                    renderingEntityId = o.Service.EntityId,
                    o.OrderTrackingNumber
                });

            var formattedEmailContent = string.Format(ResponseMessages.OrderNewMessageEmail, oderData.OrderTrackingNumber, MedExchangeCorporateAddress);
            var formattedSMSContent = string.Format(ResponseMessages.OrderNewMessageSMS, oderData.OrderTrackingNumber);

            try
            {
                if (!notesCreateDto.isOrderingMode && authRecForEntityService)
                {
                    // send notification to ordering provider entity users
                    await _entityUserService.SendEmailToPracticeStaff(oderData.orderingEntityId, ResponseMessages.OrderNewMessage, formattedEmailContent, nameof(ResponseMessages.OrderNewMessageEmail), orderId, NotificationReason.InboundOrderMessage, NotificationToRenderingOrOrderingEntityUsers.ToOrdering);

                    await _entityUserService.SendSMSNotificationToPracticeStaff(oderData.orderingEntityId, orderId, NotificationReason.InboundOrderMessage, formattedSMSContent, NotificationToRenderingOrOrderingEntityUsers.ToOrdering);
                }
                else if (notesCreateDto.isOrderingMode && authRecForEntityOrder)
                {
                    // send notification to rendering provider entity users
                    await _entityUserService.SendEmailToPracticeStaff(oderData.renderingEntityId, ResponseMessages.OrderNewMessage, formattedEmailContent, nameof(ResponseMessages.OrderNewMessageEmail), orderId, NotificationReason.InboundOrderMessage, NotificationToRenderingOrOrderingEntityUsers.ToRendering);

                    await _entityUserService.SendSMSNotificationToPracticeStaff(oderData.renderingEntityId, orderId, NotificationReason.InboundOrderMessage, formattedSMSContent, NotificationToRenderingOrOrderingEntityUsers.ToRendering);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending order new message notification");
            }

            if (userId is not null)
            {
                notesCreateDto.SendBy = userId;
                var note = notesCreateDto.Adapt<Common.Entities.Notes>();
                note.OrderId = orderId;
                var createdNote = await _notesUnitOfWork.CreateAsync(note);
                var noteForReadDto = createdNote.Adapt<NotesForReadDto>();
                noteForReadDto.CreatedAt = noteForReadDto.CreatedAt.HasValue ? DateTime.SpecifyKind(noteForReadDto.CreatedAt.Value, DateTimeKind.Utc) : null;

                return noteForReadDto;
            }

            return new AuthResponse
            {
                Status = ResponseMessages.Error,
                Message = ResponseMessages.AuthenticationRequired,
                IsAuthenticated = false
            };
        }

        public async Task<OneOf<List<NotesForReadDto>, Response>> GetNotesByOrderId(Guid orderId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRecForEntityService = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.Service.EntityId == tokenEntityId);
            var authRecForEntityOrder = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.OrderedEntityId == tokenEntityId);
            if (!authRecForEntityService && !authRecForEntityOrder)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);
            var result = await _genericService.CheckRecordExist(_ordersUnitOfWork, e => e.Id == orderId,
                ResponseMessages.Order, false);
            if (result is not null) return result;

            var notesReadDtos = await GetAndAdaptNotes(orderId);

            return notesReadDtos;
        }

        private async Task<Response> OrderStatusChecks(Common.Entities.Orders order, OrderStatus status)
        {
            var currentOrderStatus = order.Status;
            switch (currentOrderStatus)
            {
                case OrderStatus.PendingProviderApproval:
                    if (status != OrderStatus.Denied && status != OrderStatus.PendingPayment)
                        return await _genericService.CreateResponse(ResponseMessages.Error,
                            ResponseMessages.CurrentOrderStatus);
                    break;

                case OrderStatus.PendingPayment:
                    if (status != OrderStatus.CancelledByOrderingProvider)
                        return await _genericService.CreateResponse(ResponseMessages.Error,
                            ResponseMessages.CurrentOrderStatus);
                    break;

                case OrderStatus.PendingRenderApproval:
                    if (status != OrderStatus.CancelledHoldByOrderProvider &&
                        status != OrderStatus.CancelledHoldByRenderProvider && status != OrderStatus.Ordered)
                        return await _genericService.CreateResponse(ResponseMessages.Error,
                            ResponseMessages.CurrentOrderStatus);
                    break;

                case OrderStatus.Ordered:
                    if (status < OrderStatus.Scheduled && status > OrderStatus.Cancelled)
                        return await _genericService.CreateResponse(ResponseMessages.Error,
                            ResponseMessages.CurrentOrderStatus);
                    if (status == OrderStatus.Scheduled && order.ServiceType == ServiceType.WalkIn)
                        return await _genericService.CreateResponse(ResponseMessages.Error,
                            ResponseMessages.CurrentOrderStatus);
                    if (status == OrderStatus.Resulted && order.ServiceType == ServiceType.Scheduled)
                        return await _genericService.CreateResponse(ResponseMessages.Error,
                            ResponseMessages.CurrentOrderStatus);
                    break;

                case OrderStatus.Scheduled:
                    if (status < OrderStatus.Scheduled && status > OrderStatus.Resulted)
                        return await _genericService.CreateResponse(ResponseMessages.Error,
                            ResponseMessages.CurrentOrderStatus);
                    break;

                case OrderStatus.Resulted:
                    var result = await _genericService.CheckRecordExist(_paymentProcessingUnitOfWork,
                        pp => pp.OrderId == order.Id && pp.Status == PaymentProcessingStatus.Completed,
                        ResponseMessages.CurrentOrderStatus, true);
                    if (result is not null)
                        return await _genericService.CreateResponse(ResponseMessages.Error,
                            ResponseMessages.CurrentOrderStatus);
                    break;

                default:
                    return await _genericService.CreateResponse(ResponseMessages.Error,
                        ResponseMessages.CurrentOrderStatus);
            }

            return null;
        }

        /// <summary>
        /// Enrich orders with ordering provider image, user names, archive/cancel info, and payment status.
        /// </summary>
        private async Task<OneOf<List<OrdersForReadDto>, Response>> AssigningOrderingProviderImageAndName(
            List<OrdersForReadDto> ordersReadDtos, bool isRenderingView = false)
        {
            for (int i = 0; i < ordersReadDtos.Count; i++)
            {
                var order = ordersReadDtos[i];

                order.OrderedDate = DateTime.SpecifyKind(order.OrderedDate, DateTimeKind.Utc);
                order.ScheduledDate = order.ScheduledDate != null ? DateTime.SpecifyKind((DateTime)order.ScheduledDate, DateTimeKind.Utc) : null;
                order.ArchievedAt = order.ArchievedAt != null ? DateTime.SpecifyKind((DateTime)order.ArchievedAt, DateTimeKind.Utc) : null;

                // ----------------------------------------------
                // Step 1: Check if any notes exist for the order
                // ----------------------------------------------
                var notesExist = await _notesUnitOfWork.IsRecordExistByExpressionAsync(n => n.OrderId == order.Id);
                if (notesExist) order.HasNotes = true;

                // ----------------------------------------------
                // Step 2: Normalize specific cancelled statuses
                // ----------------------------------------------
                if (order.Status == OrderStatus.CancelledHoldByOrderProvider)
                    order.Status = OrderStatus.CancelledByOrderingProvider;

                if (order.Status == OrderStatus.CancelledHoldByRenderProvider)
                    order.Status = OrderStatus.Cancelled;

                // ----------------------------------------------
                // Step 3: Get OrderedBy display name if GUID is valid
                // ----------------------------------------------
                if (Guid.TryParse(order.OrderedBy, out Guid orderedByGuid))
                {
                    var orderedByResult = await _genericService.GetUserNameById(order.OrderedBy);
                    order.OrderedBy = orderedByResult.IsT0 ? orderedByResult.AsT0 : null;
                }

                // ----------------------------------------------
                // Step 4: Get CancelledBy display name
                // ----------------------------------------------
                if (!string.IsNullOrEmpty(order.CancelledBy))
                {
                    var cancelledByResult = await _genericService.GetUserNameById(order.CancelledBy);
                    order.CancelledBy = cancelledByResult.IsT0 ? cancelledByResult.AsT0 : null;
                }

                // ----------------------------------------------
                // Step 5: Get ArchievedBy display name
                // ----------------------------------------------
                if (!string.IsNullOrEmpty(order.ArchievedBy))
                {
                    var archievedByResult = await _genericService.GetUserNameById(order.ArchievedBy);
                    order.ArchievedBy = archievedByResult.IsT0 ? archievedByResult.AsT0 : null;
                }

                // ----------------------------------------------
                // Step 6: Get AssignedProviderName display name
                // ----------------------------------------------
                if (!string.IsNullOrEmpty(order.AssignedProviderId))
                {
                    var assignedProviderResult = await _genericService.GetUserNameById(order.AssignedProviderId);
                    order.AssignedProviderName = assignedProviderResult.IsT0 ? assignedProviderResult.AsT0 : null;
                }

                // ----------------------------------------------
                // Step 7: Get PaymentProcessing status to check for expiry
                // ----------------------------------------------
                var orderPaymentStatus = await _paymentProcessingUnitOfWork
                    .GetSelectedColumnsByCondition(pp => pp.OrderId == order.Id, pp => pp.Status);

                if (orderPaymentStatus == PaymentProcessingStatus.Expired)
                    order.IsExpired = true;

                if (orderPaymentStatus == PaymentProcessingStatus.Completed && isRenderingView)
                    order.Status = OrderStatus.Completed;
            }

            return ordersReadDtos;
        }


        private async Task<OneOf<List<OrderFiles>, Response>> HandleOrderStatus(
            OrdersForUpdateDto orderDto,
            Guid existingOrderId,
            Common.Entities.Orders order,
            CancellationToken ct)
        {
            var createdOrderResultFiles = new List<OrderFiles>();

            // Check if the order already has result files
            var orderHasResultFiles = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                o => o.Id == order.Id,
                o => o.OrderFiles.Any(of => of.Type == OrderFilesTypes.Result));

            var stripeOrderId = new StripeTransactionsForUpdateLinkStatusDto
            {
                OrderId = order.Id
            };

            // Get entity certificate for encryption
            var entityId = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                o => o.Id == existingOrderId,
                o => o.Service.EntityId);
            var entityCertificate = _encryptionService.ReadCertificate(entityId.ToString());

            switch (orderDto.Status)
            {
                case OrderStatus.Ordered:
                    // If already ordered and result files are provided
                    if (order.Status == OrderStatus.Ordered && orderDto.ResultFiles is not null)
                    {
                        var orderServiceType = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                            o => o.Id == order.Id,
                            o => o.Service.ServiceType);

                        if (orderServiceType == ServiceType.WalkIn)
                        {
                            var orderResultFiles = await UploadOrderFilesAsync(orderDto.ResultFiles, existingOrderId, true);

                            order.AccountEncounterIdentifier = string.IsNullOrEmpty(orderDto.AccountEncounterIdentifierRecord)
                                ? null
                                : _encryptionService.Encrypt(entityCertificate.GetRSAPublicKey(), orderDto.AccountEncounterIdentifierRecord);

                            await AddPatientMrn(order, orderDto);
                            await _ordersUnitOfWork.UpdateAsync(order);

                            if (orderResultFiles.IsT1) return orderResultFiles.AsT1;

                            createdOrderResultFiles = await _orderFilesUnitOfWork.AddRangeAsync(orderResultFiles.AsT0);
                        }
                    }
                    // If status is moving from PendingRenderApproval to Ordered
                    else if (order.Status == OrderStatus.PendingRenderApproval)
                    {
                        await _stripeTransactionsService.CaptureStripeTransactions(stripeOrderId, ct);
                    }
                    break;

                case OrderStatus.CancelledHoldByRenderProvider:
                    // Handle cancellation by render provider
                    order.CancelledBy = _currentUser.GetUserId();
                    await _stripeTransactionsService.CancelStripeTransactions(stripeOrderId, ct);
                    break;

                case OrderStatus.Scheduled:
                    // If scheduled again with result files
                    if (order.Status == OrderStatus.Scheduled && orderDto.ResultFiles is not null)
                    {
                        orderDto.ScheduledDate = order.ScheduledDate;

                        var orderResultFiles = await UploadOrderFilesAsync(orderDto.ResultFiles, existingOrderId, true);
                        if (orderResultFiles.IsT1) return orderResultFiles.AsT1;

                        await AddPatientMrn(order, orderDto);

                        order.AccountEncounterIdentifier = string.IsNullOrEmpty(orderDto.AccountEncounterIdentifierRecord)
                            ? null
                            : _encryptionService.Encrypt(entityCertificate.GetRSAPublicKey(), orderDto.AccountEncounterIdentifierRecord);

                        await _ordersUnitOfWork.UpdateAsync(order);

                        createdOrderResultFiles = await _orderFilesUnitOfWork.AddRangeAsync(orderResultFiles.AsT0);
                    }
                    // If result files are not yet uploaded
                    else if (!orderHasResultFiles)
                    {
                        var renderedLocations = await _orderRenderedLocationsUnitOfWork.ReadRecordsByExpressionAsync(
                            orl => orl.OrderId == order.Id);

                        foreach (var item in renderedLocations)
                        {
                            item.IsSelectedByRenderProvider = orderDto.SelectedLocationsByRender.Contains(item.LocationId);
                        }

                        await AddPatientMrn(order, orderDto);
                        await _orderRenderedLocationsUnitOfWork.UpdateRangeAsync(renderedLocations);
                    }
                    break;

                case OrderStatus.Cancelled:
                    // Cancel from rendering side
                    stripeOrderId.RefundPartial = order.HasNonRefundableItems & !orderDto.ForceRefund;

                    var orderBillableItems = await _orderBillableItemsUnitOfWork.GetOrderBillableItemsData(order.Id);

                    var orderRefundableAmount = order.HasNonRefundableItems == true ? order.Charge - orderBillableItems.Where(
                        obi => obi.BillableItemHistory.Classification == Classification.NonRefundableSupplyBillableItem
                    ).Sum(
                        ob => ob.UnitCharged * ob.BillableItemUnits
                    ) : 0;

                    order.CancelledBy = _currentUser.GetUserId();
                    orderDto.ScheduledDate = null;
                    orderDto.ResultFiles = null;

                    await _stripeTransactionsService.RefundStripeTransactions(stripeOrderId, orderRefundableAmount, ct);

                    // Send notifications
                    var legalInfo = await _genericService.GetGlobalInfo();
                    var technicalSupportPhone = legalInfo.TechnicalSupportPhoneNumber;
                    var supportEmail = legalInfo.SupportEmail;
                    string MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

                    var orderedEntityName = await _entityUnitOfWork.GetSelectedColumnsByCondition(
                        e => e.Id == order.OrderedEntityId,
                        e => e.Name);

                    var formattedEmailContent = string.Format(
                        ResponseMessages.CanceledOrderContent,
                        orderedEntityName,
                        order.OrderTrackingNumber,
                        orderDto.CancelationResone,
                        MedExchangeCorporateAddress);

                    await _entityUserService.SendEmailToPracticeStaff(
                        order.OrderedEntityId,
                        ResponseMessages.CanceledOrder,
                        formattedEmailContent,
                        nameof(ResponseMessages.CanceledOrderContent),
                        order.Id,
                        NotificationReason.OrderCancellation,
                        NotificationToRenderingOrOrderingEntityUsers.ToOrdering);

                    var patientInfo = await GetPatientInfo(order);

                    var formattedEmailContentForPatient = string.Format(
                        ResponseMessages.CanceledOrderContentForPatient,
                        patientInfo.Name,
                        order.OrderTrackingNumber,
                        orderDto.CancelationResone,
                        technicalSupportPhone,
                        supportEmail,
                        MedExchangeCorporateAddress);

                    await SendEmailToPatient(
                        patientInfo.Email,
                        ResponseMessages.CanceledOrder,
                        formattedEmailContentForPatient,
                        nameof(ResponseMessages.CanceledOrderContentForPatient));
                    break;

                case OrderStatus.Resulted:
                    // Result is ready, mark timestamp
                    orderDto.ScheduledDate = order.ScheduledDate;
                    orderDto.ResultedAt = DateTime.UtcNow;

                    order.AccountEncounterIdentifier = string.IsNullOrEmpty(orderDto.AccountEncounterIdentifierRecord)
                        ? null
                        : _encryptionService.Encrypt(entityCertificate.GetRSAPublicKey(), orderDto.AccountEncounterIdentifierRecord);

                    await _ordersUnitOfWork.UpdateAsync(order);

                    if (orderDto.ResultFiles is not null)
                    {
                        var orderResultFiles = await UploadOrderFilesAsync(orderDto.ResultFiles, existingOrderId, true);
                        if (orderResultFiles.IsT1) return orderResultFiles.AsT1;

                        createdOrderResultFiles = await _orderFilesUnitOfWork.AddRangeAsync(orderResultFiles.AsT0);
                    }

                    await AddPatientMrn(order, orderDto);

                    // Handle payment processing state
                    var paymentProcessing = await _genericService.GetRecordExist(
                        _paymentProcessingUnitOfWork,
                        e => e.OrderId == order.Id);

                    if (paymentProcessing.IsT1) return paymentProcessing.AsT1;

                    if (paymentProcessing.IsT0)
                    {
                        paymentProcessing.AsT0.Status = PaymentProcessingStatus.Claim;
                        paymentProcessing.AsT0.Type = PaymentProcessingLogTypes.Claim;
                        await _paymentProcessingUnitOfWork.UpdateAsync(paymentProcessing.AsT0);
                    }

                    await _stripeTransactionsService.CreatePaymentProcessingLog(
                        paymentProcessing.AsT0.Status,
                        paymentProcessing.AsT0.Id,
                        PaymentProcessingLogTypes.Claim,
                        PaymentProcessingLogNotes.Claim);
                    break;
            }

            return createdOrderResultFiles;
        }

        private async Task NotifyEntityUsersAboutOrderTracking(Guid entityId, Notification notification)
        {
            var entityUsersConnectionsIds = await _entityUserService.GetEntityUsersConnectionIds(entityId);
            foreach (var connectionId in entityUsersConnectionsIds)
                await _notify.Clients.Client(connectionId).NotifyOrderTracking(notification);
        }

        private async Task<OneOf<List<OrderFiles>, Response>> UploadOrderFilesAsync(List<FileUploadDto> uploadedFiles,
            Guid existingOrderId, bool isResult)
        {
            var uploadFiles = new List<FileUploadForReadDto>();

            for (int i = 0; i < uploadedFiles.Count; i++)
            {
                var rf = uploadedFiles[i];

                var result = await _fileService.UploadFileAsync(rf, false);

                if (result.IsT1)
                    return result.AsT1;

                uploadFiles.Add(result.AsT0);
            }

            var orderData = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == existingOrderId,
                    o => new { o.OrderedEntityId, o.Service.EntityId });
            var orderedEntityId = orderData.OrderedEntityId;
            var serviceEntityId = orderData.EntityId;

            var entityCertificate = new X509Certificate2();
            try
            {
                entityCertificate = isResult
                    ? _encryptionService.ReadCertificate(orderedEntityId.ToString())
                    : _encryptionService.ReadCertificate(serviceEntityId.ToString());
            }
            catch (Exception ex)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
            }

            var orderFiles = uploadFiles.Select(uploadedFile => new OrderFiles
            {
                OrderId = existingOrderId,
                FileId = _encryptionService.Encrypt(entityCertificate.GetRSAPublicKey(), uploadedFile.Id.ToString()),
                Type = isResult ? OrderFilesTypes.Result : OrderFilesTypes.Attachment
            }).ToList();
            return orderFiles;
        }

        private async Task<OrdersForReadDto> AdaptAndUpdateOrder(OrdersForUpdateDto orderDto, Guid existingOrderId,
            Common.Entities.Orders order)
        {
            var scheduledDate = order.ScheduledDate;
            var orderHasResultFiles = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == order.Id, o => o.OrderFiles.Any(o => o.Type == OrderFilesTypes.Result));
            var entityId = await _ordersUnitOfWork
                .GetSelectedColumnsByCondition(o => o.Id == existingOrderId, o => o.Service.EntityId);
            var entity = await _entityUnitOfWork.ReadByIdAsync(entityId);
            var generalSettingsDto = await _entitySettingsUnitOfWork.GetGeneralSettings(entityId);
            orderDto.RenderProviderTimeZone = generalSettingsDto.DefaultTimeZone;
            orderDto.Adapt(order);
            order.Id = existingOrderId;
            await _ordersUnitOfWork.UpdateAsync(order);
            var notification = new Notification();
            var orderNotificstion = new BellNotifications();

            var legalInfo = await _genericService.GetGlobalInfo();
            var technicalSupportPhone = legalInfo.TechnicalSupportPhoneNumber;
            var supportEmail = legalInfo.SupportEmail;
            string MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

            var inProgressOrdersCount = await _ordersUnitOfWork.GetInProgressOrdersCountByEntityId(entityId);

            if (orderDto.Status == OrderStatus.CancelledHoldByRenderProvider)
            {
                orderNotificstion.OrderId = existingOrderId;
                await _notificationsUnitOfWork.CreateAsync(orderNotificstion);
                notification.NotifyTo = order.OrderedEntityId.ToString();
                notification.View = Constants.Ordering;
                await NotifyEntityUsersAboutOrderTracking(order.OrderedEntityId, notification);
                var orderedEntityName = await _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id == order.OrderedEntityId, e => e.Name);
                var formattedEmailContent = string.Format(ResponseMessages.CanceledOrderContent, orderedEntityName, order.OrderTrackingNumber, orderDto.CancelationResone, MedExchangeCorporateAddress);
                await _entityUserService.SendEmailToPracticeStaff(order.OrderedEntityId, ResponseMessages.CanceledOrder, formattedEmailContent, nameof(ResponseMessages.CanceledOrderContent), order.Id, NotificationReason.OrderCancellation, NotificationToRenderingOrOrderingEntityUsers.ToOrdering);
            }
            
            if (orderDto.Status == OrderStatus.Ordered && !orderHasResultFiles)
            {
                orderNotificstion.OrderId = existingOrderId;
                await _notificationsUnitOfWork.CreateAsync(orderNotificstion);
                notification.NotifyTo = order.OrderedEntityId.ToString();
                notification.View = Constants.Ordering;
                await NotifyEntityUsersAboutOrderTracking(order.OrderedEntityId, notification);
                if (entity.MaxOrdersQuantity > 0 && inProgressOrdersCount >= entity.MaxOrdersQuantity)
                    entity.IsMaxOrdersExceeded = true;
                await _entityUnitOfWork.UpdateAsync(entity);

                if (order.ServiceType == ServiceType.WalkIn)
                {
                    var serviceEntityData = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == order.Id,
                    o => new { o.Service.EntityId, ServiceName = o.Service.Name });
                    var entityCertificate = _encryptionService.ReadCertificate(serviceEntityData.EntityId.ToString());
                    var patientPhoneNumber = order.PatientPhoneNumber != null
                        ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientPhoneNumber)
                        : null;
                    var patientEmail = order.PatientEmail != null
                        ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientEmail)
                        : null;
                    var patientName = order.PatientName != null
                        ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientName)
                        : null;
                    var patientDOB = order.PatientDOB != null
                        ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientDOB)
                        : null;
                    if (patientEmail is not null)
                    {
                        var sendCheckInPass = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == order.Id, o => o.Service.SendCheckInPass);

                        if (sendCheckInPass)
                        {
                            var pdfFilePathResult = await CreateOrderCheckInPass(entityCertificate, order.Id, new PatientReadDto { DateOfBirth = patientDOB, Name = patientName }, false);
                            if (pdfFilePathResult.IsT0)
                            {
                                var checkInPassFile = pdfFilePathResult.AsT0;
                                var checkInPassDiv = "<div style=\"text-align:left\">Please find your Check-In Pass attached to this email. You will need to present it at the time of service.</div>";
                                var baseEmailContent = string.Format(
                                    ResponseMessages.RenderHasAcceptedOrderRequestEmail,
                                    patientName,
                                    serviceEntityData.ServiceName,
                                    order.OrderTrackingNumber,
                                    checkInPassDiv,
                                    MedExchangeCorporateAddress
                                );
                                var patientMessage = new EmailSender(
                                    new string[] { patientEmail },
                                    ResponseMessages.RenderHasAcceptedOrderRequest,
                                    baseEmailContent,
                                    nameof(ResponseMessages.RenderHasAcceptedOrderRequestEmail)
                                );
                                patientMessage.Attachments.Add(new Attachment
                                {
                                    FilePath = checkInPassFile.FilePath,
                                    FileName = checkInPassFile.Name,
                                    ContentType = "application/pdf"
                                });
                                var emailResult = await _emailService.SendEmail(patientMessage, ToType.Patient);
                            }
                        }
                        else
                        {
                            var baseEmailContent = string.Format(
                                 ResponseMessages.RenderHasAcceptedOrderRequestEmail,
                                 patientName,
                                 serviceEntityData.ServiceName,
                                 order.OrderTrackingNumber,
                                 "",
                                 MedExchangeCorporateAddress
                                 );
                            var patientMessage = new EmailSender(
                                new string[] { patientEmail },
                                ResponseMessages.RenderHasAcceptedOrderRequest,
                                baseEmailContent,
                                nameof(ResponseMessages.RenderHasAcceptedOrderRequestEmail)
                            );
                            var emailResult = await _emailService.SendEmail(patientMessage, ToType.Patient);
                        }

                        try
                        {
                            var serviceDocumentsToPatient = await _entityDocumentService.SendOrderDocuments(order.Id);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(e.Message);
                        }

                        var hashedNumber = await _genericService.HashMd5Value(patientPhoneNumber);
                        var patient = await _patientsUnitOfWork.ReadRecordByExpressionAsync(p => p.PhoneNumber == hashedNumber);
                        if (patientPhoneNumber is not null)
                        {
                            if ((patient != null && patient.TwilioOptedIn) || (patient == null))
                            {
                                var formattedPatientSMS = string.Format(ResponseMessages.RenderHasAcceptedOrderRequestSms, serviceEntityData.ServiceName, order.OrderTrackingNumber);
                                var smsData = new SmsData { ToPhoneNumber = patientPhoneNumber };
                                var smsResult = await _twilioSmsService.SendSms(smsData, formattedPatientSMS, SmsReceiver.Patient);

                                if (!smsResult.IsT0 || smsResult.AsT0.Status != ResponseMessages.Disabled)
                                {
                                    TransmissionStatus finalStatus;
                                    string? sid = null;
                                    string? errorMessage = null;

                                    if (smsResult.IsT0)
                                    {
                                        var response = smsResult.AsT0;
                                        finalStatus = TransmissionStatus.Failed;
                                        errorMessage = response.Message;
                                    }
                                    else if (smsResult.IsT1)
                                    {
                                        sid = smsResult.AsT1;
                                        finalStatus = TransmissionStatus.Sending;
                                    }
                                    else
                                    {
                                        finalStatus = TransmissionStatus.Failed;
                                        errorMessage = "Unknown SMS result";
                                    }

                                    var smsNotificationAuditLogDto = new NotificationAuditLogForCreateDto
                                    {
                                        FromName = ResponseMessages.System,
                                        FromEmailOrPhoneNumber = _twilioSmsService.GetTwilioPhoneNumber(),
                                        ToType = ToType.Patient,
                                        NotificationsType = NotificationsTypes.SMS,
                                        Status = finalStatus,
                                        TwilioSmsSid = sid,
                                        TransmissionError = errorMessage,
                                        MessageTitle = ResponseMessages.RenderHasAcceptedOrderRequest,
                                        MessageContents = formattedPatientSMS,
                                        ToEmailsOrPhoneNumber = new List<NotificationAuditLogRecipientEmailOrPhoneNumberDto>
                                        {
                                            new NotificationAuditLogRecipientEmailOrPhoneNumberDto
                                            {
                                                EmailOrPhoneNumber = patientPhoneNumber
                                            }
                                        }
                                    };

                                    await _notificationAuditLogUnitOfWork.LogNotificationAsync(smsNotificationAuditLogDto);
                                }

                                if (patient == null)
                                {
                                    var newPatient = new Common.Entities.Patients
                                    {
                                        PhoneNumber = hashedNumber,
                                        TwilioOptedIn = true,
                                        OrderId = order.Id,
                                    };
                                    await _patientsUnitOfWork.CreateAsync(newPatient);
                                }
                                else
                                {
                                    patient.OrderId = order.Id;
                                    await _patientsUnitOfWork.UpdateAsync(patient);
                                }
                            }
                        }
                    }
                }
            }

            if (orderDto.Status == OrderStatus.Cancelled || orderDto.Status == OrderStatus.Resulted)
            {
                if (inProgressOrdersCount < entity.MaxOrdersQuantity)
                    entity.IsMaxOrdersExceeded = false;
                await _entityUnitOfWork.UpdateAsync(entity);
            }

            if (orderDto.Status == OrderStatus.Scheduled && !orderHasResultFiles)
            {
                var serviceEntityData = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == order.Id,
                    o => new { o.Service.EntityId, ServiceName = o.Service.Name });
                var entityCertificate = _encryptionService.ReadCertificate(serviceEntityData.EntityId.ToString());
                var patientPhoneNumber = order.PatientPhoneNumber != null
                    ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientPhoneNumber)
                    : null;
                var patientEmail = order.PatientEmail != null
                    ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientEmail)
                    : null;
                var patientName = order.PatientName != null
                    ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientName)
                    : null;
                var patientDOB = order.PatientDOB != null
                    ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientDOB)
                    : null;
                DateTime scheduledOrderDate = order.ScheduledDate.Value;
                var timeZone = string.Empty;
                if (!order.RenderProviderTimeZone.IsNullOrEmpty())
                {
                    TimeZoneInfo renderProviderTimeZone = TZConvert.GetTimeZoneInfo(generalSettingsDto.DefaultTimeZone);
                    scheduledOrderDate = TimeZoneInfo.ConvertTimeFromUtc(scheduledOrderDate, renderProviderTimeZone);
                    timeZone = $"({renderProviderTimeZone.DisplayName})";
                }
                var formattedOrderLocations = string.Empty;
                var orderStatus = scheduledDate == null
                            ? "scheduled"
                            : "rescheduled";
                if (patientEmail is not null)
                {
                    var orderRenderedLocations = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                        o => o.Id == order.Id,
                        o => o.OrderRenderedLocations.Where(orl => orl.IsSelectedByRenderProvider)
                            .Select(orl => orl.Location.Address));
                    var orderLocations = orderRenderedLocations.Select((address, index) =>
                        $"{address.ToString()}"
                    ).ToList();

                    formattedOrderLocations = string.Join(" <br/>", orderLocations);

                    var sendCheckInPass = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == order.Id, o => o.Service.SendCheckInPass);
                    if (sendCheckInPass)
                    {
                        var pdfFilePathResult = await CreateOrderCheckInPass(entityCertificate, order.Id,
                            new PatientReadDto { DateOfBirth = patientDOB, Name = patientName }, scheduledDate == null ? false : true);

                        if (pdfFilePathResult.IsT0)
                        {
                            var checkInPassFile = pdfFilePathResult.AsT0;
                            var checkInPassDiv = "<div style=\"text-align:left\">Please find your Check-In Pass attached to this email. You will need to present it at the time of service.</div>";
                            var baseEmailContent = string.Format(
                                 ResponseMessages.OrderHasBeenScheduledPatientEmail,
                                 patientName,
                                 serviceEntityData.ServiceName,
                                 order.OrderTrackingNumber,
                                 orderStatus,
                                 scheduledOrderDate.ToString("MM/dd/yyyy"),
                                 scheduledOrderDate.ToString("hh:mm tt"),
                                 formattedOrderLocations,
                                 timeZone,
                                 technicalSupportPhone,
                                 supportEmail,
                                 MedExchangeCorporateAddress
                             );
                            var patientMessage = new EmailSender(
                                new string[] { patientEmail },
                                scheduledDate == null
                                    ? ResponseMessages.OrderHasBeenScheduled
                                    : ResponseMessages.OrderHasBeenRescheduled,
                                baseEmailContent,
                                nameof(ResponseMessages.OrderHasBeenScheduledPatientEmail)
                                );
                            patientMessage.Attachments.Add(new Attachment
                            {
                                FilePath = checkInPassFile.FilePath,
                                FileName = checkInPassFile.Name,
                                ContentType = "application/pdf"
                            });
                            var emailResult = await _emailService.SendEmail(patientMessage, ToType.Patient);
                        }
                    }
                    else
                    {
                        var baseEmailContent = string.Format(
                             ResponseMessages.OrderHasBeenScheduledPatientEmail,
                             patientName,
                             serviceEntityData.ServiceName,
                             order.OrderTrackingNumber,
                             orderStatus,
                             scheduledOrderDate.ToString("MM/dd/yyyy"),
                             scheduledOrderDate.ToString("hh:mm tt"),
                             formattedOrderLocations,
                             timeZone,
                             technicalSupportPhone,
                             supportEmail,
                             MedExchangeCorporateAddress

                         );

                        var patientMessage = new EmailSender(
                            new string[] { patientEmail },
                            scheduledDate == null
                                ? ResponseMessages.OrderHasBeenScheduled
                                : ResponseMessages.OrderHasBeenRescheduled,
                            baseEmailContent,
                            nameof(ResponseMessages.OrderHasBeenScheduledPatientEmail)
                            );

                        var emailResult = await _emailService.SendEmail(patientMessage, ToType.Patient);
                    }
                    var hashedNumber = await _genericService.HashMd5Value(patientPhoneNumber);
                    var patient = await _patientsUnitOfWork.ReadRecordByExpressionAsync(p => p.PhoneNumber == hashedNumber);
                    if (patientPhoneNumber is not null)
                    {
                        if ((patient != null && patient.TwilioOptedIn) || (patient == null))
                        {
                            var formattedPatientSMS = string
                                .Format(ResponseMessages.OrderHasBeenScheduledSms,
                                    order.OrderTrackingNumber,
                                    orderStatus,
                                    scheduledOrderDate.ToString("MM/dd/yyyy"),
                                    scheduledOrderDate.ToString("hh:mm tt"),
                                    timeZone,
                                    formattedOrderLocations);

                            var smsData = new SmsData { ToPhoneNumber = patientPhoneNumber };
                            var smsResult = await _twilioSmsService.SendSms(smsData, formattedPatientSMS, SmsReceiver.Patient);

                            if (!smsResult.IsT0 || smsResult.AsT0.Status != ResponseMessages.Disabled)
                            {
                                TransmissionStatus finalStatus;
                                string? sid = null;
                                string? errorMessage = null;

                                if (smsResult.IsT0)
                                {
                                    var response = smsResult.AsT0;
                                    finalStatus = TransmissionStatus.Failed;
                                    errorMessage = response.Message;
                                }
                                else if (smsResult.IsT1)
                                {
                                    sid = smsResult.AsT1;
                                    finalStatus = TransmissionStatus.Sending;
                                }
                                else
                                {
                                    finalStatus = TransmissionStatus.Failed;
                                    errorMessage = "Unknown SMS result";
                                }

                                var smsNotificationAuditLogDto = new NotificationAuditLogForCreateDto
                                {
                                    FromName = ResponseMessages.System,
                                    FromEmailOrPhoneNumber = _twilioSmsService.GetTwilioPhoneNumber(),
                                    ToType = ToType.Patient,
                                    NotificationsType = NotificationsTypes.SMS,
                                    Status = finalStatus,
                                    TwilioSmsSid = sid,
                                    TransmissionError = errorMessage,
                                    MessageTitle = scheduledDate == null
                                                    ? ResponseMessages.OrderHasBeenScheduled
                                                    : ResponseMessages.OrderHasBeenRescheduled,
                                    MessageContents = formattedPatientSMS,
                                    ToEmailsOrPhoneNumber = new List<NotificationAuditLogRecipientEmailOrPhoneNumberDto>
                                    {
                                        new NotificationAuditLogRecipientEmailOrPhoneNumberDto
                                        {
                                            EmailOrPhoneNumber = patientPhoneNumber
                                        }
                                    }
                                };

                                await _notificationAuditLogUnitOfWork.LogNotificationAsync(smsNotificationAuditLogDto);
                            }


                            if (patient == null)
                            {
                                var newPatient = new Common.Entities.Patients
                                {
                                    PhoneNumber = hashedNumber,
                                    TwilioOptedIn = true,
                                    OrderId = order.Id,
                                };
                                await _patientsUnitOfWork.CreateAsync(newPatient);
                            }
                            else
                            {
                                patient.OrderId = order.Id;
                                await _patientsUnitOfWork.UpdateAsync(patient);
                            }
                        }
                    }

                    //send service documents to patient
                    if (orderStatus == "scheduled")
                    {
                        try
                        {
                            var serviceDocumentsToPatient = await _entityDocumentService.SendOrderDocuments(order.Id);
                        }
                        catch (Exception e)
                        {
                            _logger.LogError(e.Message);
                        }
                    }
                }
                var userToEmailId = order.OrderType == OrderType.Internal ? order.AssignedProviderId : order.OrderedBy;
                var orderAssignedProviderData = await _userManager
                                                .FindByIdAsync(userToEmailId);
                var orderPracticeName = await _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id == order.OrderedEntityId, e => e.Name);
                var entityUserId = await
                    _entityUserUnitOfWork
                    .GetSelectedColumnsByCondition(eu => eu.ApplicationUserId == userToEmailId && eu.EntityId == order.OrderedEntityId, eu => eu.Id);
                var isEmailEnabled =
                            await _entityUserNotificationsUnitOfWork
                            .IsEmailEnabled(entityUserId, NotificationReason.ScheduledOrders);
                if (orderAssignedProviderData.Email is not null && orderAssignedProviderData.EmailConfirmed && isEmailEnabled)
                {
                    var providerFormattedEmailMessage = string.Format(ResponseMessages.OrderHasBeenScheduledProviderEmail,
                        orderPracticeName,
                        order.OrderTrackingNumber,
                        scheduledOrderDate.ToString("MM/dd/yyyy hh:mm tt"),
                        technicalSupportPhone,
                        supportEmail,
                        MedExchangeCorporateAddress
                        );

                    var providerMessage = new EmailSender(
                        new string[] { orderAssignedProviderData.Email },
                        scheduledDate == null
                            ? ResponseMessages.OrderHasBeenScheduled
                            : ResponseMessages.OrderHasBeenRescheduled,
                        providerFormattedEmailMessage,
                        nameof(ResponseMessages.OrderHasBeenScheduledProviderEmail)
                        );
                    var emailResult = await _emailService.SendEmail(providerMessage, ToType.Provider);
                }

                var checkTwilio = await _twilioSmsService.CheckTwilioServiceStatus();
                if (checkTwilio.Status == "true")
                {
                    var isSMSEnabled =
                            await _entityUserNotificationsUnitOfWork
                            .IsSMSEnabled(entityUserId, NotificationReason.ScheduledOrders);
                    if (orderAssignedProviderData.PhoneNumber is not null &&
                        orderAssignedProviderData.PhoneNumberConfirmed &&
                        orderAssignedProviderData.ReceiveSmsMessages && isSMSEnabled && orderAssignedProviderData.TwilioOptedIn)
                    {
                        var formattedProviderSMS = string
                            .Format(ResponseMessages.OrderHasBeenScheduledSms,
                                order.OrderTrackingNumber,
                                orderStatus,
                                scheduledOrderDate.ToString("MM/dd/yyyy"),
                                scheduledOrderDate.ToString("hh:mm tt"),
                                timeZone,
                                formattedOrderLocations);

                        var smsData = new SmsData { ToPhoneNumber = orderAssignedProviderData.PhoneNumber };
                        var smsResult = await _twilioSmsService.SendSms(smsData, formattedProviderSMS, SmsReceiver.User);

                        if (!smsResult.IsT0 || smsResult.AsT0.Status != ResponseMessages.Disabled)
                        {
                            TransmissionStatus finalStatus;
                            string? sid = null;
                            string? errorMessage = null;

                            if (smsResult.IsT0)
                            {
                                var response = smsResult.AsT0;
                                finalStatus = TransmissionStatus.Failed;
                                errorMessage = response.Message;
                            }
                            else if (smsResult.IsT1)
                            {
                                sid = smsResult.AsT1;
                                finalStatus = TransmissionStatus.Sending;
                            }
                            else
                            {
                                finalStatus = TransmissionStatus.Failed;
                                errorMessage = "Unknown SMS result";
                            }

                            var smsNotificationAuditLogDto = new NotificationAuditLogForCreateDto
                            {
                                FromName = ResponseMessages.System,
                                FromEmailOrPhoneNumber = _twilioSmsService.GetTwilioPhoneNumber(),
                                ToType = ToType.Provider,
                                NotificationsType = NotificationsTypes.SMS,
                                Status = finalStatus,
                                TwilioSmsSid = sid,
                                TransmissionError = errorMessage,
                                MessageTitle = scheduledDate == null
                                                ? ResponseMessages.OrderHasBeenScheduled
                                                : ResponseMessages.OrderHasBeenRescheduled,
                                MessageContents = formattedProviderSMS,
                                ToEmailsOrPhoneNumber = new List<NotificationAuditLogRecipientEmailOrPhoneNumberDto>
                                {
                                    new NotificationAuditLogRecipientEmailOrPhoneNumberDto
                                    {
                                        EmailOrPhoneNumber = orderAssignedProviderData.PhoneNumber
                                    }
                                }
                            };

                            await _notificationAuditLogUnitOfWork.LogNotificationAsync(smsNotificationAuditLogDto);
                        }

                    }
                }
            }

            return new OrdersForReadDto();
        }

        private async Task<PatientInfoDto> GetPatientInfo(Common.Entities.Orders order)
        {
            var entityServiceId = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == order.Id, o => o.Service.EntityId);
            var entityServiceCertificate = _encryptionService.ReadCertificate(entityServiceId.ToString());
            var patientEmail = _encryptionService.Decrypt(entityServiceCertificate.GetRSAPrivateKey(), order.PatientEmail.ToString());
            var patientName = _encryptionService.Decrypt(entityServiceCertificate.GetRSAPrivateKey(), order.PatientName.ToString());
            return new PatientInfoDto { Email = patientEmail, Name = patientName };
        }

        private async Task SendEmailToPatient(string patientEmail, string emailSubject, string emailContent, string nameOf)
        {
            var message = new EmailSender(new string[] { patientEmail }, emailSubject, emailContent, nameOf);
            var emailResult = await _emailService.SendEmail(message, ToType.Patient);
        }

        private async Task<List<NotesForReadDto>> GetAndAdaptNotes(Guid orderId)
        {
            var notes = await _notesUnitOfWork.ReadRecordsByExpressionAsync(n => n.OrderId == orderId);
            var notesReadDtos = notes.Adapt<List<NotesForReadDto>>();

            notesReadDtos.ForEach(n =>
            {
                n.SendBy = _genericService.GetUserNameById(n.SendBy).Result.AsT0;
                n.CreatedAt = n.CreatedAt.HasValue ? DateTime.SpecifyKind(n.CreatedAt.Value, DateTimeKind.Utc) : null;
            });

            return notesReadDtos;
        }

        public async Task<OneOf<ZippedFileDownloadDto, Response>> DownloadOrderFilesByOrderId(Guid orderId,
            bool isResult)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRecForEntityService = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.Service.EntityId == tokenEntityId);
            var authRecForEntityOrder = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.OrderedEntityId == tokenEntityId);
            if (!authRecForEntityService && !authRecForEntityOrder)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);
            var result = await _genericService.GetRecordExist(_ordersUnitOfWork, e => e.Id == orderId);
            if (result.IsT1) return result.AsT1;

            if (isResult && !(result.AsT0.Status == OrderStatus.Resulted))
                return await _genericService.CreateResponse(ResponseMessages.Error,
                    ResponseMessages.OrderDownloadUnavailable);
            var acceptedStatusForAttachmentFiles = new List<int>() { 8, 9, 12, 13 };
            if (!isResult && !acceptedStatusForAttachmentFiles.Contains((int)result.AsT0.Status))
                return await _genericService.CreateResponse(ResponseMessages.Error,
                    ResponseMessages.PatientAttachmentUnavailable);
            var orderFiles = isResult
                ? await _orderFilesUnitOfWork.ReadRecordsByExpressionAsync(of =>
                    of.OrderId == orderId && of.Type == OrderFilesTypes.Result)
                : await _orderFilesUnitOfWork.ReadRecordsByExpressionAsync(of =>
                    of.OrderId == orderId && of.Type == OrderFilesTypes.Attachment);
            var orderResultsids = orderFiles.Select(a => a.FileId).ToList();
            var entityId = isResult
                ? await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.OrderedEntityId)
                : await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.Service.EntityId);
            var entityCertificate = _encryptionService.ReadCertificate(entityId.ToString());
            var decryptedOrderResultsIds = new List<Guid>();
            foreach (var orderResultsid in orderResultsids)
            {
                var decryptedOrderResultsId =
                    Guid.Parse(_encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), orderResultsid));
                decryptedOrderResultsIds.Add(decryptedOrderResultsId);
            }

            var resultFile = await _fileService.DownloadFilesByIds(decryptedOrderResultsIds);
            if (resultFile.IsT1)
                return resultFile.AsT1;

            return resultFile.AsT0;
        }

        private async Task<OneOf<Response, string>> GetUserImage(string userId)
        {
            if (userId == null)
            {
                return "null";
            }

            var user = await _genericService.GetUserById(userId, true);
            if (user.IsT1)
                return user.AsT1;

            if (user.AsT0.UserImage == null)
            {
                return "null";
            }
            else
            {
                var userImagePath = await _fileService.GetFileAsync((Guid)user.AsT0.UserImage);
                if (userImagePath.IsT1)
                    return userImagePath.AsT1;

                return userImagePath.AsT0;
            }
        }

        public async Task<OneOf<int, Response>> GetHoldedOrdersCountByEntityId(Guid entityId)
        {
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId,
                ResponseMessages.Entity, false);
            if (result is not null) return result;
            return await _ordersUnitOfWork.GetHoldedOrdersCountByEntityId(entityId);
        }

        public async Task<OneOf<List<OrderNotificationsDto>, Response>> GetOrdersNotificationsByEntityId(Guid entityId)
        {
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId,
                ResponseMessages.Entity, false);
            if (result is not null) return result;
            return await _ordersUnitOfWork.GetOrdersNotificationsByEntityId(entityId);
        }

        public async Task<OneOf<List<BillableItemFeeCalculationDto>, Response>> BillableItemsFeeCalculation(CalculateBillableItemsFeeDto billableItemsDto)
        {
            var BillableItems = billableItemsDto.BillableItems;
            var serviceEntityId = billableItemsDto.ServiceEntityId;
            var orderedEntityId = billableItemsDto.OrderedEntityId;

            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            if (tokenEntityId != orderedEntityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);

            var billableItemsWithFees = new List<BillableItemFeeCalculationDto>();
            var entityDetails = new PracticeChargeDto();

            var serviceEntity = await _entityUnitOfWork.ReadByIdAsync(serviceEntityId);

            entityDetails = new PracticeChargeDto
            {
                Fees = orderedEntityId == serviceEntityId ? serviceEntity.InternalPracticeFees : serviceEntity.Fees,
                SupplyFees = serviceEntity.SupplyFees,
                MinFees = Math.Min(serviceEntity.InternalPracticeFees, Math.Min(serviceEntity.SupplyFees, serviceEntity.Fees)),
                ServiceChargeCapacity = serviceEntity.ServiceChargeCapacity,
                OrderedEntityId = orderedEntityId
            };

            // Calculate initial fees for all items
            billableItemsWithFees = BillableItems.Select(item =>
                {
                    var feeRate = item.Classification == Classification.ServiceBillableItem
                        ? entityDetails.Fees / 100m
                        : entityDetails.SupplyFees / 100m;

                    var feeAmount = item.ChargeAmount * item.Units * feeRate;

                    return new BillableItemFeeCalculationDto
                    {
                        Item = item,
                        OriginalFeeRate = feeRate,
                        OriginalFeeAmount = feeAmount,
                        AdjustedFeeAmount = feeAmount,
                        AdjustedFeeRate = feeRate
                    };
            }).ToList();

            foreach (var item in billableItemsWithFees)
            {
                item.BillableItemHistoryId = await _billableItemsHistoryUnitOfWork.GetSelectedColumnsByCondition(
                    bih => bih.BillableItemId == item.Item.Id && bih.IsCurrent,
                    bih => bih.Id);
            }

            decimal totalFeeCharge = billableItemsWithFees.Sum(x => x.OriginalFeeAmount);
            bool exceedsServiceChargeCapacity = totalFeeCharge > entityDetails.ServiceChargeCapacity;

            // Redistribute fees if threshold is exceeded
            if (exceedsServiceChargeCapacity)
            {
                decimal overage = totalFeeCharge - entityDetails.ServiceChargeCapacity;
                decimal totalOriginalFees = billableItemsWithFees.Sum(x => x.OriginalFeeAmount);

                foreach (var item in billableItemsWithFees)
                {
                    // Calculate each item's share of the overage (proportional to original fee)
                    decimal overageShare = (item.OriginalFeeAmount / totalOriginalFees) * overage;
                    decimal adjustedFeeAmount = item.OriginalFeeAmount - overageShare;

                    // Calculate new fee rate, enforcing MinFees
                    decimal adjustedFeeRate = adjustedFeeAmount / (item.Item.ChargeAmount * item.Item.Units);
                    adjustedFeeRate = Math.Max(adjustedFeeRate, entityDetails.MinFees / 100m);

                    // Recalculate fee amount with enforced minimum rate
                    adjustedFeeAmount = item.Item.ChargeAmount * item.Item.Units * adjustedFeeRate;

                    item.AdjustedFeeAmount = adjustedFeeAmount;
                    item.AdjustedFeeRate = adjustedFeeRate;
                }
            }

            return billableItemsWithFees;
        }

        private async Task<List<OrderBillableItems>> BuildOrderBillableItemsList(OrdersForCreateDto order, Guid serviceEntityId, Guid orderId)
        {
            var orderBillableItems = new List<OrderBillableItems>();
            var billableItemsWithFees = new List<BillableItemFeeCalculationDto>();

            var billableItemsDto = new CalculateBillableItemsFeeDto
            {
                BillableItems = order.BillableItems,
                ServiceEntityId = serviceEntityId,
                OrderedEntityId = order.OrderedEntityId
            };

            var result = await BillableItemsFeeCalculation(billableItemsDto);

            if (result.IsT0)
            {
                billableItemsWithFees = result.AsT0;
            }

            // Build final list with adjusted fees
            foreach (var item in billableItemsWithFees)
            {
                    orderBillableItems.Add(new OrderBillableItems
                    {
                        OrderId = orderId,
                        BillableItemHistoryId = (Guid)item.BillableItemHistoryId,
                        BillableItemUnits = item.Item.Units,
                        UnitPrice = item.Item.ChargeAmount, // Price without fees
                        UnitCharged = item.Item.ChargeAmount * (1 + item.AdjustedFeeRate) // Price with adjusted fees
                    });
            }

            return orderBillableItems;
        }

        // Entry point for creating an order
        public async Task<OneOf<Guid, Response>> CreateOrderAsync(Guid serviceId, OrdersForCreateDto ordersDto)
        {
            // Validate entity authorization
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            if (tokenEntityId != ordersDto.OrderedEntityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            var userId = _currentUser.GetUserId();

            // Generate next tracking number for the order
            var nextOrderId = await _ordersTrackingNumberUnitOfWork.GetNextOrderTrackingNumberAsync();

            // Business validation checks before creating the order
            var checks = await CreateOrderChecks(serviceId, ordersDto, nextOrderId);
            if (checks.Status == ResponseMessages.Error) return checks;

            // If provider is self-assigned, validate PIN
            if (ordersDto.AssignedProviderId == userId)
            {
                var checkPinCodeDto = new CheckPinCodeDto
                {
                    OrderId = null,
                    PinCode = ordersDto.PinCode
                };
                var pinCode = await CheckUserPinCode(checkPinCodeDto);
                if (pinCode.Status == ResponseMessages.Error)
                    return pinCode;
            }

            // Prepare and enrich order entity
            var preparedOrderResult = await PrepareOrder(ordersDto, nextOrderId, serviceId);
            if (preparedOrderResult.IsT1) return preparedOrderResult.AsT1;
            var order = preparedOrderResult.AsT0;

            // Provider approval logic
            if (order.OrderType == OrderType.External) // ExistingOrderOnFile
            {
                order.ProviderApprovalStatus = ProviderApprovalStatus.Approved;
                order.SignedAt = order.ExistingOrderDate;
            }
            else if (ordersDto.AssignedProviderId == userId) // Provider created the order himself
            {
                order.ProviderApprovalStatus = ProviderApprovalStatus.Approved;
                order.SignedAt = order.OrderedDate;
            }

            // Save the new order to the database
            var createdOrder = await _ordersUnitOfWork.CreateAsync(order);

            // If order is assigned or external, initiate Stripe signature
            if (ordersDto.AssignedProviderId == userId || ordersDto.OrderType == OrderType.External)
                await _stripeTransactionsService.GetDataForSignature(order);

            // Upload and attach order files if provided
            var attachmentResult = await HandleOrderAttachments(ordersDto, createdOrder);
            if (attachmentResult is not null) return attachmentResult;

            // Handle order billable items logic and calculation
            await HandleBillableItems(ordersDto, serviceId, createdOrder);

            // Handle rendered location mapping to the order
            await HandleRenderedLocations(ordersDto, createdOrder);

            // Attach documents to the order
            await HandleOrderDocuments(ordersDto, createdOrder);

            // Notify assigned provider by email and/or SMS if applicable
            await HandleNotifications(createdOrder, userId);

            // Create or update patient record for this order
            await HandlePatientRecord(createdOrder.Id, ordersDto.PatientPhoneNumber);

            return createdOrder.Id;
        }

        // Maps and enriches order data before saving
        private async Task<OneOf<Common.Entities.Orders, Response>> PrepareOrder(OrdersForCreateDto ordersDto, long nextOrderId, Guid serviceId)
        {
            var order = ordersDto.Adapt<Common.Entities.Orders>();
            order.OrderTrackingNumber = nextOrderId;

            // Determine if the order contains non-refundable billable items
            order.HasNonRefundableItems = ordersDto.BillableItems
                .Any(bi => bi.Classification == Classification.NonRefundableSupplyBillableItem);

            // Fetch default time zone for the rendering provider
            var service = await _serviceUnitOfWork.GetServiceData(serviceId);
            var generalSettingsDto = await _entitySettingsUnitOfWork.GetGeneralSettings(service.EntityId);
            order.RenderProviderTimeZone = generalSettingsDto.DefaultTimeZone;

            // Set extra details into the order
            var userId = _currentUser.GetUserId();
            var orderDetailsResult = await SetOrderDetails(order, userId, ordersDto, serviceId, nextOrderId);
            if (orderDetailsResult is not null)
                return orderDetailsResult;

            return order;
        }

        // Uploads and attaches order files
        private async Task<Response?> HandleOrderAttachments(OrdersForCreateDto ordersDto, Common.Entities.Orders createdOrder)
        {
            if (ordersDto.AttachmentFiles is not null)
            {
                var orderAttachmentFiles = await UploadOrderFilesAsync(ordersDto.AttachmentFiles, createdOrder.Id, false);
                if (orderAttachmentFiles.IsT1) return orderAttachmentFiles.AsT1;
                await _orderFilesUnitOfWork.AddRangeAsync(orderAttachmentFiles.AsT0);
            }
            return null;
        }

        // Builds and saves billable items, calculates totals
        private async Task HandleBillableItems(OrdersForCreateDto ordersDto, Guid serviceId, Common.Entities.Orders createdOrder)
        {
            var serviceEntityId = await _serviceUnitOfWork.GetEntityIdByServiceId(serviceId);
            var orderBillableItems = await BuildOrderBillableItemsList(ordersDto, serviceEntityId, createdOrder.Id);
            await _orderBillableItemsUnitOfWork.AddRangeAsync(orderBillableItems);

            // Set total charge and service charge based on billable items
            createdOrder.Charge = Math.Round(orderBillableItems.Sum(obi => obi.UnitCharged * obi.BillableItemUnits), 2);
            createdOrder.ServiceCharge = Math.Round(orderBillableItems.Sum(obi => obi.UnitPrice * obi.BillableItemUnits), 2);

            await _ordersUnitOfWork.UpdateAsync(createdOrder);
        }

        // Maps rendered locations and adds them to the order
        private async Task HandleRenderedLocations(OrdersForCreateDto ordersDto, Common.Entities.Orders createdOrder)
        {
            if (ordersDto.RenderedLocations is not null)
            {
                var distinctLocationsIds = new HashSet<Guid>(ordersDto.RenderedLocations.Select(rl => rl.LocationId));
                var orderLocations = new List<OrderRenderedLocations>();

                foreach (var id in distinctLocationsIds)
                {
                    var isPreferred = ordersDto.RenderedLocations
                        .Where(rl => rl.LocationId == id)
                        .Select(rl => rl.IsPreferredByPatient)
                        .FirstOrDefault();

                    orderLocations.Add(new OrderRenderedLocations
                    {
                        OrderId = createdOrder.Id,
                        LocationId = id,
                        IsPreferredByPatient = isPreferred
                    });
                }

                await _orderRenderedLocationsUnitOfWork.AddRangeAsync(orderLocations);
            }
        }

        // Attaches entity documents to the order
        private async Task HandleOrderDocuments(OrdersForCreateDto ordersDto, Common.Entities.Orders createdOrder)
        {
            if (ordersDto.OrderDocumentsIds is not null && ordersDto.OrderDocumentsIds.Count > 0)
            {
                var orderDocumentsList = ordersDto.OrderDocumentsIds
                    .Select(docId => new OrderDocuments
                    {
                        OrderId = createdOrder.Id,
                        EntityDocumentId = docId
                    }).ToList();

                await _orderDocumentsUnitOfWork.AddRangeAsync(orderDocumentsList);
            }
        }

        // Sends email and SMS notification to provider if order is pending
        private async Task HandleNotifications(Common.Entities.Orders createdOrder, string userId)
        {
            if (createdOrder.Status != OrderStatus.PendingProviderApproval) return;

            var legalInfo = await _genericService.GetGlobalInfo();
            string MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

            var userIds = new[] { createdOrder.AssignedProviderId, userId };

            var orderUsersData = await _userManager.Users
                .Where(u => userIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id);

            var provider = orderUsersData.TryGetValue(createdOrder.AssignedProviderId, out var p) ? p : null;
            var nurse = orderUsersData.TryGetValue(userId, out var n) ? n : null;

            var providerNameFormat = new NamingFormatter()
            {
                FirstName = provider?.FirstName,
                LastName = provider?.LastName,
                NamingFormatterType = "FL"
            };
            var providerName = providerNameFormat.ToString();

            var nurseNameFormat = new NamingFormatter()
            {
                FirstName = nurse?.FirstName,
                LastName = nurse?.LastName,
                NamingFormatterType = "FL"
            };
            var nurseName = nurseNameFormat.ToString();

            // Generate confirmation token and link
            var token = _authService.GenerateMiniJwtToken(createdOrder.Id.ToString());
            var savedToken = await _linksUnitOfWork.CreateAsync(new Links { TokenOrLink = token, LinkType = LinkType.Sms });
            var url = $"{Routes.OrderConfirmation(_webHostEnvironment)}?Id={savedToken.Id}";

            var entityUserId = await _entityUserUnitOfWork.GetSelectedColumnsByCondition(
                eu => eu.ApplicationUserId == createdOrder.AssignedProviderId && eu.EntityId == createdOrder.OrderedEntityId,
                eu => eu.Id);

            // Send email if enabled
            var isEmailEnabled = await _entityUserNotificationsUnitOfWork.IsEmailEnabled(entityUserId, NotificationReason.AssignNewOrders);
            if (provider.EmailConfirmed && isEmailEnabled)
            {
                var formattedEmailMessage = string.Format(ResponseMessages.YouHaveNewOrder, providerName, url, MedExchangeCorporateAddress);
                var message = new EmailSender(new[] { provider.Email! }, ResponseMessages.ProviderHasNewOrder, formattedEmailMessage, nameof(ResponseMessages.YouHaveNewOrder));
                var emailResult = await _emailService.SendEmail(message, ToType.Provider);
            }

            // Send SMS if enabled
            var twilioStatus = await _twilioSmsService.CheckTwilioServiceStatus();
            if (twilioStatus.Status == "true")
            {
                var isSMSEnabled = await _entityUserNotificationsUnitOfWork.IsSMSEnabled(entityUserId, NotificationReason.AssignNewOrders);
                if (isSMSEnabled)
                {
                    if (provider.PhoneNumber is not null && provider.ReceiveSmsMessages && provider.PhoneNumberConfirmed && provider.TwilioOptedIn)
                    {
                        var smsData = new SmsData
                        {
                            BaseId = createdOrder.Id,
                            ToPhoneNumber = provider.PhoneNumber,
                        };
                        var formattedMessage = string.Format(ResponseMessages.NewOrderSms, createdOrder.OrderTrackingNumber, url);
                        var smsResult = await _twilioSmsService.SendSms(smsData, formattedMessage, SmsReceiver.User);

                        if (!smsResult.IsT0 || smsResult.AsT0.Status != ResponseMessages.Disabled)
                        {
                            TransmissionStatus finalStatus;
                            string? sid = null;
                            string? errorMessage = null;

                            if (smsResult.IsT0)
                            {
                                var response = smsResult.AsT0;
                                finalStatus = TransmissionStatus.Failed;
                                errorMessage = response.Message;
                            }
                            else if (smsResult.IsT1)
                            {
                                sid = smsResult.AsT1;
                                finalStatus = TransmissionStatus.Sending;
                            }
                            else
                            {
                                finalStatus = TransmissionStatus.Failed;
                                errorMessage = "Unknown SMS result";
                            }

                            var renderingPracticeSmsAuditLogDto = new NotificationAuditLogForCreateDto
                            {
                                FromName = ResponseMessages.System,
                                FromEmailOrPhoneNumber = _twilioSmsService.GetTwilioPhoneNumber(),
                                ToType = ToType.Provider,
                                NotificationsType = NotificationsTypes.SMS,
                                Status = finalStatus,
                                TwilioSmsSid = sid,
                                TransmissionError = errorMessage,
                                MessageTitle = ResponseMessages.ProviderHasNewOrder,
                                MessageContents = formattedMessage,
                                ToEmailsOrPhoneNumber = new List<NotificationAuditLogRecipientEmailOrPhoneNumberDto>
                                {
                                    new NotificationAuditLogRecipientEmailOrPhoneNumberDto
                                    {
                                        EmailOrPhoneNumber = provider.PhoneNumber
                                    }
                                }
                            };

                            await _notificationAuditLogUnitOfWork.LogNotificationAsync(renderingPracticeSmsAuditLogDto);
                        }
                    }
                }
            }

            orderUsersData.Clear();
        }

        // Creates or updates the patient record linked to the order
        private async Task HandlePatientRecord(Guid orderId, string patientPhoneNumber)
        {
            var isPhoneNumberExist = await _genericService.CompareInitialValueWithTableHashedValue(patientPhoneNumber);
            var hashedNumber = await _genericService.HashMd5Value(patientPhoneNumber);

            if (!isPhoneNumberExist)
            {
                var patient = new Common.Entities.Patients
                {
                    PhoneNumber = hashedNumber,
                    OrderId = orderId,
                    TwilioOptedIn = true
                };
                await _patientsUnitOfWork.CreateAsync(patient);
            }
            else
            {
                var patientOrderId = await _patientsUnitOfWork.ReadRecordByExpressionAsync(p => p.PhoneNumber == hashedNumber);
                if (patientOrderId is not null)
                {
                    patientOrderId.OrderId = orderId;
                    await _patientsUnitOfWork.UpdateAsync(patientOrderId);
                }
            }
        }


        public async Task<OneOf<OrderSmsDataForReadDto, Response>> GetOrderData(Guid id)
        {
            // Step 1: Retrieve and validate token
            var token = await _linksUnitOfWork.ReadRecordByExpressionAsync(l => l.Id == id);
            if (token is null || token.LinkType != LinkType.Sms || token.IsDeleted)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidLink);

            Guid orderId;
            DateTime expirationTime;

            try
            {
                // Decode and deserialize the token
                byte[] bytes = Convert.FromBase64String(token.TokenOrLink);
                string payloadJson = Encoding.UTF8.GetString(bytes);
                var payload = JsonConvert.DeserializeObject<dynamic>(payloadJson);

                // Extract order ID and expiration time
                orderId = Guid.Parse(payload.orderId.ToString());
                expirationTime = DateTime.Parse(payload.expirationTime.ToString());
            }
            catch (Exception ex)
            {
                // Handle decoding errors or invalid token format
                return await _genericService.CreateResponse(ex.Message, ResponseMessages.InvalidLink);
            }

            // Step 2: Retrieve the order
            var order = await _ordersUnitOfWork.ReadByIdAsync(orderId);
            if (order is null)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            if (order.Status != OrderStatus.PendingProviderApproval)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.OrderActionHasBeenTakenBefore);

            // Step 3: Check token expiration
            if (expirationTime < DateTime.UtcNow)
                return await _genericService.CreateResponse(ResponseMessages.LinkExpired, ResponseMessages.LinkExpired);

            // Step 4: Retrieve additional order-related information
            var providerName = await _userService.GetUserName(order.AssignedProviderId);
            var nurseName = await _userService.GetUserName(order.OrderedBy);
            var providerPracticeName = await _entityUnitOfWork.GetSelectedColumnsByCondition(
                e => e.Id == order.OrderedEntityId, e => e.Name);
            var serviceName = await _serviceUnitOfWork.GetSelectedColumnsByCondition(
                s => s.Id == order.ServiceId, s => s.Name);

            // Step 5: Prepare billing items DTO
            var billableItems = await _orderBillableItemsUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                o => o.OrderId == orderId,
                o => new
                {
                    o.BillableItemHistory.Hcpcs,
                    o.BillableItemHistory.ShortDescription,
                    o.BillableItemUnits,
                    TotalPrice = Math.Round(o.UnitCharged * o.BillableItemUnits, 2)
                });

            // Step 6: Decrypt patient name and build URLs
            var serviceEntityId = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.Service.EntityId);
            var entityCertificate = _encryptionService.ReadCertificate(serviceEntityId.ToString());
            var patientName = _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientName);

            var context = _contextAccessor.HttpContext;
            var scheme = context.Request.Scheme + "://" + context.Request.Host;
            var action = $"{Actions.AcceptOrDenyTheOrder}";

            var acceptCallBackUrl = scheme + _urlHelper.Action(action, ApiControllers.Orders, new
            {
                orderId,
                providerAction = Constants.Accept
            });

            var denyCallBackUrl = scheme + _urlHelper.Action(action, ApiControllers.Orders, new
            {
                orderId,
                providerAction = Constants.Deny
            });

            // Step 7: Return the assembled response DTO
            return new OrderSmsDataForReadDto
            {
                OrderId = orderId,
                ProviderName = providerName,
                NurseName = nurseName,
                OrderTrackingNumber = order.OrderTrackingNumber,
                ProviderPracticeName = providerPracticeName,
                AcceptCallBackUrl = acceptCallBackUrl,
                DenyCallBackUrl = denyCallBackUrl,
                ServiceName = serviceName,
                BillableItems = new List<object> { billableItems },
                PatientName = patientName
            };
        }

        public async Task<Response> ResendProviderApproval(Guid orderId)
        {
            //check that the current user entity is the same as the ordererd entity
            var order = await _ordersUnitOfWork.ReadByIdAsync(orderId);
            if (order is null || order.Status != OrderStatus.PendingProviderApproval)
                return await _genericService.CreateResponse(ResponseMessages.Error,
                    ResponseMessages.NotFound(ResponseMessages.Order));
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            if (tokenEntityId != order.OrderedEntityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);
            var provider = await _userManager.Users
                .Where(u => u.Id == order.AssignedProviderId)
                .Select(u => new
                {
                    u.PhoneNumber,
                    u.ReceiveSmsMessages,
                    u.PhoneNumberConfirmed,
                    u.EmailConfirmed,
                    u.TwilioOptedIn,
                    u.Email
                })
                .FirstOrDefaultAsync();
            var twilioStatus = await _twilioSmsService.CheckTwilioServiceStatus();

            var legalInfo = await _genericService.GetGlobalInfo();
            string MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

            var orderNumber = order.OrderTrackingNumber;
            var token = _authService.GenerateMiniJwtToken(orderId.ToString());
            var saveToken = new Links { TokenOrLink = token, LinkType = LinkType.Sms };
            var savedToken = await _linksUnitOfWork.CreateAsync(saveToken);
            var url = $"{Routes.OrderConfirmation(_webHostEnvironment)}?Id={savedToken.Id}";
            var entityUserId = await
                    _entityUserUnitOfWork
                    .GetSelectedColumnsByCondition(eu => eu.ApplicationUserId == order.AssignedProviderId && eu.EntityId == order.OrderedEntityId, eu => eu.Id);
            var isEmailEnabled =
                    await _entityUserNotificationsUnitOfWork
                    .IsEmailEnabled(entityUserId, NotificationReason.AssignNewOrders);
            if (provider.EmailConfirmed && isEmailEnabled)
            {
                var providerNameResult = await _genericService.GetUserNameById(order.AssignedProviderId);
                var providerName = providerNameResult.IsT0 ? providerNameResult.AsT0 : null;
                var formattedEmailBody = string.Format(ResponseMessages.YouHaveNewOrder, providerName, url, MedExchangeCorporateAddress);
                var message = new EmailSender(new string[] { provider.Email! }, ResponseMessages.ProviderHasNewOrder,
                    formattedEmailBody,
                    nameof(ResponseMessages.YouHaveNewOrder)
                    );
                var emailResult = await _emailService.SendEmail(message, ToType.Provider);

                if (!emailResult)
                    return await _genericService.CreateResponse(ResponseMessages.Error,
                        ResponseMessages.InvalidSendingEmail);
            }

            if (twilioStatus.Status == "true")
            {
                var isSMSEnabled =
                        await _entityUserNotificationsUnitOfWork
                        .IsSMSEnabled(entityUserId, NotificationReason.AssignNewOrders);
                if (isSMSEnabled)
                {
                    if (provider.PhoneNumber is not null && provider.ReceiveSmsMessages && provider.PhoneNumberConfirmed && provider.TwilioOptedIn)
                    {
                        var smsData = new SmsData
                        {
                            BaseId = order.Id,
                            ToPhoneNumber = provider.PhoneNumber
                        };
                        var formattedMessage = string.Format(ResponseMessages.NewOrderSms, orderNumber, url);
                        var smsResult = await _twilioSmsService.SendSms(smsData, formattedMessage, SmsReceiver.User);
                        var orderPracticeName = await _entityUnitOfWork.GetSelectedColumnsByCondition(e => e.Id == order.OrderedEntityId, e => e.Name);

                        if (!smsResult.IsT0 || smsResult.AsT0.Status != ResponseMessages.Disabled)
                        {
                            TransmissionStatus finalStatus;
                            string? sid = null;
                            string? errorMessage = null;

                            if (smsResult.IsT0)
                            {
                                var response = smsResult.AsT0;
                                finalStatus = TransmissionStatus.Failed;
                                errorMessage = response.Message;
                            }
                            else if (smsResult.IsT1)
                            {
                                sid = smsResult.AsT1;
                                finalStatus = TransmissionStatus.Sending;
                            }
                            else
                            {
                                finalStatus = TransmissionStatus.Failed;
                                errorMessage = "Unknown SMS result";
                            }

                            var smsNotificationAuditLogDto = new NotificationAuditLogForCreateDto
                            {
                                FromName = ResponseMessages.System,
                                FromEmailOrPhoneNumber = _twilioSmsService.GetTwilioPhoneNumber(),
                                ToType = ToType.Provider,
                                NotificationsType = NotificationsTypes.SMS,
                                Status = finalStatus,
                                TwilioSmsSid = sid,
                                TransmissionError = errorMessage,
                                MessageTitle = ResponseMessages.ProviderHasNewOrder,
                                MessageContents = formattedMessage,
                                ToEmailsOrPhoneNumber = new List<NotificationAuditLogRecipientEmailOrPhoneNumberDto>
                                {
                                    new NotificationAuditLogRecipientEmailOrPhoneNumberDto
                                    {
                                        EmailOrPhoneNumber = provider.PhoneNumber
                                    }
                                }
                            };

                            await _notificationAuditLogUnitOfWork.LogNotificationAsync(smsNotificationAuditLogDto);
                        }

                        if (smsResult.IsT0 && smsResult.AsT0.Status == ResponseMessages.Error)
                            return await _genericService.CreateResponse(ResponseMessages.Error,
                                string.Concat(ResponseMessages.InvalidSendingSms, ", because of ", smsResult.AsT0.Message));
                    }
                }
            }
            return await _genericService.CreateResponse(ResponseMessages.Success,
                ResponseMessages.RequestSentSuccessfully);
        }

        public async Task<Response> ResendOrderReceiptToPatient(Guid orderId)
        {
            // ----------------------------------------------------------------
            // Step 1: Validate order and payment
            var order = await _ordersUnitOfWork.ReadByIdAsync(orderId);
            var paymentProcessing = await _paymentProcessingUnitOfWork.ReadRecordByExpressionAsync(p => p.OrderId == orderId);

            if (order is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Order));

            if (paymentProcessing is null ||
                paymentProcessing.Status <= PaymentProcessingStatus.Unpaid ||
                paymentProcessing.Status == PaymentProcessingStatus.Failed)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Payment));
            }

            if (string.IsNullOrWhiteSpace(order.PatientEmail))
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Patient));
            }

            // ----------------------------------------------------------------
            // Step 2: Authorization check
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            if (tokenEntityId != order.OrderedEntityId)
            {
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            }

            // ----------------------------------------------------------------
            // Step 3: Decrypt patient info
            var serviceData = await _serviceUnitOfWork.GetSelectedColumnsByCondition(s => s.Id == order.ServiceId, s => new { s.EntityId, s.Name });
            var cert = _encryptionService.ReadCertificate(serviceData.EntityId.ToString());

            var decryptedPatientEmail = _encryptionService.Decrypt(cert.GetRSAPrivateKey(), order.PatientEmail);
            var patientPhoneNumber = order.PatientPhoneNumber != null
                ? _encryptionService.Decrypt(cert.GetRSAPrivateKey(), order.PatientPhoneNumber)
                : null;

            var patientName = order.PatientName != null
                ? _encryptionService.Decrypt(cert.GetRSAPrivateKey(), order.PatientName)
                : decryptedPatientEmail[..decryptedPatientEmail.IndexOf('@')];

            var orderNumber = order.OrderTrackingNumber;

            // ----------------------------------------------------------------
            // Step 4: get/create patient receipt
            await CreateOrderInternalReceipt(orderId, true);

            var receiptRec = await _orderFilesUnitOfWork
                .ReadRecordByExpressionAsync(of => of.OrderId == orderId && of.Type == OrderFilesTypes.PatientReceipt);

            if (receiptRec is null)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.File));
            }

            var decryptedOrderRecieptId = Guid.Empty;
            var entityCertificate = _encryptionService.ReadCertificate(order.OrderedEntityId.ToString());
            decryptedOrderRecieptId =
               Guid.Parse(_encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), receiptRec.FileId));

            var fileDetails = await _fileDetailsUnitOfWork.GetSelectedColumnsByCondition(fd => fd.Id == decryptedOrderRecieptId, fd => new { BaseId = fd.Id, FileName = fd.Name, fd.FilePath });

            var attachment = new Attachment
            {
                FilePath = fileDetails.FilePath,
                FileName = fileDetails.FileName,
                ContentType = "application/pdf"
            };

            // ----------------------------------------------------------------
            // Step 5: send patient receipt
            var legalInfo = await _genericService.GetGlobalInfo();
            var emailBody = string.Format(ResponseMessages.ResendOrderReceiptEmail,
                patientName,
                orderNumber,
                serviceData.Name,
                legalInfo.TechnicalSupportPhoneNumber,
                legalInfo.SupportEmail,
                legalInfo.MedExchangeCorporateAddress.ToString());

            var message = new EmailSender(new[] { decryptedPatientEmail }, ResponseMessages.OrderReceipt, emailBody, nameof(ResponseMessages.OrderReceiptEmail));
            message.Attachments.Add(attachment);

            var emailResult = await _emailService.SendEmail(message, ToType.Patient);

            if (!emailResult)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidSendingEmail);

            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.ReceiptSentSuccessfully);
        }

        private async Task<ReceiptOrderDetailsDto> GetReceiptOrderDetails(Common.Entities.Orders order)
        {
            // ---------------------------------------------
            // Step 1: Initialize result DTO with core dates
            var orderDetails = new ReceiptOrderDetailsDto
            {
                OrderedDate = order.OrderedDate,
                DateOfService = order.ServiceType == ServiceType.Scheduled ? order.ScheduledDate : order.ResultedAt,
                RenderingProviderName = ""
            };

            var paidAt = await _paymentProcessingUnitOfWork.GetOrderPaymentDateByOrderId(order.Id);
            orderDetails.PaidAt = paidAt ?? order.OrderedDate;

            // ---------------------------------------------
            // Step 2: Retrieve place(s) of service (addresses)
            var orderRenderedLocations = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                o => o.Id == order.Id,
                o => o.OrderRenderedLocations
                    .Where(orl => orl.IsSelectedByRenderProvider)
                    .Select(orl => orl.Location.Address)
            );
            orderDetails.PlaceOfService = orderRenderedLocations
                .Select(address => address?.ToString() ?? string.Empty)
                .ToList();

            // ---------------------------------------------
            // Step 3: Retrieve provider info (external/internal)
            // Use a strongly-typed DTO instead of dynamic
            string? providerFullName = null;
            string? providerNpi = null;

            if (order.OrderType == OrderType.External)
            {
                // Guid.Parse can throw, so use TryParse for safety
                if (Guid.TryParse(order.AssignedProviderId, out var providerGuid))
                {
                    var provider = await _externalProvidersUnitOfWork.GetSelectedColumnsByCondition(
                        ep => ep.Id == providerGuid,
                        ep => new
                        {
                            ep.NPI,
                            FullName = new NamingFormatter()
                            {
                                FirstName = ep.FirstName,
                                LastName = ep.LastName,
                                MiddleName = ep.MiddleName,
                                NamingFormatterType = "FL"
                            }.ToString(),
                        });

                    if (provider != null)
                    {
                        providerFullName = provider.FullName;
                        providerNpi = provider.NPI;
                    }
                }
                // else: invalid Guid, provider remains null (falls through to internal below)
            }

            // Fallback to internal provider if external lookup failed or not external
            if (order.OrderType == OrderType.Internal || providerFullName == null)
            {
                var provider = await _userManager.FindByIdAsync(order.AssignedProviderId);

                providerFullName = new NamingFormatter()
                {
                    FirstName = provider?.FirstName ?? "",
                    LastName = provider?.LastName ?? "",
                    NamingFormatterType = "FL"
                }.ToString();

                // Find provider identification record (e.g., for NPI lookup)
                var providerIdentifications = await _identificationUnitOfWork.ReadRecordByExpressionAsync(i =>
                    i.ApplicationUserId == order.AssignedProviderId && i.ModelType == EntityType.Individual);

                if (providerIdentifications != null)
                {
                    providerNpi = await _npIsUnitOfWork.GetSelectedColumnsByCondition(
                        i => i.IdentifierId == providerIdentifications.Id,
                        i => i.NpiNumber
                    );
                }
            }

            // ---------------------------------------------
            // Step 4: Map provider info to output DTO
            orderDetails.OrderingProviderName = providerFullName;
            orderDetails.OrderingProviderNpi = providerNpi;

            // ---------------------------------------------
            // Step 5: Return final DTO
            return orderDetails;
        }

        private async Task<Response?> CreateOrderInternalReceipt(Guid orderId, bool patientReceipt = true)
        {
            // ----------------------------------------------------------------
            // Step 1: get order 
            var order = await _ordersUnitOfWork.ReadByIdAsync(orderId);

            // ----------------------------------------------------------------
            // Step 2: Decrypt patient info
            var serviceData = await _serviceUnitOfWork.GetSelectedColumnsByCondition(s => s.Id == order.ServiceId, s => new { s.EntityId, s.Name });

            var cert = _encryptionService.ReadCertificate(serviceData.EntityId.ToString());

            var decryptedPatientEmail = _encryptionService.Decrypt(cert.GetRSAPrivateKey(), order.PatientEmail);

            var patientPhoneNumber = order.PatientPhoneNumber != null
                ? _encryptionService.Decrypt(cert.GetRSAPrivateKey(), order.PatientPhoneNumber)
                : null;

            var patientName = order.PatientName != null
                ? _encryptionService.Decrypt(cert.GetRSAPrivateKey(), order.PatientName)
                : decryptedPatientEmail[..decryptedPatientEmail.IndexOf('@')];

            var orderNumber = order.OrderTrackingNumber;

            var orderInfo = await GetReceiptOrderDetails(order);

            // ----------------------------------------------------------------
            // Step 3: Build billable items table
            var orderBillableItemsUnits = await _orderBillableItemsUnitOfWork.GetOrderBillableItemsData(orderId);
            var orderBillableItems = new List<OrderBillableItemsForReadDto>();

            foreach (var item in orderBillableItemsUnits)
            {
                var billableDetails = item.BillableItemHistory;
                var billableItemDto = billableDetails.Adapt<OrderBillableItemsForReadDto>();
                billableItemDto.Units = item.BillableItemUnits;
                billableItemDto.ChargeAmount = patientReceipt ? item.UnitCharged : item.UnitPrice;
                billableItemDto.TotalCharge = (patientReceipt ? item.UnitCharged : item.UnitPrice) * item.BillableItemUnits;
                orderBillableItems.Add(billableItemDto);
            }

            var total = orderBillableItems.Sum(o => o.TotalCharge);
            string fileName = patientReceipt ? $"{orderNumber}_patient_receipt.pdf" : $"{orderNumber}_receipt.pdf";

            // ----------------------------------------------------------------
            // Step 4: Generate receipt PDF
            using var memoryStream = new MemoryStream();
            using (var writer = new PdfWriter(memoryStream))
            {
                PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA, PdfEncodings.CP1252, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);
                DeviceRgb medxColor = new(67, 77, 196);
                DeviceRgb blackColor = new(0, 0, 0);

                PdfDocument pdfDocument = new(new PdfWriter(memoryStream));
                Document document = new(pdfDocument, PageSize.A4, false);
                document.SetMargins(20, 20, 20, 40);
                pdfDocument.AddEventHandler(PdfDocumentEvent.START_PAGE, new PDFHeaderEventHandler());
                var page = pdfDocument.AddNewPage();

                // Title
                var titleParagraph = new Paragraph()
                    .Add(new Text($"Order #{orderNumber} Receipt  ")
                        .SetFontSize(20F)
                        .SetFontColor(medxColor));

                // Conditionally append "Paid At" only for patient receipts
                if (patientReceipt)
                {
                    titleParagraph.Add(new Text($"Paid Date: {orderInfo.PaidAt:MM/dd/yyyy}")
                        .SetFontSize(12F)
                        .SetFontColor(ColorConstants.DARK_GRAY)
                        .SetBold());
                }

                // Final styling
                titleParagraph
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetPaddingTop(70);

                document.Add(titleParagraph);

                // Create a two-column table for order info (left) and patient info (right)
                var infoTable = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1 }))
                    .SetWidth(UnitValue.CreatePercentValue(100))
                    .SetMarginBottom(5)
                    .SetMarginTop(7);

                // Order Info Section
                infoTable.AddCell(new Cell().Add(new Paragraph("Order Information"))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.LEFT)
                    .SetFontColor(medxColor)
                    .SetFontSize(13F)
                    .SetMarginTop(5)
                    .SetMarginBottom(3));


                infoTable.AddCell(new Cell().Add(new Paragraph("Patient Information"))
                    .SetBorder(Border.NO_BORDER)
                    .SetTextAlignment(TextAlignment.LEFT)
                    .SetFontColor(medxColor)
                    .SetFontSize(13F)
                    .SetMarginTop(5)
                    .SetMarginBottom(3));

                // ---- LEFT: ORDER INFO ----
                var orderInfoParagraph = new Paragraph()
                    .Add($"Order Date: {orderInfo.OrderedDate:MM/dd/yyyy}\n")
                    .Add($"Date of Service: {(orderInfo.DateOfService?.ToString("MM/dd/yyyy") ?? "Pending")}\n")
                    .Add($"Ordering Provider: {orderInfo.OrderingProviderName}\n")
                    .Add(new Text($"(NPI: {orderInfo.OrderingProviderNpi ?? "N/A"})\n")
                        .SetFontColor(ColorConstants.DARK_GRAY)
                        .SetItalic());

                if (orderInfo.PlaceOfService != null && orderInfo.PlaceOfService.Any())
                {
                    orderInfoParagraph.Add("Place of Service:\n");
                    foreach (var place in orderInfo.PlaceOfService)
                    {
                        orderInfoParagraph.Add($"{place}\n");
                    }
                }

                infoTable.AddCell(new Cell().Add(orderInfoParagraph)
                    .SetBorder(Border.NO_BORDER)
                    .SetBorderLeft(new SolidBorder(ColorConstants.LIGHT_GRAY, 2))
                    .SetPaddingLeft(5)
                    .SetPaddingRight(5)
                    .SetFontSize(10F)
                    .SetVerticalAlignment(VerticalAlignment.TOP));

                // ---- RIGHT: PATIENT INFO ----
                var patientInfoParagraph = new Paragraph();
                if (!string.IsNullOrWhiteSpace(patientName))
                    patientInfoParagraph.Add($"Name: {patientName}\n");
                if (!string.IsNullOrWhiteSpace(patientPhoneNumber))
                    patientInfoParagraph.Add($"Phone: {patientPhoneNumber}\n");
                if (!string.IsNullOrWhiteSpace(decryptedPatientEmail))
                    patientInfoParagraph.Add($"Email: {decryptedPatientEmail}\n");

                infoTable.AddCell(new Cell().Add(patientInfoParagraph)
                    .SetBorder(Border.NO_BORDER)
                    .SetBorderLeft(new SolidBorder(ColorConstants.LIGHT_GRAY, 2))
                    .SetPaddingLeft(5)
                    .SetFontSize(10F)
                    .SetVerticalAlignment(VerticalAlignment.TOP));

                // Add the 2-column info table to the document
                document.Add(infoTable);

                // Order Items Section
                document.Add(new Paragraph("Order Items")
                    .SetTextAlignment(TextAlignment.LEFT)
                    .SetFontColor(medxColor)
                    .SetFontSize(13F)
                    .SetMarginTop(10));

                var table = new Table(UnitValue.CreatePointArray(new float[] { 100, 100, 100, 100, 100 }))
                    .SetFont(font)
                    .SetFontSize(10F)
                    .SetFontColor(blackColor)
                    .SetWidth(page.GetPageSize().GetWidth() - 80);

                foreach (var header in new[] { "HCPCS", "Description", "Units", "Unit Charge", "Total Charge" })
                {
                    table.AddCell(new Cell().Add(new Paragraph(header))
                        .SetFontSize(11F)
                        .SetBorder(new SolidBorder(ColorConstants.LIGHT_GRAY, 1))
                        .SetTextAlignment(TextAlignment.LEFT)
                        .SetFontColor(blackColor));
                }

                foreach (var item in orderBillableItems)
                {
                    table.AddCell(new Cell().Add(new Paragraph(item.Hcpcs +
                            (item.Classification == Classification.NonRefundableSupplyBillableItem ? "\n(Non-Refundable Supply)" : "")))
                        .SetBorder(new SolidBorder(ColorConstants.LIGHT_GRAY, 1))
                        .SetFontColor(blackColor));

                    table.AddCell(new Cell().Add(new Paragraph(item.Description))
                        .SetBorder(new SolidBorder(ColorConstants.LIGHT_GRAY, 1))
                        .SetFontColor(blackColor));

                    table.AddCell(new Cell().Add(new Paragraph(item.Units.ToString()))
                        .SetBorder(new SolidBorder(ColorConstants.LIGHT_GRAY, 1))
                        .SetFontColor(blackColor));

                    table.AddCell(new Cell().Add(new Paragraph($"${item.ChargeAmount}"))
                        .SetBorder(new SolidBorder(ColorConstants.LIGHT_GRAY, 1))
                        .SetFontColor(blackColor));

                    table.AddCell(new Cell().Add(new Paragraph($"${item.TotalCharge}"))
                        .SetBorder(new SolidBorder(ColorConstants.LIGHT_GRAY, 1))
                        .SetFontColor(blackColor));
                }

                table.AddCell(new Cell(orderBillableItems.Count + 1, table.GetNumberOfColumns())
                    .Add(new Paragraph($"Total = ${total}"))
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetBackgroundColor(ColorConstants.WHITE)
                    .SetBorder(Border.NO_BORDER)
                    .SetFontColor(blackColor));

                document.Add(table);

                if (!patientReceipt)
                {
                    var disclaimer = new Paragraph("Please note: The total fee denoted herein does not strictly align to the total charge amount captured from the patient. This receipt is indicative of what the practice will receive from the patient payment, per the practice's fee schedule. This receipt is exclusive of the service fee charged to the patient by MedExchange.")
                        .SetFontColor(blackColor)
                        .SetFontSize(9F)
                        .SetPaddingTop(15)
                        .SetTextAlignment(TextAlignment.LEFT);

                    document.Add(disclaimer);
                }

                var supportInfo = await _globalInfoUnitOfWork.GetSelectedColumnsByCondition(g => g.CreatedAt < DateTime.UtcNow,
                    g => new { g.SupportEmail, g.TechnicalSupportPhoneNumber });

                _pdfService.PrepareFooter(document, $"Order Number: {orderNumber}", supportInfo?.SupportEmail, supportInfo?.TechnicalSupportPhoneNumber);
                document.Close();
            }

            // ----------------------------------------------------------------
            // Step 5: save the receipt
            var pdfBytes = memoryStream.ToArray();
            var copiedStream = new MemoryStream(pdfBytes);
            copiedStream.Position = 0;

            var receiptType = patientReceipt ? OrderFilesTypes.PatientReceipt : OrderFilesTypes.RenderingReceipt;

            string contentDisposition = $"attachment; filename=\"{fileName}\"";
            var formFile = new FormFile(copiedStream, 0, copiedStream.Length, "file", fileName)
            {
                Headers = new HeaderDictionary
                    {
                        { "Content-Disposition", contentDisposition }
                    },
                ContentType = "application/pdf"
            };

            var orderReceiptUploadDto = new FileUploadDto
            {
                FileDetails = formFile,
                FilePropertyName = FilePropertyName.ResultFile,
                FileType = FileType.PDF,
            };

            var result = await _fileService.UploadFileAsync(orderReceiptUploadDto, false);

            var encryptedFileId = string.Empty;

            if (!result.IsT0) 
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.File));

            var entityIdForLoadingCertificate = patientReceipt ? order.OrderedEntityId.ToString() : serviceData.EntityId.ToString();

            var entityCertificate = _encryptionService.ReadCertificate(entityIdForLoadingCertificate);

            encryptedFileId = _encryptionService.Encrypt(entityCertificate.GetRSAPublicKey(), result.AsT0.Id.ToString());

            var existingReceiptRec = await _orderFilesUnitOfWork
                .ReadRecordByExpressionAsync(of => of.OrderId == orderId && of.Type == receiptType);

            if (existingReceiptRec is not null)
            {
                var existingFileId = Guid.Empty;

                try
                {
                    existingFileId = Guid.Parse(_encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), existingReceiptRec.FileId));
                }
                catch (CryptographicException)
                {
                    entityCertificate = patientReceipt ? cert : _encryptionService.ReadCertificate(order.OrderedEntityId.ToString());
                    existingFileId = Guid.Parse(_encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), existingReceiptRec.FileId));
                }
                

                existingReceiptRec.FileId = encryptedFileId;
                await _orderFilesUnitOfWork.UpdateAsync(existingReceiptRec);

                await _fileService.DeleteFileById(existingFileId);
            }
            else
            {
                await _orderFilesUnitOfWork.CreateAsync(new OrderFiles
                {
                    OrderId = orderId,
                    Type = receiptType,
                    FileId = encryptedFileId
                });
            }

            return null;
        }

        private async Task<Response> CreateOrderChecks(Guid serviceId, OrdersForCreateDto ordersDto, long orderTrackingNo)
        {
            var serviceCheck = await _genericService.CheckRecordExist(_serviceUnitOfWork, s => s.Id == serviceId && (!s.InternalOnly || s.EntityId == Guid.Parse(_currentUser.GetEntityId())),
                ResponseMessages.Service, false);
            if (serviceCheck is not null) return serviceCheck;

            var orderTrackingNumberCheck = await _genericService.CheckRecordExist(_ordersUnitOfWork,
                o => o.OrderTrackingNumber == orderTrackingNo, ResponseMessages.OrderTrackingNumber,
                true);
            if (orderTrackingNumberCheck is not null)
                return await _genericService.CreateResponse(ResponseMessages.Error,
                    ResponseMessages.OrderTrackingNumberIsDuplicated);

            var serviceEntityId =
                await _serviceUnitOfWork.GetSelectedColumnsByCondition(s => s.Id == serviceId, s => s.EntityId);

            var serviceEntityCheck = await _genericService.CheckRecordExist(_entityUnitOfWork,
                e => e.Id == serviceEntityId && !e.IsHidden, ResponseMessages.Entity, false);
            if (serviceEntityCheck is not null) return serviceEntityCheck;

            var orderedEntityCheck = await _genericService.CheckRecordExist(_entityUnitOfWork,
                e => e.Id == ordersDto.OrderedEntityId && !e.IsHidden, ResponseMessages.Entity, false);
            if (orderedEntityCheck is not null) return orderedEntityCheck;

            if (ordersDto.OrderType == OrderType.External && ordersDto.OrderedEntityId != serviceEntityId)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ExternalOrderOptionNotValid);
            if (ordersDto.OrderType == OrderType.Internal)
            {
                var providerCheck = await _genericService.CheckRecordExist(_entityUserUnitOfWork,
                    eu => eu.EntityId == ordersDto.OrderedEntityId &&
                          eu.ApplicationUserId == ordersDto.AssignedProviderId && eu.IsProvider,
                    ResponseMessages.NotAProvider, false);
                if (providerCheck is not null)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotAProvider);
            }

            return new Response { Status = ResponseMessages.Success };
        }

        // Entry point for creating an order
        // ... [existing CreateOrderAsync and all other helpers remain unchanged here] ...

        // Sets essential order fields and handles encryption, pricing, and attachments
        private async Task<Response> SetOrderDetails(Common.Entities.Orders order, string userId,
            OrdersForCreateDto ordersDto, Guid serviceId, long orderTrackingNo)
        {
            // Basic order metadata
            order.OrderedBy = userId;
            order.ServiceId = serviceId;
            order.OrderedDate = DateTime.UtcNow;

            // Generate order tracking number counter
            var orderCounter = await _ordersUnitOfWork.GetLastOrderTrackingNumberCounter();
            order.OrderTrackingNumberCounter = ++orderCounter;

            // Fetch service entity and type
            var serviceData = await _serviceUnitOfWork.GetSelectedColumnsByCondition(s => s.Id == serviceId, s => new { s.EntityId, s.ServiceType });
            var tokenEntityId = _currentUser.GetEntityId();
            var serviceEntityId = serviceData.EntityId;

            // Determine applicable fee details (internal vs external)
            var entityFeeDetails = new PracticeChargeDto();
            if (tokenEntityId == serviceEntityId.ToString())
            {
                entityFeeDetails = await _entityUnitOfWork.GetSelectedColumnsByCondition(
                    e => e.Id == serviceEntityId,
                    e => new PracticeChargeDto
                    {
                        Fees = e.InternalPracticeFees,
                        ServiceChargeCapacity = e.ServiceChargeCapacity,
                        SupplyFees = e.SupplyFees
                    });
            }
            else
            {
                entityFeeDetails = await _entityUnitOfWork.GetSelectedColumnsByCondition(
                    e => e.Id == serviceEntityId,
                    e => new PracticeChargeDto
                    {
                        Fees = e.Fees,
                        ServiceChargeCapacity = e.ServiceChargeCapacity,
                        SupplyFees = e.SupplyFees
                    });
            }

            // Apply financial details to order
            order.OrderFee = entityFeeDetails.Fees;
            order.SupplyFee = entityFeeDetails.SupplyFees;
            order.OrderChargeCapacity = entityFeeDetails.ServiceChargeCapacity;
            order.ServiceType = serviceData.ServiceType;

            // Determine initial order status
            if ((ordersDto.AssignedProviderId == userId && ordersDto.OrderType == OrderType.Internal) ||
                ordersDto.OrderType == OrderType.External)
                order.Status = OrderStatus.PendingPayment;
            else
                order.Status = OrderStatus.PendingProviderApproval;

            // Load encryption certificates
            var entityServiceCertificate = _encryptionService.ReadCertificate(serviceEntityId.ToString());
            var entityOrderCertificate = _encryptionService.ReadCertificate(ordersDto.OrderedEntityId.ToString());

            // Upload and encrypt order summary if provided
            if (ordersDto.OrderSummary is not null)
            {
                var result = await _fileService.UploadFileAsync(ordersDto.OrderSummary, false, $"{orderTrackingNo}_order_summary.pdf");
                if (result.IsT1)
                    return result.AsT1;

                order.OrderSummaryId = _encryptionService.Encrypt(
                    entityOrderCertificate.GetRSAPublicKey(), result.AsT0.Id.ToString());
            }

            // Encrypt patient details
            order.PatientName = _encryptionService.Encrypt(entityServiceCertificate.GetRSAPublicKey(), ordersDto.PatientName);
            order.PatientEmail = _encryptionService.Encrypt(entityServiceCertificate.GetRSAPublicKey(), ordersDto.PatientEmail);
            order.PatientPhoneNumber = _encryptionService.Encrypt(entityServiceCertificate.GetRSAPublicKey(), ordersDto.PatientPhoneNumber);
            string patientDobAsString = ordersDto.PatientDOB.ToString("MM/dd/yyyy");
            order.PatientDOB = _encryptionService.Encrypt(entityServiceCertificate.GetRSAPublicKey(), patientDobAsString);

            // Encrypt external reference if applicable
            if (ordersDto.OrderType == OrderType.External && ordersDto.ExistingOrderReferenceIdentifier != null)
            {
                order.ExistingOrderReferenceIdentifier = _encryptionService.Encrypt(
                    entityOrderCertificate.GetRSAPublicKey(), ordersDto.ExistingOrderReferenceIdentifier);
            }

            // Encrypt optional internal notes
            if (!ordersDto.ConfidentialInternalNote.IsNullOrEmpty())
            {
                order.ConfidentialInternalNote = _encryptionService.Encrypt(
                    entityServiceCertificate.GetRSAPublicKey(), ordersDto.ConfidentialInternalNote);
            }

            if (!ordersDto.OrderNote.IsNullOrEmpty())
            {
                order.OrderNote = _encryptionService.Encrypt(
                    entityServiceCertificate.GetRSAPublicKey(), ordersDto.OrderNote);
            }

            return null;
        }

        public async Task<OneOf<FileDownloadDto, Response>> DownloadOrderSummary(Guid orderId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var orderEntityId =
                await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.OrderedEntityId);
            var orderServiceEntityId =
                await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.Service.EntityId);
            if (tokenEntityId != orderEntityId && tokenEntityId != orderServiceEntityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            var orderStatus = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.Status);
            if (tokenEntityId == orderServiceEntityId && orderServiceEntityId != orderEntityId && orderStatus < OrderStatus.Ordered)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            var decryptedOrderSummaryId = Guid.Empty;
            try
            {
                orderEntityId =
                    await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.OrderedEntityId);
                var entityCertificate = _encryptionService.ReadCertificate(orderEntityId.ToString());
                var encryptedOrderSummaryId =
                    await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.OrderSummaryId);
                decryptedOrderSummaryId =
                    Guid.Parse(
                        _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), encryptedOrderSummaryId));
            }
            catch (Exception ex)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
            }

            return await _fileService.DownloadFileById(decryptedOrderSummaryId);
        }


        // Entry point for creating an order
        // ... [existing CreateOrderAsync and all other helpers remain unchanged here] ...

        // Filters orders by patient name with proper per-entity certificate decryption
        private async Task<List<OrdersForReadDto>> FilterOrdersByPatientName(Guid entityId, SieveModel sieveModel, bool isRendring)
        {
            var filteredOrders = new List<OrdersForReadDto>();

            // Extract patientName and status from filters using regex
            string pattern = @"patientName@=\\*(?<patientName>[^,]+),(?<status>[^,]+)";
            Match match = Regex.Match(sieveModel.Filters, pattern);
             
            if (!match.Success)
                return null;

            var patientNameValue = match.Groups["patientName"].Value.TrimStart('*').Trim();
            var statusValue = match.Groups["status"].Value;

            // Build filtered sieve model with extracted status
            var filteredModel = new SieveModel
            {
                Filters = statusValue,
                Sorts = sieveModel.Sorts
            };

            // Query orders based on rendering or ordering
            var orders = isRendring
                ? await _ordersUnitOfWork.GetOrders(entityId, filteredModel)
                : await _ordersUnitOfWork.GetOrderingPracticeOrders(entityId, filteredModel);

            if (orders.Count == 0)
                return filteredOrders;

            // Get all service entity IDs for the retrieved orders
            var orderIds = orders.Select(o => o.Id).ToList();
            var serviceEntityMap = await _ordersUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                o => orderIds.Contains(o.Id),
                o => new { o.Id, ServiceEntityId = o.Service.EntityId });

            var entityIdMap = serviceEntityMap.ToDictionary(x => x.Id, x => x.ServiceEntityId);
            var certCache = new Dictionary<Guid, X509Certificate2>();

            // Decrypt patient name and match against search value
            foreach (var order in orders)
            {
                if (order.PatientName == null || !entityIdMap.TryGetValue(order.Id, out var serviceEntityId))
                    continue;

                if (!certCache.TryGetValue(serviceEntityId, out var cert))
                {
                    cert = _encryptionService.ReadCertificate(serviceEntityId.ToString());
                    certCache[serviceEntityId] = cert;
                }

                var decryptedName = _encryptionService.Decrypt(cert.GetRSAPrivateKey(), order.PatientName);

                if (decryptedName.Contains(patientNameValue, StringComparison.OrdinalIgnoreCase))
                {
                    order.PatientName = decryptedName;

                    if (isRendring)
                    {
                        order.PatientPhoneNumber = order.PatientPhoneNumber != null
                            ? _encryptionService.Decrypt(cert.GetRSAPrivateKey(), order.PatientPhoneNumber)
                            : null;

                        order.PatientEmail = order.PatientEmail != null
                            ? _encryptionService.Decrypt(cert.GetRSAPrivateKey(), order.PatientEmail)
                            : null;
                    }

                    filteredOrders.Add(order);
                }
            }

            return filteredOrders;
        }

        private List<OrdersForReadDto> PaginateManualOrders(
            List<OrdersForReadDto> paginatedSource,
            int fullResultSetCount,
            SieveModel sieveModel)
        {
            if (sieveModel.Page is null || sieveModel.PageSize is null)
            {
                paginatedSource[0].Count = fullResultSetCount;
                return paginatedSource;
            }

            var paged = paginatedSource
                .Skip((int)((sieveModel.Page - 1) * sieveModel.PageSize))
                .Take((int)sieveModel.PageSize)
                .ToList();

            if (paged.Count > 0)
                paged[0].Count = fullResultSetCount;

            return paged;
        }

        public async Task<long> GetOrderNumber(Guid orderId)
        {
            return await _ordersUnitOfWork
                .GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.OrderTrackingNumber);
        }

        public async Task<OneOf<int, Response>> AcceptOrDenyTheOrder(AcceptOrDenyOrderDto acceptOrDenyOrder)
        {
            // Step 1: Validate order existence
            var order = await _ordersUnitOfWork.ReadByIdAsync(acceptOrDenyOrder.OrderId);
            if (order is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Order));

            // Step 2: Validate order status before proceeding
            if (order.Status != OrderStatus.PendingProviderApproval)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidLink);

            var assignedProviderId = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == acceptOrDenyOrder.OrderId,
                    o => o.AssignedProviderId);

            //check pin code in user table
            var providerUser = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == assignedProviderId);

            if (providerUser.PinCode is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NoPinCode);

            // Verify the pin code
            var passwordHasher = new PasswordHasher<ApplicationUser>();
            //hash the pin code
            var verificationResult = passwordHasher.VerifyHashedPassword(providerUser, providerUser.PinCode, acceptOrDenyOrder.ProviderPin);

            if (verificationResult == PasswordVerificationResult.Failed)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidPinCode);

            var status = OrderStatus.PendingProviderApproval;

            // Step 3: If provider accepts the order
            if (acceptOrDenyOrder.ProviderAction == Constants.Accept)
            {
                var paymentProcessing = await _paymentProcessingUnitOfWork.ReadRecordByExpressionAsync(p => p.OrderId == acceptOrDenyOrder.OrderId);
                var serviceEntityId = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == acceptOrDenyOrder.OrderId, o => o.Service.EntityId);

                // Step 3a: Generate order signature for Stripe
                await _stripeTransactionsService.GetDataForSignature(order);

                // Step 3b: If payment is on hold, move to render approval and notify
                if (paymentProcessing is not null && paymentProcessing.Status == PaymentProcessingStatus.Hold)
                {
                    if (order.OrderedEntityId == serviceEntityId)
                    {
                        status = OrderStatus.Ordered;
                    }
                    else
                    {
                        status = OrderStatus.PendingRenderApproval;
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
                    }
                }
                else
                {
                    // Step 3c: Otherwise move to payment step
                    status = OrderStatus.PendingPayment;
                }

                order.ProviderApprovalStatus = ProviderApprovalStatus.Approved;
                order.SignedAt = DateTime.UtcNow;
            }
            else if (acceptOrDenyOrder.ProviderAction == Constants.Deny)
            {
                // Step 4: Provider denied the order
                status = OrderStatus.Denied;

                order.ProviderApprovalStatus = ProviderApprovalStatus.Denied;
                order.SignedAt = DateTime.UtcNow;
            }

            // Step 5: Prevent duplicate status transitions
            if (order?.Status == OrderStatus.PendingPayment || order?.Status == OrderStatus.PendingRenderApproval ||
                order?.Status == OrderStatus.Denied || order?.Status == OrderStatus.Ordered)
                return await _genericService.CreateResponse(ResponseMessages.Error, order?.Status.ToString());

            // Step 6: Apply status change and persist
            order.Status = status;
            var updatedOrder = await _ordersUnitOfWork.UpdateAsync(order);

            if (status == OrderStatus.Ordered)
            {
                var stripeOrderId = new StripeTransactionsForUpdateLinkStatusDto
                {
                    OrderId = acceptOrDenyOrder.OrderId
                };

                await _stripeTransactionsService.CaptureStripeTransactions(stripeOrderId, CancellationToken.None);
                await AdaptAndUpdateOrder(new OrdersForUpdateDto { Status = status }, acceptOrDenyOrder.OrderId, order);
            }

            // Step 7: Mark the link as deleted
            var link = await _linksUnitOfWork.ReadRecordByExpressionAsync(l => l.Id == acceptOrDenyOrder.LinkId);
            link.IsDeleted = true;
            await _linksUnitOfWork.UpdateAsync(link);

            // Step 8: Return new status as integer
            return (int)updatedOrder.Status;
        }


        public async Task<Response> DeleteOrder(Guid orderId)
        {
            var order = await _ordersUnitOfWork.ReadByIdAsync(orderId);
            if (order is null)
                return await _genericService.CreateResponse(ResponseMessages.Error,
                    ResponseMessages.NotFound(ResponseMessages.Order));
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            if (tokenEntityId != order.OrderedEntityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized);
            if (order.Status > OrderStatus.PendingPayment)
                return await _genericService.CreateResponse(ResponseMessages.Error,
                    ResponseMessages.OrderCantBeDeleted);

            await _ordersUnitOfWork.DeleteAsync(orderId);
            return await _genericService.CreateResponse(ResponseMessages.Success,
                ResponseMessages.Deleted(ResponseMessages.Order));
        }

        public static string RemoveEscapeCharacters(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            var result = input.Replace("\n", "").Replace("\r", "").Replace("\t", "");
            result = result.TrimEnd();

            return result;
        }

        public async Task<OneOf<FileUploadForReadDto, Response>> CreateOrderCheckInPass(
            X509Certificate2 entityCertificate,
            Guid orderId,
            PatientReadDto patient,
            bool scheduledDateChanged)
        {
            // ------------------------------
            // Step 1: Check if a check-in pass file already exists and if the scheduled date has not changed
            var checkInPassFileId = await _orderFilesUnitOfWork
                .GetSelectedColumnsByCondition(of => of.OrderId == orderId && of.Type == OrderFilesTypes.CheckInPass, o => o.FileId);

            var uploadedCheckInPassFile = new OneOf<FileUploadForReadDto, Response>();
            if (checkInPassFileId is not null && !scheduledDateChanged)
            {
                // ------------------------------
                // Step 1a: Decrypt and fetch existing file details
                var decryptedCheckInPassId = Guid.Parse(_encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), checkInPassFileId));
                var fileDetailresult = await _genericService.CheckRecordExist(
                    _fileDetailsUnitOfWork, e => e.Id == decryptedCheckInPassId, ResponseMessages.File, false);
                if (fileDetailresult is not null) return fileDetailresult;

                var fileDetails = await _fileDetailsUnitOfWork.GetSelectedColumnsByCondition(
                    fd => fd.Id == decryptedCheckInPassId,
                    fd => new { BaseId = fd.Id, FileName = fd.Name, FilePath = fd.FilePath });

                uploadedCheckInPassFile = new FileUploadForReadDto
                {
                    Name = fileDetails.FileName,
                    FilePath = fileDetails.FilePath,
                    Id = decryptedCheckInPassId,
                };
            }
            else
            {
                // ------------------------------
                // Step 2: Gather required order and service data for new check-in pass
                var _orderData = await _ordersUnitOfWork
                    .GetSelectedColumnsByCondition(o => o.Id == orderId, o => new
                    {
                        o.OrderTrackingNumber,
                        serviceEntityId = o.Service.Entity.Id,
                        serviceData = new
                        {
                            o.Service.Description,
                            o.Service.Name,
                            o.ServiceType,
                            PracticeName = o.Service.Entity.Name,
                            PracticePhneNumber = o.Service.Entity.TechnicalSupportPhoneNumber,
                            PracticeEmail = o.Service.Entity.TechnicalSupportEmail
                        }
                    });

                var orderNumber = _orderData.OrderTrackingNumber;
                var entityId = _orderData.serviceEntityId;
                var generalSettings = await _entitySettingsUnitOfWork.GetGeneralSettings(entityId);
                var serviceData = _orderData.serviceData;

                string fileName = $"{orderNumber}_checkinpass.pdf";
                using (var memoryStream = new MemoryStream())
                {
                    using (var writer = new PdfWriter(memoryStream))
                    {
                        // ------------------------------
                        // Step 3: Prepare fonts, colors, and PDF document
                        PdfFont fontRegular = PdfFontFactory.CreateFont(StandardFonts.HELVETICA, PdfEncodings.CP1252, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);
                        PdfFont fontBold = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD, PdfEncodings.CP1252, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);
                        DeviceRgb medxColor = new(67, 77, 196);

                        PdfDocument pdfDocument = new(new PdfWriter(memoryStream));
                        Document document = new(pdfDocument, PageSize.A5, false);
                        document.SetMargins(18, 40, 30, 40);
                        pdfDocument.AddEventHandler(PdfDocumentEvent.START_PAGE, new PDFHeaderEventHandler());
                        var page = pdfDocument.AddNewPage();

                        // ------------------------------
                        // Step 4: Add check-in pass header
                        var header = new Paragraph("CHECK-IN PASS")
                            .SetTextAlignment(TextAlignment.CENTER)
                            .SetFontColor(ColorConstants.WHITE)
                            .SetFontSize(18F)
                            .SetBackgroundColor(medxColor)
                            .SetPadding(5)
                            .SetMarginTop(80);
                        document.Add(header);

                        // ------------------------------
                        // Step 5: Generate QR Code if enabled in settings
                        Image qrCodeImage = null;
                        if (generalSettings.IsIncludeOrderBarcodeOnCheckInPass)
                        {
                            QRCodeGenerator qrGenerator = new QRCodeGenerator();
                            QRCodeData qrCodeData = qrGenerator.CreateQrCode($"AHS MedExchange - #{orderNumber}", QRCodeGenerator.ECCLevel.Q);
                            PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
                            byte[] qrCodeAsPngByteArr = qrCode.GetGraphic(10);

                            ImageData imageData = ImageDataFactory.Create(qrCodeAsPngByteArr);
                            qrCodeImage = new Image(imageData)
                                .SetWidth(80)
                                .SetHeight(80)
                                .SetMarginTop(15)
                                .SetHorizontalAlignment(HorizontalAlignment.RIGHT);
                        }

                        // ------------------------------
                        // Step 6: Add a 2-column table with service info (left) and QR code (right)
                        Table table = new Table(UnitValue.CreatePercentArray(new float[] { 70f, 30f })).UseAllAvailableWidth();

                        // Left column (service information)
                        Cell leftCell = new Cell();
                        leftCell.SetBorder(Border.NO_BORDER);
                        leftCell.Add(new Paragraph($"Order Number: {orderNumber}")
                            .SetFont(fontBold)
                            .SetFontSize(10)
                            .SetTextAlignment(TextAlignment.LEFT)
                            .SetPaddingTop(5));
                        leftCell.Add(new Paragraph("SERVICE INFORMATION")
                            .SetFont(fontBold)
                            .SetFontSize(12)
                            .SetFontColor(medxColor)
                            .SetPaddingTop(8));
                        leftCell.Add(new Paragraph()
                            .Add(new Text($"Name: {serviceData.Name}\n").SetFont(fontRegular).SetFontSize(10))
                            .Add(new Text($"Description: {serviceData.Description}\n").SetFont(fontRegular).SetFontSize(10))
                            .Add(new Text($"Type: {(serviceData.ServiceType == ServiceType.WalkIn ? "Walk-In Service" : "Scheduled Appointment Service")}\n")
                                .SetFont(fontRegular)
                                .SetFontSize(10))
                            .Add(new Text($"Practice Name: {serviceData.PracticeName}\n").SetFont(fontRegular).SetFontSize(10))
                            .SetPaddingTop(5)
                            .SetTextAlignment(TextAlignment.LEFT));

                        // Right column (QR code if present)
                        Cell rightCell = new Cell().SetBorder(Border.NO_BORDER);
                        if (qrCodeImage != null) rightCell.Add(qrCodeImage);
                        rightCell.SetVerticalAlignment(VerticalAlignment.TOP);

                        table.AddCell(leftCell);
                        table.AddCell(rightCell);

                        document.Add(table);

                        // ------------------------------
                        // Step 7: Add patient details section
                        var patientDetailsTitle = new Paragraph("PATIENT DETAILS")
                            .SetFont(fontBold)
                            .SetFontSize(12)
                            .SetFontColor(medxColor)
                            .SetPaddingTop(5);
                        document.Add(patientDetailsTitle);

                        var patientDetails = new Paragraph()
                            .Add(new Text($"Name: {patient.Name}\n").SetFont(fontRegular).SetFontSize(10));
                        if (patient.DateOfBirth != null)
                        {
                            if (DateTime.TryParseExact(patient.DateOfBirth, "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dob))
                            {
                                var age = CalculateAge(dob);
                                patientDetails.Add(new Text($"Date of Birth: {patient.DateOfBirth}\n").SetFont(fontRegular).SetFontSize(10))
                                    .Add(new Text($"Age: {age} year(s)\n").SetFont(fontRegular).SetFontSize(10))
                                    .SetPaddingTop(5)
                                    .SetTextAlignment(TextAlignment.LEFT);
                            }
                            else
                            {
                                patientDetails.Add(new Text($"Date of Birth: {patient.DateOfBirth}\n").SetFont(fontRegular).SetFontSize(10))
                                    .SetPaddingTop(5)
                                    .SetTextAlignment(TextAlignment.LEFT);
                            }
                        }
                        document.Add(patientDetails);

                        // ------------------------------
                        // Step 8: Add appointment information section
                        var appointmentInfoTitle = new Paragraph("APPOINTMENT INFORMATION")
                           .SetFont(fontBold)
                           .SetFontSize(12)
                           .SetFontColor(medxColor)
                           .SetPaddingTop(8);
                        document.Add(appointmentInfoTitle);

                        var appointmentInfo = new Paragraph();

                        // Fetch scheduled date and locations for appointment info
                        var orderData = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                            o => o.Id == orderId,
                            o => new
                            {
                                o.ScheduledDate,
                                generalSettings.DefaultTimeZone,
                                Locations = o.OrderRenderedLocations
                                .Where(orl => serviceData.ServiceType == ServiceType.Scheduled ? orl.IsSelectedByRenderProvider : true)
                                .Select(orl => new
                                {
                                    orl.Location.Id,
                                    LocationAddress = orl.Location.Address,
                                    LocationName = orl.Location.Name,
                                })
                            });

                        var locationBuilder = new StringBuilder();
                        int indexer = 0;
                        foreach (var address in orderData.Locations)
                        {
                            locationBuilder.AppendLine($"({++indexer}) {address.LocationAddress.ToString()}");
                        }

                        var formattedOrderLocations = locationBuilder.ToString();

                        if (serviceData.ServiceType == ServiceType.Scheduled && orderData.ScheduledDate.HasValue)
                        {
                            DateTime scheduledOrderDate = orderData.ScheduledDate.Value;
                            var timeZone = "";

                            if (!orderData.DefaultTimeZone.IsNullOrEmpty())
                            {
                                TimeZoneInfo renderProviderTimeZone = TZConvert.GetTimeZoneInfo(orderData.DefaultTimeZone);
                                scheduledOrderDate = TimeZoneInfo.ConvertTimeFromUtc(scheduledOrderDate, renderProviderTimeZone);
                                timeZone = $"({renderProviderTimeZone.DisplayName})";
                            }

                            appointmentInfo
                                .Add(new Text($"Scheduled Date: {scheduledOrderDate:MM/dd/yyyy} at {scheduledOrderDate:hh:mm tt} {timeZone}\n"))
                                .Add(new Text($"Location: {formattedOrderLocations}\n")).SetFont(fontRegular);
                        }
                        else
                        {
                            appointmentInfo
                                .Add(new Text($"{orderData.Locations.Count()} Available Location(s): \n").SetFont(fontBold))
                                .Add(new Text($"{formattedOrderLocations}\n")).SetFont(fontRegular);
                        }

                        appointmentInfo
                            .SetFontColor(ColorConstants.BLACK)
                            .SetFontSize(10)
                            .SetPaddingTop(5)
                            .SetTextAlignment(TextAlignment.LEFT);

                        document.Add(appointmentInfo);

                        // ------------------------------
                        // Step 9: Add Hours of Operation Section
                        if (serviceData.ServiceType == ServiceType.WalkIn)
                        {
                            if (document.GetRenderer().GetCurrentArea().GetBBox().GetHeight() < 200)
                            {
                                document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                            }
                            var hoursTitle = new Paragraph("HOURS OF OPERATION")
                                .SetFont(fontBold)
                                .SetFontSize(12)
                                .SetFontColor(medxColor)
                                .SetPaddingTop(10);
                            document.Add(hoursTitle);

                            int locationCount = 0;

                            var allLocationsWithHours = new List<(string LocationName, string Address, Dictionary<DaysOfWork, List<HoursOfOperationForReadDto>> Hours)>();
                            var allLocationsWithoutHours = new List<(string LocationName, string Address)>();

                            foreach (var location in orderData.Locations)
                            {
                                var locationName = await _locationsUnitOfWork.GetLocationName(location.Id);
                                var hoursByDay = await _hoursOfOperationUnitOfWork.GetHoursForCheckInPassAsync(location.Id);

                                bool hasAnyHours = hoursByDay.Values.Any(list => list.Any());

                                if (hasAnyHours)
                                    allLocationsWithHours.Add((locationName, location.LocationAddress.ToString(), hoursByDay));
                                else
                                    allLocationsWithoutHours.Add((locationName, location.LocationAddress.ToString()));
                            }

                            // ----- First: Locations with hours -----
                            foreach (var (locationName, address, hoursByDay) in allLocationsWithHours)
                            {
                                if (locationCount > 0 && locationCount % 2 == 0)
                                    document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));

                                var locationHeader = new Paragraph($"{locationName}: {address}")
                                    .SetFont(fontBold)
                                    .SetFontSize(11)
                                    .SetFontColor(ColorConstants.BLACK)
                                    .SetPaddingTop(6);
                                document.Add(locationHeader);

                                Table hoursTable = new Table(UnitValue.CreatePercentArray(new float[] { 30f, 70f }))
                                    .UseAllAvailableWidth()
                                    .SetMarginTop(5);

                                foreach (DaysOfWork day in Enum.GetValues(typeof(DaysOfWork)).Cast<DaysOfWork>().Where(d => d > DaysOfWork.AllWeekDays))
                                {
                                    hoursTable.AddCell(new Cell().Add(new Paragraph(day.ToString())).SetFont(fontBold).SetFontSize(10));

                                    if (hoursByDay.TryGetValue(day, out var hours) && hours.Any())
                                    {
                                        var timesText = string.Join("; ", hours.OrderBy(h => h.StartTime)
                                            .Select(h => $"{DateTime.Today.Add(h.StartTime):hh:mm tt} - {DateTime.Today.Add(h.EndTime):hh:mm tt}"));

                                        hoursTable.AddCell(new Cell().Add(new Paragraph(timesText)).SetFont(fontRegular).SetFontSize(10));
                                    }
                                    else
                                    {
                                        hoursTable.AddCell(new Cell().Add(new Paragraph("Closed")).SetFont(fontRegular).SetFontSize(10));
                                    }
                                }

                                document.Add(hoursTable);
                                locationCount++;
                            }

                            if (allLocationsWithoutHours.Any() && allLocationsWithHours.Any())
                                document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));

                            locationCount = 0;
                            // ----- Second: Locations without hours -----
                            foreach (var (locationName, address) in allLocationsWithoutHours)
                            {
                                if (locationCount > 0 && locationCount % 5 == 0)
                                    document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));

                                var locationHeader = new Paragraph($"{locationName}: {address}")
                                    .SetFont(fontBold)
                                    .SetFontSize(11)
                                    .SetFontColor(ColorConstants.BLACK)
                                    .SetPaddingTop(10);
                                document.Add(locationHeader);

                                var contactParts = new List<string>();

                                if (!string.IsNullOrWhiteSpace(_orderData.serviceData.PracticeEmail))
                                    contactParts.Add($"email us at {_orderData.serviceData.PracticeEmail}");

                                if (!string.IsNullOrWhiteSpace(_orderData.serviceData.PracticePhneNumber))
                                    contactParts.Add($"call us at {_orderData.serviceData.PracticePhneNumber}");

                                var contactInfo = contactParts.Any()
                                    ? $"For more information, please {string.Join(" or ", contactParts)}."
                                    : "For more information, please contact us.";

                                var noHoursNote = new Paragraph($"Hours not available for this location.\n{contactInfo}")
                                    .SetFont(fontRegular)
                                    .SetFontSize(10)
                                    .SetFontColor(ColorConstants.DARK_GRAY)
                                    .SetPaddingTop(5);

                                document.Add(noHoursNote);
                                locationCount++;
                            }

                        }
                        // ------------------------------
                        // Step 10: Add support info footer and close document
                        var supportInfo = await _globalInfoUnitOfWork
                            .GetSelectedColumnsByCondition(g => g.CreatedAt < DateTime.UtcNow, g => new { g.SupportEmail, g.TechnicalSupportPhoneNumber });
                        _pdfService.PrepareFooter(document, $"Order Number: {orderNumber}", supportInfo?.SupportEmail, supportInfo?.TechnicalSupportPhoneNumber);
                        document.Close();
                    }

                    // ------------------------------
                    // Step 11: Upload generated PDF and create OrderFiles record
                    var pdfBytes = memoryStream.ToArray();
                    var copiedStream = new MemoryStream(pdfBytes);
                    copiedStream.Position = 0;
                    string contentDisposition = $"attachment; filename=\"{fileName}\"";
                    var formFile = new FormFile(copiedStream, 0, copiedStream.Length, "file", fileName)
                    {
                        Headers = new HeaderDictionary { { "Content-Disposition", contentDisposition } },
                        ContentType = "application/pdf"
                    };

                    var orderCheckInPassUploadDto = new FileUploadDto
                    {
                        FileDetails = formFile,
                        FilePropertyName = FilePropertyName.CheckInPass,
                        FileType = FileType.PDF,
                    };
                    uploadedCheckInPassFile = await _fileService.UploadFileAsync(orderCheckInPassUploadDto, false);

                    // Encrypt the file ID and store in OrderFiles
                    var encryptedFileId = string.Empty;
                    if (uploadedCheckInPassFile.IsT0)
                    {
                        encryptedFileId = _encryptionService.Encrypt(entityCertificate.GetRSAPublicKey(),
                           uploadedCheckInPassFile.AsT0.Id.ToString());
                    }
                    else return uploadedCheckInPassFile.AsT1;

                    if (checkInPassFileId is not null)
                    {
                        var existingCheckInFileRec = await _orderFilesUnitOfWork
                            .ReadRecordByExpressionAsync(of => of.OrderId == orderId && of.Type == OrderFilesTypes.CheckInPass);

                        existingCheckInFileRec.FileId = encryptedFileId;

                        await _orderFilesUnitOfWork.UpdateAsync(existingCheckInFileRec);

                        var existingCheckInPassFileId = _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), checkInPassFileId);
                        await _fileService.DeleteFileById(Guid.Parse(existingCheckInPassFileId));
                    }
                    else
                    {
                        var orderFiles = new OrderFiles
                        {
                            OrderId = orderId,
                            Type = OrderFilesTypes.CheckInPass,
                            FileId = encryptedFileId,
                        };
                        await _orderFilesUnitOfWork.CreateAsync(orderFiles);
                    }
                    
                }
            }
            return uploadedCheckInPassFile;
        }


        private int CalculateAge(DateTime dateOfBirth)
        {
            var today = DateTime.Today;
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }

        public async Task<OneOf<FileDownloadDto, Response>> DownloadRendringRecieptSummary(Guid orderId)
        {
            // ----------------------------------------------------------------
            // Step 1: Validate order and payment
            var order = await _ordersUnitOfWork.ReadByIdAsync(orderId);
            var paymentProcessing = await _paymentProcessingUnitOfWork.ReadRecordByExpressionAsync(p => p.OrderId == orderId);

            if (order is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Order));

            if (paymentProcessing is null ||
                paymentProcessing.Status <= PaymentProcessingStatus.Unpaid ||
                paymentProcessing.Status == PaymentProcessingStatus.Failed)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Payment));
            }

            if (string.IsNullOrWhiteSpace(order.PatientEmail))
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Patient));
            }

            // ----------------------------------------------------------------
            // Step 2: Authorization check
            var serviceData = await _serviceUnitOfWork.GetSelectedColumnsByCondition(s => s.Id == order.ServiceId, s => new { s.EntityId, s.Name });

            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());

            if (tokenEntityId != serviceData.EntityId)
            {
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            }

            // ----------------------------------------------------------------
            // Step 3: Create and download the receipt
            await CreateOrderInternalReceipt(orderId, false);

            var receiptRec = await _orderFilesUnitOfWork
                .ReadRecordByExpressionAsync(of => of.OrderId == orderId && of.Type == OrderFilesTypes.RenderingReceipt);

            if (receiptRec is null)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.File));
            }

            var decryptedOrderRecieptId = Guid.Empty;
            var entityCertificate = _encryptionService.ReadCertificate(serviceData.EntityId.ToString());
            decryptedOrderRecieptId =
               Guid.Parse(_encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), receiptRec.FileId));

            return await _fileService.DownloadFileById(decryptedOrderRecieptId);
        }

        public async Task<OneOf<FileDownloadDto, Response>> DownloadPatientRecieptSummary(Guid orderId)
        {
            // ----------------------------------------------------------------
            // Step 1: Validate order and payment
            var order = await _ordersUnitOfWork.ReadByIdAsync(orderId);
            var paymentProcessing = await _paymentProcessingUnitOfWork.ReadRecordByExpressionAsync(p => p.OrderId == orderId);

            if (order is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Order));

            if (paymentProcessing is null ||
                paymentProcessing.Status <= PaymentProcessingStatus.Unpaid ||
                paymentProcessing.Status == PaymentProcessingStatus.Failed)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Payment));
            }

            if (string.IsNullOrWhiteSpace(order.PatientEmail))
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Patient));
            }

            // ----------------------------------------------------------------
            // Step 2: Authorization check
            var serviceData = await _serviceUnitOfWork.GetSelectedColumnsByCondition(s => s.Id == order.ServiceId, s => new { s.EntityId, s.Name });

            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());

            if (tokenEntityId != order.OrderedEntityId)
            {
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            }

            // ----------------------------------------------------------------
            // Step 3: Create and download the receipt
            await CreateOrderInternalReceipt(orderId, true);

            var receiptRec = await _orderFilesUnitOfWork
                .ReadRecordByExpressionAsync(of => of.OrderId == orderId && of.Type == OrderFilesTypes.PatientReceipt);

            if (receiptRec is null)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.File));
            }
            
            var decryptedOrderRecieptId = Guid.Empty;
            var entityCertificate = _encryptionService.ReadCertificate(order.OrderedEntityId.ToString());
            decryptedOrderRecieptId =
               Guid.Parse(_encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), receiptRec.FileId));

            return await _fileService.DownloadFileById(decryptedOrderRecieptId);
        }

        public async Task<OneOf<FileDownloadDto, Response>> DownloadOrderCheckInPass(Guid orderId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var orderEntityIds =
                await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => new { o.OrderedEntityId, o.Service.EntityId });
            if (tokenEntityId != orderEntityIds.OrderedEntityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);
            var result = await _genericService.GetRecordExist(_ordersUnitOfWork, e => e.Id == orderId);
            if (result.IsT1) return result.AsT1;

            var order = result.AsT0;
            var serviceDetails = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => new { o.ServiceType, o.Service.SendCheckInPass });
            if (!serviceDetails.SendCheckInPass ||
                (serviceDetails.ServiceType == ServiceType.WalkIn && order.Status != OrderStatus.Ordered) ||
                (serviceDetails.ServiceType == ServiceType.Scheduled && order.Status != OrderStatus.Scheduled))
                return await _genericService.CreateResponse(ResponseMessages.Error,
                    ResponseMessages.CheckInPassUnavailable);

            
            var entityCertificate = _encryptionService.ReadCertificate(orderEntityIds.EntityId.ToString());
            
            var patientName = order.PatientName != null
                    ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientName)
                    : null;
            var patientDOB = order.PatientDOB != null
                ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), order.PatientDOB)
                : null;
            
            var pdfFileResult = await CreateOrderCheckInPass(entityCertificate, orderId, new PatientReadDto { DateOfBirth = patientDOB, Name = patientName }, true);
            
            if (pdfFileResult.IsT1)
                return pdfFileResult.AsT1;
            
            var decryptedOrderCheckInPassId = pdfFileResult.AsT0.Id;
            
            return await _fileService.DownloadFileById(decryptedOrderCheckInPassId);
        }

        public async Task<Response> CheckProviderPinCodeExistenceByOrderId(Guid orderId)
        {
            var assignedProviderId = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId,
                    o => o.AssignedProviderId);

            //check pin code in user table
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == assignedProviderId);

            if (user?.PinCode is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NoPinCode);

            //return success message
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Success);
        }

        //check user pin code
        public async Task<Response> CheckUserPinCode(CheckPinCodeDto checkPinCodeDto)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var userId = _currentUser.GetUserId();

            if (checkPinCodeDto.OrderId is not null)
            {
                var authRec = await _ordersUnitOfWork
               .IsRecordExistByExpressionAsync(o => o.Id == checkPinCodeDto.OrderId && o.OrderedEntityId == tokenEntityId);
                if (!authRec)
                    return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                        ResponseMessages.UnAuthorized);
                //get assign provider from order table with order id
                var assignedProviderId = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == checkPinCodeDto.OrderId,
                    o => o.AssignedProviderId);
                if (assignedProviderId != userId)
                    return await _genericService.CreateResponse(ResponseMessages.UnAuthorized,
                        ResponseMessages.UnAuthorized);
            }

            //check pin code in user table
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user.PinCode is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NoPinCode);

            // Verify the pin code
            var passwordHasher = new PasswordHasher<ApplicationUser>();
            //hash the pin code
            var verificationResult = passwordHasher.VerifyHashedPassword(user, user.PinCode, checkPinCodeDto.PinCode);
            if (verificationResult == PasswordVerificationResult.Failed)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidPinCode);

            //return success message
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Success);
        }

        public async Task<OneOf<FileDownloadDto, Response>> DownloadRemittanceAdviceDocumentByOrderNo(long orderNo)
        {
            var entityId = Guid.Parse(_currentUser.GetEntityId());
            var order = await _ordersUnitOfWork.ReadRecordByExpressionAsync(
                o => o.OrderTrackingNumber == orderNo
                && o.Service.EntityId == entityId
                && o.PaymentProcessing.Type == PaymentProcessingLogTypes.Completed
                && o.PaymentProcessing.Status == PaymentProcessingStatus.Completed
                );

            if (order is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.Order));

            return await _orderFilesService.DownloadRemittanceAdviceDocumentByOrderId(order.Id);
        }

        private async Task AddPatientMrn(Common.Entities.Orders order, OrdersForUpdateDto orderDto)
        {
            var entityId = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                 o => o.Id == order.Id, o => o.Service.EntityId);

            var entityCertificate = _encryptionService.ReadCertificate(entityId.ToString());
            var decryptedPhoneNumber = _encryptionService.Decrypt(
                entityCertificate.GetRSAPrivateKey(),
                order.PatientPhoneNumber
            );

            var phoneNumber = await _genericService.HashMd5Value(decryptedPhoneNumber);
            var patient = await _patientsUnitOfWork.ReadRecordByExpressionAsync(
                p => p.PhoneNumber == phoneNumber
            );

            string encryptedMrn = null;
            if (!string.IsNullOrEmpty(orderDto.MedicalRecordNumber))
            {
                encryptedMrn = _encryptionService.Encrypt(
                    entityCertificate.GetRSAPublicKey(),
                    orderDto.MedicalRecordNumber
                );
            }
            if (patient != null)
            {
                patient.MedicalRecordNumber = encryptedMrn;
                patient.OrderId = order.Id;
                await _patientsUnitOfWork.UpdateAsync(patient);
            }
            else
            {
                var newPatient = new Common.Entities.Patients
                {
                    PhoneNumber = phoneNumber,
                    MedicalRecordNumber = encryptedMrn,
                    OrderId = order.Id,
                    TwilioOptedIn = true
                };

                await _patientsUnitOfWork.CreateAsync(newPatient);
            }
        }
    }
}