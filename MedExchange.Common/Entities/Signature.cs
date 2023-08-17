namespace MedExchange.Common.Entities
{
    public class Signature : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Orders Order { get; set; }
        public string AuthSignature { get; set; }
    }
}