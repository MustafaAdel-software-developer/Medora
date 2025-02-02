namespace MedExchange.BAL.Domains.BankAccountInfo.Contracts.Services;

public interface IBankAccountInfosService
{
    Task<Response> UpdateBankAccount(Guid id, BankAccountInfosForUpdateDto entityDto);
    Task<OneOf<List<BankAccountInfosForReadDto>, Response>> GetBankAccounts(Guid entityId, SieveModel sieveModel);
    Task<Response> AddBankAccount(BankAccountInfosForCreateDto entityDto);
    Task<Response> DeleteBankAccount(Guid id);
}