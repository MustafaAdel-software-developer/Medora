namespace MedExchange.PL.ServicesInstaller
{
    public class PresentationServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "MedExchange.PL",
                    Description = "Through this API you can access MedExchange Business Requirements.",
                    Contact = new()
                    {
                        Email = "abdel-alrahman@nweave.com",
                        Name = "nWeave",
                        Url = new Uri("https://www.nweave.com/")
                    },
                    License = new()
                    {
                        Name = "MIT License",
                        Url = new Uri("https://opensource.org/licenses/MIT")
                    }
                });
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter a valid token",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            Array.Empty<string>()
                        }
                    });
                var executingAssemblyName = Assembly.GetExecutingAssembly().GetName().Name;
                var baseDirectory = AppContext.BaseDirectory;
                var xmlFiles = Directory.GetFiles(baseDirectory, "*.xml", SearchOption.TopDirectoryOnly);
                var xmlCommentsFiles = xmlFiles
                    .Where(file => Path.GetFileNameWithoutExtension(file) == executingAssemblyName
                    | Path.GetFileNameWithoutExtension(file) == "MedExchange.Common"
                    | Path.GetFileNameWithoutExtension(file) == "MedExchange.DAL"
                    | Path.GetFileNameWithoutExtension(file) == "MedExchange.BAL")
                    .ToList();
                foreach (var xmlCommentsFullPath in xmlCommentsFiles)
                    options.IncludeXmlComments(xmlCommentsFullPath);
            });
        }
    }
}