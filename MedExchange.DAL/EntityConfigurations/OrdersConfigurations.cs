namespace MedExchange.DAL.EntityConfigurations
{
    public class OrdersConfigurations : BaseEntityConfiguration<Orders>
    {
        public override void Configure(EntityTypeBuilder<Orders> builder)
        {
            base.Configure(builder);
            builder.Ignore(o => o.Name);
            builder.Property(o => o.IsEnabled).HasDefaultValue(true);
            builder.Property(o => o.ServiceType).HasDefaultValue(ServiceType.Scheduled);
            builder.Property(o => o.PatientName).IsRequired();
            builder
                .HasMany(o => o.Notes)
                .WithOne(n => n.Order)
                .HasForeignKey(n => n.OrderId)
                .HasPrincipalKey(o => o.Id);
            builder
                .HasMany(o => o.OrderFiles)
                .WithOne(or => or.Order)
                .HasForeignKey(or => or.OrderId)
                .HasPrincipalKey(o => o.Id);

            builder
                .HasOne(o => o.BellNotifications)
                .WithOne(n => n.Order)
                .HasForeignKey<BellNotifications>(n => n.OrderId);
            builder.HasIndex(o => o.OrderTrackingNumber).IsUnique();
            builder.Property(o => o.AccountEncounterIdentifier)
                .HasMaxLength(1000)
                .HasColumnType("varchar(1000)");
        }
    }
}