namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public class OrderRenderedLocationsReadDto
    {
        public Guid LocationId { get; set; }    
        public string Name { get; set; }    
        public AddressesForReadDto Address { get; set; }
        public bool IsSelectedByRenderProvider { get; set; }
        public bool IsPreferredByPatient { get; set; }

    }
}
