public class NotificationAuditLogRepository : BaseRepository<NotificationAuditLog>, INotificationAuditLogRepository
{
    private readonly ISieveProcessor _sieveProcessor;

    public NotificationAuditLogRepository(ApplicationDbContext dbContext, ISieveProcessor sieveProcessor) : base(dbContext)
    {
        _sieveProcessor = sieveProcessor;
    }

    public async Task LogNotificationAsync(NotificationAuditLogForCreateDto logDto)
    {
        var log = new NotificationAuditLog
        {
            FromName = logDto.FromName,
            FromEmailOrPhoneNumber = logDto.FromEmailOrPhoneNumber,
            ToType = logDto.ToType,
            ToName = logDto.ToName,
            NotificationsType = logDto.NotificationsType,
            Status = logDto.Status,
            TransmissionError = logDto.TransmissionError,
            MessageTitle = logDto.MessageTitle,
            MessageContents = logDto.MessageContents,
            ToEmailsOrPhoneNumber = logDto.ToEmailsOrPhoneNumber?.Select(emailOrPhoneNumberDto => new NotificationAuditLogRecipientEmailOrPhoneNumber
            {
                EmailOrPhoneNumber = emailOrPhoneNumberDto.EmailOrPhoneNumber
            }).ToList(),
            TwilioSmsSid = logDto.TwilioSmsSid
        };

        await _table.AddAsync(log);
    }

    public async Task<List<NotificationAuditLogForReadDto>> GetAllNotificationLogsAsync(SieveModel sieveModel)
    {
        var query = _table
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .Include(o => o.ToEmailsOrPhoneNumber)
            .Select(o => new NotificationAuditLogForReadDto
            {
                Id = o.Id,
                FromName = o.FromName,
                FromEmailOrPhoneNumber = o.FromEmailOrPhoneNumber,
                ToType = o.ToType,
                ToName = o.ToName,
                NotificationsType = o.NotificationsType,
                Status = o.Status,
                TransmissionError = o.TransmissionError,
                MessageTitle = o.MessageTitle,
                MessageContents = o.MessageContents,
                CreatedAt = DateTime.SpecifyKind(o.CreatedAt, DateTimeKind.Utc),
                ToEmailsOrPhoneNumber = o.ToEmailsOrPhoneNumber.Select(e => new NotificationAuditLogRecipientEmailOrPhoneNumberDto
                {
                    EmailOrPhoneNumber = o.ToType == ToType.Patient
                        ? (
                            !string.IsNullOrEmpty(e.EmailOrPhoneNumber) && e.EmailOrPhoneNumber.Contains("@")
                            ? MaskEmail(e.EmailOrPhoneNumber)
                            : MaskPhone(e.EmailOrPhoneNumber)
                          )
                        : e.EmailOrPhoneNumber
                }).ToList(),
                TwilioSmsSid = o.TwilioSmsSid,
            });

        var countQuery = _sieveProcessor.Apply(sieveModel, query, applyPagination: false);
        var totalCount = await countQuery.CountAsync();

        var filteredQuery = _sieveProcessor.Apply(sieveModel, query);
        var data = await filteredQuery.ToListAsync();

        if (data.Any())
        {
            data[0].Count = totalCount;
        }

        return data;
    }

    private static string MaskEmail(string email)
    {
        int at = email.IndexOf('@');
        if (at <= 0) return email;

        string domain = email.Substring(at);
        string local = email.Substring(0, at);

        if (local.Length < 4)
        {
            return "***" + domain;
        }

        return local.Substring(0, 4) + new string('*', local.Length - 4) + domain;
    }

    private static string MaskPhone(string? phone)
    {
        if (string.IsNullOrEmpty(phone)) return string.Empty;

        return phone.Length > 4
            ? new string('*', phone.Length - 4) + phone.Substring(phone.Length - 4)
            : phone;
    }

    public async Task<NotificationAuditLog?> GetByTwilioSmsSidAsync(string sid)
    {
        return await _table.FirstOrDefaultAsync(x => x.TwilioSmsSid == sid);
    }
}