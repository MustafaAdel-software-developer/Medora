namespace MedExchange.BAL.Domains.PaymentProcessingLogs.Concretes.Services
{
    public class PaymentProcessingLogsService : IPaymentProcessingLogsService
    {
        private readonly IPaymentProcessingLogsUnitOfWork _paymentProcessingLogsUnitOfWork;
        private readonly IStripeTransactionsUnitOfWork _stripeTransactionUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly IPaymentProcessingUnitOfWork _paymentProcessingUnitOfWork;

        public PaymentProcessingLogsService(IPaymentProcessingLogsUnitOfWork paymentProcessingLogsUnitOfWork,
            IStripeTransactionsUnitOfWork stripeTransactionUnitOfWork, IGenericService genericService, IPaymentProcessingUnitOfWork paymentProcessingUnitOfWork)
        {
            _paymentProcessingLogsUnitOfWork = paymentProcessingLogsUnitOfWork;
            _stripeTransactionUnitOfWork = stripeTransactionUnitOfWork;
            _genericService = genericService;
            _paymentProcessingUnitOfWork = paymentProcessingUnitOfWork;
        }

        //method to insert payment processing logs

        public async Task<PaymentProcessingLogsForReadDto> InsertPaymentProcessingLogs(
            PaymentProcessingLogsForCreateDto paymentProcessingLogs)
        {
            var createdPaymentProcessingLogs =
                await _paymentProcessingLogsUnitOfWork.CreateAsync(paymentProcessingLogs
                    .Adapt<Common.Entities.PaymentProcessingLogs>());
            return createdPaymentProcessingLogs.Adapt<PaymentProcessingLogsForReadDto>();
        }

        //get payment processing logs by order id
        public async Task<OneOf<List<PaymentProcessingLogsForReadDto>, Response>> GetPaymentProcessingLogsByOrderId(Guid orderId)
        {
            var result = await _genericService.GetRecordExist(_paymentProcessingUnitOfWork, e => e.OrderId == orderId);
            if (result.IsT1) return result.AsT1;

            //check if payment processing is null
            var paymentProcessingId = result.AsT0.Id;
            var paymentProcessingLogs = await _paymentProcessingLogsUnitOfWork.ReadRecordsByExpressionAsync(e => e.PaymentProcessingId == paymentProcessingId);
            var stripeTransaction = await _stripeTransactionUnitOfWork.ReadRecordByExpressionAsync(e => e.PaymentProcessingId == paymentProcessingId);

            var paymentProcessingLogsList = paymentProcessingLogs.Select(PaymentLogs => new PaymentProcessingLogsForReadDto
            {
                Status = PaymentLogs.Status,
                transactionId = PaymentLogs.Type == "Payment" || PaymentLogs.Type == "Claim" ? stripeTransaction.PaymentIntentId : PaymentLogs.Type == "Remit" ? result.AsT0.TransactionId : null,
                CreatedAt = DateTime.SpecifyKind(PaymentLogs.CreatedAt, DateTimeKind.Utc),
                Type = PaymentLogs.Type,
                Notes = PaymentLogs.Notes
            })
                .OrderBy(pp => pp.Status)
                .ToList();

            return paymentProcessingLogsList;
        }
    }
}