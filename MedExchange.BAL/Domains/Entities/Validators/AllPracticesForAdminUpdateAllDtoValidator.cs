namespace MedExchange.BAL.Domains.Entities.Validators
{
    public class AllPracticesForAdminUpdateAllDtoValidator : BaseDtoValidator<AllPracticesForAdminUpdateAllDto>
    {
        public AllPracticesForAdminUpdateAllDtoValidator()
        {
            RuleFor(dto => dto.practicesForAdminUpdateDtos)
                .ForEach(practicesForAdminUpdateDtos =>
                {
                    practicesForAdminUpdateDtos.SetValidator(new AllPracticesForAdminUpdateDtoValidator());
                });
        }
    }
}
