namespace MedExchange.DAL.EntityConfigurations
{
    public class TemplateVariablesConfigurations : BaseEntityConfiguration<TemplateVariables>
    {
        public override void Configure(EntityTypeBuilder<TemplateVariables> builder)
        {
            builder.Property(o => o.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("getutcdate()");

            builder.Property(tv => tv.Key)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(tv => tv.Value)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(tv => tv.IsSystem)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasIndex(tv => new { tv.EntityId, tv.Key })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0"); ;

            builder.HasOne(tv => tv.Entity)
                .WithMany(e => e.TemplateVariables)
                .HasForeignKey(tv => tv.EntityId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(tv => tv.IsDeleted)
                .HasDefaultValue(false);

            builder.Property(tv => tv.IsEnabled)
                .HasDefaultValue(true);


        }
    }
}
