namespace MedExchange.BAL.Domains.BankAccountInfo.Concretes.Repositories;
public class BankAccountInfosRepository : BaseRepository<BankAccountInfos>, IBankAccountInfosRepository
{
    private readonly ISieveProcessor _sieveProcessor;
    private readonly IDataProtector _dataProtector;
    private readonly IBaseUnitOfWork<BankAccountRemittanceEmails> _bankAccountRemittanceEmails;

    public BankAccountInfosRepository(ApplicationDbContext dbContext,
        ISieveProcessor sieveProcessor, IEntityUnitOfWork entityUnitOfWork,
        IDataProtectionProvider dataProtectionProvider,
        IBaseUnitOfWork<BankAccountRemittanceEmails> bankAccountRemittanceEmails) : base(dbContext)
    {
        _sieveProcessor = sieveProcessor;
        _bankAccountRemittanceEmails = bankAccountRemittanceEmails;
        _dataProtector = dataProtectionProvider.CreateProtector("MedExchange.BAL.BankAccountInfosService");
    }

    public async Task<List<BankAccountInfosForReadDto>> GetBankAccounts(Guid entityId, SieveModel sieveModel)
    {
        var bankAccounts = _table.AsNoTracking()
            .Where(b => b.EntityId == entityId)
            .Select(b => new BankAccountInfosForReadDto
            {
                Id = b.Id,
                AccountOwnerName = b.AccountOwnerName,
                BankAccountNumber = _dataProtector.Unprotect(b.BankAccountNumber),
                RoutingNumber = _dataProtector.Unprotect(b.RoutingNumber),
                BankName = b.BankName,
                IsDefault = b.IsDefault,
                EntityId = b.EntityId,
                RemittanceEmails = new List<string>()
            }).ToList();

        foreach (var dto in bankAccounts)
        {
            dto.RemittanceEmails = await _bankAccountRemittanceEmails
                .GetSelectedColumnsByConditionToListAsync(
                    re => re.BankAccountInfoId == dto.Id,
                    re => re.Email);
        }

        var filteredBankAccounts = _sieveProcessor.Apply(sieveModel, bankAccounts.AsQueryable());
        return bankAccounts.ToList();
    }
}