namespace MedExchange.BAL.Domains.BankAccountInfo.Validators;

public class BankAccountInfosForUpdateDtoValidator : BaseDtoValidator<BankAccountInfosForUpdateDto>
{
    public BankAccountInfosForUpdateDtoValidator()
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