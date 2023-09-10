namespace MedExchange.DAL.EntityConfigurations
{
    public class DiagnosisConfiguration : BaseEntityConfiguration<Diagnosis>
    {
        public override void Configure(EntityTypeBuilder<Diagnosis> builder)
        {
            base.Configure(builder);
            builder.HasKey(x => x.Key);
            builder.Ignore(s => s.Id);
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(e => e.IsEnabled).HasDefaultValue(true);
            builder.Property(e => e.IsDeleted).HasDefaultValue(false);
        }
    }
}
