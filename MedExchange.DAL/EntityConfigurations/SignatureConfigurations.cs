namespace MedExchange.DAL.EntityConfigurations
{
    public class SignatureConfigurations : BaseEntityConfiguration<Signature>
    {
        public override void Configure(EntityTypeBuilder<Signature> builder)
        {
            base.Configure(builder);
            builder.HasOne(i => i.Order)
                .WithOne(i => i.Signature)
                .HasForeignKey<Signature>(i => i.OrderId);
            builder.Ignore(i => i.Name);
        }
    }
}