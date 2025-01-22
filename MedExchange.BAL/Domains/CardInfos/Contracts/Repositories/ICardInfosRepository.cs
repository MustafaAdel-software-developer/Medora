public interface ICardInfosRepository : IBaseRepository<CardInfos>
{
    Task<List<CardInfosForReadDto>> GetCards(Guid entityId);
}