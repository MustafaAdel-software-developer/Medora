namespace MedExchange.BAL.Domains.NPI.Contracts.Services
{
    public interface INPIsService
    {
        Task<OneOf<List<NPIsForReadDto>, Response>> GetNPIsByIdentifierId(Guid id);

        Task<OneOf<List<NPIsForReadDto>, ValidationResponse, Response>> AssignNPIsToIdentifierId(Guid identifierId, List<NPIsForCreateDto> listOfNPIs);
    }
}