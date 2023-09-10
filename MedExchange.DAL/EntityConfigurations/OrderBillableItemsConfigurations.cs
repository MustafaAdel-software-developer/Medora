namespace MedExchange.DAL.EntityConfigurations;
public class OrderBillableItemsConfigurations : BaseEntityConfiguration<OrderBillableItems>
{
    public override void Configure(EntityTypeBuilder<OrderBillableItems> builder)
    {
        base.Configure(builder);
        builder.HasKey(ob => new { ob.BillableItemHistoryId, ob.OrderId });

        builder.HasOne(ob => ob.Order)
               .WithMany(o => o.OrderBillableItems)
               .HasForeignKey(ob => ob.OrderId);

        builder.HasOne(ob => ob.BillableItemHistory)
               .WithMany(b => b.OrderBillableItems)
               .HasForeignKey(ob => ob.BillableItemHistoryId);

        builder.Ignore(ob => ob.Name);
    }
}
