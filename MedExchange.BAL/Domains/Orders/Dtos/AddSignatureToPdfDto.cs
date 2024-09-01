namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record AddSignatureToPdfDto
    {
        public string OrderPdf { get; set; }
        public string SignatureText { get; set; }
        public string AuthId { get; set; }
        public string PrintedName { get; set; }
        public string Npi { get; set; }
        public string OrderedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? ExistingOrderReferenceIdentifier { get; set; }
    }
}