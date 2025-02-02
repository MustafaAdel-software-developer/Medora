namespace MedExchange.BAL.Domains.BankAccountInfo.Concretes.UnitOfWorks;

public class BankAccountInfosUnitOfWork : BaseUnitOfWork<BankAccountInfos>, IBankAccountInfosUnitOfWork
{
    private readonly IBankAccountInfosRepository _repository;

    public BankAccountInfosUnitOfWork(IBaseRepository<BankAccountInfos> repsitory, IBankAccountInfosRepository repository) : base(repsitory)
    {
        _repository = repository;
    }

    public async Task<List<BankAccountInfosForReadDto>> GetBankAccounts(Guid entityId, SieveModel sieveModel)
    {
        return await _repository.GetBankAccounts(entityId, sieveModel);
    }
}