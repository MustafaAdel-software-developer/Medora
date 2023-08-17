namespace MedExchange.Common.Entities
{
    public class Links : BaseEntity
    {
        public LinkType LinkType { get; set; }
        public string TokenOrLink { get; set; }
    }
}