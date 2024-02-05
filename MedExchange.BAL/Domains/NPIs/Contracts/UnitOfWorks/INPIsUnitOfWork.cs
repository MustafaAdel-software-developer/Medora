public interface INPIsUnitOfWork : IBaseUnitOfWork<NPIs>
{
    Task<List<NPIsForReadDto>> GetAllNPIsByIdentifierId(Guid Id);
}