namespace MedExchange.DAL.EntityConfigurations
{
    public class OrderDocumentsConfigurations : BaseEntityConfiguration<OrderDocuments>
    {
        public override void Configure(EntityTypeBuilder<OrderDocuments> builder)
        {
            base.Configure(builder);
            builder.HasKey(od => new { od.EntityDocumentId, od.OrderId });

            builder.HasOne(od => od.Order)
                   .WithMany(o => o.OrderDocuments)
                   .HasForeignKey(od => od.OrderId);

            builder.HasOne(od => od.EntityDocument)
                   .WithMany(b => b.OrderDocuments)
                   .HasForeignKey(od => od.EntityDocumentId);

            builder.Ignore(od => od.Name);


            builder.Property(od => od.DocLanguageCustom)
               .HasMaxLength(25)
               .IsRequired(false);

            builder.HasOne(od => od.DocLanguage)
                   .WithMany()
                   .HasForeignKey(od => od.DocLanguageId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
