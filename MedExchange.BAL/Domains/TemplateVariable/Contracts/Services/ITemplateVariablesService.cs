namespace MedExchange.BAL.Domains.TemplateVariable.Contracts.Services
{
    public interface ITemplateVariablesService
    {
        Task<OneOf<List<TemplateVariablesForReadDto>, Response>> GetAllVariablesAsync(Guid entityId);
        Task<OneOf<TemplateVariablesForReadDto, Response>> AddVariableAsync(TemplateVariablesForCreateDto dto);
        Task<OneOf<TemplateVariablesForReadDto, Response>> UpdateVariableAsync(Guid id, TemplateVariablesForUpdateDto dto);
        Task<Response> DeleteVariableAsync(Guid id);
    }
}
