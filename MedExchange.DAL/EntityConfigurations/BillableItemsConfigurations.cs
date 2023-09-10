namespace MedExchange.DAL.EntityConfigurations
{
    public class BillableItemsConfigurations : BaseEntityConfiguration<BillableItems>
    {
        public override void Configure(EntityTypeBuilder<BillableItems> builder)
        {
            base.Configure(builder);

            builder.HasIndex(bi => new { bi.EntityId, bi.Hcpcs, bi.Mod1, bi.Mod2, bi.Mod3, bi.Mod4, bi.AttributeType, bi.AttributeTypeValue }).IsUnique();
            builder.Property(bi => bi.IsEnabled).HasDefaultValue(true);
            builder.Property(bi => bi.Classification).HasDefaultValue(Classification.ServiceBillableItem);
        }
    }
}