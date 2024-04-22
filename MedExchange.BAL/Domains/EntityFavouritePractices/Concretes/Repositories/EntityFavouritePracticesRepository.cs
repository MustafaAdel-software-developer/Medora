namespace MedExchange.BAL.Domains.EntityFavouritePractice.Concretes.Repositories;

public class EntityFavouritePracticesRepository : BaseRepository<EntityFavouritePractices>, IEntityFavouritePracticesRepository
{
    private readonly IEntityRepository _entityRepository;

    public EntityFavouritePracticesRepository(ApplicationDbContext dbContext, IEntityRepository entityRepository) : base(dbContext)
    {
        _entityRepository = entityRepository;
    }

    public async Task<List<EntityFavouritePracticesForReadDto>> EntityFavouritePractices(Guid entityId)
    {
        var entityFavouritePractices = await _table
            .Where(ef => ef.EntityId == entityId)
            .Select(ef => ef.FavouritePracticeId)
            .ToListAsync();
        var entityFavouritePracticesDto = new List<EntityFavouritePracticesForReadDto>();
        foreach (var entityFavouritePractice in entityFavouritePractices)
        {
            var entityFavouritePracticeDto = new EntityFavouritePracticesForReadDto();
            var favouritePracticeData = await _entityRepository.GetFavoritePracticesData(entityFavouritePractice);
            entityFavouritePracticeDto = favouritePracticeData;
            if(favouritePracticeData != null) entityFavouritePracticesDto.Add(entityFavouritePracticeDto);
        }
        return entityFavouritePracticesDto;
    }
}