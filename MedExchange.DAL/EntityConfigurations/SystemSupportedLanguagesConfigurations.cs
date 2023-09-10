namespace MedExchange.DAL.EntityConfigurations
{
    public class SystemSupportedLanguagesConfigurations : BaseEntityConfiguration<SystemSupportedLanguages>
    {
        public override void Configure(EntityTypeBuilder<SystemSupportedLanguages> builder)
        {
            base.Configure(builder);

            builder.Property(l => l.CreatedAt)
                 .HasColumnType("datetime2")
                 .HasDefaultValueSql("getutcdate()");

            builder.Property(l => l.IsDeleted)
                .HasDefaultValue(false);

            builder.Property(l => l.IsEnabled)
                .HasDefaultValue(true);

            builder.Property(l => l.Name)
            .IsRequired()
            .HasMaxLength(30);
        }
    }
}
