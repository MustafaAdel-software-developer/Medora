namespace MedExchange.BAL.Domains.PaymentMethods.Concretes.Services
{
    public class PaymentMethodsService : IPaymentMethodsService
    {
        private readonly IInternalPaymentAdp _internalPaymentAdp;
        private readonly IPaymentCustomersService _paymentCustomersService;
        private readonly IPaymentCustomersUnitOfWork _paymentCustomersUnitOfWork;
        private readonly IPaymentMethodsUnitOfWork _paymentMethodsUnitOfWork;
        private readonly IStripeTransactionsUnitOfWork _stripeTransactionsUnitOfWork;
        private readonly IPaymentProcessingUnitOfWork _paymentProcessingUnitOfWork;
        private readonly IPaymentProcessingLogsUnitOfWork _paymentProcessingLogsUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly IOrdersUnitOfWork _ordersUnitOfWork;
        private readonly IOrderBillableItemsUnitOfWork _orderBillableItemsUnitOfWork;
        private readonly ICurrentUser _currentUser;
        private readonly ILinkPaymentAdp _linkPaymentAdp;
        private readonly IServicesUnitOfWork _servicesUnitOfWork;
        private readonly RequestStateServiceDictionary _requestStateServiceDictionary;

        public PaymentMethodsService(IInternalPaymentAdp internalPaymentAdp,
            IPaymentMethodsUnitOfWork paymentMethodsUnitOfWork,
            IPaymentCustomersService paymentCustomersService,
            IPaymentCustomersUnitOfWork paymentCustomersUnitOfWork,
            IPaymentProcessingUnitOfWork paymentProcessingUnitOfWork,
            IStripeTransactionsUnitOfWork stripeTransactionsUnitOfWork,
            IPaymentProcessingLogsUnitOfWork paymentProcessingLogsUnitOfWork,
            IGenericService genericService, IOrdersUnitOfWork ordersUnitOfWork,
            IOrderBillableItemsUnitOfWork orderBillableItemsUnitOfWork,
            ICurrentUser currentUser, ILinkPaymentAdp linkPaymentAdp, IServicesUnitOfWork servicesUnitOfWork, RequestStateServiceDictionary requestStateServiceDictionary)

        {
            _internalPaymentAdp = internalPaymentAdp;
            _paymentMethodsUnitOfWork = paymentMethodsUnitOfWork;
            _paymentCustomersService = paymentCustomersService;
            _paymentCustomersUnitOfWork = paymentCustomersUnitOfWork;
            _paymentProcessingUnitOfWork = paymentProcessingUnitOfWork;
            _stripeTransactionsUnitOfWork = stripeTransactionsUnitOfWork;
            _paymentProcessingLogsUnitOfWork = paymentProcessingLogsUnitOfWork;
            _genericService = genericService;
            _ordersUnitOfWork = ordersUnitOfWork;
            _orderBillableItemsUnitOfWork = orderBillableItemsUnitOfWork;
            _currentUser = currentUser;
            _linkPaymentAdp = linkPaymentAdp;
            _servicesUnitOfWork = servicesUnitOfWork;
            _requestStateServiceDictionary = requestStateServiceDictionary;
        }

        //create internal payment
        public async Task<OneOf<Response, StripeTransactionDataDto>> CreateInternalPaymentAsync(InternalPaymentForCreateDto internalPayment, CancellationToken ct)
        {
            var paymentMethod = new Common.Entities.PaymentMethods();
            var stripeReceipt = new StripeTransactionDataDto();

            // Check if customer exists
            var entityUser = await _paymentCustomersService.GetEntityUserPaymentMethodAsync();
            var customer = await _paymentCustomersUnitOfWork.GetCustomerByEntityUserIdAsync(entityUser.Id);
            var customerId = string.Empty;

            // Validate order
            var result = await _genericService.CheckRecordExist(_ordersUnitOfWork, o => o.Id == internalPayment.OrderId, ResponseMessages.Order, false);
            var entityId = _currentUser.GetEntityId();
            if (result is not null) return result;

            var order = await _ordersUnitOfWork.ReadByIdAsync(internalPayment.OrderId);
            var serviceName = await _servicesUnitOfWork.GetSelectedColumnsByCondition(s => s.Id == order.ServiceId, s => s.Name);

            var stripeTestDto = new StripeTransactionDataDto
            {
                ServiceName = serviceName,
                OrderTrackingNumber = order.OrderTrackingNumber,
            };

            // Store the state in the dictionary
            var requestKey = Guid.NewGuid().ToString();
            _requestStateServiceDictionary.UpdateState(requestKey, stripeTestDto);

            if (order.OrderedEntityId.ToString() != entityId)
            {
                return new Response { Status = ResponseMessages.UnAuthorized };
            }

            // Create or attach payment method
            if (customer is null)
            {
                var customerResult = await _paymentCustomersService.CreateCustomerWithCardAsync(new AddStripeCustomer
                {
                    Email = internalPayment.Email,
                    Name = internalPayment.Name,
                    CardNumber = internalPayment.CardNumber,
                    Cvc = internalPayment.Cvc,
                    ExpiryMonth = internalPayment.ExpiryMonth,
                    ExpiryYear = internalPayment.ExpiryYear,
                    type = "card",
                }, CancellationToken.None);

                if (customerResult.IsT0) return customerResult.AsT0;

                var createdCustomer = customerResult.AsT1;
                paymentMethod = await _paymentMethodsUnitOfWork.CreateAsync(new Common.Entities.PaymentMethods
                {
                    PaymentMethodId = createdCustomer.PaymentMethodId,
                    PaymentCustomerId = createdCustomer.Id,
                });

                customerId =  createdCustomer.Id.ToString();
            }
            else
            {
                var attachCardResult = await _paymentCustomersService.AttachPaymentMethodToCustomerAsync(new AttachCardToCustomer
                {
                    CardNumber = internalPayment.CardNumber,
                    Cvc = internalPayment.Cvc,
                    ExpiryMonth = internalPayment.ExpiryMonth,
                    ExpiryYear = internalPayment.ExpiryYear,
                    CustomerId = customer.CustomerId,
                    type = "card"
                }, CancellationToken.None);

                customerId = customer.CustomerId;

                if (attachCardResult.IsT0) return attachCardResult.AsT0;

                var attachCard = attachCardResult.AsT1;
                paymentMethod = await _paymentMethodsUnitOfWork.CreateAsync(new Common.Entities.PaymentMethods
                {
                    PaymentMethodId = attachCard.PaymentMethod.Id,
                    PaymentCustomerId = customer.Id
                });
            }

            // Calculate receipt and charges
            var orderBillableItems = await _orderBillableItemsUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                ob => ob.OrderId == internalPayment.OrderId,
                ob => new { 
                    ob.BillableItemHistory.ShortDescription, 
                    ob.BillableItemUnits, 
                    ob.UnitCharged,
                    ob.UnitPrice,
                    ob.BillableItemHistory.Classification
                });

            var receiptItems = orderBillableItems.Select(item =>
            {
                decimal itemTotalCharge = Math.Round(item.UnitCharged * item.BillableItemUnits, 2);

                return new PaymentReceiptItemsDto
                {
                    Name = RemoveEscapeCharacters(item.ShortDescription) + (item.Classification == Classification.NonRefundableSupplyBillableItem ? " (Non-Refundable Supply)" : ""),
                    Charge = itemTotalCharge,
                    Unit = item.BillableItemUnits
                };
            }).ToList();

            var receiptSummary = "";
            for (int i = 0; i < receiptItems.Count; i++)
            {
                var item = receiptItems[i];
                receiptSummary += $"\n\nService {i + 1}: {item.Name}\nQty: {item.Unit}\nPrice= ${item.Charge}";
            }

            //Add internal payment
            var internalPaymentData = await _internalPaymentAdp.AddPayment<InternalPaymentData>(new AddInternalPayment
            {
                Amount = order.Charge,
                Currency = "USD",
                CaptureMethod = "manual",
                CustomerId = customerId,
                ReceiptEmail = internalPayment.Email,
                RedirectUrl = internalPayment.RedirectUrl,
                paymentMethodId = paymentMethod.PaymentMethodId,
                Name = internalPayment.Name,
                Email = internalPayment.Email,
                Description = receiptSummary,
                RequestKey = requestKey
            }, ct);

            var paymentProcessingRecord = await _genericService.GetRecordExist(_paymentProcessingUnitOfWork, pp => pp.OrderId == internalPayment.OrderId);
            if (paymentProcessingRecord.IsT0)
            {
                var record = paymentProcessingRecord.AsT0;
                var stripetransactionRecord = await _stripeTransactionsUnitOfWork.ReadRecordByExpressionAsync(st => st.PaymentProcessingId == record.Id);

                if (stripetransactionRecord.PaymentIntentId != null)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.OrderPaidWithLink);

                record.Status = PaymentProcessingStatus.Hold;
                record.Type = PaymentProcessingLogTypes.Hold;
                var updatedPaymentOrocessing = await _paymentProcessingUnitOfWork.UpdateAsync(record);

                await _paymentProcessingLogsUnitOfWork.CreateAsync(new Common.Entities.PaymentProcessingLogs
                {
                    PaymentProcessingId = updatedPaymentOrocessing.Id,
                    Status = PaymentProcessingStatus.Hold,
                    Type = PaymentProcessingLogTypes.Hold,
                    Notes = PaymentProcessingLogNotes.Hold
                });

                stripetransactionRecord.PaymentMethodId = paymentMethod.Id;
                stripetransactionRecord.PaymentIntentId = internalPaymentData.id;
                await _stripeTransactionsUnitOfWork.UpdateAsync(stripetransactionRecord);

                var paymentLinkId = await _stripeTransactionsUnitOfWork.GetSelectedColumnsByCondition(st => st.PaymentProcessingId == record.Id, st => st.PaymentLink.PaymentLinkId);
                await _linkPaymentAdp.ExpirePaymentLink<PaymentLinkDataForAdapter>(new GetPaymentLink { PaymentLinkId = paymentLinkId }, ct);
            }
            else
            {
                // create payment processing object
                var paymentProcessing = await _paymentProcessingUnitOfWork.CreateAsync(new Common.Entities.PaymentProcessing
                {
                    OrderId = internalPayment.OrderId,
                    Status = PaymentProcessingStatus.Hold,
                    Type = PaymentProcessingLogTypes.Hold
                });

                //create object to send to payment intent service
                var createStripeTransaction = await _stripeTransactionsUnitOfWork.CreateAsync(new Common.Entities.StripeTransactions()
                {
                    PaymentIntentId = internalPaymentData.id,
                    PaymentMethodId = paymentMethod.Id,
                    PaymentProcessingId = paymentProcessing.Id
                });

                //create payment processing log
                var paymentProcessingLog = await _paymentProcessingLogsUnitOfWork.CreateAsync(new Common.Entities.PaymentProcessingLogs
                {
                    PaymentProcessingId = paymentProcessing.Id,
                    Status = PaymentProcessingStatus.Hold,
                    Type = PaymentProcessingLogTypes.Hold,
                    Notes = PaymentProcessingLogNotes.Hold
                });
            }

            // Update order status
            if (order.Status == OrderStatus.PendingPayment)
                order.Status = OrderStatus.PendingRenderApproval;

            await _ordersUnitOfWork.UpdateAsync(order);

            _requestStateServiceDictionary.TryGetState(requestKey, out var stripeTestDtoRead);
            stripeReceipt = stripeTestDtoRead;
            _requestStateServiceDictionary.RemoveState(requestKey);

            return stripeReceipt;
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
    }
}