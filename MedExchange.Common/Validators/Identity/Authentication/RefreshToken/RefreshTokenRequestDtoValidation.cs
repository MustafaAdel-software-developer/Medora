namespace MedExchange.Common.Validators.Identity.Authentication.RefreshToken
{
    public class RefreshTokenDtoValidation : BaseDtoValidator<RefreshTokenDto>
    {
        public RefreshTokenDtoValidation()
        {
            //RuleFor(dto => dto.JwtToken)
            //        .Cascade(CascadeMode.Stop)
            //        .NotEmpty().WithMessage(ResponseMessages.JwtTokenIsRequired);

            //RuleFor(dto => dto.RefreshToken)
            //        .Cascade(CascadeMode.Stop)
            //        .NotEmpty().WithMessage(ResponseMessages.RefreshTokenIsRequired);
        }
    }
}