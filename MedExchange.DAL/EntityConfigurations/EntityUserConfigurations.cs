namespace MedExchange.DAL.EntityConfigurations
{
    public class EntityUserConfigurations : BaseEntityConfiguration<EntityUsers>
    {
        public override void Configure(EntityTypeBuilder<EntityUsers> builder)
        {
            base.Configure(builder);
            builder.HasIndex(eu => new { eu.EntityId, eu.ApplicationUserId });

            builder.HasOne(eu => eu.Entity)
                .WithMany(e => e.EntityUsers)
            .HasForeignKey(eu => eu.EntityId);

            builder.HasOne(eu => eu.ApplicationUser)
                .WithMany(au => au.EntityUsers)
                .HasForeignKey(eu => eu.ApplicationUserId);

            builder.Ignore(e => e.Name);
            builder.Property(e => e.IsCertified).HasDefaultValue(false);
            builder.Property(e => e.IsEnabled).HasDefaultValue(false);
        }
    }
}