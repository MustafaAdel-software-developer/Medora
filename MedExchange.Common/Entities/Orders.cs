namespace MedExchange.Common.Entities
{
    public class Orders : BaseEntity
    {
        public Orders()
        {
            Notes = new HashSet<Notes>();
            OrderFiles = new HashSet<OrderFiles>();
            OrderBillableItems = new HashSet<OrderBillableItems>();
            OrderRenderedLocations = new HashSet<OrderRenderedLocations>();
            OrderDocuments = new HashSet<OrderDocuments>();
        }

        public OrderStatus Status { get; set; }
        public long OrderTrackingNumber { get; set; }
        public int OrderTrackingNumberCounter { get; set; }
        public decimal Charge { get; set; }
        public decimal ServiceCharge { get; set; }
        public ServiceType ServiceType { get; set; }
        public OrderType OrderType { get; set; }
        public DateTime? ExistingOrderDate { get; set; }
        public string? ExistingOrderReferenceIdentifier { get; set; }
        public decimal OrderFee { get; set; }
        public decimal SupplyFee { get; set; }
        public decimal OrderChargeCapacity { get; set; }
        public string OrderedBy { get; set; }
        public string? CancelledBy { get; set; }
        public string? ArchievedBy { get; set; }
        public DateTime? ArchievedAt { get; set; }
        public DateTime OrderedDate { get; set; }
        public DateTime? ResultedAt { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public string OrderSummaryId { get; set; }
        public string OrderProviderTimeZone { get; set; }
        public string RenderProviderTimeZone { get; set; }
        public Guid ServiceId { get; set; }
        public Services Service { get; set; }
        public Guid OrderedEntityId { get; set; }
        public string AssignedProviderId { get; set; }
        public string PatientName { get; set; }
        public string PatientDOB { get; set; }
        public string PatientEmail { get; set; }
        public string PatientPhoneNumber { get; set; }
        public string? ConfidentialInternalNote { get; set; }
        public string? OrderNote { get; set; }
        public string? AccountEncounterIdentifier { get; set; }
        public Entity Entity { get; set; }
        public BellNotifications BellNotifications { get; set; }
        public ICollection<OrderFiles> OrderFiles { get; set; }
        public ICollection<Notes> Notes { get; set; }
        public PaymentProcessing PaymentProcessing { get; set; }
        public OrderRefundDetails OrderRefundDetails { get; set; }
        public ICollection<OrderBillableItems> OrderBillableItems { get; set; }
        public ICollection<OrderDocuments> OrderDocuments { get; set; }
        public ICollection<OrderRenderedLocations> OrderRenderedLocations { get; set; }
        public Signature Signature { get; set; }
        public Patients Patient { get; set; }
        public string? CancelationResone { get; set; }
        public bool HasNonRefundableItems { get; set; } = false;
        public ProviderApprovalStatus? ProviderApprovalStatus { get; set; }
        public DateTime? SignedAt { get; set; }
    }
}