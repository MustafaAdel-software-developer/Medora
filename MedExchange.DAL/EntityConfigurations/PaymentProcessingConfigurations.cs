namespace MedExchange.DAL.EntityConfigurations
{
    public class PaymentProcessingConfigurations : BaseEntityConfiguration<PaymentProcessing>
    {
        public override void Configure(EntityTypeBuilder<PaymentProcessing> builder)
        {
            base.Configure(builder);
            builder.HasOne(pp => pp.Order)
                .WithOne(o => o.PaymentProcessing)
                .HasForeignKey<PaymentProcessing>(pp => pp.OrderId);

            builder.HasMany(pp => pp.PaymentProcessingLogs)
                .WithOne(ppl => ppl.PaymentProcessing)
                .HasForeignKey(ppl => ppl.PaymentProcessingId);

            builder.HasOne(pp => pp.BankAccount)
              .WithMany(ba => ba.PaymentProcessings)
              .HasForeignKey(pp => pp.BankAccountId)
              .IsRequired(false);
        }
    }
}