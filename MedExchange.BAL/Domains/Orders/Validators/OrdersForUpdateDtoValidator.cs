namespace MedExchange.BAL.Domains.Orders.Validators
{
    public class OrdersForUpdateDtoValidator : BaseDtoValidator<OrdersForUpdateDto>
    {
        public OrdersForUpdateDtoValidator()
        {
            RuleFor(dto => dto.ResultFiles).ForEach(resultFile =>
            {
                resultFile.SetValidator(new FileUploadDtoValidator());
            }).When(o => o.Status == OrderStatus.Resulted);

            RuleFor(c => c.ScheduledDate)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ScheduledDate))
                    .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ScheduledDate))
                    .Must(date=> date.Value.Kind == DateTimeKind.Utc)
                    .Must((c, scheduledDate) => scheduledDate > DateTime.UtcNow)
                    .When(c => c.Status == OrderStatus.Scheduled && c.ResultFiles.IsNullOrEmpty())
                    .WithMessage(ValidationMessages.FutureScheduledDate);
            

            RuleFor(c => c.SelectedLocationsByRender)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.SelectedLocationsByRender))
                    .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.SelectedLocationsByRender))
                    .When(c => c.Status == OrderStatus.Scheduled && c.ResultFiles is null);

            RuleFor(c => c.Status)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.OrderStatus))
                    .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.OrderStatus));

            RuleFor(c => c.CancelationResone)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.CancelationResone))
                    .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.CancelationResone))
                    .When(o => o.Status == OrderStatus.CancelledHoldByRenderProvider || o.Status == OrderStatus.Cancelled);
        }
    }
}