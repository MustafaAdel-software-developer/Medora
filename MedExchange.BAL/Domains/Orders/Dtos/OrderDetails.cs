namespace MedExchange.BAL.Domains.Orders.Dtos;
public record OrderDetails
{
    public OrderDetails()
    {
        OrderLocations = new List<OrderRenderedLocationsReadDto>();
        OrderBillableItems = new List<OrderBillableItemsForReadDto>();
    }

    public OrderStatus OrderStatus { get; set; }
    public bool HasMessagingNotes { get; set; } = false;
    public bool IsExpired { get; set; } = false;
    public bool hasAttachmentFiles { get; set; } = false;
    public List<OrderRenderedLocationsReadDto> OrderLocations { get; set; }
    public List<OrderBillableItemsForReadDto> OrderBillableItems { get; set; }
    public ExistingOnFileOrderData? ExistingOnFileData { get; set; }
    public string? ConfidentialInternalNote { get; set; }
    public string? OrderNote { get; set; }
    public long OrderTrackingNumber { get; set; }
    public string ServiceName { get; set; }
    public ServiceType ServiceType { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public string? MedicalRecordNumber { get; set; }
    public TechnicalSupportReadDto TechnicalSupport { get; set; } = new TechnicalSupportReadDto();
    public bool IsCheckInPassFileAvailable { get; set; } = false;
    public bool HasNonRefundableItems { get; set; } = false;
    public bool hasServiceDocs { get; set; } = false;
    public OrderType OrderType { get; set; }
    public string OrderingProvider { get; set; }
    public string OrderedBy { get; set; }
    public DateTime? OrderedDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ArchievedAt { get; set; }
    public string? PaymentLink { get; set; }
    public Guid ServiceId { get; set; }
    public ProviderApprovalStatus? ProviderApprovalStatus { get; set; }
}
