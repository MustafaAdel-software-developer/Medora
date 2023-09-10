namespace MedExchange.DAL.EntityConfigurations
{
    public class ExternalProvidersConfiguration : BaseEntityConfiguration<ExternalProviders>
    {
        public override void Configure(EntityTypeBuilder<ExternalProviders> builder)
        {
            base.Configure(builder);
            builder.Ignore(p => p.Name);
        }
    }
}
