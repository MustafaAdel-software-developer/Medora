namespace MedExchange.DAL.EntityConfigurations
{
    public class ServiceCapabilityCategoriesConfigurations : BaseEntityConfiguration<ServiceCapabilityCategories>
    {
        public override void Configure(EntityTypeBuilder<ServiceCapabilityCategories> builder)
        {
            base.Configure(builder);

            builder.HasOne(sc => sc.ServiceCapability)
                   .WithMany(c => c.ServiceCapabilityCategories)
                   .HasForeignKey(sc => sc.ServiceCapabilityId);

            builder.HasOne(sc => sc.Category)
                   .WithMany(c => c.ServiceCapabilityCategories)
                   .HasForeignKey(sc => sc.CategoryId);

            builder.HasIndex(sc => new { sc.ServiceCapabilityId, sc.CategoryId })
                   .IsUnique();

            builder.Property(sc => sc.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("getutcdate()");

            builder.Property(sc => sc.IsEnabled)
                .HasDefaultValue(true);
        }
    }
}
