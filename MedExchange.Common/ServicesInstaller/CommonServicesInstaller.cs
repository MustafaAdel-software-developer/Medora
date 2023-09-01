using Microsoft.Extensions.ObjectPool;

namespace Common.ServicesInstaller
{
    public class CommonServicesInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {

            services.AddSingleton<ObjectPoolProvider, DefaultObjectPoolProvider>();
            services.AddSingleton<IPooledObjectPolicy<MemoryStream>, MemoryStreamPoolPolicy>();
            services.AddSingleton<ObjectPool<MemoryStream>>(serviceProvider =>
            {
                var provider = serviceProvider.GetRequiredService<ObjectPoolProvider>();
                var policy = serviceProvider.GetRequiredService<IPooledObjectPolicy<MemoryStream>>();
                return provider.Create(policy);
            });

            services.AddScoped<IGenericService, GenericService>();
            services.AddScoped<ICurrentUser, CurrentUser>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IDataProtectorService, DataProtectorService>();
            services.AddScoped<IEncryptionService, EncryptionService>();
            services.AddScoped<IValidator<FileUploadDto>, FileUploadDtoValidator>();
            services.AddTransient<IPdfService, PdfService>();
            services.Configure<FormOptions>(o =>
            {
                o.ValueLengthLimit = int.MaxValue;
                o.MultipartBodyLengthLimit = int.MaxValue;
                o.MemoryBufferThreshold = int.MaxValue;
            });
            string pathToSave = Path.Combine(Directory.GetCurrentDirectory(), Constants.ProtectionKeys);
            services.AddDataProtection()
                .SetApplicationName("MedExchange Services")
                .PersistKeysToFileSystem(new DirectoryInfo( pathToSave))
                .SetDefaultKeyLifetime(TimeSpan.FromDays(9999));
            services.Configure<SieveOptions>(configuration.GetSection("Sieve"));
            services.AddSignalR(options => 
            { 
                options.HandshakeTimeout = TimeSpan.FromSeconds(30); 
            });
        }
    }
}