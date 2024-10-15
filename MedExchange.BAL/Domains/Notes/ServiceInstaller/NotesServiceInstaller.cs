namespace MedExchange.BAL.Domains.Notes.ServiceInstaller
{
    public class NotesServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IValidator<NotesForCreateDto>, NotesForCreateDtoValidator>();
            services.AddScoped<IValidator<NotesForUpdateDto>, NotesForUpdateDtoValidator>();
            services.AddScoped<INotesRepository, NotesRepository>();
            services.AddScoped<INotesUnitOfWork, NotesUnitOfWork>();
        }
    }
}