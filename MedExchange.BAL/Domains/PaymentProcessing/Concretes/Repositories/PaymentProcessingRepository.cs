namespace MedExchange.BAL.Domains.PaymentProcessing.Concretes.Repositories
{
    public class PaymentProcessingRepository : BaseRepository<Common.Entities.PaymentProcessing>, IPaymentProcessingRepository
    {
        private readonly ISieveProcessor _sieveProcessor;

        public PaymentProcessingRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor) : base(dbContext)
        {
            _sieveProcessor = sieveProcessor;
        }

        public async Task<List<TransactionsForReadDto>> GetEntityTransactionsAsync(Guid entityId, SieveModel sieveModel)
        {
            // Step 1: Apply the base query without the DTO projection
            var baseQuery = _table.AsNoTracking()
                .Where(pp => pp.Order.Service.EntityId == entityId).OrderByDescending(pp => pp.Order.OrderTrackingNumber);

            // Step 2: Apply Sieve filtering and sorting to the base query
            var filteredQuery = _sieveProcessor.Apply(sieveModel, baseQuery);

            // Step 3: Project the filtered results into the DTO
            var transactions = filteredQuery.Select(pp => new TransactionsForReadDto
            {
                Id = pp.Id,
                OrderNumber = pp.Order.OrderTrackingNumber,
                ServiceName = pp.Order.Service.Name,
                OrderedBy = pp.Order.Entity.Name,
                EntityId = pp.Order.Entity.Id,
                ResultedAt = pp.Order.ResultedAt != null ? DateTime.SpecifyKind(pp.Order.ResultedAt.Value, DateTimeKind.Utc) : null,
                Order = pp.Order,
                Type = pp.Type,
                Charge = pp.Order.ServiceCharge,
                CompletedTransactionDate = pp.CompletedTransactionDate,
                TransactionId = pp.TransactionId
            });

            // Step 4: Execute the query and return the results
            return await transactions.ToListAsync();
        }

        public async Task<List<RemittanceAdivePdfInitialDto>> GetTransactionsByExpressionAsync(Expression<Func<Common.Entities.PaymentProcessing, bool>> expression)
        {
            return await _table
                .Where(expression)
                .Select(pp => new RemittanceAdivePdfInitialDto
                {
                    Id = pp.Id,
                    OrderId = pp.OrderId,
                    EntityId = pp.Order.Service.Entity.Id,
                    TransactionId = pp.TransactionId,
                    CompletedTransactionDate = pp.CompletedTransactionDate,
                    StripeTransactionIntentId = pp.StripeTransactions.PaymentIntentId,
                    EntityName = pp.Order.Service.Entity.Name,
                    EntityPrincipalAddress = pp.Order.Service.Entity.Locations.FirstOrDefault(loc => loc.AddressId == pp.Order.Service.Entity.EntityPrincipalAddressId).Address,
                    TaxId = pp.Order.Service.Entity.Identifications.TaxID,
                    Npis = pp.Order.Service.Entity.Identifications.Npis.Select(npi => npi.NpiNumber).ToList(),
                    AccountEncounterIdentifier = pp.Order.AccountEncounterIdentifier,
                    OrderTrackingNumber = pp.Order.OrderTrackingNumber,
                    ServiceCharge = pp.Order.ServiceCharge,
                    EncryptedPatientName = pp.Order.PatientName,
                    EncryptedPatientPhoneNumber = pp.Order.PatientPhoneNumber,
                    BillableItems = pp.Order.OrderBillableItems.Select(bi => new RemittanceAdiveBillableItemInitialDto
                    {
                        Hcpcs = bi.BillableItemHistory.Hcpcs,
                        Mod1 = bi.BillableItemHistory.Mod1,
                        Mod2 = bi.BillableItemHistory.Mod2,
                        Mod3 = bi.BillableItemHistory.Mod3,
                        Mod4 = bi.BillableItemHistory.Mod4,
                        Units = bi.BillableItemUnits,
                        UnitPrice = bi.UnitPrice,
                    }).ToList(),
                })
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> GetTransactionsCountByEntityIdAndFilterQuery(SieveModel sieveModel, Guid entityId)
        {
            var queryableRecords = _table
                .AsNoTracking()
                .Where(pp => pp.Order.Service.EntityId == entityId);
            queryableRecords = _sieveProcessor.Apply(sieveModel, queryableRecords);
            var count = await queryableRecords.CountAsync();
            return count;
        }

        public async Task<DateTime?> GetOrderPaymentDateByOrderId(Guid orderId)
        {
            var paymentProcessing = await _table
                .AsNoTracking()
                .Include(pp => pp.PaymentProcessingLogs)
                .FirstOrDefaultAsync(pp => pp.OrderId == orderId);

            if (paymentProcessing?.PaymentProcessingLogs == null)
            {
                return null;
            }

            var paymentDate = paymentProcessing.PaymentProcessingLogs
                .Where(ppl => ppl.Status == PaymentProcessingStatus.Captured || ppl.Status == PaymentProcessingStatus.Hold)
                .Max(ppl => (DateTime?)ppl.CreatedAt);

            return paymentDate;
        }
    }
}