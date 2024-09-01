namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record ReceiptOrderDetailsDto
    {
        public string OrderingProviderName { get; set; }
        public string RenderingProviderName { get; set; }
        public string OrderingProviderNpi { get; set; }
        public DateTime? DateOfService { get; set; }
        public DateTime OrderedDate { get; set; }
        public DateTime PaidAt { get; set; }
        public List<string> PlaceOfService { get; set; }
    }
}