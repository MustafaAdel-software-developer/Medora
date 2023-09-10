namespace MedExchange.DAL.EntityConfigurations
{
    public class ServiceBillableItemsConfiguration : BaseEntityConfiguration<ServiceBillableItems>
    {
        public override void Configure(EntityTypeBuilder<ServiceBillableItems> builder)
        {
            base.Configure(builder);

            builder.HasOne(sb => sb.Services)
                .WithMany(s => s.ServiceBillableItems)
            .HasForeignKey(sb => sb.ServiceId);

            builder.HasOne(sb => sb.BillableItems)
                .WithMany(b => b.ServiceBillableItems)
                .HasForeignKey(sb => sb.BillableItemId);

            builder.Ignore(sb => sb.Name);
            builder.Property(sb => sb.IsEnabled).HasDefaultValue(true);
            builder.Property(sb => sb.IsDefault).HasDefaultValue(true);
        }
    }
}