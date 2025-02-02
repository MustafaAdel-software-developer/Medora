namespace MedExchange.BAL.Domains.BankAccountInfo.Contracts.UnitOfWorks;

public interface IBankAccountInfosUnitOfWork : IBaseUnitOfWork<BankAccountInfos>
{
    Task<List<BankAccountInfosForReadDto>> GetBankAccounts(Guid entityId, SieveModel sieveModel);
}