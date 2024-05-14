namespace MedExchange.BAL.Domains.Service.Validators;
public class BillableItemValidator : AbstractValidator<Service.Dtos.BillableItem>
{
    public BillableItemValidator()
    {
        RuleFor(bl => bl.Id)
            .NotEmpty()
            .NotNull();
        RuleFor(bl => bl.Units)
            .NotEmpty()
            .NotNull();
    }
}
