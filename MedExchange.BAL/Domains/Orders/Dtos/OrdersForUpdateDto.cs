namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record OrdersForUpdateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the Status of the order.
        /// </summary>
        public OrderStatus Status { get; set; }
        /// <summary>
        /// Gets or sets the list of result file ids of the order.
        /// </summary>
        public List<FileUploadDto> ResultFiles { get; set; }
        public List<Guid>? SelectedLocationsByRender { get; set; }
        /// <summary>
        /// Gets or sets the time when the order is scheduled.
        /// </summary>
        public DateTime? ScheduledDate { get; set; }
        [JsonIgnore]
        public DateTime? ResultedAt { get; set; }
        public string? CancelationResone { get; set; }

        public string? MedicalRecordNumber { get; set; }

        public string? AccountEncounterIdentifierRecord { get; set; }

        public string RenderProviderTimeZone { get; set; }

        public bool? ForceRefund { get; set; }
    }
}