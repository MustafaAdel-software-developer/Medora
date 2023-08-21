namespace Common.Dtos
{
    public record BaseDto
    {
        [JsonIgnore]
        public Guid? BaseId { get; set; }
    }
}