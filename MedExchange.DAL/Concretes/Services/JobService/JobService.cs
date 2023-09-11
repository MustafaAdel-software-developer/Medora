using TimeZoneConverter;

namespace MedExchange.DAL.Concretes.Services.JobService;

public class JobService : IJobService
{
    private readonly IBaseUnitOfWork<EntityUsers> _entityUsersUnitOfWork;
    private readonly IEmailService _emailService;
    private readonly IGenericService _genericService;
    private readonly IServiceProvider _serviceProvider;
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILinkPaymentAdp _linkPaymentAdp;
    private readonly IUserService _userService;
    private readonly StripeSettings _stripeSettings;
    private readonly ILogger<JobService> _logger;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly EmailConfiguration _emailConfig;

    public JobService(IBaseUnitOfWork<EntityUsers> entityUsersUnitOfWork,
        IEmailService emailService, IGenericService genericService,
        IServiceProvider serviceProvider, ApplicationDbContext context, IConfiguration configuration,
        ILinkPaymentAdp linkPaymentAdp, IOptions<StripeSettings> stripeSettings, ILogger<JobService> logger,
        RoleManager<ApplicationRole> roleManager, IUserService userService, EmailConfiguration emailConfig)
    {
        _entityUsersUnitOfWork = entityUsersUnitOfWork;
        _emailService = emailService;
        _genericService = genericService;
        _serviceProvider = serviceProvider;
        _context = context;
        _configuration = configuration;
        _linkPaymentAdp = linkPaymentAdp;
        _logger = logger;
        var stripeSettings1 = stripeSettings.Value;
        StripeConfiguration.ApiKey = stripeSettings1.SecretKey;
        _roleManager = roleManager;
        _userService = userService;
        _emailConfig = emailConfig;
    }

    /************************************************************ Cron Jobs ***********************************************************/

    private async Task<Response> DailyReminderForOutstandingAndNotScheduledOrders(string actionForce = null)
    {
        var cronName = "dailyReminderForOutstandingAndNotScheduledOrders";
        var checkEligibility = await CheckCronEligibility(cronName);
        if (checkEligibility.Status != ResponseMessages.Success)
            return checkEligibility;
        var runTime = TimeSpan.FromHours(14);
        using var scope = _serviceProvider.CreateScope();
        var check = await PerformCronCheck(cronName, runTime, scope, actionForce);
        string formattedMessage;
        if (check.IsT0)
            return check.AsT0;
        if (!check.AsT1.IsRunnable)
        {
            formattedMessage = string.Format(ResponseMessages.CannotRunCronTask, cronName);
            return await _genericService.CreateResponse(ResponseMessages.Warning, formattedMessage);
        }

        var legalInfo = await _genericService.GetGlobalInfo();
        var MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

        try
        {
            var timePassedWithoutAction = DateTime.UtcNow.AddDays(-1);
            var outstandingAndNotScheduledOrders = await check.AsT1.DbContext
                .Set<Orders>()
                .Include(o => o.Service)
                .Where(o => (o.Status == OrderStatus.PendingRenderApproval || o.Status == OrderStatus.Ordered) &&
                            timePassedWithoutAction > o.UpdatedAt && o.DeletedAt == null)
                .GroupBy(o => o.Service.EntityId)
                .Select(g => new
                {
                    EntityId = g.Key,
                    Orders = g.ToList()
                })
                .ToListAsync();
            //check if there are any outstanding orders
            if (!outstandingAndNotScheduledOrders.Any())
            {
                return await ReturnUpdatedCronResponse(check.AsT1.DbContext, check.AsT1.CronId,
                    CronJobsStatus.Completed, cronName,
                    ResponseMessages.EmptyCronAction, ResponseMessages.Success, "outStandingOrders");
            }

            foreach (var group in outstandingAndNotScheduledOrders)
            {
                var enabledEntityUsers = await _entityUsersUnitOfWork
                    .GetSelectedColumnsByConditionToListAsync(
                        eu => eu.EntityId == group.EntityId && eu.IsEnabled,
                        eu => new { eu.ApplicationUserId, eu.ApplicationUser.Email });

                var practiceUsersEmail = new List<string>();
                foreach (var user in enabledEntityUsers)
                {
                    var role = await _userService.GetEntityUserRole(group.EntityId, user.ApplicationUserId);
                    if (role != Roles.OrderingOnlyStaff)
                    {
                        practiceUsersEmail.Add(user.Email);
                    }
                }

                var emailContent = new StringBuilder();
                var renderPracticeName = await check.AsT1.DbContext.Set<Entity>()
                    .Where(e => e.Id == group.EntityId)
                    .Select(e => e.Name)
                    .FirstOrDefaultAsync();

                var pendingOrdersTable = new StringBuilder();
                var orderedOrdersTable = new StringBuilder();
                bool hasPendingOrders = group.Orders.Any(order => order.Status == OrderStatus.PendingRenderApproval);
                bool hasOrderedOrders = group.Orders.Any(order => order.Status == OrderStatus.Ordered);

                if (hasPendingOrders)
                {
                    pendingOrdersTable.Append(
                       "<p style='text-align: center'>The orders below are outstanding and require your action, please review them and take needed action</ p>");
                    pendingOrdersTable.Append(
                       "<table rules='all' style = 'margin: 0 auto; width: 90%; border-collapse: collapse; border: 1px solid #ddd;'>");
                    pendingOrdersTable.Append("<tr>");
                    pendingOrdersTable.Append(
                       "<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Order Number</th>");
                    pendingOrdersTable.Append(
                        "<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Order Status</th>");
                    pendingOrdersTable.Append(
                        "<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Service</th>");
                    pendingOrdersTable.Append(
                       "<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Ordered by</th>");
                    pendingOrdersTable.Append(
                       "<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Ordered At</th>");
                    pendingOrdersTable.Append("</tr>");

                    foreach (var order in group.Orders.Where(order =>
                                 order.Status == OrderStatus.PendingRenderApproval))
                    {
                        var orderPracticeName = await _context.Set<Entity>()
                            .Where(e => e.Id == order.OrderedEntityId)
                            .Select(e => e.Name)
                            .FirstOrDefaultAsync();

                        TimeZoneInfo orderProviderTimeZone = TZConvert.GetTimeZoneInfo(order.OrderProviderTimeZone ?? "Central Standard Time");
                        var updatedAt = TimeZoneInfo.ConvertTimeFromUtc((DateTime)order.UpdatedAt, orderProviderTimeZone);

                        pendingOrdersTable.Append("<tr style='text-align:center'>");
                        pendingOrdersTable.Append(
                            $"<td style='padding: 8px; border-bottom: 1px solid #ddd;'> {order.OrderTrackingNumber}</td>");
                        pendingOrdersTable.Append(
                            $"<td style = 'padding: 8px; border-bottom: 1px solid #ddd;'>{FormatStatus(order.Status.Adapt<OrderStatus>().ToString())}</td>");
                        pendingOrdersTable.Append(
                            $"<td style = 'padding: 8px; border-bottom: 1px solid #ddd;'>{order.Service.Name}</td>");
                        pendingOrdersTable.Append(
                            $" <td style='padding: 8px; border-bottom: 1px solid #ddd;'>{orderPracticeName}</td>");
                        pendingOrdersTable.Append(
                            $"<td style = 'padding: 8px; border-bottom: 1px solid #ddd;'>{updatedAt}</td>");
                        pendingOrdersTable.Append("</tr>");
                    }

                    pendingOrdersTable.Append("</table>");
                }

                if (hasOrderedOrders)
                {
                    orderedOrdersTable.Append(
                        "<p style='text-align: center; margin: 16px;'>The orders below are outstanding and require your action, please review them and take needed action</p>");
                    orderedOrdersTable.Append(
                        "<table rules='all' style='margin: 0 auto; width: 90%; border-collapse: collapse; border: 1px solid #ddd;'>");
                    orderedOrdersTable.Append("<tr>");
                    orderedOrdersTable.Append(
                        "<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Order Number</th>");
                    orderedOrdersTable.Append(
                        "<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Order Status</th>");
                    orderedOrdersTable.Append(
                        "<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Service</th>");
                    orderedOrdersTable.Append(
                        "<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Ordered by</th>");
                    orderedOrdersTable.Append(
                        "<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Ordered At</th>");
                    orderedOrdersTable.Append("</tr>");

                    foreach (var order in group.Orders.Where(order => order.Status == OrderStatus.Ordered))
                    {
                        var orderPracticeName = await _context.Set
                                <Entity>
                                ()
                            .Where(e => e.Id == order.OrderedEntityId)
                            .Select(e => e.Name)
                            .FirstOrDefaultAsync();

                        TimeZoneInfo orderProviderTimeZone = TZConvert.GetTimeZoneInfo(order.OrderProviderTimeZone ?? "Central Standard Time");
                        var updatedAt = TimeZoneInfo.ConvertTimeFromUtc((DateTime)order.UpdatedAt, orderProviderTimeZone);

                        orderedOrdersTable.Append("<tr style='text-align:center'>");
                        orderedOrdersTable.Append(
                            $"<td style='padding: 8px; border-bottom: 1px solid #ddd;'> {order.OrderTrackingNumber}</td>");
                        orderedOrdersTable.Append(
                            $"<td style = 'padding: 8px; border-bottom: 1px solid #ddd;'>{FormatStatus(order.Status.Adapt<OrderStatus>().ToString())}</td>");
                        orderedOrdersTable.Append(
                            $"<td style = 'padding: 8px; border-bottom: 1px solid #ddd;'>{order.Service.Name}</td>");
                        orderedOrdersTable.Append(
                            $" <td style='padding: 8px; border-bottom: 1px solid #ddd;'>{orderPracticeName}</td>");
                        orderedOrdersTable.Append(
                            $"<td style = 'padding: 8px; border-bottom: 1px solid #ddd;'>{updatedAt}</td>");
                        orderedOrdersTable.Append("</tr>");
                    }

                    orderedOrdersTable.Append("</table>");
                }

                var htmlTemplate = ResponseMessages.DailyReminderForOutstandingAndNotScheduledOrders
                    .Replace("{0}", renderPracticeName)
                    .Replace("{1}", pendingOrdersTable.ToString())
                    .Replace("{2}", orderedOrdersTable.ToString())
                    .Replace("{3}", await GetEmailFooter())
                    .Replace("{4}", MedExchangeCorporateAddress);

                var message = new EmailSender(practiceUsersEmail,
                    $"Pending Orders Require Action for {renderPracticeName} Practice", htmlTemplate, nameof(ResponseMessages.CronTask));

                var emailResult = await _emailService.SendEmail(message, ToType.RenderingPracticeStaff);
            }

            return await ReturnUpdatedCronResponse(check.AsT1.DbContext, check.AsT1.CronId,
                CronJobsStatus.Completed,
                cronName, ResponseMessages.CronTaskSuccess, ResponseMessages.Success);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.ToString());
            await UpdateCronRecord(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Failed, cronName);
            var adminMail = await SendEmailOnFailure(actionForce, cronName, check.AsT1.CronId, CronJobsStatus.Failed,
                ex.Message);
            if (adminMail.IsT1)
                return adminMail.AsT1;
            return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
        }
    }

    private async Task<Response> SendsReminderToPatient(string actionForce = null)
    {
        var cronName = "SendsReminderToPatient";
        var checkEligibility = await CheckCronEligibility(cronName);
        if (checkEligibility.Status != ResponseMessages.Success)
            return checkEligibility;
        var runTime = TimeSpan.FromHours(14);
        using var scope = _serviceProvider.CreateScope();
        var check = await PerformCronCheck(cronName, runTime, scope, actionForce);
        if (check.IsT0)
            return check.AsT0;
        if (!check.AsT1.IsRunnable)
        {
            var formattedMessage = string.Format(ResponseMessages.CannotRunCronTask, cronName);
            return await _genericService.CreateResponse(ResponseMessages.Warning, formattedMessage);
        }
        try
        {
            var emails = new List<string>();
            var link = await _context.Set<PaymentLinks>()
                .Select(pl => new
                {
                    pl.PaymentLinkId,
                    pl.StripeTransactions.PaymentProcessing.Status,
                    pl.StripeTransactions.PaymentIntentId,
                    PaymentProcessingLogs = pl.StripeTransactions.PaymentProcessing.PaymentProcessingLogs.Where(
                        pp => pp.Status == PaymentProcessingStatus.Captured).Select(pp => pp.CreatedAt).FirstOrDefault(),
                    pl.StripeTransactions.PaymentProcessing.Order.Charge,
                    RenderName = pl.StripeTransactions.PaymentProcessing.Order.Service.Entity.Name,
                    OrderName = pl.StripeTransactions.PaymentProcessing.Order.Entity.Name,
                    pl.StripeTransactions.PaymentProcessing.Order.OrderedDate,
                    OrderingTimeZone = pl.StripeTransactions.PaymentProcessing.Order.OrderProviderTimeZone
                })
                .Where(pl => pl.Status == PaymentProcessingStatus.Captured).ToListAsync();
            if (link.Count != 0)
            {
                var lastRun = await CheckLastSuccessfulRun(cronName);

                foreach (var item in link)
                {
                    var getPaymentLink = new RetrieveCustomerById
                    {
                        PaymentIntentId = item.PaymentIntentId
                    };
                    var stripeLink =
                        await _linkPaymentAdp.GetPaymentLinkCustomerEmail<CustomerData>(getPaymentLink,
                            CancellationToken.None);
                    if (stripeLink != null)
                    {
                        if (!string.IsNullOrEmpty(stripeLink.Email))
                        {
                            var lastPayment = item.PaymentProcessingLogs;

                            var capturedDate = lastPayment;
                            var reminderDay = lastPayment.AddDays(3).Date;

                            bool shouldSend =
                                DateTime.UtcNow.Date >= reminderDay &&
                                (lastRun == null || lastRun.FinishedAt.Value.Date < reminderDay);

                            if (shouldSend)
                            {
                                TimeZoneInfo orderProviderTimeZone = TZConvert.GetTimeZoneInfo(item.OrderingTimeZone ?? "Central Standard Time");
                                var orderedDate = TimeZoneInfo.ConvertTimeFromUtc((DateTime)item.OrderedDate, orderProviderTimeZone);

                                var legalInfo = await _genericService.GetGlobalInfo();
                                var MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

                                var formattedMessage = string.Format(ResponseMessages.PaymentEmail,
                                    item.Charge, item.RenderName, orderedDate, item.OrderName,
                                    item.PaymentProcessingLogs.ToLocalTime(), await GetEmailFooter(true), MedExchangeCorporateAddress);
                                var message = new EmailSender(new[] { stripeLink.Email },
                                    $" MedExchange Services Friendly Reminder: Recent Transaction on Your Payment Method",
                                    formattedMessage, nameof(ResponseMessages.PaymentEmail));
                                var emailResult = await _emailService.SendEmail(message, ToType.Patient);
                            }
                        }
                    }
                }
            }
            return await ReturnUpdatedCronResponse(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Completed, cronName, ResponseMessages.CronTaskSuccess, ResponseMessages.Success);
        }
        catch (Exception ex)
        {
            var updateCronRecord = await UpdateCronRecord(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Failed, cronName);
            if (updateCronRecord.Status == ResponseMessages.Error)
                return updateCronRecord;
            var adminMail = await SendEmailOnFailure(actionForce, cronName, check.AsT1.CronId, CronJobsStatus.Failed, ex.Message);
            if (adminMail.IsT1)
                return adminMail.AsT1;
            return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
        }
    }

    private async Task<Response> DeleteAuditLogsRecordsOlderThan90Days(string actionForce = null)
    {
        var cronName = "DeleteAuditLogsRecordsOlderThan90Days";
        var checkEligibility = await CheckCronEligibility(cronName);
        if (checkEligibility.Status != ResponseMessages.Success)
            return checkEligibility;

        var runTime = TimeSpan.FromHours(14);
        using var scope = _serviceProvider.CreateScope();
        var check = await PerformCronCheck(cronName, runTime, scope, actionForce);
        string formattedMessage;

        if (check.IsT0)
            return check.AsT0;

        if (!check.AsT1.IsRunnable)
        {
            formattedMessage = string.Format(ResponseMessages.CannotRunCronTask, cronName);
            return await _genericService.CreateResponse(ResponseMessages.Warning, formattedMessage);
        }

        try
        {
            var deletionTime = DateTime.UtcNow.AddDays(-90);

            // --- AuditLog ---
            var auditLogRecords = check.AsT1.DbContext.Set<AuditLog>()
                .Where(e => e.Timestamp < deletionTime)
                .ToList();
            if (auditLogRecords.Any())
                check.AsT1.DbContext.Set<AuditLog>().RemoveRange(auditLogRecords);

            // --- RefreshToken ---
            var refreshTokenRecords = check.AsT1.DbContext.Set<RefreshToken>()
                .Where(e => e.CreatedAt < deletionTime)
                .ToList();
            if (refreshTokenRecords.Any())
                check.AsT1.DbContext.Set<RefreshToken>().RemoveRange(refreshTokenRecords);

            // --- NotificationAuditLog ---
            var notificationAuditLogRecords = check.AsT1.DbContext.Set<NotificationAuditLog>()
                .Where(e => e.CreatedAt < deletionTime)
                .ToList();
            if (notificationAuditLogRecords.Any())
                check.AsT1.DbContext.Set<NotificationAuditLog>().RemoveRange(notificationAuditLogRecords);

            // Save all deletions in one transaction
            await check.AsT1.DbContext.SaveChangesAsync();

            var updateCronRecord = await UpdateCronRecord(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Completed, cronName);
            if (updateCronRecord.Status == ResponseMessages.Error)
                return updateCronRecord;
            formattedMessage = string.Format(ResponseMessages.CronTaskSuccess, cronName);
            return await _genericService.CreateResponse(ResponseMessages.Success, formattedMessage);
        }
        catch (Exception ex)
        {
            var updateCronRecord = await UpdateCronRecord(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Failed, cronName);
            if (updateCronRecord.Status == ResponseMessages.Error)
                return updateCronRecord;
            var adminMail = await SendEmailOnFailure(actionForce, cronName, check.AsT1.CronId, CronJobsStatus.Failed, ex.Message);
            if (adminMail.IsT1)
                return adminMail.AsT1;
            return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
        }
    }

    private async Task<Response> Past30DaysInactivePractices(string actionForce = null)
    {
        var cronName = "Past30DaysInactivePractices";
        var checkEligibility = await CheckCronEligibility(cronName);
        if (checkEligibility.Status != ResponseMessages.Success)
            return checkEligibility;
        var runTime = TimeSpan.FromHours(14);
        using var scope = _serviceProvider.CreateScope();
        var check = await PerformCronCheck(cronName, runTime, scope, actionForce);
        string formattedMessage;
        if (check.IsT0)
            return check.AsT0;
        if (!check.AsT1.IsRunnable)
        {
            formattedMessage = string.Format(ResponseMessages.CannotRunCronTask, cronName);
            return await _genericService.CreateResponse(ResponseMessages.Warning, formattedMessage);
        }
        try
        {
            var legalInfo = await _genericService.GetGlobalInfo();
            var MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

            //select all entity users where last login time has no value
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

            var inactiveEntities = await check.AsT1.DbContext.Set<Entity>()
                .Where(x => x.Id != Guid.Empty && x.IsEnabled && x.IsApproved && x.EntityUsers.Max(eu => eu.LastLoginTime) < thirtyDaysAgo) // Filter for active and approved entities
                .Select(x => new
                {
                    x.Name,
                    LastLoginTime = x.EntityUsers.Max(eu => eu.LastLoginTime) // Get the last login time
                })
                .ToListAsync();

            if (inactiveEntities.Count == 0)
            {
                await UpdateCronRecord(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Completed, cronName);
                return await ReturnUpdatedCronResponse(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Completed, cronName, ResponseMessages.EmptyCronAction, ResponseMessages.Success, "inactive practice");
            }
            //send email to admin with all the entities that are inactive
            var emailContent = new StringBuilder();

            emailContent.Append("<h2 style='text-align: center;'>Inactive Practices</h2>");

            emailContent.Append("<table rules='all' style='margin: 0 auto; width: 80%; border-collapse: collapse; border: 1px solid #ddd;' >");

            emailContent.Append("<tr>");

            emailContent.Append("<th style = 'padding: 8px; border-bottom: 1px solid #ddd;'> # </th>");

            emailContent.Append("<th style = 'padding: 8px; border-bottom: 1px solid #ddd;'> Name </th>");

            emailContent.Append("<th style = 'padding: 8px; border-bottom: 1px solid #ddd;'> Last Login Time </th>");

            emailContent.Append("</tr>");

            var count = 1;

            foreach (var entity in inactiveEntities)
            {
                emailContent.Append("<tr>");
                emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{count}</td>");
                emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{entity.Name}</td>");
                emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{(entity.LastLoginTime.HasValue ? entity.LastLoginTime.Value.ToLocalTime() : "N/A")}</td>");
                emailContent.Append("</tr>");
                count++;
            }

            emailContent.Append("</table>");
            var htmlTemplate = ResponseMessages.Past30DaysInactivePractices
                .Replace("{0}", emailContent.ToString())
                .Replace("{1}", await GetEmailFooter())
                .Replace("{2}", MedExchangeCorporateAddress);

            //get the admins email by IsAdmin column in the database
            var adminsEmails = check.AsT1.DbContext.Set<ApplicationUser>().Where(u => u.IsAdmin && u.IsEnabled == true).Select(u => u.Email).ToList();

            var message = new EmailSender(adminsEmails, "Inactive Entities Report", htmlTemplate, nameof(ResponseMessages.CronTask));
            await _emailService.SendEmail(message, ToType.SystemAdmin);

            return await ReturnUpdatedCronResponse(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Completed, cronName, ResponseMessages.CronTaskSuccess, ResponseMessages.Success);
        }
        catch (Exception ex)
        {
            var updateCronRecord = await UpdateCronRecord(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Failed, cronName);
            if (updateCronRecord.Status == ResponseMessages.Error)
                return updateCronRecord;
            var adminMail = await SendEmailOnFailure(actionForce, cronName, check.AsT1.CronId, CronJobsStatus.Failed, ex.Message);
            if (adminMail.IsT1)
                return adminMail.AsT1;
            return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
        }
    }

    private async Task<Response> CertificationExpiryNotifications(string actionForce = null)
    {
        var cronName = "CertificationExpiryNotifications";
        var checkEligibility = await CheckCronEligibility(cronName);
        if (checkEligibility.Status != ResponseMessages.Success)
            return checkEligibility;
        var runTime = TimeSpan.FromHours(14);
        using var scope = _serviceProvider.CreateScope();
        var check = await PerformCronCheck(cronName, runTime, scope, actionForce);
        string formattedMessage;
        if (check.IsT0)
            return check.AsT0;
        if (!check.AsT1.IsRunnable)
        {
            formattedMessage = string.Format(ResponseMessages.CannotRunCronTask, cronName);
            return await _genericService.CreateResponse(ResponseMessages.Warning, formattedMessage);
        }
        try
        {
            var legalInfo = await _genericService.GetGlobalInfo();
            var MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

            var fourteenDaysFromNow = DateTime.UtcNow.AddDays(14);

            var groupedExpiringCertificates = await check.AsT1.DbContext.Set<Entity>()
                .Where(x => x.IsApproved && x.Id != Guid.Empty)
                .Select(entity => new
                {
                    EntityName = entity.Name,
                    Owner = entity.EntityUsers
                        .Where(u => u.IsOwner)
                        .Select(u => new
                        {
                            Name = new NamingFormatter()
                            {
                                FirstName = u.ApplicationUser.FirstName,
                                LastName = u.ApplicationUser.LastName,
                                NamingFormatterType = "FL"
                            }.ToString(),
                            u.ApplicationUser.Email
                        })
                        .FirstOrDefault(),
                    ExpiringUsers = entity.EntityUsers
                        .Where(u => !u.IsOwner &&
                                    u.LastCertifiedDate != null &&
                                    u.LastCertifiedDate.Value.AddDays(90) <= fourteenDaysFromNow)
                        .Select(u => new
                        {
                            u.LastCertifiedDate,
                            Name = new NamingFormatter()
                            {
                                FirstName = u.ApplicationUser.FirstName,
                                LastName = u.ApplicationUser.LastName,
                                NamingFormatterType = "FL"
                            }.ToString(),
                            u.ApplicationUser.Email
                        })
                        .ToList()
                })
                .Where(x => x.Owner != null && x.ExpiringUsers.Any())
                .ToListAsync();

            // Check count before sending email
            if (groupedExpiringCertificates.Count == 0)
            {
                return await ReturnUpdatedCronResponse(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Completed, cronName, ResponseMessages.EmptyCronAction, ResponseMessages.Success, "users");
            }

            foreach (var group in groupedExpiringCertificates)
            {
                var entityName = group.EntityName;
                var emailContent = new StringBuilder();

                emailContent.Append($"<h2 style='text-align: center; font-family: Arial, sans-serif;'>Your entity {entityName} users certificate expiration </h2>");

                // Add the new paragraph before the table
                emailContent.Append("<p style='font-family: Arial, sans-serif; margin-bottom: 20px;'>");
                emailContent.Append("The accounts listed below require re-certification. Please login to the system with your account and re-certify the users that are still a part of your practice under the Staff management section.");
                emailContent.Append("If you do not re-certify these users, their account will automatically be disabled and they will no longer have access to your practice.");
                emailContent.Append("If they are no longer with your practice, you can disable them, and that will suppress this notification moving forward.");
                emailContent.Append("</p>");

                emailContent.Append("<table rules='all' style='margin: 0 auto; width: 80%; border-collapse: collapse; border: 1px solid #ddd;'>");
                emailContent.Append("<tr style='background-color: #f2f2f2;'>");
                emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>#</th>");
                emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>User Name</th>");
                emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Email</th>");
                emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Certificate Expiration Time</th>");
                emailContent.Append("</tr>");

                var count = 1;
                foreach (var user in group.ExpiringUsers)
                {
                    var expiryDate = user.LastCertifiedDate.HasValue
                       ? user.LastCertifiedDate.Value.ToLocalTime().AddDays(90).ToString("MM/dd/yyyy")
                       : "N/A";

                    emailContent.Append("<tr style='text-align: center'>");
                    emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{count}</td>");
                    emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{user.Name}</td>");
                    emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{user.Email}</td>");
                    emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{expiryDate}</td>");
                    emailContent.Append("</tr>");
                    count++;
                }
                emailContent.Append("</table>");
                var htmlTemplate = ResponseMessages.CertificationExpiryNotifications
                    .Replace("{0}", emailContent.ToString())
                    .Replace("{1}", await GetEmailFooter())
                    .Replace("{2}", MedExchangeCorporateAddress);

                try
                {
                    var message = new EmailSender(
                        new[] { group.Owner.Email },
                       "Certificate Expiry Notification",
                        htmlTemplate,
                        nameof(ResponseMessages.CronTask)
                    );
                    var emailResult = await _emailService.SendEmail(message, ToType.PracticeOwner);

                    _logger.LogInformation($"Email sent to {group.Owner.Email} for expiring certifications in entity {group.EntityName}");
                }
                catch (Exception e)
                {
                    _logger.LogError(e, $"Exception sending email to {group.Owner.Email}");
                }

            }

            return await ReturnUpdatedCronResponse(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Completed, cronName, ResponseMessages.CronTaskSuccess, ResponseMessages.Success);
        }
        catch (Exception ex)
        {
            var updateCronRecord = await UpdateCronRecord(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Failed, cronName);
            if (updateCronRecord.Status == ResponseMessages.Error)
                return updateCronRecord;
            var adminMail = await SendEmailOnFailure(actionForce, cronName, check.AsT1.CronId, CronJobsStatus.Failed, ex.Message);
            if (adminMail.IsT1)
                return adminMail.AsT1;
            return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
        }
    }

    private async Task<Response> UnCertifyUsersIfLastCertifiedDateOlderThan90Days(string actionForce = null)
    {
        var cronName = "UnCertifyUsersIfLastCertifiedDateOlderThan90Days";
        var checkEligibility = await CheckCronEligibility(cronName);
        if (checkEligibility.Status != ResponseMessages.Success)
            return checkEligibility;
        var runTime = TimeSpan.FromHours(14);
        using var scope = _serviceProvider.CreateScope();
        var check = await PerformCronCheck(cronName, runTime, scope, actionForce);
        string formattedMessage;
        if (check.IsT0)
            return check.AsT0;
        if (!check.AsT1.IsRunnable)
        {
            formattedMessage = string.Format(ResponseMessages.CannotRunCronTask, cronName);
            return await _genericService.CreateResponse(ResponseMessages.Warning, formattedMessage);
        }
        try
        {
            var deletionTime = DateTime.UtcNow.AddDays(-90);
            var usersToBeUnCertify = await _entityUsersUnitOfWork
                .ReadRecordsByExpressionAsync(eu => eu.IsOwner == false && eu.LastCertifiedDate < deletionTime);
            foreach (var user in usersToBeUnCertify)
            {
                user.IsEnabled = false;
                user.IsCertified = false;
            }

            await _entityUsersUnitOfWork.UpdateRangeAsync(usersToBeUnCertify);
            return await ReturnUpdatedCronResponse(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Completed, cronName, ResponseMessages.CronTaskSuccess, ResponseMessages.Success);
        }
        catch (Exception ex)
        {
            var updateCronRecord = await UpdateCronRecord(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Failed, cronName);
            if (updateCronRecord.Status == ResponseMessages.Error)
                return updateCronRecord;
            var adminMail = await SendEmailOnFailure(actionForce, cronName, check.AsT1.CronId, CronJobsStatus.Failed, ex.Message);
            if (adminMail.IsT1)
                return adminMail.AsT1;
            return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
        }
    }

    private async Task<Response> ExportOrderSummaryToEmailTask(string actionForce = null)
    {
        var cronName = "rendProvTransactionReport";
        var checkEligibility = await CheckCronEligibility(cronName);
        if (checkEligibility.Status != ResponseMessages.Success)
            return checkEligibility;
        var runTime = TimeSpan.FromHours(14);
        using var scope = _serviceProvider.CreateScope();
        var check = await PerformCronCheck(cronName, runTime, scope, actionForce);
        if (check.IsT0)
            return check.AsT0;
        string formattedMessage;
        if (!check.AsT1.IsRunnable)
        {
            formattedMessage = string.Format(ResponseMessages.CannotRunCronTask, cronName);
            return await _genericService.CreateResponse(ResponseMessages.Warning, formattedMessage);
        }
        try
        {
            var legalInfo = await _genericService.GetGlobalInfo();
            var MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

            var report = await _context.RetrieveOrdersSummaryData();

            //check if there are any records to export
            if (report.Orders.Count == 0)
            {
                return await ReturnUpdatedCronResponse(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Completed, cronName, ResponseMessages.EmptyCronAction, ResponseMessages.Success, "orders");
            }

            // Create the email content
            var emailContent = new StringBuilder();

            emailContent.Append("<table rules='all' style = 'margin: 0 auto; width: 80%; border-collapse: collapse; border: 1px solid #ddd;'>");

            emailContent.Append("<tr>");

            emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Submitted</th>");

            emailContent.Append("<th style='style='padding: 8px; border-bottom: 1px solid #ddd;''>Approved</th>");

            emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Pending Results Orders</th>");

            emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Completed Orders Today</th>");

            emailContent.Append("</tr>");

            emailContent.Append("</thead>");

            emailContent.Append("<tbody>");

            emailContent.Append("<tr>");

            emailContent.Append(

             $"<th style='padding: 8px; border-bottom: 1px solid #ddd;'>{report.Summary.Submitted}</th>");

            emailContent.Append(

             $"<th style='padding: 8px; border-bottom: 1px solid #ddd;'>{report.Summary.Approved}</th>");

            emailContent.Append(

             $"<th style='padding: 8px; border-bottom: 1px solid #ddd;'>{report.Summary.PendingResultsOrders}</th>");

            emailContent.Append(

             $"<th style='padding: 8px; border-bottom: 1px solid #ddd;'>{report.Summary.CompletedOrdersToday}</th>");

            emailContent.Append("</tr>");

            emailContent.Append("</tbody>");

            emailContent.Append("</table>");

            // Add orders details

            emailContent.Append("<h2 style='color: #000; margin:20px auto; text-align: center'>Orders</h2>");

            emailContent.Append("<table rules='all' style = 'margin: 0 auto; width: 80%; border-collapse: collapse; border: 1px solid #ddd;'>"); ;

            emailContent.Append("<thead>");

            emailContent.Append("<tr>");

            emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Order Number</th>");
            emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Status</th>");
            emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Ordered At</th>");
            emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Render Provider Name</th>");
            emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Staff Login Name</th>");
            emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Last Login Time</th>");
            emailContent.Append("</tr>");

            emailContent.Append("</thead>");

            emailContent.Append("<tbody>");

            foreach (var order in report.Orders)

            {
                emailContent.Append("<tr>");

                emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{order.OrderTrackingNumber}</td>");

                emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{FormatStatus(order.Status.Adapt<OrderStatus>().ToString())}</td>");

                emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{(order.CreatedAt.HasValue ? order.CreatedAt.Value.ToLocalTime().ToString("MM/dd/yyyy hh:mm tt") : "N/A")}</td>");

                emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{order.RenderProviderName}</td>");

                emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{order.StaffLoginName}</td>");

                emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{(order.LastLoginTime.HasValue ? order.LastLoginTime.Value.ToLocalTime().ToString("MM/dd/yyyy hh:mm tt") : "N/A")}</td>");

                emailContent.Append("</tr>");
            }

            emailContent.Append("</tbody>");

            emailContent.Append("</table>");

            //emailContent.Append("</div>");

            //emailContent.Append("</div>");
            var htmlTemplate = ResponseMessages.ExportOrderSummaryToEmailTask
                .Replace("{0}", emailContent.ToString())
                .Replace("{1}", await GetEmailFooter())
                .Replace("{2}", MedExchangeCorporateAddress);

            //get the admins email by IsAdmin column in the database
            var adminsEmails = check.AsT1.DbContext.Set<ApplicationUser>().Where(u => u.IsAdmin && u.IsEnabled).ToList().Select(u => u.Email);

            var message = new EmailSender(adminsEmails, "Order Summary Report", htmlTemplate, nameof(ResponseMessages.CronTask));
            await _emailService.SendEmail(message, ToType.SystemAdmin);

            return await ReturnUpdatedCronResponse(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Completed, cronName, ResponseMessages.CronTaskSuccess, ResponseMessages.Success);
        }
        catch (Exception ex)
        {
            var updateCronRecord = await UpdateCronRecord(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Failed, cronName);
            var adminMail = await SendEmailOnFailure(actionForce, cronName, check.AsT1.CronId, CronJobsStatus.Failed, ex.Message);
            if (adminMail.IsT1)
                return adminMail.AsT1;
            return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
        }
    }

    private async Task<Response> OrdersPendingAndUnpaidReport(string actionForce = null)
    {
        var cronName = "OrdersPendingAndUnpaidReport";
        var checkEligibility = await CheckCronEligibility(cronName);
        if (checkEligibility.Status != ResponseMessages.Success)
            return checkEligibility;

        var runTime = TimeSpan.FromHours(14);
        using var scope = _serviceProvider.CreateScope();
        var check = await PerformCronCheck(cronName, runTime, scope, actionForce);
        if (check.IsT0)
            return check.AsT0;

        string formattedMessage;
        if (!check.AsT1.IsRunnable)
        {
            formattedMessage = string.Format(ResponseMessages.CannotRunCronTask, cronName);
            return await _genericService.CreateResponse(ResponseMessages.Warning, formattedMessage);
        }

        try
        {
            var legalInfo = await _genericService.GetGlobalInfo();
            var MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

            var context = check.AsT1.DbContext;

            // Rendering Providers with Pending Orders
            var pendingRenderingOrders = await context.Set<Orders>()
                .Where(o => o.Status == OrderStatus.PendingRenderApproval && o.DeletedAt == null)
                .Select(o => new
                {
                    RenderEntityName = o.Service.Entity.Name,
                    OrderNumber = o.OrderTrackingNumber,
                    InQueueSince = o.UpdatedAt ?? o.CreatedAt
                })
                .OrderBy(o => o.RenderEntityName)
                .ThenBy(o => o.InQueueSince)
                .ToListAsync();

            // Ordering Providers with Unpaid Orders (not expired)
            var unpaidOrders = await context.Set<Orders>()
                .Where(o =>
                    o.PaymentProcessing.Status == PaymentProcessingStatus.Unpaid &&
                    o.PaymentProcessing.StripeTransactions.PaymentLink != null &&
                    o.PaymentProcessing.StripeTransactions.PaymentLink.ExpiresAt > DateTime.UtcNow)
                .Select(o => new
                {
                    o.PaymentProcessing.StripeTransactions.PaymentLink.PaymentLink,
                    o.PaymentProcessing.StripeTransactions.PaymentLink.ExpiresAt,
                    Order = o,
                    OrderingEntityName = o.Entity.Name,
                    o.SignedAt
                })
                .OrderBy(x => x.OrderingEntityName)
                .ThenBy(x => x.SignedAt)
                .ToListAsync();

            var hasRenderingData = pendingRenderingOrders.Any();
            var hasUnpaidData = unpaidOrders.Any();

            if (!hasRenderingData && !hasUnpaidData)
            {
                return await ReturnUpdatedCronResponse(context, check.AsT1.CronId, CronJobsStatus.Completed,
                    cronName, ResponseMessages.EmptyCronAction, ResponseMessages.Success, "orders");
            }

            // Build lookup for last payment reminder email per payment link (using last payment link email send time)
            //var lastReminderByLink = new Dictionary<string, DateTime?>();

            //if (hasUnpaidData)
            //{
            //    var paymentLinks = unpaidOrders
            //        .Select(u => u.PaymentLink)
            //        .Distinct()
            //        .ToList();

            //    var notificationLogs = await context.Set<NotificationAuditLog>()
            //        .Where(n => n.NotificationsType == NotificationsTypes.Email &&
            //                    n.ToType == ToType.Patient &&
            //                    n.MessageTitle.Contains(ResponseMessages.OrderPaymentLink))
            //        .Select(n => new { n.MessageContents, n.CreatedAt })
            //        .ToListAsync();

            //    foreach (var link in paymentLinks)
            //    {
            //        var lastLog = notificationLogs
            //            .Where(n => n.MessageContents.Contains(link))
            //            .OrderByDescending(n => n.CreatedAt)
            //            .FirstOrDefault();

            //        lastReminderByLink[link] = lastLog?.CreatedAt;
            //    }
            //}

            var emailContent = new StringBuilder();

            if (hasRenderingData)
            {
                emailContent.Append("<h2 style='text-align: center;'>Rendering Providers with Pending Orders</h2>");
                emailContent.Append("<table rules='all' style='margin: 0 auto; width: 90%; border-collapse: collapse; border: 1px solid #ddd;'>");
                emailContent.Append("<tr>");
                emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Rendering Provider</th>");
                emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Order Number</th>");
                emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>In Queue Since</th>");
                emailContent.Append("</tr>");

                foreach (var order in pendingRenderingOrders)
                {
                    emailContent.Append("<tr style='text-align:center'>");
                    emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{order.RenderEntityName}</td>");
                    emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{order.OrderNumber}</td>");
                    emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{(order.InQueueSince.ToLocalTime().ToString("MM/dd/yyyy hh:mm tt"))}</td>");
                    emailContent.Append("</tr>");
                }

                emailContent.Append("</table>");
            }

            if (hasUnpaidData)
            {
                if (hasRenderingData)
                    emailContent.Append("<br/><br/>");

                emailContent.Append("<h2 style='text-align: center;'>Ordering Providers with Unpaid Orders</h2>");
                emailContent.Append("<table rules='all' style='margin: 0 auto; width: 90%; border-collapse: collapse; border: 1px solid #ddd;'>");
                emailContent.Append("<tr>");
                emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Ordering Provider</th>");
                emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Order Number</th>");
                emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Submitted (Signed At)</th>");
                //emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Last Payment Reminder Email</th>");
                emailContent.Append("<th style='padding: 8px; border-bottom: 1px solid #ddd;'>Hours Until Expiration</th>");
                emailContent.Append("</tr>");

                foreach (var item in unpaidOrders)
                {
                    //lastReminderByLink.TryGetValue(item.PaymentLink, out var lastReminder);
                    var hoursUntilExpiration = Math.Max(0, (item.ExpiresAt - DateTime.UtcNow).TotalHours);

                    emailContent.Append("<tr style='text-align:center'>");
                    emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{item.OrderingEntityName}</td>");
                    emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{item.Order.OrderTrackingNumber}</td>");
                    emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{(item.SignedAt.HasValue ? item.SignedAt.Value.ToLocalTime() : "N/A")}</td>");
                    //emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{(lastReminder.HasValue ? lastReminder.Value.ToString() : "-")}</td>");
                    emailContent.Append($"<td style='padding: 8px; border-bottom: 1px solid #ddd;'>{Math.Round(hoursUntilExpiration, 1)}</td>");
                    emailContent.Append("</tr>");
                }

                emailContent.Append("</table>");
            }

            var htmlTemplate = string.Format(
                 ResponseMessages.OrdersPendingAndUnpaidReportEmailBody,
                 emailContent.ToString(),
                 MedExchangeCorporateAddress);

            var adminsEmails = await context.Set<ApplicationUser>()
                .Where(u => u.IsAdmin && u.IsEnabled)
                .Select(u => u.Email)
                .ToListAsync();

            var message = new EmailSender(adminsEmails,
                ResponseMessages.DailyPendingAndUnpaidOrdersReport,
                htmlTemplate,
                nameof(ResponseMessages.CronTask));
            var emailResult = await _emailService.SendEmail(message, ToType.SystemAdmin);

            return await ReturnUpdatedCronResponse(context, check.AsT1.CronId, CronJobsStatus.Completed, cronName, ResponseMessages.CronTaskSuccess, ResponseMessages.Success);
        }
        catch (Exception ex)
        {
            var updateCronRecord = await UpdateCronRecord(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Failed, cronName);
            var adminMail = await SendEmailOnFailure(actionForce, cronName, check.AsT1.CronId, CronJobsStatus.Failed, ex.Message);
            if (adminMail.IsT1)
                return adminMail.AsT1;
            return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
        }
    }

    private async Task<Response> CheckExpiredLinks(string actionForce = null)
    {
        const string cronName = "CheckExpiredLinks";
        var checkEligibility = await CheckCronEligibility(cronName);
        if (checkEligibility.Status != ResponseMessages.Success)
            return checkEligibility;

        var runTime = TimeSpan.FromHours(14);
        using var scope = _serviceProvider.CreateScope();
        var check = await PerformCronCheck(cronName, runTime, scope, actionForce);

        if (check.IsT0)
            return check.AsT0;

        if (!check.AsT1.IsRunnable)
        {
            var formattedMessage = string.Format(ResponseMessages.CannotRunCronTask, cronName);
            return await _genericService.CreateResponse(ResponseMessages.Warning, formattedMessage);
        }

        try
        {
            // Get the last successful run date
            var lastSuccessfulRun = await CheckLastSuccessfulRun(cronName);

            var filterDate = lastSuccessfulRun?.FinishedAt.Value ?? DateTime.UtcNow.AddDays(-60);

            // Fetch payment links that are currently Unpaid
            var paymentLinks = await _context.Set<PaymentLinks>()
                .Include(pl => pl.StripeTransactions)
                    .ThenInclude(st => st.PaymentProcessing)
                .Where(pl => pl.CreatedAt > filterDate &&
                    (pl.StripeTransactions.PaymentProcessing.Status == PaymentProcessingStatus.Unpaid ||
                    pl.StripeTransactions.PaymentProcessing.Status == PaymentProcessingStatus.Captured))
                .ToListAsync();

            foreach (var paymentLink in paymentLinks)
            {
                var getPaymentLink = new GetPaymentLink()
                {
                    PaymentLinkId = paymentLink.PaymentLinkId
                };

                var stripeLink = await _linkPaymentAdp.RetrieveLinkStatus<PaymentLinkData>(
                    getPaymentLink,
                    CancellationToken.None
                );

                // Check if link is expired in Stripe
                if (stripeLink?.Status == "expired")
                {
                    // Update payment processing status
                    paymentLink.StripeTransactions.PaymentProcessing.Status = PaymentProcessingStatus.Expired;

                    // Create log entry
                    var paymentProcessingLog = new PaymentProcessingLogs()
                    {
                        PaymentProcessingId = paymentLink.StripeTransactions.PaymentProcessingId,
                        Status = PaymentProcessingStatus.Expired,
                        CreatedAt = DateTime.UtcNow, // Actual expiration time
                        Notes = "Link expired - synced from Stripe"
                    };

                    await _context.Set<PaymentProcessingLogs>().AddAsync(paymentProcessingLog);
                }
            }

            await _context.SaveChangesAsync();

            return await ReturnUpdatedCronResponse(
                check.AsT1.DbContext,
                check.AsT1.CronId,
                CronJobsStatus.Completed,
                cronName,
                ResponseMessages.CronTaskSuccess,
                ResponseMessages.Success
            );
        }
        catch (Exception ex)
        {
            await UpdateCronRecord(check.AsT1.DbContext, check.AsT1.CronId, CronJobsStatus.Failed, cronName);
            await SendEmailOnFailure(actionForce, cronName, check.AsT1.CronId, CronJobsStatus.Failed, ex.Message);
            return await _genericService.CreateResponse(ResponseMessages.Error, ex.Message);
        }
    }

    /******************************************************************** RunAllTasks ********************************************************************/

    public async Task<Response[]> RunAllTasks(string actionKey = null, string actionForce = null)
    {
        var tasks = new Dictionary<string, Func<string, Task<Response>>>
        {
            {
               "dailyReminderForOutstandingAndNotScheduledOrders",
                _ => DailyReminderForOutstandingAndNotScheduledOrders(actionForce)
            },
            {
               "rendProvTransactionReport", _ => ExportOrderSummaryToEmailTask(actionForce)
            },
            {
               "OrdersPendingAndUnpaidReport", _ => OrdersPendingAndUnpaidReport(actionForce)
            },
            {
               "UnCertifyUsersIfLastCertifiedDateOlderThan90Days",
                _ => UnCertifyUsersIfLastCertifiedDateOlderThan90Days(actionForce)
            },
            {
               "DeleteAuditLogsRecordsOlderThan90Days", _ => DeleteAuditLogsRecordsOlderThan90Days(actionForce)
            },
            {
               "SendsReminderToPatient",_ => SendsReminderToPatient(actionForce)
            },
            {
               "Past30DaysInactivePractices",_ => Past30DaysInactivePractices(actionForce)
            },
            {
               "CertificationExpiryNotifications",_ => CertificationExpiryNotifications(actionForce)
            },
            {
               "CheckExpiredLinks",_ => CheckExpiredLinks(actionForce)
            }
        };
        var results = new List<Response>();

        if (string.IsNullOrEmpty(actionKey) || actionKey is "RunAllTasks" or "All")
        {
            // Run each task sequentially, waiting for one to complete before starting the next
            foreach (var task in tasks.Values)
            {
                var result = await task(actionKey);
                if (result.Status != ResponseMessages.CronNotFound)
                {
                    results.Add(result);
                }
            }
            return results.ToArray();
        }

        if (tasks.TryGetValue(actionKey, out var taskFunc))
        {
            var result = await taskFunc(actionKey);
            results.Add(result);
            return results.ToArray();
        }
        results.Add(await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.CronActionNoKey));
        return results.ToArray();
    }

    /******************************************************************** Helper Methods ********************************************************************/

    private async Task<CronJobs> CheckLastSuccessfulRun(string methodName)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var cronTask = await context.Set<CronJobs>()
            .Where(c => c.Name == methodName & c.FinishedAt != null & c.Status == CronJobsStatus.Completed)
            .OrderBy(c => c.FinishedAt)
            .LastOrDefaultAsync();
        return cronTask;
    }

    private async Task<CronJobs> CheckIfCronStillRunning(string methodName)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var cronTask = await context.Set<CronJobs>()
            .Where(c => c.Name == methodName && c.FinishedAt == null && c.StartedAt > DateTime.UtcNow.AddDays(-2) && c.Status == CronJobsStatus.Running)
            .OrderBy(c => c.StartedAt)
            .LastOrDefaultAsync();
        return cronTask;
    }

    private async Task<Guid> CreateCronRecord(DbContext context, string cronName)
    {
        var cronJob = await context.Set<CronJobs>().AddAsync(
            new CronJobs
            {
                Name = cronName,
                StartedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                Status = CronJobsStatus.Running
            });
        await context.SaveChangesAsync();
        //get id of newly added cron job
        var cronJobId = cronJob.Entity.Id;
        return cronJobId;
    }

    private async Task<Response> UpdateCronRecord(DbContext context, Guid cronJobId, CronJobsStatus status, string cronName)
    {
        var cronJob = await context.Set<CronJobs>().FindAsync(cronJobId);
        if (cronJob == null)
        {
            string formattedMessage = string.Format(ResponseMessages.CronRecordError, cronName);
            return await _genericService.CreateResponse(ResponseMessages.Error, formattedMessage);
        }

        cronJob.FinishedAt = DateTime.UtcNow;
        cronJob.Status = status;
        await context.SaveChangesAsync();
        return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Success);
    }

    private async Task<OneOf<Response, CronDataForCheckDto>> PerformCronCheck(
        string cronName,
        TimeSpan runTime,
        IServiceScope scope,
        string actionForce = null)
    {
        var lastRun = await CheckLastSuccessfulRun(cronName);

        bool isForced = actionForce != null && actionForce.ToLower() == "true";
        bool isWeeklyCron = cronName == "Past30DaysInactivePractices";

        bool shouldRunWeekly = isWeeklyCron &&
            (lastRun == null ||
             !lastRun.FinishedAt.HasValue ||
             lastRun.FinishedAt.Value.Date <= DateTime.UtcNow.AddDays(-7).Date);

        bool shouldRunDaily = !isWeeklyCron &&
            (lastRun == null ||
             (lastRun.FinishedAt.HasValue &&
              lastRun.FinishedAt.Value.Date == DateTime.UtcNow.AddDays(-1).Date &&
              lastRun.FinishedAt.Value.TimeOfDay >= runTime) ||
             (lastRun.FinishedAt.HasValue &&
              lastRun.FinishedAt.Value.Date < DateTime.UtcNow.AddDays(-1).Date));

        if (isForced || shouldRunWeekly || shouldRunDaily)
        {
            var checkIfTaskRunning = await CheckIfCronStillRunning(cronName);

            if (checkIfTaskRunning != null)
            {
                string formattedMessage = string.Format(ResponseMessages.CronTaskRunning, cronName);
                return await _genericService.CreateResponse(ResponseMessages.Error, formattedMessage);
            }

            var context = _context;
            var cronId = await CreateCronRecord(context, cronName);

            return new CronDataForCheckDto()
            {
                IsRunnable = true,
                CronId = cronId,
                DbContext = context
            };
        }

        return new CronDataForCheckDto()
        {
            IsRunnable = false,
        };
    }



    private async Task<OneOf<bool, Response>> SendEmailOnFailure(string actionForce, string cronName, Guid cronId, CronJobsStatus cronStatus, string exceptionMessage)
    {
        var recipients = _configuration.GetSection("CronSettings:DeveloperEmails").Get<string[]>();
        var formattedMessage = string.Format(ResponseMessages.CronTaskFailed, cronName, cronId, cronStatus, DateTime.Now, actionForce, exceptionMessage);
        var adminMessage = new EmailSender(recipients, $"Cron Task {cronName} Failed", formattedMessage, nameof(ResponseMessages.CronTaskFailed)
        );
        var send = await _emailService.SendEmail(adminMessage, ToType.SystemAdmin);

        if (send) return true;
        formattedMessage = string.Format(ResponseMessages.CronEmailError, cronName);
        return await _genericService.CreateResponse(ResponseMessages.Error, formattedMessage);
    }

    private async Task<Response> CheckCronEligibility(string cronName)
    {
        var cronSettings = _configuration.GetSection("CronSettings:CronTasks").Get<Dictionary<string, bool>>();

        if (cronSettings == null || !cronSettings.Any())
        {
            return await _genericService.CreateResponse(ResponseMessages.Warning, ResponseMessages.CronActionNoKey);
        }
        var cronExists = cronSettings.TryGetValue(cronName, out var cronEnabled);

        if (!cronExists)
        {
            var formattedMessage = string.Format(ResponseMessages.CronActionNotFound, cronName);
            return await _genericService.CreateResponse(ResponseMessages.CronNotFound, formattedMessage);
        }
        if (!cronEnabled)
        {
            var formattedMessage = string.Format(ResponseMessages.CronActionNotEnabled, cronName);
            return await _genericService.CreateResponse(ResponseMessages.Warning, formattedMessage);
        }
        return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Success);
    }

    private async Task<Response> ReturnUpdatedCronResponse(DbContext context, Guid cronJobId, CronJobsStatus status, string cronName, string responseMessage, string responseStatus, string cronNoChange = null)
    {
        var updateRecord = await UpdateCronRecord(context, cronJobId, status, cronName);
        if (updateRecord.Status == ResponseMessages.Error)
            return updateRecord;
        var formattedMessage = cronNoChange != null ? string.Format(responseMessage, cronNoChange, cronName) : string.Format(responseMessage, cronName);
        return await _genericService.CreateResponse(responseStatus, formattedMessage);
    }

    private async Task<string> GetPatientWarning(bool patient)
    {
        if (patient == false)
        {
            return string.Empty;
        }
        var legalInfo = await _genericService.GetGlobalInfo();
        var technicalSupportPhone = legalInfo.TechnicalSupportPhoneNumber;
        var supportEmail = legalInfo.SupportEmail;
        string MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();
        return $@" <p style='font-size: 0.6rem; text-align: justify'>
        <b>WARNING: CONFIDENTIALITY NOTICE</b> � The information enclosed with this transmission
        are the private, confidential property of the sender, and the material is privileged communication
        intended solely for the individual indicated. If you are not the intended recipient, you
        are notified that any review, disclosure, copying, distribution, or the taking of any other
        action relevant to the contents of this transmission are strictly prohibited. If you have
        received this transmission in error, please notify us immediately at
        <span style='text-decoration:underline'>{technicalSupportPhone}</span> or
        <span style='text-decoration:underline'>{supportEmail}</span>.
        <span style='text-decoration:underline'>{MedExchangeCorporateAddress}</span>.
        <hr style='border-top: 1px dashed; margin-top: 50px;'>
    </p>";
    }

    private async Task<string> GetEmailFooter(bool patient = false)
    {
        return $"{await GetPatientWarning(patient)}<p style=\"color: #1D6AB2; font-size: 0.6rem; margin-top: 40px; text-align:center\">Please do not reply to this email, as mail sent to this address cannot be answered. If you have questions, please contact our <a\n      href=\"customerSupportURL\"> Customer Support</a>  page and select the applicable contact method.</p></div>";
    }

    private string FormatStatus(string status)
    {
        // Insert a space before each uppercase letter, except the first letter
        return System.Text.RegularExpressions.Regex.Replace(status, "(?<!^)([A-Z])", " $1");
    }
}