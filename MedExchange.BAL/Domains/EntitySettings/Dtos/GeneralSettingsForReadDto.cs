namespace MedExchange.BAL.Domains.EntitySettings.Dtos
{
    public record GeneralSettingsForReadDto : BaseDto
    {
        public bool IsIncludeOrderBarcodeOnCheckInPass { get; set; }
        public string DefaultTimeZone { get; set; }
    }
}
