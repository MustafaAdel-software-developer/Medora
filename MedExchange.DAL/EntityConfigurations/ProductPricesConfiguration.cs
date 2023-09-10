namespace MedExchange.DAL.EntityConfigurations
{
    public class ProductPricesConfiguration : BaseEntityConfiguration<ProductPrices>
    {
        public override void Configure(EntityTypeBuilder<ProductPrices> builder)
        {
            builder.Property(pp => pp.PriceId).IsRequired();
            builder.Property(pp => pp.ProductId).IsRequired();
        }
    }
}