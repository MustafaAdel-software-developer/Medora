namespace MedExchange.BAL.Domains.Orders.Validators
{
    public class OrderingOrderForUpdateDtoValidator : BaseDtoValidator<OrderingOrderForUpdateDto>
    {
        public OrderingOrderForUpdateDtoValidator()
        {
            RuleFor(c => c.Status)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.OrderStatus))
                .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.OrderStatus));

            RuleFor(c => c.CancelationResone)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.CancelationResone))
                    .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.CancelationResone))
                    .When(o => o.Status == OrderStatus.CancelledHoldByOrderProvider || o.Status == OrderStatus.Recalled);
        }
    }
}
