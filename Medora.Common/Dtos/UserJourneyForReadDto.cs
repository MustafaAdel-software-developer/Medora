public record UserJourneyForReadDto : BaseDto
{
    public string UserId { get; set; }
    public Guid? EntityId { get; set; }
    public SetupStatus ActionStatus { get; set; }
    public EntityType EntityType { get; set; }

}