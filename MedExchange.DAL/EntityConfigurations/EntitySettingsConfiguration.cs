namespace MedExchange.DAL.EntityConfigurations
{
    public class EntitySettingsConfiguration : BaseEntityConfiguration<EntitySettings>
    {
        public override void Configure(EntityTypeBuilder<EntitySettings> builder)
        {
            {
                base.Configure(builder);
                builder.Ignore(e => e.Name);
                builder.Property(e => e.Key).IsRequired().HasMaxLength(150);
                builder.Property(e => e.Value).HasMaxLength(1000).HasDefaultValue(null);
                builder.HasOne(e => e.Entity)
                    .WithMany(e => e.Settings)
                    .HasForeignKey(e => e.EntityId);
            }
        }
    }
}