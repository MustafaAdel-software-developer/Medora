namespace MedExchange.BAL.Domains.Identification.Validators
{
    public class CaptureViaMobileDtoValidator : BaseDtoValidator<CaptureViaMobileDto>
    {
        public CaptureViaMobileDtoValidator()
        {
            RuleFor(dto => dto.IdentityTypes)
                .NotNull()
                .NotEmpty();
        }
    }
}
