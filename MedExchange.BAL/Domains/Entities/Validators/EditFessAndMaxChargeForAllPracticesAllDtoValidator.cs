namespace MedExchange.BAL.Domains.Entities.Validators
{
    public class EditFessAndMaxChargeForAllPracticesAllDtoValidator : BaseDtoValidator<EditFessAndMaxChargeForAllPracticesAllDto>
    {
        public EditFessAndMaxChargeForAllPracticesAllDtoValidator()
        {
            RuleFor(dto => dto.practicesForAdminUpdateDtos)
            .ForEach(practicesForAdminUpdateDtos =>
            {
                practicesForAdminUpdateDtos.SetValidator(new EditFessAndMaxChargeForAllPracticesDtoValidator());
            });
        }
    }
}
