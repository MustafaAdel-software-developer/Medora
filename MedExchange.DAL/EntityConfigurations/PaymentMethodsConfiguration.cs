namespace MedExchange.DAL.EntityConfigurations
{
    public class PaymentMethodsConfiguration : BaseEntityConfiguration<PaymentMethods>
    {
        public override void Configure(EntityTypeBuilder<PaymentMethods> builder)
        {
            base.Configure(builder);
            builder.HasMany(pi => pi.StripeTransactions)
                .WithOne(pm => pm.PaymentMethod)
                .HasForeignKey(pm => pm.PaymentMethodId);

            builder.HasOne(pm => pm.PaymentCustomers)
                .WithMany(pc => pc.PaymentMethods)
                .HasForeignKey(pm => pm.PaymentCustomerId);
        }
    }
}