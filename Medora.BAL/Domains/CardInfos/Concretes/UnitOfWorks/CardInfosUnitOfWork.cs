public class CardInfosUnitOfWork : BaseUnitOfWork<CardInfos>, ICardInfosUnitOfWork
{
    private readonly ICardInfosRepository _repository;

    public CardInfosUnitOfWork(IBaseRepository<CardInfos> repsitory, ICardInfosRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<List<CardInfosForReadDto>> GetCards(Guid entityId)
    {
        return await _repository.GetCards(entityId);
    }
}