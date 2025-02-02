namespace MedExchange.BAL.Domains.BankAccountInfo.SieveConfiguration;

public class SieveConfigurationsForBankAccountInfos : ISieveConfiguration
{
    public void Configure(SievePropertyMapper mapper)
    {
        mapper.Property<BankAccountInfos>(e => e.EntityId)
              .CanFilter();

        mapper.Property<BankAccountInfosForReadDto>(e => e.EntityId)
              .CanFilter();
    }
}