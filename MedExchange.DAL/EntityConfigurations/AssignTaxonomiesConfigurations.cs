namespace MedExchange.DAL.EntityConfigurations
{
    public class AssignTaxonomiesConfigurations : BaseEntityConfiguration<AssignTaxonomies>
    {
        public override void Configure(EntityTypeBuilder<AssignTaxonomies> builder)
        {
            base.Configure(builder);
            builder.Ignore(p => p.Name);
            builder.Property(e => e.IsPrimary).HasDefaultValue(false);
        }
    }
}