namespace MedExchange.BAL.Domains.Invitation.Validators
{
    public class InvitationsDtoValidator : BaseDtoValidator<InvitationsDto>
    {
        public InvitationsDtoValidator()
        {
            RuleFor(i => i.StaffEmail)
                .Cascade(CascadeMode.Stop)
                .EmailAddress()
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.StaffEmail))
              .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.StaffEmail));

            RuleFor(i => i.StaffRole)
               .Cascade(CascadeMode.Stop)
               .IsInEnum()
               .NotNull()
               .WithMessage(ValidationMessages.NotNull(ValidationMessages.StaffRole))
             .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.StaffRole));
        }
    }
}