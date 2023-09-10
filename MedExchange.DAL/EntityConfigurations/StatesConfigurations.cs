namespace MedExchange.DAL.EntityConfigurations
{
    public class StatesConfigurations : BaseEntityConfiguration<States>
    {
        public override void Configure(EntityTypeBuilder<States> builder)
        {
            base.Configure(builder);
            builder.HasKey(x => x.Id);
            builder.Property(s => s.Id).HasDefaultValueSql("NEWID()");
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            builder.HasMany(t => t.MedicalLicenses)
                .WithOne(at => at.States)
                .HasForeignKey(at => at.StateId);
        }
    }
}