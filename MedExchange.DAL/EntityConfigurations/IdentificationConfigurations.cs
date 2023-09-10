namespace MedExchange.DAL.EntityConfigurations
{
    public class IdentificationConfigurations : BaseEntityConfiguration<Identifications>
    {
        public override void Configure(EntityTypeBuilder<Identifications> builder)
        {
            base.Configure(builder);
            builder.HasOne(i => i.ApplicationUser)
                .WithMany(u => u.Identifications)
                .HasForeignKey(i => i.ApplicationUserId);

            builder.HasOne(eu => eu.Entity)
                .WithOne(e => e.Identifications)
            .HasForeignKey<Identifications>(eu => eu.EntityId);

            builder.HasMany(t => t.AssignTaxonomies)
                .WithOne(at => at.Identifier)
                .HasForeignKey(at => at.IdentifierId);

            builder.HasMany(t => t.MedicalLicenses)
                .WithOne(at => at.Identifier)
                .HasForeignKey(at => at.IdentifierId);

            builder.HasMany(t => t.Npis)
                .WithOne(at => at.Identifier)
                .HasForeignKey(at => at.IdentifierId);

            builder.Ignore(e => e.Name);
            builder.Property(i => i.ApplicationUserId).IsRequired();

            builder.HasIndex(t => t.TaxID).IsUnique(false);
        }
    }
}