namespace MedExchange.BAL.Domains.DueDiligence.Dtos
{
    public record DueDiligenceForUpdateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the updated status of the due diligence.
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// Gets or sets the Denial Reason of the due diligence.
        /// </summary>
        public string? DenialReason { get; set; }
        /// <summary>
        /// Gets or sets the date and time when the due diligence was approved.
        /// </summary>
        [JsonIgnore]
        public DateTime? ApprovedAt { get; set; }
        /// <summary>
        /// Gets or sets the identifier of the user who approved the due diligence.
        /// </summary>
        [JsonIgnore]
        public string ApprovedBy { get; set; }
        /// <summary>
        /// Gets or sets the date and time when the due diligence was denied.
        /// </summary>
        [JsonIgnore]
        public DateTime? DeniedAt { get; set; }
        /// <summary>
        /// Gets or sets the identifier of the user who denied the due diligence.
        /// </summary>
        [JsonIgnore]
        public string DeniedBy { get; set; }
        [JsonIgnore]
        public bool IsReDueDiligence { get; set; }
    }
}