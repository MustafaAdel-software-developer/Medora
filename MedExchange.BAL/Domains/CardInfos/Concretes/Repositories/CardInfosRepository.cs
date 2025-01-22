public class CardInfosRepository : BaseRepository<CardInfos>, ICardInfosRepository
{
    public CardInfosRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<CardInfosForReadDto>> GetCards(Guid entityId)
    {
        var orders = await _table.AsNoTracking()
            .Where(o => o.EntityId == entityId)
            .Select(o => new CardInfosForReadDto
            {
                Id = o.Id,
                CardHolderName = o.CardHolderName,
                StripeCustomerId = o.StripeCustomerId,
                IsDefault = o.IsDefault
            }).ToListAsync();
        return orders;
    }
}