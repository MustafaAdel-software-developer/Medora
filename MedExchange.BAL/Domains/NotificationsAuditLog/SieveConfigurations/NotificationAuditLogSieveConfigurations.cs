public class NotificationAuditLogSieveConfigurations : ISieveConfiguration
{
    public void Configure(SievePropertyMapper mapper)
    {
        mapper.Property<NotificationAuditLogForReadDto>(o => o.FromName)
             .CanFilter()
             .CanSort();

        mapper.Property<NotificationAuditLogForReadDto>(o => o.FromEmailOrPhoneNumber)
             .CanFilter()
             .CanSort();

        mapper.Property<NotificationAuditLogForReadDto>(o => o.ToType)
             .CanFilter()
             .CanSort();
        
        mapper.Property<NotificationAuditLogForReadDto>(o => o.ToName)
             .CanFilter()
             .CanSort();

        mapper.Property<NotificationAuditLogForReadDto>(o => o.ToEmailsOrPhoneNumber)
             .CanFilter()
             .CanSort();

        mapper.Property<NotificationAuditLogForReadDto>(o => o.NotificationsType)
             .CanFilter()
             .CanSort();

        mapper.Property<NotificationAuditLogForReadDto>(o => o.Status)
             .CanFilter()
             .CanSort();

        mapper.Property<NotificationAuditLogForReadDto>(o => o.TransmissionError)
             .CanFilter()
             .CanSort();

        mapper.Property<NotificationAuditLogForReadDto>(o => o.MessageContents)
             .CanFilter()
             .CanSort();

        mapper.Property<NotificationAuditLogForReadDto>(o => o.CreatedAt)
             .CanFilter()
             .CanSort();

        mapper.Property<NotificationAuditLogForReadDto>(o => o.MessageTitle)
             .CanFilter()
             .CanSort();
    }
}