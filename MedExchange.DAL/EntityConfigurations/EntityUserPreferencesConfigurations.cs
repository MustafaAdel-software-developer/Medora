namespace MedExchange.DAL.EntityConfigurations
{
    public class EntityUserPreferencesConfigurations : BaseEntityConfiguration<EntityUserPreferences>
    {
        public override void Configure(EntityTypeBuilder<EntityUserPreferences> builder)
        {
            {
                base.Configure(builder);
                builder.Ignore(e => e.Name);
                builder.Property(e => e.Key).IsRequired().HasMaxLength(50);
                builder.Property(e => e.Value).HasMaxLength(50).HasDefaultValue(null);
                builder.HasOne(e => e.EntityUser).WithMany(e => e.Preferences).HasForeignKey(e => e.EntityUserId);
                builder.HasIndex(e => new { e.EntityUserId, e.Key }).IsUnique();
                builder.Property(e => e.CreatedAt).HasColumnType("datetime2").HasDefaultValueSql("getutcdate()");
                builder.Property(e => e.IsEnabled).HasDefaultValue(true);

            }
        }
    }
}
