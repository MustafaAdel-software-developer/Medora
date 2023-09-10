public class ServicesConfigurations : BaseEntityConfiguration<Services>
{
    public override void Configure(EntityTypeBuilder<Services> builder)
    {
        base.Configure(builder);

        builder.HasKey(s => s.Id);

        builder.HasMany(s => s.Orders)
                .WithOne(o => o.Service)
                .HasForeignKey(o => o.ServiceId)
                .HasPrincipalKey(e => e.Id);
        builder
                .HasMany(s => s.SavedServices)
                .WithOne(ss => ss.Service)
                .HasForeignKey(ss => ss.ServiceId)
                .HasPrincipalKey(s => s.Id);

        builder.Property(s => s.IsEnabled).HasDefaultValue(false);
        builder.Property(s => s.IsTemplate).HasDefaultValue(false);
        builder.Property(s => s.ServiceType).HasDefaultValue(ServiceType.Scheduled);
    }
}