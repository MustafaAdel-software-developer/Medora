namespace MedExchange.Common.Entities
{
    public class Teams:BaseEntity
    {
        public Teams() 
        {
            TeamsEntityUsers = new HashSet<TeamsEntityUsers>();
        }
        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }
        public ICollection<TeamsEntityUsers> TeamsEntityUsers { get; set; }
        public bool ProviderExists { get; set; }
    }
}
