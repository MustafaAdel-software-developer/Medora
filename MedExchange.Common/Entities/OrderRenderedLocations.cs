namespace MedExchange.Common.Entities
{
    public class OrderRenderedLocations :BaseEntity
    {
        public Guid OrderId { get; set; }
        public Orders Order { get; set; }
        public Guid LocationId { get; set; }
        public Locations Location { get; set; }
        public bool IsSelectedByRenderProvider { get; set; }
        public bool IsPreferredByPatient { get; set; }
    }
}
