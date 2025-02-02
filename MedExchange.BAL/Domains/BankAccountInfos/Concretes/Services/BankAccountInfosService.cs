namespace MedExchange.BAL.Domains.BankAccountInfo.Concretes.Services;
public class BankAccountInfosService : IBankAccountInfosService
{
    private readonly IBankAccountInfosUnitOfWork _bankAccountInfosUnitOfWork;
    private readonly IEntityUnitOfWork _entityUnitOfWork;
    private readonly IGenericService _genericService;
    private readonly ICurrentUser _currentUser;
    private readonly IDataProtector _dataProtector;
    private readonly IBaseUnitOfWork<BankAccountRemittanceEmails> _bankAccountRemittanceEmails;

    public BankAccountInfosService(IBankAccountInfosUnitOfWork bankAccountInfosUnitOfWork,
        IEntityUnitOfWork entityUnitOfWork, IGenericService genericService, ICurrentUser currentUser,
        IDataProtectionProvider dataProtectionProvider, IBaseUnitOfWork<BankAccountRemittanceEmails> bankAccountRemittanceEmails)
    {
        _bankAccountInfosUnitOfWork = bankAccountInfosUnitOfWork;
        _entityUnitOfWork = entityUnitOfWork;
        _genericService = genericService;
        _currentUser = currentUser;
        _bankAccountRemittanceEmails = bankAccountRemittanceEmails;
        _dataProtector = dataProtectionProvider.CreateProtector("MedExchange.BAL.BankAccountInfosService");
    }

    public async Task<Response> AddBankAccount(BankAccountInfosForCreateDto entityDto)
    {
        var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
        if (entityDto.entityId != tokenEntityId)
            return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

        var entityResult = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityDto.entityId && !e.IsHidden, null, false);
        if (entityResult is not null)
            return entityResult;

        var decryptedBankAccountsNumbers = new List<string>();
        var encryptedBankAccountsNumbers = await _bankAccountInfosUnitOfWork
            .GetSelectedColumnsByConditionToListAsync(b => b.EntityId == entityDto.entityId, b => b.BankAccountNumber);
        foreach (var bankAccountsNumber in encryptedBankAccountsNumbers)
        {
            var decryptedBankAccountNumber = _dataProtector.Unprotect(bankAccountsNumber);
            decryptedBankAccountsNumbers.Add(decryptedBankAccountNumber);
        }

        if (decryptedBankAccountsNumbers.Contains(entityDto.bankAccountNumber.ToString()))
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.Unique(ResponseMessages.BankAccountNumber));

        var decryptedRoutingNumbers = new List<string>();
        var encryptedRoutingNumbers = await _bankAccountInfosUnitOfWork
            .GetSelectedColumnsByConditionToListAsync(b => b.EntityId == entityDto.entityId, b => b.RoutingNumber);
        foreach (var routingNumber in encryptedRoutingNumbers)
        {
            var decryptedRoutingNumber = _dataProtector.Unprotect(routingNumber);
            decryptedRoutingNumbers.Add(decryptedRoutingNumber);
        }

        if (decryptedRoutingNumbers.Contains(entityDto.routingNumber.ToString()))
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.Unique(ResponseMessages.RoutingNumber));

        var checkFirstBankAccount = await _bankAccountInfosUnitOfWork
            .ReadRecordByExpressionAsync(ba => ba.EntityId == entityDto.entityId);
        if (checkFirstBankAccount is null)
            entityDto.isDefault = true;

        var encryptBankNumber = _dataProtector.Protect(entityDto.bankAccountNumber.ToString());
        var encryptRoutingNumber = _dataProtector.Protect(entityDto.routingNumber.ToString());

        var bankAccount = new BankAccountInfos
        {
            EntityId = tokenEntityId,
            BankAccountNumber = encryptBankNumber,
            RoutingNumber = encryptRoutingNumber,
            AccountOwnerName = entityDto.accountOwnerName,
            BankName = entityDto.bankName,
            IsDefault = entityDto.isDefault
        };

        var result = await _bankAccountInfosUnitOfWork.CreateAsync(bankAccount);

        if (entityDto.remittanceEmails != null && entityDto.remittanceEmails.Any())
        {
            var remittanceEmailEntities = entityDto.remittanceEmails.Select(email => new BankAccountRemittanceEmails
            {
                BankAccountInfoId = bankAccount.Id,
                Email = email,
            }).ToList();

            await _bankAccountRemittanceEmails.AddRangeAsync(remittanceEmailEntities);
        }

        return null;
    }

    public async Task<Response> DeleteBankAccount(Guid id)
    {
        var depositMethod = await _bankAccountInfosUnitOfWork
            .ReadByIdAsync(id);

        if (depositMethod is null)
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.DepositMethod));

        if (depositMethod.IsDefault)
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.DeleteDefaultDepositMethod);

        var remittanceEmails = await _bankAccountRemittanceEmails.ReadRecordsByExpressionAsync(re => re.BankAccountInfoId == id);

        if (remittanceEmails != null && remittanceEmails.Any())
        {
            foreach (var email in remittanceEmails)
            {
                await _bankAccountRemittanceEmails.DeleteAsync(email.Id);
            }
        }

        return null;
    }

    public async Task<OneOf<List<BankAccountInfosForReadDto>, Response>> GetBankAccounts(Guid entityId, SieveModel sieveModel)
    {
        var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId, ResponseMessages.Entity, false);
        if (result is not null) return result;

        return await _bankAccountInfosUnitOfWork.GetBankAccounts(entityId, sieveModel);
    }

    public async Task<Response> UpdateBankAccount(Guid id, BankAccountInfosForUpdateDto entityDto)
    {
        // Validate the input DTO
        if (entityDto == null)
        {
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.Invalid);
        }

        // Retrieve the existing bank account record
        var bankRec = await _bankAccountInfosUnitOfWork.ReadByIdAsync(id);
        if (bankRec == null)
        {
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.BankAccountNotFound);
        }

        // Check bank account number is unique
        var decryptedBankAccountsNumbers = new List<string>();
        var encryptedBankAccountsNumbers = await _bankAccountInfosUnitOfWork
            .GetSelectedColumnsByConditionToListAsync(b => b.EntityId == entityDto.entityId && b.Id != id, b => b.BankAccountNumber);
        foreach (var bankAccountsNumber in encryptedBankAccountsNumbers)
        {
            var decryptedBankAccountNumber = _dataProtector.Unprotect(bankAccountsNumber);
            decryptedBankAccountsNumbers.Add(decryptedBankAccountNumber);
        }

        if (decryptedBankAccountsNumbers.Contains(entityDto.bankAccountNumber.ToString()))
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.Unique(ResponseMessages.BankAccountNumber));

        // Check routing number is unique
        var decryptedRoutingNumbers = new List<string>();
        var encryptedRoutingNumbers = await _bankAccountInfosUnitOfWork
            .GetSelectedColumnsByConditionToListAsync(b => b.EntityId == entityDto.entityId && b.Id != id, b => b.RoutingNumber);
        foreach (var routingNumber in encryptedRoutingNumbers)
        {
            var decryptedRoutingNumber = _dataProtector.Unprotect(routingNumber);
            decryptedRoutingNumbers.Add(decryptedRoutingNumber);
        }

        if (decryptedRoutingNumbers.Contains(entityDto.routingNumber.ToString()))
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.Unique(ResponseMessages.RoutingNumber));

        // If the account is being set as default, unset any existing default account
        if (entityDto.isDefault != bankRec.IsDefault)
        {
            var preDefaultBanks = await _bankAccountInfosUnitOfWork.ReadRecordsByExpressionAsync(b => b.IsDefault == true);
            foreach (var preDefaultBank in preDefaultBanks)
            {
                if (preDefaultBank is not null)
                {
                    preDefaultBank.IsDefault = false;
                }
            }

            await _bankAccountInfosUnitOfWork.UpdateRangeAsync(preDefaultBanks);
        }

        var encryptBankNumber = _dataProtector.Protect(entityDto.bankAccountNumber.ToString());
        var encryptRoutingNumber = _dataProtector.Protect(entityDto.routingNumber.ToString());

        // Update the bank account details
        bankRec.BankName = entityDto.bankName;
        bankRec.BankAccountNumber = encryptBankNumber;
        bankRec.RoutingNumber = encryptRoutingNumber;
        bankRec.AccountOwnerName = entityDto.accountOwnerName;
        bankRec.IsDefault = entityDto.isDefault;

        // Save the changes to the database
        await _bankAccountInfosUnitOfWork.UpdateAsync(bankRec);

        // Add new emails
        var existingEmails = await _bankAccountRemittanceEmails.GetSelectedColumnsByConditionToListAsync(e => e.BankAccountInfoId == bankRec.Id, e => e.Email);
        var newEmails = entityDto.remittanceEmails
            .Where(email => !existingEmails.Contains(email, StringComparer.OrdinalIgnoreCase))
            .Select(email => new BankAccountRemittanceEmails
            {
                BankAccountInfoId = bankRec.Id,
                Email = email,
            }).ToList();

        if (newEmails.Any())
        {
            await _bankAccountRemittanceEmails.AddRangeAsync(newEmails);
        }

        // Remove old emails
        var emailsToRemove = existingEmails
            .Where(email => !entityDto.remittanceEmails.Contains(email, StringComparer.OrdinalIgnoreCase))
            .ToList();

        if (emailsToRemove.Any())
        {
            var emailsDTOsToRemove = await _bankAccountRemittanceEmails.ReadRecordsByExpressionAsync(e => e.BankAccountInfoId == bankRec.Id && emailsToRemove.Contains(e.Email));

            foreach (var email in emailsDTOsToRemove)
            {
                await _bankAccountRemittanceEmails.DeleteAsync(email.Id);
            }
        }

        return null;
    }
}