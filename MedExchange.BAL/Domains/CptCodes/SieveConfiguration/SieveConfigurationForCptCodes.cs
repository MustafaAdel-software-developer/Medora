namespace MedExchange.BAL.Domains.CptCode.SieveConfiguration;
public class SieveConfigurationForCptCodes : ISieveConfiguration
{
    public void Configure(SievePropertyMapper mapper)
    {
        mapper.Property<CptCodesForReadDto>(e => e.Description)
                .CanFilter();
        mapper.Property<CptCodesForReadDto>(e => e.CPTCode)
              .CanFilter();
        mapper.Property<CptCodesForReadDto>(e => e.FriendlyShort)
              .CanFilter();
        mapper.Property<CptCodesForReadDto>(e => e.FriendlyFull)
              .CanFilter();
        
        mapper.Property<CptCodes>(e => e.Description)
                .CanFilter();
        mapper.Property<CptCodes>(e => e.CPTCode)
              .CanFilter();
        mapper.Property<CptCodes>(e => e.FriendlyShort)
              .CanFilter();
        mapper.Property<CptCodes>(e => e.FriendlyFull)
             .CanFilter();
    }
}
