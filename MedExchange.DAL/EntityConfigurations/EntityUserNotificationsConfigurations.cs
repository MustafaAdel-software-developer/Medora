namespace MedExchange.DAL.EntityConfigurations
{
    public class EntityUserNotificationsConfigurations : BaseEntityConfiguration<EntityUserNotifications>
    {
        public override void Configure(EntityTypeBuilder<EntityUserNotifications> builder)
        {
            base.Configure(builder);

            builder.HasKey(eun => new { eun.NotificationId, eun.EntityUserId });

            builder
                .HasOne(eun => eun.Notifications)
                .WithMany(n => n.EntityUserNotifications)
                .HasForeignKey(eun => eun.NotificationId);

            builder
               .HasOne(eun => eun.EntityUsers)
               .WithMany(n => n.EntityUserNotifications)
               .HasForeignKey(eun => eun.EntityUserId);

            builder
                .Ignore(sl => sl.Name);
            builder
                .Property(sl => sl.IsEnabled)
                .HasDefaultValue(true);

            builder
               .Property(sl => sl.IsSMSEnabled)
               .HasDefaultValue(false);

            builder
              .Property(sl => sl.IsEmailEnabled)
              .HasDefaultValue(true);
        }
    }
}