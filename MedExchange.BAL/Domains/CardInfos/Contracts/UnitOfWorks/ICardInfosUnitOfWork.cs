public interface ICardInfosUnitOfWork : IBaseUnitOfWork<CardInfos>
{
    Task<List<CardInfosForReadDto>> GetCards(Guid entityId);
}