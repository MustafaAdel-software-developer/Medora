namespace MedExchange.DAL.EntityConfigurations
{
    public class PaymentLinksProductsConfigurations : BaseEntityConfiguration<PaymentLinksProducts>
    {
        public override void Configure(EntityTypeBuilder<PaymentLinksProducts> builder)
        {
            base.Configure(builder);
            builder.Ignore(s => s.Name);

            builder.HasOne(plp => plp.ProductPrice)
               .WithOne(pp => pp.PaymentLinksProduct)
               .HasForeignKey<PaymentLinksProducts>(plp => plp.ProductPriceId);

            builder.HasOne(plp => plp.PaymentLink)
                .WithMany(pl => pl.PaymentLinksProducts)
            .HasForeignKey(plp => plp.PaymentLinkId);
        }
    }
}
