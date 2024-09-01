public class OrdersRepository : BaseRepository<Orders>, IOrdersRepository
{
    private readonly ISieveProcessor _sieveProcessor;
    private readonly IGenericService _genericService;
    private readonly ApplicationDbContext _dbContext;

    public OrdersRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor, IUserService userService, IGenericService genericService) : base(dbContext)
    {
        _sieveProcessor = sieveProcessor;
        _genericService = genericService;
        _dbContext = dbContext;
    }

    public async Task<int> GetInProgressOrdersCountByEntityId(Guid entityId)
    => await _table.AsNoTracking()
        .Where(o => o.Service.EntityId == entityId &&
        (o.Status == OrderStatus.Ordered || o.Status == OrderStatus.Scheduled))
        .CountAsync();

    public async Task<List<OrdersForReadDto>> GetOrders(Guid entityId, SieveModel sieveModel)
    {
        var orders = (
            from o in _table.AsNoTracking()
                          .Where(o => o.Service.EntityId == entityId)
                          .AsSplitQuery()
                          .Include(o => o.PaymentProcessing.StripeTransactions.PaymentLink)

            // Join for ArchievedByUserName
            join archievedUser in _dbContext.Users
                on o.ArchievedBy equals archievedUser.Id into archievedUserJoin
            from archieved in archievedUserJoin.DefaultIfEmpty()

            // Join for CancelledByUserName
            join cancelledUser in _dbContext.Users
                on o.CancelledBy equals cancelledUser.Id into cancelledUserJoin
            from cancelled in cancelledUserJoin.DefaultIfEmpty()

            select new OrdersForReadDto
            {
                Id = o.Id,
                PatientName = o.PatientName,
                PatientPhoneNumber = o.PatientPhoneNumber,
                PatientEmail = o.PatientEmail,
                HasConfidentialInternalNote = !o.ConfidentialInternalNote.IsNullOrEmpty(),
                OrderTrackingNumber = o.OrderTrackingNumber,
                ServiceName = o.Service.Name,
                ServiceType = o.ServiceType,
                Service = o.Service,
                Entity = o.Entity,
                OrderedEntityId = o.OrderedEntityId,
                Status = o.Status,
                Charge = o.ServiceCharge,
                OrderType = o.OrderType,
                OrderedBy = o.Entity.Name,
                CancelledBy = o.CancelledBy,
                ArchievedBy = o.ArchievedBy,
                ArchievedByUserName = archieved.UserName,
                CancelledByUserName = cancelled.UserName,
                ArchievedAt = o.ArchievedAt,
                OrderedDate = o.OrderedDate,
                ScheduledDate = o.ScheduledDate,
                HasResultFiles = o.OrderFiles.Any(f => f.Type == OrderFilesTypes.Result),
                HasAttachmentFiles = o.OrderFiles.Any(f => f.Type == OrderFilesTypes.Attachment),
                PaymentLink = o.PaymentProcessing.StripeTransactions.PaymentLink.PaymentLink,
                HasNonRefundableItems = o.HasNonRefundableItems
            }
        );

        orders = _sieveProcessor.Apply(sieveModel, orders);
        return await orders.ToListAsync();
    }

    public async Task<List<OrdersForReadDto>> GetOrderingPracticeOrders(Guid entityId, SieveModel sieveModel)
    {
        var (providersIds, hasTeamsWithoutProviders) = await _genericService.GetEntityUserTeamsProvidersIds();

        // Base query that's common to all cases
        var baseQuery = _table.AsNoTracking()
            .Where(o => o.OrderedEntityId == entityId);

        IQueryable<Orders> query;

        if (providersIds == null)
            query = baseQuery;

        else if (!providersIds.Any())
            // Case 2: providersIds is empty - return only external orders
            query = baseQuery.Where(o => o.OrderType == OrderType.External);

        else
            // Case 3: providersIds has values - return internal orders for these providers + all external orders
            query = baseQuery.Where(o =>
                providersIds.Contains(o.AssignedProviderId) ||
                o.OrderType == OrderType.External);

        var orders = (
            from o in query
                // Join for AssignedProviderName
            join assignedUser in _dbContext.Users
                on (o.OrderType == OrderType.Internal ? o.AssignedProviderId : o.OrderedBy) equals assignedUser.Id into assignedUserJoin
            from assigned in assignedUserJoin.DefaultIfEmpty()

                // Join for ArchievedByName
            join archievedUser in _dbContext.Users
                on o.ArchievedBy equals archievedUser.Id into archievedUserJoin
            from archieved in archievedUserJoin.DefaultIfEmpty()

                // Join for CancelledByName
            join cancelledUser in _dbContext.Users
                on o.CancelledBy equals cancelledUser.Id into cancelledUserJoin
            from cancelled in cancelledUserJoin.DefaultIfEmpty()

            select new OrdersForReadDto
            {
                Id = o.Id,
                PatientName = o.PatientName,
                OrderTrackingNumber = o.OrderTrackingNumber,
                ServiceName = o.Service.Name,
                Service = o.Service,
                Entity = o.Entity,
                OrderType = o.OrderType,
                OrderedEntityId = o.OrderedEntityId,
                Status = o.Status,
                Charge = o.Charge,
                ServiceType = o.ServiceType,
                OrderedBy = o.OrderedBy,
                OfferedBy = o.Service.Entity.Name,
                CancelledBy = o.CancelledBy,
                ArchievedBy = o.ArchievedBy,
                ArchievedAt = o.ArchievedAt,
                OrderedDate = o.OrderedDate,
                ScheduledDate = o.ScheduledDate,
                HasResultFiles = o.OrderFiles.Any(o => o.Type == OrderFilesTypes.Result),
                HasAttachmentFiles = o.OrderFiles.Any(o => o.Type == OrderFilesTypes.Attachment),
                HasDocuments = o.OrderDocuments.Any(),
                PaymentLink = o.PaymentProcessing.StripeTransactions.PaymentLink.PaymentLink,
                AssignedProviderId = o.OrderType == OrderType.Internal ? o.AssignedProviderId : o.OrderedBy,
                ServiceId = o.ServiceId,
                AssignedProviderName = assigned.UserName,
                ArchievedByUserName = archieved.UserName,
                CancelledByUserName = cancelled.UserName,
                IsCheckInPassFileAvailable =
                    ((o.Status == OrderStatus.Ordered && o.ServiceType == ServiceType.WalkIn) ||
                        (o.Status == OrderStatus.Scheduled && o.ServiceType == ServiceType.Scheduled))
                    && o.Service.SendCheckInPass,
                HasNonRefundableItems = o.HasNonRefundableItems
            }
        );

        orders = _sieveProcessor.Apply(sieveModel, orders);
        return await orders.ToListAsync();
    }

    public async Task<int> GetOrdersCount(OrderStatus status, Guid entityId, int days)
    {
        IQueryable<Orders> query = _table.AsNoTracking()
            .Where(o => o.Service.EntityId == entityId &&
                        o.Status == status);

        if (days > 0)
        {
            DateTime startDate = DateTime.UtcNow.AddDays(-days);
            query = query.Where(o => o.OrderedDate >= startDate);
        }

        return await query.CountAsync();
    }

    public async Task<decimal> GetOrdersRevenue(Guid entityId, int days)
    {
        IQueryable<Orders> query = _table.AsNoTracking()
            .Where(o => o.Service.EntityId == entityId &&
                        o.Status == OrderStatus.Resulted && o.PaymentProcessing.Status == PaymentProcessingStatus.Completed);

        if (days > 0)
        {
            DateTime startDate = DateTime.UtcNow.AddDays(-days);
            query = query.Where(o => o.OrderedDate >= startDate);
        }
        return await query
        .Select(o => o.ServiceCharge)
            .SumAsync();
    }

    public async Task<List<OrderChargeDto>> GetResultedOrdersCharge(Guid serviceId)
    {
        var ordersRows = await _table.AsNoTracking()
            .Where(o => o.ServiceId == serviceId && o.Status == OrderStatus.Resulted && o.PaymentProcessing.Status == PaymentProcessingStatus.Claim)
            .Select(o => new OrderChargeDto
            {
                Id = o.Id,
                Charge = o.Charge,
                OrderNumber = o.OrderTrackingNumber,
                ServiceFees = o.OrderFee != 0
                    ? o.OrderFee
                    : (o.Charge == o.ServiceCharge
                        ? 0
                        : (o.Service.EntityId == o.OrderedEntityId
                            ? o.Entity.InternalPracticeFees
                            : o.Service.Entity.Fees)),
                PracticeChargeCapacity = o.OrderChargeCapacity != 0
                    ? o.OrderChargeCapacity
                    : (o.Charge == o.ServiceCharge ? 0 : o.Service.Entity.ServiceChargeCapacity),
                ServiceCharge = o.ServiceCharge,
                SupplyFees = o.Service.Entity.SupplyFees
            })
            .ToListAsync();
        return ordersRows;
    }

    public async Task<int> GetResultedOrdersCount(List<Guid> servicesIds)
    {
        var count = 0;
        foreach (var serviceId in servicesIds)
        {
            var orderRow = await _table.AsNoTracking()
                .Where(o => o.ServiceId == serviceId && o.Status == OrderStatus.Resulted && o.PaymentProcessing.Status == PaymentProcessingStatus.Claim)
                .CountAsync();
            if (orderRow > 0)
                count += orderRow;
        }
        return count;
    }

    public async Task<List<TopOrderingProvidersReadDto>> GetTopOrderingProviders(Guid entityId, int days)
    {
        IQueryable<Orders> query = _table.AsNoTracking().AsSplitQuery()
            .Where(o => o.Service.EntityId == entityId && o.Status == OrderStatus.Resulted);

        if (days > 0)
        {
            DateTime startDate = DateTime.UtcNow.AddDays(-days);
            query = query.Where(o => o.OrderedDate >= startDate);
        }

        var topFiveOrderingProviders = await query
            .GroupBy(o => o.OrderedBy)
            .OrderByDescending(group => group.Count())
            .Take(5)
            .AsSplitQuery()
            .AsNoTracking()
            .Select(group => new TopOrderingProvidersReadDto
            {
                OrderProviderName = group.Key,
                OrderPracticeName = group.First().Entity.Name,
                LastOrderDate = group.Max(o => o.OrderedDate),
                OrdersCount = group.Count(),
                OrderProviderImage = group.First().OrderedBy
            })
            .ToListAsync();

        return topFiveOrderingProviders;
    }

    public async Task<int> GetOrdersCountByEntityIdAndFilterQuery(SieveModel sieveModel, Guid entityId)
    {
        var queryableRecords = _table
            .AsNoTracking()
            .Where(pp => pp.Service.EntityId == entityId);
        queryableRecords = _sieveProcessor.Apply(sieveModel, queryableRecords);
        var count = await queryableRecords.CountAsync();
        return count;
    }

    public async Task<int> GetOrderingPracticeOrdersCountByEntityIdAndFilterQuery(
    SieveModel sieveModel,
    Guid entityId)
    {
        var (providersIds, hasTeamsWithoutProviders) = await _genericService.GetEntityUserTeamsProvidersIds();

        // Base query that's common to all cases
        var baseQuery = _table.AsNoTracking()
            .Where(o => o.OrderedEntityId == entityId);

        IQueryable<Orders> queryableRecords;

        if (providersIds == null)
            queryableRecords = baseQuery;

        else if (!providersIds.Any())
            // Case 2: providersIds is empty - return only external orders
            queryableRecords = baseQuery.Where(o => o.OrderType == OrderType.External);

        else
            // Case 3: providersIds has values - return internal orders for these providers + all external orders
            queryableRecords = baseQuery.Where(o =>
                providersIds.Contains(o.AssignedProviderId) ||
                o.OrderType == OrderType.External);

        return await _sieveProcessor.Apply(sieveModel, queryableRecords)
            .CountAsync();
    }

    public async Task<List<OrdersForTransactionTrackingReadDto>> GetOrders(SieveModel sieveModel)
    {
        var queryableOrders = _table
            .AsNoTracking()
            .AsSplitQuery()
            .Where(
                o => o.PaymentProcessing.Status >= PaymentProcessingStatus.Unpaid &&
                o.Entity.DeletedAt == null && o.Service.Entity.DeletedAt == null
            );
        
        var filteredOrders = _sieveProcessor.Apply(sieveModel, queryableOrders);

        var orders = filteredOrders.Select(orders => new OrdersForTransactionTrackingReadDto
            {
                Id = orders.Id,
                OrderById = orders.OrderedBy,
                OrderedDate = DateTime.SpecifyKind(orders.OrderedDate, DateTimeKind.Utc),
                Fees = orders.Service.EntityId == orders.OrderedEntityId ? orders.Entity.InternalPracticeFees : orders.Service.Entity.Fees,
                Charge = orders.Charge,
                ServiceCharg = orders.ServiceCharge,
                EntityId = orders.Service.EntityId,
                OfferedBy = orders.Service.Entity.Name,
                Status = orders.PaymentProcessing.Status,
                TransactionId = orders.PaymentProcessing.TransactionId ?? orders.PaymentProcessing.StripeTransactions.PaymentIntentId,
                OrderedBy = orders.Entity.Name,
                Entity = orders.Entity,
                Service = orders.Service,
                PaymentProcessing = orders.PaymentProcessing,
                OrderTrackingNumber = orders.OrderTrackingNumber
            });

        return await orders.ToListAsync();
    }

    public async Task<int> GetAdminTransactionsCountByFilterQuery(SieveModel sieveModel)
    {
        var queryableRecords = _table
            .AsNoTracking()
            .Where(
                o => o.PaymentProcessing.Status >= PaymentProcessingStatus.Unpaid &&
                o.Entity.DeletedAt == null && o.Service.Entity.DeletedAt == null
            );
        queryableRecords = _sieveProcessor.Apply(sieveModel, queryableRecords);
        var count = await queryableRecords.CountAsync();
        return count;
    }

    public async Task<int> GetHoldedOrdersCountByEntityId(Guid entityId)
    => await _table
        .AsNoTracking()
        .Where(o => o.Status == OrderStatus.PendingRenderApproval && o.Service.EntityId == entityId)
        .AsSplitQuery()
        .CountAsync();

    public async Task<List<OrderNotificationsDto>> GetOrdersNotificationsByEntityId(Guid entityId)
    => await _table.AsNoTracking()
        .Where(o => o.OrderedEntityId == entityId && o.BellNotifications.IsRead == false && (o.Status == OrderStatus.Ordered || o.Status == OrderStatus.CancelledHoldByRenderProvider))
        .AsSplitQuery()
        .Select(o => new OrderNotificationsDto
        {
            OrderNotificationId = o.BellNotifications.Id,
            OrderTrackingNumber = o.OrderTrackingNumber,
            OfferedBy = o.Service.Entity.Name,
            Status = o.Status,
        })
        .ToListAsync();

    public async Task<int> GetLastOrderTrackingNumberCounter()
    {
        return await _table
        .AsNoTracking()
        .IgnoreQueryFilters()
        .Select(o => o.OrderTrackingNumberCounter)
        .MaxAsync();
    }

    public async Task<long> GetLastOrderTrackingNumber()
    {
        var maxTrackingNumber = await _table
        .AsNoTracking()
        .IgnoreQueryFilters()
        .OrderByDescending(o => o.OrderTrackingNumber)
        .Select(o => o.OrderTrackingNumber)
        .FirstOrDefaultAsync();

        return maxTrackingNumber;
    }


    public async Task<int> GetInProgressOrders(Guid entityId, int days)
    {
        var query = _table
            .AsNoTracking()
            .Where(order => order.Service.EntityId == entityId &&
                      (order.Status == OrderStatus.Ordered || order.Status == OrderStatus.Scheduled));

        if (days > 0)
        {
            DateTime startDate = DateTime.UtcNow.AddDays(-days);
            query = query.Where(order => order.OrderedDate >= startDate);
        }

        return await query.CountAsync();
    }
}