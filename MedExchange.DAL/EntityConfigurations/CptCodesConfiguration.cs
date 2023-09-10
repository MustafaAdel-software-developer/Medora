namespace MedExchange.DAL.EntityConfigurations
{
    public class CptCodesConfiguration : BaseEntityConfiguration<CptCodes>
    {
        public override void Configure(EntityTypeBuilder<CptCodes> builder)
        {
            base.Configure(builder);
            builder.Ignore(s => s.Name);
            builder.HasKey(x => x.Id);
            builder.HasMany(c => c.BillableItems)
            .WithOne(b => b.CptCode)
            .HasForeignKey(b => b.CptCodeId)
            .HasPrincipalKey(c => c.Id);

            builder.HasIndex(c => c.CPTCode).IsUnique();
            builder.Property(s => s.Id).HasDefaultValueSql("NEWID()");
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            builder.Property(e => e.IsEnabled).HasDefaultValue(false);
            builder.Property(e => e.IsDeleted).HasDefaultValue(false);
        }
    }
}