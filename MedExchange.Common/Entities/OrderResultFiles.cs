namespace MedExchange.Common.Entities
{
    public class OrderFiles : BaseEntity
    {
        public string FileId { get; set; }
        public Guid OrderId { get; set; }
        public OrderFilesTypes Type { get; set; }
        public Orders Order { get; set; }
    }
}