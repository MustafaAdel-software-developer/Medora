namespace MedExchange.BAL.Domains.Entities.SieveConfiguration
{
    public class SieveConfigurationsForEntities : ISieveConfiguration
    {
        public void Configure(SievePropertyMapper mapper)
        {
            mapper.Property<Entity>(e => e.Name)
                  .CanFilter()
                  .CanSort();
            mapper.Property<Entity>(e => e.Fees)
                  .CanFilter()
                  .CanSort();
            mapper.Property<Entity>(e => e.Id)
                   .CanFilter()
                   .CanSort();
            mapper.Property<Entity>(e => e.IsApproved)
                  .CanFilter()
                  .CanSort();
            mapper.Property<PracticesForReadDto>(e => e.Name)
                  .CanFilter()
                  .CanSort();

            mapper.Property<AllPracticesForAdminReadDto>(e => e.Name)
                  .CanFilter()
                  .CanSort();

            mapper.Property<AllPracticesForAdminReadDto>(e => e.Id)
                  .CanFilter()
                  .CanSort();
        }
    }
}