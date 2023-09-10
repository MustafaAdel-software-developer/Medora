namespace MedExchange.DAL.EntityConfigurations
{
    public class ConfigurationSettingsConfigurations : BaseEntityConfiguration<ConfigurationSettings>
    {
        public override void Configure(EntityTypeBuilder<ConfigurationSettings> builder)
        {
            base.Configure(builder);
            builder.Ignore(a => a.Name);
        }
    }
}