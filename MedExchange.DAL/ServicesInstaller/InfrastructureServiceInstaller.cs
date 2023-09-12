using Microsoft.EntityFrameworkCore;

public class InfrastructureServiceInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            options.UseSqlServer(connectionString, builder => 
            {
                builder.MigrationsAssembly("MedExchange.DAL");
                builder.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                builder.EnableRetryOnFailure();
                builder.CommandTimeout(20000);
            })
               .EnableDetailedErrors(false)
               .EnableSensitiveDataLogging(false)
               .UseQueryTrackingBehavior(QueryTrackingBehavior.TrackAll);
        });
        services.AddScoped<DbContext, ApplicationDbContext>();
    }
}