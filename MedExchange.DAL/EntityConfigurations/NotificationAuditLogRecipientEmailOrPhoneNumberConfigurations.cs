namespace MedExchange.DAL.EntityConfigurations
{
    public class NotificationAuditLogRecipientEmailOrPhoneNumberConfigurations : BaseEntityConfiguration<NotificationAuditLogRecipientEmailOrPhoneNumber>
    {
        public override void Configure(EntityTypeBuilder<NotificationAuditLogRecipientEmailOrPhoneNumber> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.NotificationAuditLogId)
                   .IsRequired();

            builder.Property(x => x.CreatedAt)
                   .HasColumnType("datetime2")
                   .HasDefaultValueSql("getutcdate()");

            builder.HasOne(x => x.NotificationAuditLog)
                .WithMany(log => log.ToEmailsOrPhoneNumber)
                .HasForeignKey(x => x.NotificationAuditLogId);
        }
    }
}