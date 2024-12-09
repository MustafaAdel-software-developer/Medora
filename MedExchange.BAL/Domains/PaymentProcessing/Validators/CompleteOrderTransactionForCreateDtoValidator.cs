namespace MedExchange.BAL.Domains.PaymentProcessing.Validators
{
    public class CompleteOrderTransactionForCreateDtoValidator : BaseDtoValidator<CompleteOrderTransactionForCreateDto>
    {
        public CompleteOrderTransactionForCreateDtoValidator()
        {
            RuleForEach(dto => dto.OrderIds)
                .NotEmpty()
                .NotNull();

            RuleFor(dto => dto.TransactionId)
                .NotEmpty()
                .NotNull();

            RuleFor(dto => dto.BankAccountId)
                .NotEmpty()
                .NotNull();

            RuleFor(dto => dto.CompletedTransactionDate)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .NotEmpty()
                .Must(stringDate => BeValidDateOnly(stringDate))
                .Must(stringDate => BeWithinValidRange(stringDate))
                .WithMessage(ValidationMessages.CompletedTransactionDate);

        }

        private bool BeValidDateOnly (string stringDate)
        {
            return DateTime.TryParseExact(stringDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
        }

        private bool BeWithinValidRange(string stringDate)
        {
            if(!DateTime.TryParseExact(stringDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                return false;
            var oneYearAgo = DateTime.UtcNow.AddYears(-1).Date;
            var oneWeekFromNow = DateTime.UtcNow.AddDays(7).Date;

            return parsedDate >= oneYearAgo && parsedDate <= oneWeekFromNow;
        }
    }
}
