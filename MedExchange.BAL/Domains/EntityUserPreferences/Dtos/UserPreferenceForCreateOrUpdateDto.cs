namespace MedExchange.BAL.Domains.EntityUserPreferences.Dtos
{
    public record UserPreferenceForCreateOrUpdateDto : BaseDto
    {
        public string Key { get; set; }
        public string? Value { get; set; }
        public Guid EntityUserId { get; set; }
    }
}
