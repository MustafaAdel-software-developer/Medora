public class OrdersSieveConfigurations : ISieveConfiguration
{
    public void Configure(SievePropertyMapper mapper)
    {
        // --------------
        // OrdersForReadDto
        // --------------

        mapper.Property<OrdersForReadDto>(o => o.ArchievedAt)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.Status)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.OrderTrackingNumber)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.PatientName)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.OrderedBy)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.CancelledBy)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.ScheduledDate)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.OrderedDate)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.Entity.Name)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(op => op.Entity.Identifications.ApplicationUser.FirstName)
            .CanFilter();

        mapper.Property<OrdersForReadDto>(o => o.Service.Name)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(op => op.Service.Entity.Name)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.ServiceName)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.AssignedProviderName)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.OfferedBy)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.Charge)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.ServiceType)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.ArchievedBy)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.ArchievedByUserName)
            .CanFilter().CanSort();

        mapper.Property<OrdersForReadDto>(o => o.CancelledByUserName)
            .CanFilter().CanSort();

        // --------------
        // Orders
        // --------------

        mapper.Property<Orders>(o => o.ArchievedAt)
            .CanFilter().CanSort();

        mapper.Property<Orders>(o => o.Status)
            .CanFilter().CanSort();

        mapper.Property<Orders>(op => op.OrderTrackingNumber)
            .CanFilter().CanSort();

        mapper.Property<Orders>(o => o.PatientName)
            .CanFilter().CanSort();

        mapper.Property<Orders>(o => o.OrderedBy)
            .CanFilter().CanSort();

        mapper.Property<Orders>(o => o.ScheduledDate)
            .CanFilter().CanSort();

        mapper.Property<Orders>(op => op.OrderedDate)
            .CanFilter().CanSort();

        mapper.Property<Orders>(op => op.Entity.Name)
            .CanFilter().CanSort();

        mapper.Property<Orders>(op => op.Entity.Identifications.ApplicationUser.FirstName)
            .CanFilter();

        mapper.Property<Orders>(o => o.Service.Name)
            .CanFilter().CanSort();

        mapper.Property<Orders>(op => op.Service.Entity.Name)
            .CanFilter().CanSort();

        mapper.Property<Orders>(o => o.Service.ServiceType)
            .CanFilter().CanSort();

        mapper.Property<Orders>(o => o.CancelledBy)
            .CanFilter().CanSort();

        mapper.Property<Orders>(o => o.ArchievedBy)
            .CanFilter().CanSort();

        mapper.Property<Orders>(o => o.Charge)
            .CanFilter().CanSort();

        mapper.Property<Orders>(op => op.Id)
            .CanFilter().CanSort();

        mapper.Property<Orders>(op => op.PaymentProcessing.Status)
            .CanFilter();

        mapper.Property<Orders>(op => op.PaymentProcessing.TransactionId)
            .CanFilter();

        mapper.Property<Orders>(op => op.PaymentProcessing.StripeTransactions.PaymentIntentId)
            .CanFilter();
    }
}