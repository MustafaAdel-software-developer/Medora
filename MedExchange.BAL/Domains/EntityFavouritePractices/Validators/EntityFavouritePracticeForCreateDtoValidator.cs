namespace MedExchange.BAL.Domains.EntityFavouritePractice.Validators;

public class EntityFavouritePracticeForCreateDtoValidator : BaseDtoValidator<EntityFavouritePracticeForCreateDto>
{
    public EntityFavouritePracticeForCreateDtoValidator()
    {
        RuleFor(ef => ef.EntityId)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.EntityId))
            .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.EntityId));

        RuleFor(ef => ef.FavouritePracticeId)
           .Cascade(CascadeMode.Stop)
           .NotNull().WithMessage(ValidationMessages.NotNull(ValidationMessages.FavouritePracticeId))
           .NotEmpty().WithMessage(ValidationMessages.Required(ValidationMessages.FavouritePracticeId))
           .NotEqual(ef => ef.EntityId).WithMessage(ValidationMessages.FavouritePracticeMatch);
    }
}