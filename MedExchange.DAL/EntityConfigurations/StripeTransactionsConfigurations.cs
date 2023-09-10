namespace MedExchange.DAL.EntityConfigurations
{
    public class StripeTransactionsConfigurations : BaseEntityConfiguration<StripeTransactions>
    {
        public override void Configure(EntityTypeBuilder<StripeTransactions> builder)
        {
            base.Configure(builder);
            builder.ToTable("StripeTransactions");
            builder.HasOne(st => st.PaymentProcessing)
                .WithOne(pl => pl.StripeTransactions)
                .HasForeignKey<StripeTransactions>(st => st.PaymentProcessingId);
        }
    }
}