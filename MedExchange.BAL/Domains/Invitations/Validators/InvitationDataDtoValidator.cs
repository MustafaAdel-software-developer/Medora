namespace MedExchange.BAL.Domains.Invitation.Validators
{
    public class InvitationDataDtoValidator : BaseDtoValidator<InvitationDataDto>
    {
        public InvitationDataDtoValidator()
        {
            RuleForEach(r => r.Invitations).SetValidator(new InvitationsDtoValidator());
        }
    }
}
