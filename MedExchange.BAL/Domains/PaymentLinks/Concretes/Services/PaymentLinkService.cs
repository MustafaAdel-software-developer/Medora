namespace MedExchange.BAL.Domains.PaymentLinks.Concretes.Services
{
    public class PaymentLinkService : IPaymentLinkService
    {
        private readonly ILinkPaymentAdp _linkPaymentAdp;
        private readonly IPaymentLinksUnitOfWork _paymentLinksUnitOfWork;
        private readonly IProductPricesService _productPricesService;
        private readonly IStripeTransactionsService _stripeTransactionsService;
        private readonly StripeSettings _stripeSettings;
        private readonly IGenericService _genericService;
        private readonly IOrdersUnitOfWork _ordersUnitOfWork;
        private readonly IOrderBillableItemsUnitOfWork _orderBillableItemsUnitOfWork;
        private readonly IBaseUnitOfWork<PaymentLinksProducts> _paymentLinksProductsUnitOfWork;
        private readonly IPaymentProcessingUnitOfWork _paymentProcessingUnitOfWork;
        private readonly IEmailService _emailService;
        private readonly ITwilioSmsService _twilioSmsService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ICurrentUser _currentUser;
        private readonly IStripeTransactionsUnitOfWork _stripeTransactionsUnitOfWork;
        private readonly IBaseUnitOfWork<Links> _linkUnitOfWork;
        private readonly RequestStateServiceDictionary _requestStateServiceDictionary;
        private readonly IBaseUnitOfWork<GlobalInfo> _globalInfoUnitOfWork;
        private readonly INotificationAuditLogUnitOfWork _notificationAuditLogUnitOfWork;
        private readonly IEncryptionService _encryptionService;

        public PaymentLinkService(ILinkPaymentAdp linkPaymentAdp,
            IPaymentLinksUnitOfWork paymentLinksUnitOfWork,
            IProductPricesService productPricesService,
            IOptions<StripeSettings> stripeSettings,
            IStripeTransactionsService stripeTransactionsService,
            IGenericService genericService,
            IOrdersUnitOfWork ordersUnitOfWork,
            IOrderBillableItemsUnitOfWork orderBillableItemsUnitOfWork,
            IBaseUnitOfWork<PaymentLinksProducts> paymentLinksProducts,
            IPaymentProcessingUnitOfWork paymentProcessingUnitOfWork,
            IEmailService emailService,
            IEncryptionService encryptionService,
            IWebHostEnvironment webHostEnvironment,
            ITwilioSmsService twilioSmsService, ICurrentUser currentUser,
            IStripeTransactionsUnitOfWork stripeTransactionsUnitOfWork, IBaseUnitOfWork<Links> linkUnitOfWork, RequestStateServiceDictionary requestStateServiceDictionary, IBaseUnitOfWork<GlobalInfo> globalInfoUnitOfWork,
            INotificationAuditLogUnitOfWork notificationAuditLogUnitOfWork)

        {
            _linkPaymentAdp = linkPaymentAdp;
            _paymentLinksUnitOfWork = paymentLinksUnitOfWork;
            _productPricesService = productPricesService;
            _stripeTransactionsService = stripeTransactionsService;
            _stripeSettings = stripeSettings.Value;
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            _genericService = genericService;
            _ordersUnitOfWork = ordersUnitOfWork;
            _orderBillableItemsUnitOfWork = orderBillableItemsUnitOfWork;
            _paymentLinksProductsUnitOfWork = paymentLinksProducts;
            _paymentProcessingUnitOfWork = paymentProcessingUnitOfWork;
            _emailService = emailService;
            _webHostEnvironment = webHostEnvironment;
            _twilioSmsService = twilioSmsService;
            _currentUser = currentUser;
            _stripeTransactionsUnitOfWork = stripeTransactionsUnitOfWork;
            _linkUnitOfWork = linkUnitOfWork;
            _requestStateServiceDictionary = requestStateServiceDictionary;
            _globalInfoUnitOfWork = globalInfoUnitOfWork;
            _notificationAuditLogUnitOfWork = notificationAuditLogUnitOfWork;
            _encryptionService = encryptionService;
        }

        //create payment link
        public async Task<OneOf<SendLinkDataForReadDto, Response>> CreatePaymentLink(PaymentLinkForCreateDto paymentLinkForCreate,
            CancellationToken ct)
        {
            // 1. Check if order exists
            var result = await _genericService.CheckRecordExist(
                _ordersUnitOfWork,
                o => o.Id == paymentLinkForCreate.OrderId,
                ResponseMessages.Order,
                false
            );
            if (result is not null) return result;

            // 2. Get entity fee and capacity details
            var tokenEntityId = _currentUser.GetEntityId();
            var orderEntities = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                o => o.Id == paymentLinkForCreate.OrderId,
                o => new
                {
                    serviceEntityId = o.Service.EntityId,
                    orderedEntityId = o.OrderedEntityId
                }
            );
            var serviceEntityId = orderEntities.serviceEntityId;
            var OrderedEntityId = orderEntities.orderedEntityId;

            if (OrderedEntityId.ToString() != tokenEntityId)
            {
                return new Response { Status = ResponseMessages.UnAuthorized };
            }

            // 3. Get billable items and calculate total charges and fees
            var orderBillableItems = await _orderBillableItemsUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                ob => ob.OrderId == paymentLinkForCreate.OrderId,
                ob => new
                {
                    ob.BillableItemHistory.ShortDescription,
                    ob.BillableItemUnits,
                    ob.UnitCharged,
                    ob.BillableItemHistoryId,
                    ob.BillableItemHistory.Classification
                });

            // 4. Prepare products with adjusted prices
            var productsWithPrices = orderBillableItems.Select(item =>
            {
                return new CreateProductWithPrice
                {
                    Name = item.ShortDescription + (item.Classification == Classification.NonRefundableSupplyBillableItem ? " (Non-Refundable Supply)" : ""),
                    Amount = item.UnitCharged,
                    Id = item.BillableItemHistoryId.ToString()
                };
            }).ToList();

            // 5. Create Stripe products and prices
            var productPrices = await _productPricesService.CreateProductsAndPrices(productsWithPrices, ct);

            // 6. Prepare session line items for Stripe
            var sessionLineItems = productPrices.Select(item => new SessionLineItems
            {
                PriceId = item.PriceId,
                Quantity = orderBillableItems
                    .Where(ob => ob.BillableItemHistoryId == Guid.Parse(item.ProductId))
                    .Select(pp => pp.BillableItemUnits)
                    .FirstOrDefault()
            }).ToList();

            // 7. Create Stripe payment link
            var createStripeLink = await CreateStripePaymentLinkAsync(
                sessionLineItems,
                paymentLinkForCreate.ProductWithPrice.Name,
                paymentLinkForCreate.SuccessUrl,
                ct
            );

            if (createStripeLink.Status != "open")
                return await _genericService.CreateResponse(createStripeLink.Status, ResponseMessages.PaymentLinkError);

            // 8. Save generated link into local DB
            var link = await _linkUnitOfWork.CreateAsync(new Links
            {
                LinkType = LinkType.Payment,
                TokenOrLink = createStripeLink.ClientSecret,
            });

            var url = $"{Routes.CheckOut(_webHostEnvironment)}?Id={link.Id}";

            var paymentLinkData = new Common.Entities.PaymentLinks
            {
                PaymentLink = url,
                PaymentLinkId = createStripeLink.Id,
                PaymentLinkKey = createStripeLink.ClientSecret,
                ExpiresAt = createStripeLink.ExpiresAt
            };

            var createdPaymentLink = await _paymentLinksUnitOfWork.CreateAsync(paymentLinkData);

            // 9. Save product-price relationships
            var paymentLinksProducts = productPrices.Select(productPrice => new PaymentLinksProducts
            {
                PaymentLinkId = createdPaymentLink.Id,
                ProductPriceId = productPrice.Id
            }).ToList();

            await _paymentLinksProductsUnitOfWork.AddRangeAsync(paymentLinksProducts);

            // 10. Create Stripe transaction record
            var paymentIntentData = new StripeTransactionsForCreateDto
            {
                PaymentLinkId = createdPaymentLink.Id,
                ModelId = createdPaymentLink.Id,
                OrderId = paymentLinkForCreate.OrderId
            };

            await _stripeTransactionsService.CreateStripeTransactions(paymentIntentData, ct);

            // 11. Return DTO
            return new SendLinkDataForReadDto
            {
                Id = link.Id,
                PaymentLink = url
            };
        }

        public async Task<OneOf<OrderPaymentLinkDataReadDto, Response>> GetOrderPaymentLinkData(Guid orderId)
        {
            // -------------------------------
            // Step 1: Authorization Check
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var isAuthorized = await _ordersUnitOfWork.IsRecordExistByExpressionAsync(
                o => o.Id == orderId && o.OrderedEntityId == tokenEntityId
            );

            if (!isAuthorized)
            {
                var unauthorizedResponse = await _genericService.CreateResponse(
                    ResponseMessages.UnAuthorized,
                    ResponseMessages.UnAuthorized
                );
                return unauthorizedResponse;
            }

            // -------------------------------
            // Step 2: Retrieve Payment Link Data
            var paymentLinkData = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                o => o.Id == orderId && o.PaymentProcessing.Status == PaymentProcessingStatus.Unpaid,
                o => new
                {
                    ServiceEntityId = o.Service.EntityId,
                    o.PatientName,
                    o.PatientEmail,
                    o.PatientPhoneNumber,
                    o.PaymentProcessing.StripeTransactions.PaymentLink.PaymentLink,
                    o.PaymentProcessing.StripeTransactions.PaymentLink.PaymentLinkId,
                    o.PaymentProcessing.StripeTransactions.PaymentLink.ExpiresAt
                }
            );

            // -------------------------------
            // Step 3: Decrypt Patient Data (if present)
            var entityCertificate = _encryptionService.ReadCertificate(paymentLinkData.ServiceEntityId.ToString());

            bool hasAllPatientData =
                paymentLinkData.PatientName != null &&
                paymentLinkData.PatientEmail != null &&
                paymentLinkData.PatientPhoneNumber != null;

            var (patientName, patientEmail, patientPhoneNumber) = hasAllPatientData
                ? DecryptPatientData(entityCertificate.GetRSAPrivateKey(), paymentLinkData)
                : (null, null, null);

            // -------------------------------
            // Step 4: Prepare DTO for Response
            var orderPaymentLinkData = new OrderPaymentLinkDataReadDto
            {
                PatientName = patientName,
                PatientEmail = patientEmail,
                PatientPhoneNumber = patientPhoneNumber,
                PaymentLink = paymentLinkData.PaymentLink,
                ExpiresAt = paymentLinkData.ExpiresAt
            };

            // -------------------------------
            // Step 5: Check Stripe Link Status
            var getPaymentLink = new GetPaymentLink()
            {
                PaymentLinkId = paymentLinkData.PaymentLinkId
            };

            var stripeLink = await _linkPaymentAdp.RetrieveLinkStatus<PaymentLinkData>(
                getPaymentLink,
                CancellationToken.None
            );

            // If Stripe link is expired, regenerate link and return the new data
            if (stripeLink is { Status: "expired" })
            {
                var stripeTransactionsForUpdateLinkStatusDto = new StripeTransactionsForUpdateLinkStatusDto()
                {
                    OrderId = orderId,
                    IsExpired = true,
                };

                var newLink = await RegeneratePaymentLink(stripeTransactionsForUpdateLinkStatusDto, CancellationToken.None);

                if (newLink.IsT1)
                    return newLink.AsT1;

                return new OrderPaymentLinkDataReadDto
                {
                    PatientPhoneNumber = patientPhoneNumber,
                    PatientName = patientName,
                    PatientEmail = patientEmail,
                    PaymentLink = newLink.AsT0.PaymentLink,
                    ExpiresAt = newLink.AsT0.ExpiresAt
                };
            }

            // -------------------------------
            // Step 6: Handle Not Found/Null Cases
            if (orderPaymentLinkData is null || orderPaymentLinkData.PaymentLink is null)
            {
                return await _genericService.CreateResponse(
                    ResponseMessages.Error,
                    ResponseMessages.NotFound(ResponseMessages.PaymentLink)
                );
            }

            // -------------------------------
            // Step 7: Ensure ExpiresAt is UTC or Calculate if Missing
            if (orderPaymentLinkData.ExpiresAt != DateTime.MinValue)
            {
                orderPaymentLinkData.ExpiresAt = DateTime.SpecifyKind(
                    orderPaymentLinkData.ExpiresAt,
                    DateTimeKind.Utc
                );
            }
            else
            {
                var oldExpirationDate = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                    o => o.Id == orderId && o.PaymentProcessing.Status == PaymentProcessingStatus.Unpaid,
                    o =>
                        o.PaymentProcessing.StripeTransactions.PaymentLink.UpdatedAt ??
                        o.PaymentProcessing.StripeTransactions.PaymentLink.CreatedAt
                );
                var calculatedExpirationDate = oldExpirationDate.AddHours(24);
                orderPaymentLinkData.ExpiresAt = DateTime.SpecifyKind(calculatedExpirationDate, DateTimeKind.Utc);
            }

            // -------------------------------
            // Step 8: Return the Result DTO
            return orderPaymentLinkData;
        }


        private (string name, string email, string phone) DecryptPatientData(RSA privateKey, dynamic data)
        {
            return (
                _encryptionService.Decrypt(privateKey, data.PatientName),
                _encryptionService.Decrypt(privateKey, data.PatientEmail),
                _encryptionService.Decrypt(privateKey, data.PatientPhoneNumber)
            );
        }

        public async Task<OneOf<string, Response>> Checkout(Guid id)
        {
            //select payment link by id
            var link = await _linkUnitOfWork.GetSelectedColumnsByCondition(
                               l => l.Id == id, l => new { l.TokenOrLink });
            if (link is null)
                return new Response { Message = ResponseMessages.UnAuthorized, Status = ResponseMessages.UnAuthorized };
            //return the token
            return link.TokenOrLink;
        }

        public async Task<OneOf<Response, StripeTransactionDataDto>> GetReceiptTask(Guid id)
        {
            await Task.Delay(4000);
            var requestKey = id.ToString();
            var getReceiptData = _requestStateServiceDictionary.TryGetState(requestKey, out var stripeTestDtoRead);

            if (requestKey == "" || !getReceiptData)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidLink);
            }
            if (stripeTestDtoRead.ExpiresAt < DateTime.UtcNow)
            {
                _requestStateServiceDictionary.RemoveState(requestKey);
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.LinkExpired);
            }
            var stripeReceipt = stripeTestDtoRead;
            return stripeReceipt;
        }

        //retrieve payment link data with session id
        public async Task<OneOf<PaymentLinkData, Response>> GetPaymentLinkData(string sessionId, CancellationToken ct)
        {
            var paymentLinkId = new GetPaymentLink
            {
                PaymentLinkId = sessionId
            };
            //get the adapter by session id
            return await _linkPaymentAdp.RetrieveLinkStatus<PaymentLinkData>(paymentLinkId, ct);
        }

        //regenerate payment link after it expires
        public async Task<OneOf<OrderPaymentLinkDataReadDto, Response>> RegeneratePaymentLink(
    StripeTransactionsForUpdateLinkStatusDto transactionsForRegenerateLinkDto,
    CancellationToken ct)
        {
            // -------------------------------
            // Step 1: Validate Order Existence
            var result1 = await _genericService.CheckRecordExist(
                _ordersUnitOfWork,
                o => o.Id == transactionsForRegenerateLinkDto.OrderId,
                ResponseMessages.Order,
                false
            );
            if (result1 is not null) return result1;

            // -------------------------------
            // Step 2: Authorization Check (Ordered Entity)
            var entityDetails = await _ordersUnitOfWork.GetSelectedColumnsByCondition(
                o => o.Id == transactionsForRegenerateLinkDto.OrderId,
                o => new
                {
                    o.OrderedEntityId,
                    serviceName = o.Service.Name,
                    serviceEntityId = o.Service.EntityId,
                    o.PatientName,
                    o.PatientEmail,
                    o.PatientPhoneNumber
                }
            );
            var entityId = _currentUser.GetEntityId();
            if (entityDetails.OrderedEntityId.ToString() != entityId)
                return new Response { Status = ResponseMessages.UnAuthorized };

            // -------------------------------
            // Step 3: Decrypt Patient Data (if available)
            var entityCertificate = _encryptionService.ReadCertificate(entityDetails.serviceEntityId.ToString());
            bool hasAllPatientData =
                entityDetails.PatientName != null &&
                entityDetails.PatientEmail != null &&
                entityDetails.PatientPhoneNumber != null;
            var (patientName, patientEmail, patientPhoneNumber) = hasAllPatientData
                ? DecryptPatientData(entityCertificate.GetRSAPrivateKey(), entityDetails)
                : (null, null, null);

            // -------------------------------
            // Step 4: Retrieve Payment Intent & Validate Status
            var result2 = await _genericService.GetRecordExist(
                _stripeTransactionsUnitOfWork,
                st => st.PaymentProcessing.OrderId == transactionsForRegenerateLinkDto.OrderId &&
                      (st.PaymentProcessing.Status == PaymentProcessingStatus.Unpaid ||
                       st.PaymentProcessing.Status == PaymentProcessingStatus.Expired)
            );
            if (result2.IsT1)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.RegenerateLinkFailed);

            var paymentIntent = result2.AsT0;
            var paymentProcessing = await _stripeTransactionsUnitOfWork.GetSelectedColumnsByCondition(
                st => st.Id == paymentIntent.Id,
                st => st.PaymentProcessing
            );
            var paymentLinkId = paymentIntent.PaymentLinkId;

            // -------------------------------
            // Step 5: Retrieve and Possibly Expire Old Payment Link
            var paymentLink = await _paymentLinksUnitOfWork.ReadRecordByExpressionAsync(
                pl => pl.Id == paymentLinkId
            );
            if (paymentProcessing.Status == PaymentProcessingStatus.Unpaid)
            {
                var linkInputDto = new GetPaymentLink
                {
                    PaymentLinkId = paymentLink.PaymentLinkId
                };

                if (!transactionsForRegenerateLinkDto.IsExpired)
                {
                    var linkStatus = await _linkPaymentAdp.RetrieveLinkStatus<PaymentLinkData>(
                        linkInputDto,
                        CancellationToken.None
                    );
                    if (linkStatus is { Status: "open" })
                        await _linkPaymentAdp.ExpirePaymentLink<PaymentLinkDataForAdapter>(linkInputDto, ct);
                }
            }

            // -------------------------------
            // Step 6: Retrieve Stripe Line Items & Link Data
            var creatLinkInputDto = new GetPaymentLink
            {
                PaymentLinkId = paymentLink.PaymentLinkId
            };
            var lineItemsData = await _linkPaymentAdp.RetrieveLinkItems<LineItemDataWithPrice>(creatLinkInputDto, ct);
            var linkData = await _linkPaymentAdp.GetPaymentLinkAdapter<PaymentLinkDataForAdapter>(creatLinkInputDto, ct);

            // Access and map list of line items
            var lineItems = lineItemsData.LineItems;
            var sessionLineItems = lineItems
                .Select(item => new SessionLineItems
                {
                    PriceId = item.PriceLineItem.Id,
                    Quantity = item.Quantity,
                })
                .ToList();

            // -------------------------------
            // Step 7: Create New Stripe Payment Link
            var regeneratedLink = await CreateStripePaymentLinkAsync(
                sessionLineItems,
                linkData.Description ?? entityDetails.serviceName,
                linkData.SuccessUrl,
                ct
            );

            // -------------------------------
            // Step 8: Persist New Link to Database
            var link = await _linkUnitOfWork.CreateAsync(new Links
            {
                LinkType = LinkType.Payment,
                TokenOrLink = regeneratedLink.ClientSecret,
            });
            var url = $"{Routes.CheckOut(_webHostEnvironment)}?Id={link.Id}";

            paymentLink.PaymentLink = url;
            paymentLink.PaymentLinkId = regeneratedLink.Id;
            paymentLink.PaymentLinkKey = regeneratedLink.ClientSecret;
            paymentLink.ExpiresAt = regeneratedLink.ExpiresAt;

            paymentProcessing.Status = PaymentProcessingStatus.Unpaid;

            await _paymentLinksUnitOfWork.UpdateAsync(paymentLink);

            var paymentProcessingUpdateAsync = await _paymentProcessingUnitOfWork.UpdateAsync(paymentProcessing);
            await _stripeTransactionsService.CreatePaymentProcessingLog(
                paymentProcessingUpdateAsync.Status,
                paymentProcessingUpdateAsync.Id,
                PaymentProcessingLogTypes.Unpaid,
                PaymentProcessingLogNotes.Unpaid
            );

            // -------------------------------
            // Step 9: Return DTO with Regenerated Link
            return new OrderPaymentLinkDataReadDto
            {
                PatientName = patientName,
                PatientEmail = patientEmail,
                PatientPhoneNumber = patientPhoneNumber,
                PaymentLink = url,
                ExpiresAt = DateTime.SpecifyKind(regeneratedLink.ExpiresAt, DateTimeKind.Utc)
            };
        }

        public async Task<Response> SendPaymentLink(Guid orderId, SendPaymentLinkDto dto)
        {
            var OrderedEntityId =
                await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.OrderedEntityId);
            var entityId = _currentUser.GetEntityId();
            if (OrderedEntityId.ToString() != entityId)
                return new Response { Status = ResponseMessages.UnAuthorized };
            var orderPaymentLink = await _paymentLinksUnitOfWork.ReadRecordByExpressionAsync(pl =>
                            pl.StripeTransactions.PaymentProcessing.OrderId == orderId &&
                            pl.StripeTransactions.PaymentProcessing.Status == PaymentProcessingStatus.Unpaid);

            if (orderPaymentLink is not null)
            {
                if (dto.MessageOptions == MessageOptions.Email || dto.MessageOptions == MessageOptions.Both)
                {
                    var (emailBody, nameOf) = await CheckIfEmailToPatientOrNot(dto.EmailData.IsPatient, dto.EmailData.UserName, orderPaymentLink.PaymentLink);

                    var message = new EmailSender(new string[] { dto.EmailData.Email! },
                        ResponseMessages.OrderPaymentLink, emailBody, nameOf);
                    var emailResult = await _emailService.SendEmail(message, ToType.Patient);

                }
                if (dto.MessageOptions == MessageOptions.SMS || dto.MessageOptions == MessageOptions.Both)
                {
                    var formattedMessage = string.Format(ResponseMessages.PaymentSms, orderPaymentLink.PaymentLink);
                    var smsResult = await _twilioSmsService.SendSms(dto.SMSData, formattedMessage, SmsReceiver.Any);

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
                        ///////////////
                        var smsNotificationAuditLogDto = new NotificationAuditLogForCreateDto
                        {
                            FromName = ResponseMessages.System,
                            FromEmailOrPhoneNumber = _twilioSmsService.GetTwilioPhoneNumber(),
                            ToType = ToType.Patient,
                            NotificationsType = NotificationsTypes.SMS,
                            Status = finalStatus,
                            TwilioSmsSid = sid,
                            TransmissionError = errorMessage,
                            MessageTitle = ResponseMessages.OrderPaymentLink,
                            MessageContents = formattedMessage,
                            ToEmailsOrPhoneNumber = new List<NotificationAuditLogRecipientEmailOrPhoneNumberDto>
                            {
                                new NotificationAuditLogRecipientEmailOrPhoneNumberDto
                                {
                                    EmailOrPhoneNumber = dto.SMSData.ToPhoneNumber
                                }
                            }
                        };

                        await _notificationAuditLogUnitOfWork.LogNotificationAsync(smsNotificationAuditLogDto);
                    }


                    if (smsResult.IsT0 && smsResult.AsT0.Status == ResponseMessages.Error) return smsResult.AsT0;
                }

                return await _genericService.CreateResponse(ResponseMessages.Success,
                        ResponseMessages.PaymentLinkSent);
            }

            return await _genericService.CreateResponse(ResponseMessages.Error,
                ResponseMessages.NotFound(ResponseMessages.PaymentLink));
        }

        private async Task<PaymentLinkForRead> CreateStripePaymentLinkAsync(
                List<SessionLineItems> sessionLineItems, string Description, string SuccessUrl, CancellationToken ct)
        {
            //create payment link object
            var paymentLink = new BuildPaymentLink
            {
                Description = Description,
                SuccessUrl = Routes.CheckOutReturn(_webHostEnvironment),
                CaptureMethod = "manual",
                Mode = "payment",
                SessionLineItems = sessionLineItems,
            };
            //create payment link in stripe
            var createStripeLink =
                await _linkPaymentAdp.CreatePaymentLinkAdapter<PaymentLinkForRead>(paymentLink, ct);
            //return payment link
            return createStripeLink;
        }

        private async Task<(string FormattedEmailBody, string NameOf)> CheckIfEmailToPatientOrNot(bool isPatient, string userName, string paymentLink)
        {
            var legalInfo = await _genericService.GetGlobalInfo();
            var legalPhone = legalInfo.LegalPhoneNumber;
            var legalEmail = legalInfo.LegalEmail;
            var MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

            string formattedEmailMessage;
            string formattedEmailBody;
            string nameOf;
            if (isPatient)
            {
                formattedEmailMessage = ResponseMessages.OrderPaymentLinkEmailPatient;
                formattedEmailBody = string.Format(formattedEmailMessage,
                    userName, paymentLink, legalPhone, legalEmail, MedExchangeCorporateAddress);
                nameOf = nameof(ResponseMessages.OrderPaymentLinkEmailPatient);
            }
            else
            {
                formattedEmailMessage = ResponseMessages.OrderPaymentLinkEmail;
                formattedEmailBody = string.Format(formattedEmailMessage,
                    userName, paymentLink, MedExchangeCorporateAddress);
                nameOf = nameof(ResponseMessages.OrderPaymentLinkEmail);
            }

            return (formattedEmailBody, nameOf);
        }
    }
}