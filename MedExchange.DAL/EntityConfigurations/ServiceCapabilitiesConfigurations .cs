namespace MedExchange.DAL.EntityConfigurations
{
    public class ServiceCapabilitiesConfigurations : BaseEntityConfiguration<ServiceCapabilities>
    {
        public override void Configure(EntityTypeBuilder<ServiceCapabilities> builder)
        {
            base.Configure(builder);
            builder.Property(sc => sc.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(sc => sc.TagTitle)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasOne(sc => sc.Entity)
                   .WithMany(e => e.ServiceCapabilities)
                   .HasForeignKey(sc => sc.EntityId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(sc => sc.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("getutcdate()");

            builder.Property(sc => sc.IsEnabled)
                .HasDefaultValue(true);
        }
    }
}
