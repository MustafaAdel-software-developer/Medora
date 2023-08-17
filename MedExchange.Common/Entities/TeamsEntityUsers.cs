namespace MedExchange.Common.Entities
{
    public class TeamsEntityUsers:BaseEntity
    {
        public Guid TeamId { get; set; }
        public Teams Teams { get; set; }
        public Guid EntityUserId { get; set; }
        public EntityUsers EntityUsers { get; set; }
    }
}
