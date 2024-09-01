namespace MedExchange.BAL.Domains.Orders.Validators
{
    public class OrdersForCreateDtoValidator : BaseDtoValidator<OrdersForCreateDto>
    {
        public OrdersForCreateDtoValidator()
        {
            RuleFor(c => c.OrderedEntityId)
                   .Cascade(CascadeMode.Stop)
                   .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EntityId))
                   .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.EntityId));
            RuleFor(c => c.Charge)
                   .Cascade(CascadeMode.Stop)
                   .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.ChargeAmount))
                   .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.ChargeAmount));
            RuleFor(c => c.AssignedProviderId)
                   .Cascade(CascadeMode.Stop)
                   .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.AssignedProviderId))
                   .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.AssignedProviderId));
            RuleFor(c => c.OrderType)
                   .Cascade(CascadeMode.Stop)
                   .NotEmpty().NotNull();
            RuleFor(c => c.OrderProviderTimeZone)
                   .Cascade(CascadeMode.Stop)
                   .NotNull().NotEmpty().Must(BeAValidTimeZone).WithMessage(ValidationMessages.MustbeValidTimeZone);

            When(o => o.OrderType == OrderType.External, () =>
            {
                RuleFor(c => c.ExistingOrderDate)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .NotNull();
            });

            When(o => o.OrderType == OrderType.Internal, () =>
            {
                RuleFor(c => c.ExistingOrderDate)
                                   .Cascade(CascadeMode.Stop)
                                   .Null().Empty();
                RuleFor(c => c.ExistingOrderReferenceIdentifier)
                                   .Cascade(CascadeMode.Stop)
                                   .Null().Empty();
            });

            RuleFor(c => c.OrderSummary)
                   .Cascade(CascadeMode.Stop)
                   .SetValidator(new FileUploadDtoValidator());

            RuleFor(c => c.PatientName)
                   .Cascade(CascadeMode.Stop)
                   .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.PatientName))
                   .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.PatientName));

            RuleFor(c => c.PatientEmail)
                   .Cascade(CascadeMode.Stop)
                   .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.PatientEmail))
                   .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.PatientEmail));

            RuleFor(c => c.ConfidentialInternalNote)
                   .MaximumLength(400)
                   .When(o => !o.ConfidentialInternalNote.IsNullOrEmpty())
                   .Matches(@"^[\x00-\x7F]*$")
                   .WithMessage(ValidationMessages.MustBeASCII);

            RuleFor(c => c.OrderNote)
                   .MaximumLength(400)
                   .When(o => !o.OrderNote.IsNullOrEmpty())
                   .Matches(@"^[\x00-\x7F]*$")
                   .WithMessage(ValidationMessages.MustBeASCII);


            RuleFor(c => c.PatientPhoneNumber)
                   .Cascade(CascadeMode.Stop)
                   .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.PatientPhoneNumber))
                   .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.PatientPhoneNumber))
                   .Matches(@"^\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$")
                   .WithMessage(ValidationMessages.PleaseEnterAValidPhoneNumber);
            
            RuleFor(dto => dto.BillableItems).ForEach(billableItem =>
            {
                billableItem.SetValidator(new BillableItemValidator());
            });
            
            RuleFor(c => c.RenderedLocations)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .NotNull();
            
            RuleForEach(c => c.RenderedLocations)
                .ChildRules(renderedLocation =>
                {
                    renderedLocation.RuleFor(rl => rl.LocationId)
                        .Cascade(CascadeMode.Stop)
                        .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.LocationId))
                        .NotNull().WithMessage(ValidationMessages.Required(ValidationMessages.LocationId));
                });
        }
    }
}