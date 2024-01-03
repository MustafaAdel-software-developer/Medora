namespace MedExchange.BAL.Domains.EntityUser.SieveConfigurations
{
    public class SieveConfigurationsForEntityUser : ISieveConfiguration
    {
        public void Configure(SievePropertyMapper mapper)
        {
            mapper.Property<EntityUserForReadDto>(eu => eu.ApplicationUserId)
                  .CanFilter();

            mapper.Property<EntityUserForReadDto>(eu => eu.EntityId)
                  .CanFilter();

            mapper.Property<EntityUserForReadDto>(eu => eu.IsApproved)
                  .CanFilter();

            mapper.Property<EntityUserForReadDto>(eu => eu.IsCertified)
                  .CanFilter()
                  .CanSort();

            mapper.Property<EntityUserForReadDto>(eu => eu.LastCertifiedDate)
                  .CanFilter()
                  .CanSort();

            mapper.Property<EntityUserForReadDto>(eu => eu.IsEnabled)
                  .CanFilter();

            mapper.Property<EntityUserForReadDto>(eu => eu.IsDeleted)
                  .CanFilter();
            mapper.Property<EntityUsersForReadDto>(eus => eus.Name)
               .CanFilter();
        }
    }
}