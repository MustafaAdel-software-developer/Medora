using MedExchange.BAL.Domains.Question.Concretes.Services;

namespace MedExchange.BAL.Domains.Question.ServiceInstaller
{
    public class QuestionsServiceInstaller : IServiceInstaller
    {
        public void Install(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IValidator<QuestionsForCreateDto>, QuestionsForCreateDtoValidator>();
            services.AddScoped<IValidator<QuestionsForUpdateDto>, QuestionsForUpdateDtoValidator>();
            services.AddScoped<IQuestionsRepository, QuestionsRepository>();
            services.AddScoped<IQuestionsUnitOfWork, QuestionsUnitOfWork>();
            services.AddScoped<IQuestionsServices, QuestionsServices>();

        }
    }
}