namespace MedExchange.BAL.Domains.OrderBillableItem.Concretes.Repositories
{
    public class OrderBillableItemsRepository : BaseRepository<OrderBillableItems>, IOrderBillableItemsRepository
    {
        public OrderBillableItemsRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<List<Service.Dtos.BillableItem>> GetBillableItemsByOrderId(Guid orderId)
        {
            var queryablePractices = _table
            .AsNoTracking()
            .Where(bi => bi.OrderId == orderId)
            .Select(bi => new Service.Dtos.BillableItem
            {
                Id = bi.BillableItemHistoryId,
                Units = bi.BillableItemUnits
            });
            return await queryablePractices.ToListAsync();
        }

        public async Task<List<OrderBillableItems>> GetOrderBillableItemsData(Guid orderId)
        {
            var orderBillableItems = await _table
                .AsNoTracking()
                .Include(obi => obi.BillableItemHistory)
                .Where(obi => obi.OrderId == orderId)
                .ToListAsync();

            return orderBillableItems;
        }
    }
}
