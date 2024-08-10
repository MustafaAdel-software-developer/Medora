namespace MedExchange.BAL.Domains.EntitySavedService.SieveConfigurations;

public class SieveConfigurationsForEntitySavedServices : ISieveConfiguration
{
    public void Configure(SievePropertyMapper mapper)
    {
        mapper.Property<EntitySavedServicesForReadDto>(es => es.Service.Name)
                  .CanFilter();
        mapper.Property<EntitySavedServicesForReadDto>(es => es.Service.Entity.Name)
                  .CanFilter();
        mapper.Property<EntitySavedServicesForReadDto>(es => es.Service.Entity.DoingBusinessAsName)
                  .CanFilter();
        mapper.Property<EntitySavedServicesForReadDto>(es => es.Service.CreatedAt)
                 .CanSort();
        mapper.Property<EntitySavedServicesForReadDto>(es => es.Service.MinFees)
                 .CanSort();

        mapper.Property<EntitySavedServices>(es => es.Service.Name)
                  .CanFilter();
        mapper.Property<EntitySavedServices>(es => es.Service.Entity.Name)
                  .CanFilter();
        mapper.Property<EntitySavedServices>(es => es.Service.Entity.DoingBusinessAsName)
                  .CanFilter();
        mapper.Property<EntitySavedServices>(es => es.Service.CreatedAt)
                 .CanSort();
        mapper.Property<EntitySavedServices>(es => es.Service.MinFees)
                 .CanSort();
    }
}