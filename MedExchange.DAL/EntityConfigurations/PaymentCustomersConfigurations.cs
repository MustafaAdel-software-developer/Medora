namespace MedExchange.DAL.EntityConfigurations
{
    public class PaymentCustomersConfigurations : BaseEntityConfiguration<PaymentCustomers>
    {
        public override void Configure(EntityTypeBuilder<PaymentCustomers> builder)
        {
            base.Configure(builder);
            builder.Ignore(s => s.Name);

            builder.HasMany(pc => pc.PaymentMethods)
                .WithOne(pm => pm.PaymentCustomers)
                .HasForeignKey(pm => pm.PaymentCustomerId);

            builder.HasOne(pc => pc.EntityUsers)
                .WithOne(eu => eu.PaymentCustomer)
                .HasForeignKey<PaymentCustomers>(pc => pc.EntityUsersId);
        }
    }
}