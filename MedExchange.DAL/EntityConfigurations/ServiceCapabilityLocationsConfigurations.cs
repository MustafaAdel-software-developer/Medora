namespace MedExchange.DAL.EntityConfigurations
{
    public class ServiceCapabilityLocationsConfigurations : BaseEntityConfiguration<ServiceCapabilityLocations>
    {
        public override void Configure(EntityTypeBuilder<ServiceCapabilityLocations> builder)
        {
            base.Configure(builder);

            builder.HasOne(sl => sl.ServiceCapability)
                   .WithMany(c => c.ServiceCapabilityLocations)
                   .HasForeignKey(sl => sl.ServiceCapabilityId);

            builder.HasOne(sl => sl.Location)
                   .WithMany(l => l.ServiceCapabilityLocations)
                   .HasForeignKey(sl => sl.LocationId);

            builder.HasIndex(sl => new { sl.ServiceCapabilityId, sl.LocationId })
                   .IsUnique();

            builder.Property(sc => sc.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("getutcdate()");

            builder.Property(sc => sc.IsEnabled)
                .HasDefaultValue(true);
        }
    }
}
