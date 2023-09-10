namespace MedExchange.DAL.EntityConfigurations
{
    public class UserNotificationsConfigurations : BaseEntityConfiguration<UserNotifications>
    {
        public override void Configure(EntityTypeBuilder<UserNotifications> builder)
        {
            base.Configure(builder);

            builder.HasKey(un => new { un.NotificationId, un.ApplicationUserId });
            builder
                .HasOne(n => n.Notifications)
                .WithMany(un => un.UserNotifications)
                .HasForeignKey(un => un.NotificationId);

            builder
                .HasOne(n => n.ApplicationUser)
                .WithMany(un => un.UserNotifications)
                .HasForeignKey(un => un.ApplicationUserId);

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