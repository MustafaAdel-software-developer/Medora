public class IdentificationServicesInstaller : IServiceInstaller
{
    public void Install(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IValidator<IdentificationForCreateDto>, IdentificationForCreateDtoValidator>();
        services.AddScoped<IValidator<IdentificationForUpdateDto>, IdentificationForUpdateDtoValidator>();
        services.AddScoped<IValidator<IdentificationFlowForCreateDto>, IdentificationFlowForCreateDtoValidator>();
        services.AddScoped<IValidator<AssignDueDiligenceForCreateDto>, AssignDueDiligenceForCreateDtoValidator>();
        services.AddScoped<IValidator<IndividualVerificationForCreateDto>, IndividualVerificationForCreateDtoValidator>();
        services.AddScoped<IValidator<IndividualVerificationForUpdateDto>, IndividualVerificationForUpdateDtoValidator>();
        services.AddScoped<IIdentificationRepository, IdentificationRepository>();
        services.AddScoped<IIdentificationUnitOfWork, IdentificationUnitOfWork>();
        services.AddScoped<IIdentificationService, IdentificationService>();
        services.AddScoped<IValidator<DueDiligenceDataForUpdateDto>, DueDiligenceDataForUpdateDtoValidator>();
        services.AddScoped<IValidator<IdentificationFlowForUpdateDto>, IdentificationFlowForUpdateDtoValidator>();
        services.AddScoped<IValidator<SendIdentityDocumentsLinkDto>, SendIdentityDocumentsLinkDtoValidator>();
        services.AddScoped<IValidator<IncompleteIdentificationForCreateDto>, IncompleteIdentificationForCreateDtoValidator>();
        services.AddScoped<IValidator<CaptureViaMobileDto>, CaptureViaMobileDtoValidator>();
        services.AddScoped<IValidator<SendCaptureViaMobileLinkDto>, SendCaptureViaMobileLinkDtoValidator>();
    }
}