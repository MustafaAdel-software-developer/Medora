namespace MedExchange.BAL.Domains.TemplateVariable.Contracts.Repositories
{
    public interface ITemplateVariablesRepository : IBaseRepository<TemplateVariables>
    {
        Task<List<TemplateVariablesForReadDto>> GetAllVariablesAsync(Guid entityId);

    }
}