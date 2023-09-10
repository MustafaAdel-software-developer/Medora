namespace MedExchange.DAL.EntityConfigurations
{
    public class NotificationAuditLogConfigurations : BaseEntityConfiguration<NotificationAuditLog>
    {
        public override void Configure(EntityTypeBuilder<NotificationAuditLog> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.ToType)
                   .IsRequired();

            builder.Property(x => x.NotificationsType)
                   .IsRequired();

            builder.Property(x => x.FromName)
                   .IsRequired();

            builder.Property(x => x.TransmissionError)
                   .HasColumnType("nvarchar(max)");

            builder.Property(x => x.MessageContents)
                   .HasColumnType("nvarchar(max)")
                   .HasDefaultValue(string.Empty)
                   .IsRequired();

            builder.Property(x => x.MessageTitle)
                   .HasMaxLength(500)
                   .IsRequired();

            builder.Property(x => x.CreatedAt)
                   .HasColumnType("datetime2")
                   .HasDefaultValueSql("getutcdate()");

            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => x.NotificationsType);
            builder.HasIndex(x => x.MessageTitle);


            builder
                .HasMany(log => log.ToEmailsOrPhoneNumber)
                .WithOne(emailOrPhoneNumber => emailOrPhoneNumber.NotificationAuditLog)
                .HasForeignKey(emailOrPhoneNumber => emailOrPhoneNumber.NotificationAuditLogId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
