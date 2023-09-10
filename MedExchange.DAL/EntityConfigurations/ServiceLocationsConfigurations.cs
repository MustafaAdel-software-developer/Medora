namespace MedExchange.DAL.EntityConfigurations
{
    public class ServiceLocationsConfigurations : BaseEntityConfiguration<ServiceLocations>
    {
        public override void Configure(EntityTypeBuilder<ServiceLocations> builder)
        {
            base.Configure(builder);

            builder.HasKey(sl => new { sl.ServiceId, sl.LocationId });

            builder.HasOne(sl => sl.Services)
                .WithMany(s => s.ServiceLocations)
            .HasForeignKey(sl => sl.ServiceId);

            builder.HasOne(sl => sl.Locations)
                .WithMany(l => l.ServiceLocations)
                .HasForeignKey(sl => sl.LocationId);

            builder.Ignore(sl => sl.Name);
        }
    }
}