namespace MedExchange.BAL.Domains.BankAccountInfo.Validators;

public class BankAccountInfosForCreateDtoValidator : BaseDtoValidator<BankAccountInfosForCreateDto>
{
    public BankAccountInfosForCreateDtoValidator()
    {
        RuleFor(dto => dto.remittanceEmails).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.NotNull(ValidationMessages.RemittanceAdviceNoticeEmail))
            .Must(emails => emails.Any()).WithMessage(ValidationMessages.Required(ValidationMessages.RemittanceAdviceNoticeEmail))
            .Must(emails => emails.Distinct().Count() == emails.Count())
            .WithMessage("Each email address must be unique.");

        RuleForEach(dto => dto.remittanceEmails).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.RemittanceAdviceNoticeEmail))
            .EmailAddress().WithMessage(ValidationMessages.InvalidEmailAddress);

        RuleFor(dto => dto.bankName).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.BankName))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.BankName));

        RuleFor(dto => dto.bankAccountNumber).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.BankAccountNumber))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.BankAccountNumber))
            .Must(BeValidAccountNumber).WithMessage(ValidationMessages.InvalidAccountNumber);

        RuleFor(dto => dto.confirmBankAccountNumber).Cascade(CascadeMode.Stop)
           .Equal(dto => dto.bankAccountNumber).WithMessage(ValidationMessages.BankAccountNumberDoNotMatch);

        RuleFor(dto => dto.routingNumber).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.RoutingNumber))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.RoutingNumber));

        RuleFor(dto => dto.accountOwnerName).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.AccountOwnerName))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.AccountOwnerName));

        RuleFor(dto => dto.entityId).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EntityId))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.EntityId));
    }

    private bool BeValidAccountNumber(long accountNumber)
    {
        string accountNumberStr = accountNumber.ToString();
        long maxLength = 17;

        if (accountNumberStr.Length > maxLength)
            return false;

        if (!accountNumberStr.All(char.IsDigit))
            return false;
        return true;
    }
}