public class ApplicationDbContext : IdentityDbContext<ApplicationUser,
    ApplicationRole, string,
    IdentityUserClaim<string>,
    ApplicationUserRole,
    IdentityUserLogin<string>,
    IdentityRoleClaim<string>,
    IdentityUserToken<string>>
{
    private readonly ICurrentUser _currentUser;
    private readonly IConfiguration _configuration;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentUser currentUser, IConfiguration configuration) : base(options)
    {
        _currentUser = currentUser;
        _configuration = configuration;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        object value = modelBuilder.Entity<ApplicationFee>().UseTpMappingStrategy();
        modelBuilder.Entity<ApplicationUser>().ToTable("Users", "identity");
        modelBuilder.Entity<ApplicationRole>().ToTable("Roles", "identity");
        modelBuilder.Entity<ApplicationUserRole>().ToTable("UserRoles", "identity");
        modelBuilder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims", "identity");
        modelBuilder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins", "identity");
        modelBuilder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims", "identity");
        modelBuilder.Entity<IdentityUserToken<string>>().ToTable("UserTokens", "identity");
        if (_configuration.GetValue<bool>("MigrationSettings:ApplyUpdateSystemAdminUser"))
            modelBuilder.Ignore<RegisterationCode>();
        var baseModelType = typeof(BaseEntity);
        var entityTypes = modelBuilder.Model.GetEntityTypes().Where(t => baseModelType.IsAssignableFrom(t.ClrType) || t.ClrType == typeof(ApplicationUser));

        modelBuilder.Entity<OrderReportDto>().HasNoKey().ToView(null);

        foreach (var entityType in entityTypes)
        {
            // Skip applying the filter for the Taxonomies entity type
            if (entityType.ClrType == typeof(Taxonomies) || entityType.ClrType == typeof(UserJourney) || entityType.ClrType == typeof(States) || entityType.ClrType == typeof(RefreshToken))
            {
                continue;
            }
            var isDeletedProperty = entityType.ClrType.GetProperty(nameof(BaseEntity.IsDeleted));

            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var filterExpression = Expression.Lambda(
              Expression.NotEqual(
                Expression.Property(parameter, isDeletedProperty), Expression.Constant(true)), parameter);
            modelBuilder.Entity(entityType.ClrType).HasQueryFilter((LambdaExpression)filterExpression);
        }
        modelBuilder.Entity<RefreshToken>().ToTable("RefreshTokens", "identity");
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var modifiedEntities = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added
            || e.State == EntityState.Modified
            || e.State == EntityState.Deleted)
            .ToList();

        foreach (var modifiedEntity in modifiedEntities)
        {
            if (modifiedEntity.Entity.GetType() != typeof(AuditLog))
            {
                var auditLog = new AuditLog
                {
                    UserId = _currentUser.GetUserId(),
                    Username = _currentUser.GetUserName(),
                    EntityName = modifiedEntity.Entity.GetType().Name,
                    Action = modifiedEntity.State.ToString(),
                    Timestamp = DateTime.UtcNow,
                    Values = GetValues(modifiedEntity),
                    Changes = GetChanges(modifiedEntity)
                };
                AuditLogs.Add(auditLog);
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    private static string GetValues(EntityEntry entity)
    {
        var values = new StringBuilder();
        if (entity.State == EntityState.Added)
        {
            foreach (var property in entity.CurrentValues.Properties)
            {
                values.AppendLine($"{property.Name}:'{entity.CurrentValues[property]}'");
            }
        }
        return values.ToString();
    }

    private static string GetChanges(EntityEntry entity)
    {
        var changes = new StringBuilder();
        foreach (var property in entity.OriginalValues.Properties)
        {
            var originalValue = entity.OriginalValues[property];
            var currentValue = entity.CurrentValues[property];

            if (!Equals(originalValue, currentValue))
            {
                changes.AppendLine($"{property.Name}: From '{originalValue}' to '{currentValue}'");
            }
        }
        return changes.ToString();
    }

    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<FileDetails> FileDetails { get; set; }
    public DbSet<OrderReportDto> OrderReportDto { get; set; }

    public async Task<OrderReportResponseDto> RetrieveOrdersSummaryData()
    {
        var orders = await OrderReportDto
            .FromSqlRaw("EXEC OrderReport")
            .ToListAsync();

        // Assuming the summary fields are the same across all orders, you can extract them from the first item.
        var summary = orders.FirstOrDefault() != null ? new OrderSummaryDto
        {
            Submitted = orders.First().Submitted ?? 0,
            Approved = orders.First().Approved ?? 0,
            PendingResultsOrders = orders.First().PendingResultsOrders ?? 0,
            CompletedOrdersToday = orders.First().CompletedOrdersToday ?? 0
        } : new OrderSummaryDto();

        // Remove the summary fields from individual orders
        var cleanedOrders = orders.Select(o => new OrderReportDto
        {
            OrderTrackingNumber = o.OrderTrackingNumber,
            Status = o.Status,
            CreatedAt = o.CreatedAt,
            RenderProviderName = o.RenderProviderName,
            StaffLoginName = o.StaffLoginName,
            LastLoginTime = o.LastLoginTime
        }).ToList();

        var result = new OrderReportResponseDto
        {
            Summary = summary,
            Orders = cleanedOrders
        };

        return result;
    }
}