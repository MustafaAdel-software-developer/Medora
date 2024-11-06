namespace MedExchange.BAL.Domains.OrderResultFiles.Dtos
{
    public record RemittanceAdvicePdfDocumentDto
    {
        public Guid Id { get; set; }
        public RemittanceReference RemittanceReference { get; set; }
        public RemittanceTo RemittanceTo { get; set; }
        public RemittanceToIdentifiers RemittanceToIdentifiers { get; set; }
        public PaymentReference PaymentReference { get; set; }
        public RemittanceDetails RemittanceDetails { get; set; }
        public List<BillableItemDetail> BillableItemDetails { get; set; }
    }

    public record RemittanceReference
    {
        public string RemittanceAdviceNumber { get; set; }
        public DateTime RemittanceAdviceGeneratedOn { get; set; }

    }

    public record RemittanceTo
    {
        public string Name { get; set; }
        public string Attn { get; set; } = "ATTN: PAYMENT POSTERS";
        public string Address { get; set; }
    }

    public record RemittanceToIdentifiers
    {
        public string EIN { get; set; }
        public string NPI { get; set; }
    }

    public record PaymentReference
    {
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } = "ACH";
        public string PaymentReferenceNumber { get; set; }
    }

    public record RemittanceDetails
    {
        public string MRN { get; set; }
        public string AccountNumber { get; set; }
        public string PatientName { get; set; }
        public long InternalControlNumber { get; set; }
        public decimal TotalCharged { get; set; }
        public decimal TotalAllowed { get; set; }
        public decimal TotalAdjustment { get; set; } = 0.00m;
        public decimal TotalPatientResponsibility { get; set; } = 0.00m;
        public decimal TotalTransferred { get; set; } = 0.00m;
        public decimal TotalPayment { get; set; }
    }

    public record BillableItemDetail
    {
        public string PROC { get; set; }
        public string MOD1 { get; set; } = "";
        public string MOD2 { get; set; } = "";
        public string MOD3 { get; set; } = "";
        public string MOD4 { get; set; } = "";
        public int NOS { get; set; } = 1;
        public decimal Billed { get; set; }
        public decimal Allowed { get; set; }
        public decimal? PatientResponsibility { get; set; } = 0.00m;
        public string CodeAdjusted { get; set; } = "COPAY COINS DED";
        public decimal? Adjusted { get; set; } = 0.00m;
        public string CodeTransferred { get; set; } = "NA";
        public decimal? Transfered { get; set; } = 0.00m;
        public string CodePaid { get; set; } = "NA";
        public decimal Paid { get; set; } = 0.00m;

    }
}
