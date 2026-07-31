namespace Common.Validators
{
    public class BaseDtoValidator<T> : AbstractValidator<T>
    where T : BaseDto
    {
        public BaseDtoValidator()
        {
        }
        public bool BeAValidTimeZone(string timeZoneId)
        {
            try
            {
                TZConvert.GetTimeZoneInfo(timeZoneId);
                return true;
            }
            catch (TimeZoneNotFoundException)
            {
                return false;
            }
            catch (InvalidTimeZoneException)
            {
                return false;
            }
        }

    }
}