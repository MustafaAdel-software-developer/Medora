namespace MedExchange.BAL.Domains.BillableItem.Validators
{
    public class BillableItemsForCreateDtoValidator : BaseDtoValidator<BillableItemsForCreateDto>
    {
        public BillableItemsForCreateDtoValidator()
        {
            RuleFor(c => c.ShortDescription).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ShortDescription))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ShortDescription));

            RuleFor(c => c.Description).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Description))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Description));

            RuleFor(c => c.Hcpcs).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.Hcpcs))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.Hcpcs));

            RuleFor(c => c.AttributeType).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.AttributeType))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.AttributeType));

            RuleFor(c => c.AttributeTypeValue).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.AttributeTypeValue)).When(bi => bi.AttributeType != AttributeType.None)
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.AttributeTypeValue)).When(bi => bi.AttributeType != AttributeType.None);

            RuleFor(c => c.DefaultUnits)
            .GreaterThan(0).WithMessage(ValidationMessages.MatchesPattern(ValidationMessages.DefaultUnits))
            .Must(BeANumber).WithMessage(ValidationMessages.MatchesPattern(ValidationMessages.DefaultUnits));

            RuleFor(c => c.ChargeAmount).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ChargeAmount))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ChargeAmount))
            .Must(HaveTwoDecimalPlaces).WithMessage(ValidationMessages.ChargeAmountDecimalPlaces);

            RuleFor(c => c.CptCodeId).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.CptCodeId))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.CptCodeId));

            RuleFor(c => c.EntityId).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EntityId))
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.EntityId));
        }
        private bool HaveTwoDecimalPlaces(decimal chargeAmount)
        {
            return decimal.Round(chargeAmount, 2) == chargeAmount;
        }
        private bool BeANumber(int defaultUnits)
        {
            return int.TryParse(defaultUnits.ToString(), out _);
        }
    }
}
