namespace MedExchange.BAL.Domains.Service.SieveConfiguration
{
    public class ServicesSieveConfiguration : ISieveConfiguration
    {
        public void Configure(SievePropertyMapper mapper)
        {
            mapper.Property<EntityServicesForReadDto>(p => p.Name)
                  .CanFilter()
                  .CanSort();
            mapper.Property<EntityServicesForReadDto>(p => p.Description)
                   .CanFilter()
                   .CanSort();
            mapper.Property<EntityServicesForReadDto>(p => p.UpdatedAt)
                  .CanSort();
            mapper.Property<EntityServicesForReadDto>(s => s.IsPublished)
                  .CanFilter();
            mapper.Property<EntityServicesForReadDto>(s => s.IsTemplate)
                .CanFilter();
            mapper.Property<EntityServicesForReadDto>(s => s.IsEnabled)
                .CanFilter();


            mapper.Property<Services>(p => p.Entity.Name)
                  .CanFilter()
                  .CanSort();
            mapper.Property<Services>(p => p.Entity.DoingBusinessAsName)
                  .CanFilter()
                  .CanSort();
            mapper.Property<EntitySavedServicesForReadDto>(es => es.Name)
                .CanSort();
            mapper.Property<Services>(s => s.Name)
                .CanFilter()
                .CanSort();
            mapper.Property<Services>(s => s.Description)
                  .CanFilter()
                  .CanSort();
            mapper.Property<Services>(s => s.IsPublished)
                 .CanFilter();
            mapper.Property<Services>(s => s.IsTemplate)
                 .CanFilter();
            mapper.Property<Services>(s => s.IsEnabled)
                 .CanFilter();
            mapper.Property<ServicesForReadDto>(s => s.Name)
                  .CanFilter()
                  .CanSort();
            mapper.Property<ServicesForReadDto>(s => s.Entity.Name)
                  .CanFilter();
            mapper.Property<ServicesForReadDto>(s => s.Entity.DoingBusinessAsName)
                  .CanFilter();
            mapper.Property<ServicesForReadDto>(s => s.MinFees)
                  .CanSort();
            mapper.Property<ServicesForReadDto>(s => s.CreatedAt)
                  .CanSort();
            mapper.Property<ServicesForReadDto>(s => s.Locations.Address.State)
                .CanFilter();
            mapper.Property<ServicesForReadDto>(s => s.Services.Name)
                   .CanFilter();
            mapper.Property<ServicesForReadDto>(s => s.Services.Entity.Name)
                   .CanFilter();
            mapper.Property<ServicesForReadDto>(s => s.Services.Entity.DoingBusinessAsName)
                   .CanFilter();
            mapper.Property<LandingServicesForReadDto>(s => s.Name)
                  .CanFilter();
            mapper.Property<LandingServicesForReadDto>(s => s.Entity.Name)
                  .CanFilter();


        }
    }
}