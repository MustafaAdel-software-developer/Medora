namespace MedExchange.BAL.Domains.BillableItem.Concretes.Repositories
{
    public class BillableItemsRepository : BaseRepository<BillableItems>, IBillableItemsRepository
    {
        private readonly ISieveProcessor _sieveProcessor;

        public BillableItemsRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor) : base(dbContext)
        {
            _sieveProcessor = sieveProcessor;
        }

        public async Task<List<BillableItemsForReadDto>> GetAllBillableItems(Guid entityId, SieveModel sieveModel, List<Guid>? idsToExcept, bool isExcept)
        {
            var queryableBillableItems = isExcept
                ? _table.AsNoTracking().Where(bi =>
                    bi.EntityId == entityId && bi.IsEnabled == true && !idsToExcept.Contains(bi.Id))
                : _table.AsNoTracking().Where(bi =>
                    bi.EntityId == entityId && bi.IsEnabled == true && idsToExcept.Contains(bi.Id));

            var billableItemsForRead = queryableBillableItems.Select(bi => new BillableItemsForReadDto
            {
                Id = bi.Id,
                AttributeType = bi.AttributeType,
                Classification = bi.Classification,
                AttributeTypeValue = bi.AttributeTypeValue,
                ChargeAmount = bi.ChargeAmount,
                ShortDescription = bi.ShortDescription,
                LongDescription = bi.LongDescription,
                Description = bi.Description,
                Hcpcs = bi.Hcpcs,
                Mod1 = bi.Mod1,
                Mod2 = bi.Mod2,
                Mod3 = bi.Mod3,
                Mod4 = bi.Mod4,
                DefaultUnits = bi.DefaultUnits,
                IsEnabled = bi.IsEnabled,
                CptCode = bi.CptCode != null ? new CptCodesForReadDto
                {
                    Id = bi.CptCode.Id,
                    CPTCode = bi.CptCode.CPTCode,
                    CriticalMod = bi.CptCode.CriticalMod,
                    Description = bi.CptCode.Description,
                    FriendlyFull = bi.CptCode.FriendlyFull,
                    FriendlyShort = bi.CptCode.FriendlyShort
                } : null
            });
            var filterString = sieveModel.Filters;
            if (sieveModel.Filters is not null)
            {
                var searchTerms = sieveModel.Filters.Split(' ');
                var filterBuilder = new StringBuilder();

                foreach (var term in searchTerms)
                {
                    filterBuilder.Append($"(longDescription|description|shortDescription|hcpcs)@=*{term},");
                }
                sieveModel.Filters = filterBuilder.ToString().TrimEnd(',');
            }
            billableItemsForRead = _sieveProcessor.Apply(sieveModel, billableItemsForRead);
            var billableItems = await billableItemsForRead.ToListAsync();
            var filteredModel = new SieveModel
            {
                Filters = sieveModel.Filters,
                Sorts = sieveModel.Sorts
            };

            billableItems = billableItems.OrderBy(c => c.Hcpcs).ToList();
            if (billableItems.Count > 0)
            {
                var count = await GetBillableItemsCountByEntityIdAndFilter(entityId, filteredModel, idsToExcept, isExcept);
                billableItems[0].Count = count;
            }

            return billableItems;
        }

        private async Task<int> GetBillableItemsCountByEntityIdAndFilter(Guid entityId, SieveModel sieveModel, List<Guid>? idsToExcept, bool isExcept)
        {
            var queryableRecords = isExcept
                ? _table
                    .AsNoTracking()
                    .Where(bi => bi.EntityId == entityId && bi.IsEnabled == true && !idsToExcept.Contains(bi.Id))
                : _table
                    .AsNoTracking()
                    .Where(bi => bi.EntityId == entityId && bi.IsEnabled == true && idsToExcept.Contains(bi.Id));
            queryableRecords = _sieveProcessor.Apply(sieveModel, queryableRecords);
            var count = await queryableRecords.CountAsync();
            return count;
        }
    }
}