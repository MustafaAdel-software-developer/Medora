namespace MedExchange.BAL.Domains.ServiceLocation.SieveConfiguration;
public class ServiceLocationsSieveConfiguration : ISieveConfiguration
{
    public void Configure(SievePropertyMapper mapper)
    {
        mapper.Property<ServicesBySatateForReadDto>(s => s.State)
                .CanFilter();
        mapper.Property<ServicesBySatateForReadDto>(s => s.Services.Name)
               .CanFilter();
        mapper.Property<ServicesBySatateForReadDto>(s => s.Services.Entity.Name)
               .CanFilter();
        mapper.Property<ServicesBySatateForReadDto>(s => s.Services.Entity.DoingBusinessAsName)
               .CanFilter();
        mapper.Property<ServiceLocations>(s => s.Locations.Address.State)
                .CanFilter();
        mapper.Property<ServiceLocations>(s => s.Services.Name)
               .CanFilter();
        mapper.Property<ServiceLocations>(s => s.Services.Entity.Name)
               .CanFilter();
        mapper.Property<ServiceLocations>(s => s.Services.Entity.DoingBusinessAsName)
               .CanFilter();
    }
}
