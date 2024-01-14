namespace MedExchange.BAL.Domains.Identification.Validators
{
    public class IdentificationFlowForCreateDtoValidator : AbstractValidator<IdentificationFlowForCreateDto>
    {
        public IdentificationFlowForCreateDtoValidator()
        {
            RuleFor(dto => dto.Entity).SetValidator(new EntityForCreateDtoValidator());
            RuleFor(dto => dto.EntityPrincipalAddress).SetValidator(new AddressesForCreateDtoValidator());
            RuleFor(c => c.ApplicationUserId).Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ApplicationUserId))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ApplicationUserId));
            When(c => c.Entity.EntityType == EntityType.Group, () =>
            {
                RuleFor(dto => dto.RegisteredAgentAddress)
                .Cascade(CascadeMode.Stop)
                .SetValidator(new AddressesForCreateDtoValidator());
            });
            When(c => c.Entity.EntityType == EntityType.Individual, () =>
            {
                RuleFor(c => c.Identification.TaxID)
                  .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.TaxID))
                  .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.TaxID))
                  .Matches(@"^(?:\d-?){9}$").WithMessage(ValidationMessages.PleaseEnterAValidTaxId);
            });
        }
      
    }
}