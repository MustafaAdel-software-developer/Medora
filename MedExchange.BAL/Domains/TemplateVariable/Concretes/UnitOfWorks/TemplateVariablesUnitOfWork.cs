namespace MedExchange.BAL.Domains.TemplateVariable.Concretes.UnitOfWorks
{
    public class TemplateVariablesUnitOfWork : BaseUnitOfWork<TemplateVariables>, ITemplateVariablesUnitOfWork
    {
        private readonly ITemplateVariablesRepository _repository;
        public TemplateVariablesUnitOfWork(IBaseRepository<TemplateVariables> repsitory, ITemplateVariablesRepository repository) : base(repsitory)
        {
            _repository = repository;
        }
        public async Task<List<TemplateVariablesForReadDto>> GetAllVariablesAsync(Guid entityId)
        {
            return await _repository.GetAllVariablesAsync(entityId);
        }
    }
}
