namespace MedExchange.Common.Entities
{
    public class OrderRefundDetails  :BaseEntity
    {
        public Guid OrderId { get; set; }
        public Orders Order { get; set; }
        public string Reference { get; set; }
        public string ReferenceType { get; set; }
    }
}
