namespace MedExchange.PL.ServicesInstaller
{
    public class SerilogServicesInstaller : IServiceInstaller
    {
        private static IConfiguration Configuration { get; set; }

        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            Configuration = configuration;

            var defaultLogLevel = Configuration["Logging:LogLevel:Default"];
            var microsoftLogLevel = Configuration["Logging:LogLevel:Microsoft"];
            var consoleLogLevel = Configuration["Logging:Console:LogLevel:Default"];
            var fileLogLevel = Configuration["Logging:File:LogLevel:Default"];

            // Parse the log levels to LogEventLevel
            LogEventLevel defaultLevel = Enum.TryParse(defaultLogLevel, true, out LogEventLevel parsedDefaultLevel)
                ? parsedDefaultLevel
                : LogEventLevel.Error; // Fallback to Error if parsing fails

            LogEventLevel microsoftLevel = Enum.TryParse(microsoftLogLevel, true, out LogEventLevel parsedMicrosoftLevel)
                ? parsedMicrosoftLevel
                : LogEventLevel.Error; // Fallback to Error if parsing fails

            LogEventLevel consoleLevel = Enum.TryParse(consoleLogLevel, true, out LogEventLevel parsedConsoleLevel)
                ? parsedConsoleLevel
                : LogEventLevel.Error; // Fallback to Error if parsing fails

            LogEventLevel fileLevel = Enum.TryParse(fileLogLevel, true, out LogEventLevel parsedFileLevel)
                ? parsedFileLevel
                : LogEventLevel.Error; // Fallback to Error if parsing fails

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Is(defaultLevel) // Set minimum level to Default
                .MinimumLevel.Override("Microsoft", microsoftLevel) // Override for Microsoft
                .WriteTo.Console().MinimumLevel.Is(consoleLevel) // Set console minimum level
                .WriteTo.File($"Logs/.json", rollingInterval: RollingInterval.Day,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .MinimumLevel.Is(fileLevel) // Set file minimum level
                .CreateBootstrapLogger();

            Log.Information("Starting Serilog");
        }
    }
}