namespace MedExchange.BAL.Domains.EntitySettings.Dtos
{
    public record GlobalPracticeLimitForCreateOrUpdateDto : EntitySettingsForCreateOrUpdateDto
    {
        public bool HasMinimumAge { get; set; }
        public int? MinimumAge { get; set; }
        public string? MinimumAgeAlertMessage { get; set; }
        public bool HasMaximumAge { get; set; }
        public int? MaximumAge { get; set; }
        public string MaximumAgeAlertMessage { get; set; }
        public bool IsDisallowedUnspecifiedGender { get; set; }
        public bool ProhibitOrderingProviderSelfOrders { get; set; }
    }
}