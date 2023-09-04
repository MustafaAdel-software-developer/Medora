namespace MedExchange.Common.SieveConfigurations
{
    public class ApplicationUserRoleConfiguration : ISieveConfiguration
    {
        public void Configure(SievePropertyMapper mapper)
        {
            mapper.Property<UserRolesForReadDto>(ur => ur.UserId)
               .CanFilter();
            mapper.Property<UserRolesForReadDto>(ur => ur.EntityId)
                .CanFilter();
            mapper.Property<UserRolesForReadDto>(ur => ur.RoleId)
               .CanFilter();
            mapper.Property<UserRolesForReadDto>(ur => ur.IsEnabled)
               .CanFilter();
        }
    }
}