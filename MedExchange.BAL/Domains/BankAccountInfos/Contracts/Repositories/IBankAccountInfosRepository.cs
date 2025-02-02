namespace MedExchange.BAL.Domains.BankAccountInfo.Contracts.Repositories;

public interface IBankAccountInfosRepository : IBaseRepository<BankAccountInfos>
{
    Task<List<BankAccountInfosForReadDto>> GetBankAccounts(Guid entityId, SieveModel sieveModel);
}