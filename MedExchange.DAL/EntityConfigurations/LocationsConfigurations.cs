namespace MedExchange.DAL.EntityConfigurations
{
    public class LocationsConfigurations : BaseEntityConfiguration<Locations>
    {
        public override void Configure(EntityTypeBuilder<Locations> builder)
        {
            base.Configure(builder);
            builder.Property(l => l.Name).IsRequired();
            builder.Property(l => l.IsEnabled).HasDefaultValue(true);
        }
    }
}