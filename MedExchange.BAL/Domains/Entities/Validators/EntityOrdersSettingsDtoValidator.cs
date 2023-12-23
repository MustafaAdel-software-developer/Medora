namespace MedExchange.BAL.Domains.Entities.Validators
{
    public class EntityOrdersSettingsDtoValidator : BaseDtoValidator<EntityOrdersSettingsDto>
    {
        public EntityOrdersSettingsDtoValidator()
        {
            RuleFor(dto => dto.MaxOrdersQuantity)
                .GreaterThanOrEqualTo(0);
        }
    }
}
