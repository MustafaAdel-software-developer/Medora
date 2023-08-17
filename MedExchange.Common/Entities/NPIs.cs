namespace MedExchange.Common.Entities
{
    public class NPIs : BaseEntity
    {
        public string NpiNumber { get; set; }
        public Guid IdentifierId { get; set; }
        public Identifications Identifier { get; set; }
    }
}