namespace MedExchange.DAL.EntityConfigurations
{
    public class PaymentLinksConfigurations : BaseEntityConfiguration<PaymentLinks>
    {
        public override void Configure(EntityTypeBuilder<PaymentLinks> builder)
        {
            base.Configure(builder);
            builder.HasOne(pi => pi.StripeTransactions)
                .WithOne(pl => pl.PaymentLink)
                .HasForeignKey<StripeTransactions>(pl => pl.PaymentLinkId);
        }
    }
}