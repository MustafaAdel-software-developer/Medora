namespace MedExchange.DAL.EntityConfigurations
{
    public class NPIsConfigurations : BaseEntityConfiguration<NPIs>
    {
        public override void Configure(EntityTypeBuilder<NPIs> builder)
        {
            base.Configure(builder);
            builder.Ignore(p => p.Name);
            builder.HasIndex(m => m.NpiNumber).IsUnique(false);
        }
    }
}