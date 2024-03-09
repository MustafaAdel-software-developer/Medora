public class InvitationsServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<InvitationsForCreateDto>, InvitationsForCreateDtoValidator>();
        services.AddScoped<IValidator<InvitationsForUpdateDto>, InvitationsForUpdateDtoValidator>();
        services.AddScoped<IValidator<InvitationsDto>, InvitationsDtoValidator>();
        services.AddScoped<IInvitationRepository, InvitationsRepository>();
        services.AddScoped<IInvitationUnitOfWork, InvitationUnitOfWork>();
        services.AddScoped<IInvitationService, InvitationService>();
    }
}