namespace MedExchange.DAL.EntityConfigurations
{
    public class OrderRefundDetailsConfigurations : BaseEntityConfiguration<OrderRefundDetails>
    {
        public override void Configure(EntityTypeBuilder<OrderRefundDetails> builder)
        {
            base.Configure(builder);
            builder.Ignore(or => or.Name);
            builder.HasOne(or => or.Order)
               .WithOne(o => o.OrderRefundDetails)
               .HasForeignKey<OrderRefundDetails>(or => or.OrderId);
        }
    }
}
