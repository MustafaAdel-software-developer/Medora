public class TaxonomiesConfigurations : BaseEntityConfiguration<Taxonomies>
{
    public override void Configure(EntityTypeBuilder<Taxonomies> builder)
    {
        base.Configure(builder);
        builder.HasKey(s => s.Key);
        builder.Ignore(s => s.Id);
        builder.Ignore(s => s.Name);
        builder.HasMany(t => t.AssignTaxonomies)
            .WithOne(at => at.Taxonomy)
            .HasForeignKey(at => at.TaxonomyId);
    }
}