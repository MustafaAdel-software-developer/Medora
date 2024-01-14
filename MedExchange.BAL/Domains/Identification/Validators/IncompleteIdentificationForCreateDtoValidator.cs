namespace MedExchange.BAL.Domains.Identification.Validators
{
    public class IncompleteIdentificationForCreateDtoValidator : AbstractValidator<IncompleteIdentificationForCreateDto>
    {
        public IncompleteIdentificationForCreateDtoValidator()
        {
           // RuleFor(dto => dto.IdentityImageFile)
           //.Cascade(CascadeMode.Stop)
           //.SetValidator(new FileUploadDtoValidator());

           // RuleFor(dto => dto.SelfieImageFile)
           // .Cascade(CascadeMode.Stop)
           // .SetValidator(new FileUploadDtoValidator());
        }
    }
}
