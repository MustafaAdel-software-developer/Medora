public class StatesSieveConfiguration : ISieveConfiguration
{
    public void Configure(SievePropertyMapper mapper)
    {
        mapper.Property<States>(e => e.Name)
              .CanSort();
    }
}