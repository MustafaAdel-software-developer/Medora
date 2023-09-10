namespace MedExchange.DAL.EntityConfigurations
{
    public class EntityDocumentsConfigurations : BaseEntityConfiguration<EntityDocuments>
    {
        public override void Configure(EntityTypeBuilder<EntityDocuments> builder)
        {
            base.Configure(builder);
            builder.Ignore(e => e.Name);

            builder.Property(d => d.DocLanguageCustom)
               .HasMaxLength(25)
               .IsRequired(false);

            builder.HasOne(d => d.DocLanguage)
                   .WithMany()
                   .HasForeignKey(d => d.DocLanguageId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
