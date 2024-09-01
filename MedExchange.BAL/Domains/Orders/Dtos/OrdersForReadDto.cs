namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record OrdersForReadDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the id of the order.
        /// </summary>
        public Guid Id { get; set; }
        /// <summary>
        /// Gets or sets the service name of the order.
        /// </summary>
        public long OrderTrackingNumber { get; set; }
        public string ServiceName { get; set; }
        /// <summary>
        /// Gets or sets the type of the order.
        /// </summary>
        public OrderType OrderType { get; set; }

        /// <summary>
        /// Gets or sets the type of the service.
        /// </summary>
        public ServiceType ServiceType { get; set; }
        [JsonIgnore]
        public Services Service { get; set; }
        [JsonIgnore]
        public Entity Entity { get; set; }
        [JsonIgnore]
        public Guid OrderedEntityId { get; set; }
        /// <summary>
        /// Gets or sets the Status of the order.
        /// </summary>
        public OrderStatus Status { get; set; }
        /// <summary>
        /// Gets or sets the Charge of the order.
        /// </summary>
        public decimal Charge { get; set; }
        /// <summary>
        /// Gets or sets the user id who made the order.
        /// </summary>
        public string OrderedBy { get; set; }
        public string OfferedBy { get; set; }
        public string OrderingProviderImage { get; set; }

        /// <summary>
        /// Gets or sets the user id who cancelled the order.
        /// </summary>
        public string? CancelledBy { get; set; }
        public string? CancelledByUserName { get; set; }
        public string? CancelledByProviderImage { get; set; }

        /// <summary>
        /// Gets or sets the list of result file ids of the order.
        /// </summary>
        public bool HasResultFiles { get; set; } = false;
        public bool HasAttachmentFiles { get; set; } = false;
        public bool HasDocuments { get; set; } 
        /// <summary>
        /// Gets or sets the user id who archieved the order.
        /// </summary>
        public string? ArchievedBy { get; set; }
        public string? ArchievedByUserName { get; set; }
        public string? ArchievedByProviderImage { get; set; }

        /// <summary>
        /// Gets or sets the time when the order is archived.
        /// </summary>
        public DateTime? ArchievedAt { get; set; }
        /// <summary>
        /// Gets or sets the time when the order is ordered.
        /// </summary>
        public DateTime OrderedDate { get; set; }
        /// <summary>
        /// Gets or sets the time when the order is scheduled.
        /// </summary>
        public DateTime? ScheduledDate { get; set; }
        
        /// <summary>
        /// Gets or sets the boolean result of the order that has Notes.
        /// </summary>
        public bool HasNotes { get; set; } = false;
        public int Count { get; set; }
        public string? PaymentLink { get; set; }
        public bool IsExpired { get; set; } = false;
        public string AssignedProviderId { get; set; }
        public string AssignedProviderName { get; set; }
        public string Reference { get; set; }
        public string PatientName { get; set; }
        public string PatientPhoneNumber { get; set; }
        public string PatientEmail { get; set; }
        public bool HasConfidentialInternalNote { get; set; }
        public Guid ServiceId { get; set; }
        public bool IsCheckInPassFileAvailable { get; set; } = false;
        public bool HasNonRefundableItems { get; set; } = false;
    }
}