namespace MedExchange.BAL.Domains.PaymentProcessing.Concretes.Services
{
    public class PaymentProcessingService : IPaymentProcessingService
    {
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly IPaymentProcessingUnitOfWork _paymentProcessingUnitOfWork;
        private readonly IOrdersUnitOfWork _ordersUnitOfWork;
        private readonly IPaymentProcessingLogsUnitOfWork _logsUnitOfWork;
        private readonly IEmailService _emailService;
        private readonly IBaseUnitOfWork<BankAccountRemittanceEmails> _remittanceEmailsUnitOfWork;
        private readonly IOrderFilesService _orderFilesService;

        public PaymentProcessingService(IEntityUnitOfWork entityUnitOfWork,
            IGenericService genericService, IPaymentProcessingUnitOfWork paymentProcessingUnitOfWork,
            IOrdersUnitOfWork ordersUnitOfWork, IPaymentProcessingLogsUnitOfWork logsUnitOfWork, 
            IEmailService emailService, IBaseUnitOfWork<BankAccountRemittanceEmails> remittanceEmailsUnitOfWork,
            IOrderFilesService orderFilesService)
        {
            _entityUnitOfWork = entityUnitOfWork;
            _genericService = genericService;
            _paymentProcessingUnitOfWork = paymentProcessingUnitOfWork;
            _ordersUnitOfWork = ordersUnitOfWork;
            _logsUnitOfWork = logsUnitOfWork;
            _emailService = emailService;
            _remittanceEmailsUnitOfWork = remittanceEmailsUnitOfWork;
            _orderFilesService = orderFilesService;
        }

        public async Task<OneOf<List<TransactionsForReadDto>, Response>> GetEntityTransactionsAsync(Guid entityId, SieveModel sieveModel)
        {
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId, ResponseMessages.Entity, false);
            if (result is not null) return result;

            var transactions = await _paymentProcessingUnitOfWork.GetEntityTransactionsAsync(entityId, sieveModel);

            var filtredModel = new SieveModel();
            filtredModel.Filters = sieveModel.Filters;
            filtredModel.Sorts = sieveModel.Sorts;
            var transactionsReadDto = await AssigningOrderingProviderImage(transactions);
            if (transactionsReadDto.IsT1) return transactionsReadDto.AsT1;

            if (transactionsReadDto.AsT0.Count > 0)
            {
                var count = await _paymentProcessingUnitOfWork.GetTransactionsCountByEntityIdAndFilterQuery(filtredModel, entityId);
                transactionsReadDto.AsT0[0].Count = count;
            }
            return transactionsReadDto;
        }

        private async Task<OneOf<List<TransactionsForReadDto>, Response>> AssigningOrderingProviderImage(List<TransactionsForReadDto> transactionsForReadDtos)
        {
            for (int i = 0; i < transactionsForReadDtos.Count; i++)
            {
                var transaction = transactionsForReadDtos[i];

                var OrderingProviderImage = await _entityUnitOfWork.GetEntityImage(transaction.EntityId);
                if (OrderingProviderImage != string.Empty)
                    transaction.OrderingProviderImage = OrderingProviderImage;
            }
            return transactionsForReadDtos;
        }

        public async Task<Response> CompleteOrderTransactionAsync(CompleteOrderTransactionForCreateDto orderTransactionForCreateDto)
        {
            //check order ids existence in db
            var orderIdsExist = await _genericService.CheckRecordExist(_ordersUnitOfWork, e => orderTransactionForCreateDto.OrderIds.Contains(e.Id), ResponseMessages.Order, false);
            if (orderIdsExist is not null) return orderIdsExist;
                        
            //retrive list of payment processing records
            var listOfPaymentProcessingRecords = await _paymentProcessingUnitOfWork.ReadRecordsByExpressionAsync(p => orderTransactionForCreateDto.OrderIds.Contains(p.OrderId) && p.Type == PaymentProcessingLogTypes.Claim);

            var transactionDate = DateTime.ParseExact(orderTransactionForCreateDto.CompletedTransactionDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None);
            
            //update payment processing records (transaction id and Type)
            listOfPaymentProcessingRecords.ForEach(p =>
            {
                p.TransactionId = orderTransactionForCreateDto.TransactionId;
                p.Type = PaymentProcessingLogTypes.Completed;
                p.Status = PaymentProcessingStatus.Completed;
                p.CompletedTransactionDate = transactionDate;
                p.BankAccountId = orderTransactionForCreateDto.BankAccountId;
            });
            //update payment processing records in db
            await _paymentProcessingUnitOfWork.UpdateRangeAsync(listOfPaymentProcessingRecords);

            var orderIds = listOfPaymentProcessingRecords.Select(pp => pp.OrderId).ToList();

            var entity = await _entityUnitOfWork.ReadRecordByExpressionAsync(
                e => e.Orders.Any(o => o.Id == orderIds[0])
                );

            var uploadedFilesDetails = await _orderFilesService.GenerateRemittanceAdviceDocuments(orderIds);

            var remittanceAdviceEmails = await _remittanceEmailsUnitOfWork.GetSelectedColumnsByConditionToListAsync(e =>
                e.BankAccountInfos.EntityId == entity.Id
                && orderTransactionForCreateDto.BankAccountId == e.BankAccountInfos.Id,
                e => e.Email
            );

            if (remittanceAdviceEmails.Count > 0)
            {
                var orderNumbers = await _ordersUnitOfWork.GetSelectedColumnsByConditionToListAsync(
                    o=> orderIds.Contains(o.Id),
                    o => o.OrderTrackingNumber
                );

                var legalInfo = await _genericService.GetGlobalInfo();
                var emailBody = string.Format(
                    ResponseMessages.RemittanceAdviceTransactionEmail,
                    entity.Name,
                    orderTransactionForCreateDto.TransactionId,
                    Formatter.CommaSeparetedListToString(orderNumbers),
                    transactionDate.Date.ToShortDateString(),
                    legalInfo.TechnicalSupportPhoneNumber,
                    legalInfo.SupportEmail,
                    legalInfo.MedExchangeCorporateAddress.ToString()
                );

                var message = new EmailSender(remittanceAdviceEmails, ResponseMessages.RemittanceAdviceDocument, emailBody, nameof(ResponseMessages.RemittanceAdviceTransactionEmail));
                message.Attachments.AddRange(uploadedFilesDetails);
                var emailResult = await _emailService.SendEmail(message, ToType.RenderingPracticeAdmin);

                if (!emailResult)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidSendingEmail);
            }

            //create payment processing log column for each order
            var listOfPaymentProcessingLogs = listOfPaymentProcessingRecords.Select(p =>
                new PaymentProcessingLogsForCreateDto()
                {
                    PaymentProcessingId = p.Id,
                    Type = PaymentProcessingLogTypes.Completed,
                    Notes = PaymentProcessingLogNotes.Completed,
                    Status = PaymentProcessingStatus.Completed,
                }).ToList();
            //create payment processing logs in db for each order
            var createdLogs = await _logsUnitOfWork.AddRangeAsync(listOfPaymentProcessingLogs.Adapt<List<Common.Entities.PaymentProcessingLogs>>());
            //return created logs
            return await _genericService.CreateResponse(ResponseMessages.Success,ResponseMessages.TransactionCompleted);
        }

        //methode to retrive all orders
        public async Task<List<OrdersForTransactionTrackingReadDto>> GetAllOrders(SieveModel model)
        {
            //get ordersTransactions from db
            var orders = await _ordersUnitOfWork.GetOrders(model);
            //get orders count
            var filteredModel = new SieveModel();
            filteredModel.Filters = model.Filters;
            filteredModel.Sorts = model.Sorts;

            if (orders.Count > 0)
            {
                var count = await _ordersUnitOfWork.GetAdminTransactionsCountByFilterQuery(filteredModel);
                orders[0].Count = count;
            }
            return orders;
        }
    }
}