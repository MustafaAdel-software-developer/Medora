
namespace MedExchange.BAL.Domains.EntitySettings.Dtos
{
    public record GeneralSettingsForCreateOrUpdateDto : EntitySettingsForCreateOrUpdateDto
    {
        public bool IsIncludeOrderBarcodeOnCheckInPass { get; set; }
        public string DefaultTimeZone { get; set; }
    }
}
