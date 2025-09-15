// Start time
using Microsoft.AspNetCore.ResponseCompression;
using System.IO.Compression;

var startTime = DateTime.UtcNow; 

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
var configuration = builder.Configuration;

// Add response compression services
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<GzipCompressionProvider>();
    options.Providers.Add<BrotliCompressionProvider>();
});

// Configure compression levels
builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest; // You can use Optimal, Fastest, or NoCompression
});

builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest; // You can use Optimal, Fastest, or NoCompression
});

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(opt =>
{
    opt.User.RequireUniqueEmail = false;
    opt.SignIn.RequireConfirmedEmail = true;
    opt.Password.RequiredLength = 8;
    opt.Password.RequireDigit = true;
    opt.Tokens.EmailConfirmationTokenProvider = "emailconfirmation";
})
  .AddEntityFrameworkStores<ApplicationDbContext>()
  .AddDefaultTokenProviders()
  .AddTokenProvider<EmailConfirmationTokenProvider<ApplicationUser>>("emailconfirmation");

builder.Services.Configure<DataProtectionTokenProviderOptions>(
       opts => opts.TokenLifespan = TimeSpan.FromHours(2));
builder.Services.Configure<EmailConfirmationTokenProviderOptions>(opt =>
     opt.TokenLifespan = TimeSpan.FromDays(1));

builder.Services.AddInstallerFromAssembly<BaseServiceInstaller>(configuration);
builder.Services.AddInstallerFromAssembly<InfrastructureServiceInstaller>(configuration);
builder.Services.AddInstallerFromAssembly<CommonServicesInstaller>(configuration);
builder.Services.AddInstallerFromAssembly<ServicesServicesInstaller>(configuration);
builder.Services.AddInstallerFromAssembly<AuthServiceInstaller>(configuration);
builder.Services.AddInstallerFromAssembly<UserServiceInstaller>(configuration);
builder.Services.AddInstallerFromAssembly<SerilogServicesInstaller>(configuration);
builder.Services.AddControllers()
           .ConfigureApiBehaviorOptions(options =>
           {
               options.InvalidModelStateResponseFactory = actionContext =>
               {
                   var response = ResponseMessages.CreateValidationErrorResponse(actionContext.ModelState);
                   return new BadRequestObjectResult(response);
               };
           });
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews(configure =>
{
    configure.ReturnHttpNotAcceptable = false;
}).AddJsonOptions(x =>
                x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Host.UseSerilog();
var app = builder.Build();
app.UseResponseCompression();
app.UseMiddleware<RedirectWwwToNonWwwMiddleware>();
// Configure the HTTP request pipeline.
app.UseGlobalExceptionHandlingMiddleware();

//***************** Seed Registration Code Data ******************/
//await ProductionService.MakeExistedUsersConfirmedWithRegistrationCode(app);

//app.UseMiddleware<StaticFileAuthorizationMiddleware>();
//app.UseIpRateLimiting();

if (!app.Environment.IsDevelopment())
{
    app.UseAuthorizedRoutes();
    app.UseHsts();
}

app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        var currentUser = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        diagnosticContext.Set("CurrentUser", currentUser);
    };
    options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} {CurrentUser} responded {StatusCode} in {Elapsed:0.0000}ms";
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseTokenValidationMiddleware();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");

app.MapFallbackToFile("index.html");

app.MapHub<NotificationHub>("notify");

app.Use((context, next) =>
{
    //context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    return next();
});

var totalStartupTime = DateTime.UtcNow - startTime;
Console.WriteLine($"Total application startup time: {totalStartupTime.TotalMilliseconds} ms = {totalStartupTime.TotalSeconds} s");

app.Run();