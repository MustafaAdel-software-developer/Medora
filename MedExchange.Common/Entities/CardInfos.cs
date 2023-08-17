namespace MedExchange.Common.Entities
{
    public class CardInfos : BaseEntity
    {
        public string StripeCustomerId { get; set; }
        public string CardHolderName { get; set; }
        public bool IsDefault { get; set; }
        public Guid EntityId { get; set; }
        public Entity Entity { get; set; }
    }
}