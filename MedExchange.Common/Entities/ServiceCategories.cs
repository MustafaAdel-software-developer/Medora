namespace MedExchange.Common.Entities
{
    public class ServiceCategories : BaseEntity
    {
        public Guid ServiceId { get; set; }
        public Services Services { get; set; }
        public Guid CategoryId { get; set; }
        public Categories Categories { get; set; }
    }
}
