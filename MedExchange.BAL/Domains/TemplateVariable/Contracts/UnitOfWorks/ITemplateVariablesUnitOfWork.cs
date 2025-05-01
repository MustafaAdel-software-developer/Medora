namespace MedExchange.BAL.Domains.TemplateVariable.Contracts.UnitOfWorks
{
    public interface ITemplateVariablesUnitOfWork : IBaseUnitOfWork<TemplateVariables>
    {
        Task<List<TemplateVariablesForReadDto>> GetAllVariablesAsync(Guid entityId);
    }
}
