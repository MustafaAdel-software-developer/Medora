namespace MedExchange.DAL.EntityConfigurations
{
    public class AddressesConfigurations : BaseEntityConfiguration<Addresses>
    {
        public override void Configure(EntityTypeBuilder<Addresses> builder)
        {
            base.Configure(builder);
            builder.Ignore(a => a.Name);
            builder.Property(a => a.City).IsRequired();
        }
    }
}