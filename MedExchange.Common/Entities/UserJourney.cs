namespace MedExchange.Common.Entities
{
    public class UserJourney : BaseEntity
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public Guid? EntityId { get; set; }
        public SetupStatus ActionStatus { get; set; }
    }
}
