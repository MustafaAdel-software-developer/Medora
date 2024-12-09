namespace MedExchange.BAL.Domains.PaymentProcessing.SieveConfiguration
{
    public class PaymentProcessingSieveConfiguration : ISieveConfiguration
    {
        public void Configure(SievePropertyMapper mapper)
        {
            mapper.Property<TransactionsForReadDto>(t => t.Type)
                  .CanFilter();
            mapper.Property<TransactionsForReadDto>(t => t.Order.Service.Name)
                  .CanFilter().CanSort();
            mapper.Property<TransactionsForReadDto>(t => t.Order.Entity.Name)
                 .CanFilter().CanSort();
            mapper.Property<TransactionsForReadDto>(t => t.Order.ResultedAt)
                  .CanFilter().CanSort();
            mapper.Property<TransactionsForReadDto>(t => t.Order.Charge).CanSort();
            mapper.Property<TransactionsForReadDto>(t => t.CompletedTransactionDate).CanFilter().CanSort();

            mapper.Property<Common.Entities.PaymentProcessing>(pp => pp.Type)
                  .CanFilter();
            mapper.Property<Common.Entities.PaymentProcessing>(pp => pp.Order.Service.Name)
                  .CanFilter().CanSort();
            mapper.Property<Common.Entities.PaymentProcessing>(pp => pp.Order.Entity.Name)
                  .CanFilter().CanSort();
            mapper.Property<Common.Entities.PaymentProcessing>(pp => pp.Order.ResultedAt)
                  .CanFilter().CanSort();
            mapper.Property<Common.Entities.PaymentProcessing>(pp => pp.Order.Charge).CanSort();
            mapper.Property<Common.Entities.PaymentProcessing>(t => t.CompletedTransactionDate).CanFilter().CanSort();

            mapper.Property<OrdersForTransactionTrackingReadDto>(op => op.Entity.Identifications.ApplicationUser.FirstName).CanFilter();
            mapper.Property<OrdersForTransactionTrackingReadDto>(op => op.OrderedDate).CanSort().CanFilter();
            mapper.Property<OrdersForTransactionTrackingReadDto>(op => op.Service.Entity.Name).CanFilter();
            mapper.Property<OrdersForTransactionTrackingReadDto>(op => op.Entity.Name).CanFilter();
            mapper.Property<OrdersForTransactionTrackingReadDto>(op => op.Id).CanSort().CanFilter();
            mapper.Property<OrdersForTransactionTrackingReadDto>(op => op.OrderTrackingNumber).CanSort().CanFilter();
            mapper.Property<OrdersForTransactionTrackingReadDto>(op => op.PaymentProcessing.Status).CanFilter();
            mapper.Property<OrdersForTransactionTrackingReadDto>(op => op.PaymentProcessing.TransactionId).CanFilter();
            mapper.Property<OrdersForTransactionTrackingReadDto>(op => op.PaymentProcessing.StripeTransactions.PaymentIntentId).CanFilter();
        }
    }
}