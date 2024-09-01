namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record OrdersForCreateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the Charge of the order.
        /// </summary>
        public decimal Charge { get; set; }

        /// <summary>
        /// Gets or sets the PatientInfoId of the order.
        /// </summary>
        public FileUploadDto OrderSummary { get; set; }
        public OrderType OrderType { get; set; }
        public DateTime? ExistingOrderDate { get; set; }
        public string OrderProviderTimeZone { get; set; }
        public string? ExistingOrderReferenceIdentifier { get; set; }
        public string? ConfidentialInternalNote { get; set; }
        public string? OrderNote { get; set; }
        public Guid OrderedEntityId { get; set; }
        public string PatientName { get; set; }
        public string PatientEmail { get; set; }
        public DateTime PatientDOB { get; set; }
        public string PatientPhoneNumber { get; set; }
        public string AssignedProviderId { get; set; }
        public List<Service.Dtos.BillableItem> BillableItems { get; set; }
        public List<OrderRenderedLocationsCreateDto> RenderedLocations { get; set; }
        public List<Guid>? OrderDocumentsIds { get; set; }
        public List<FileUploadDto> AttachmentFiles { get; set; }
        public string? PinCode { get; set; }
    }
}