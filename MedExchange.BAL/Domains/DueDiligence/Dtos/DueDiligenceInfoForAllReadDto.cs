namespace MedExchange.BAL.Domains.DueDiligence.Dtos
{
    public record DueDiligenceInfoForAllReadDto
    {
        public Guid Id { get; set; }
        public Status Status { get; set; }
        public string UserName { get; set; }
        public string ApprovedBy { get; set; }
        public string DeniedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public EntityForReadDto? Entity { get; set; }
        public IdentificationForReadDto Identifications { get; set; }
        [JsonIgnore]
        public EntityType EntityType { get; set; }
        [JsonIgnore]
        public bool IsReDueDiligence { get; set; }
        [JsonIgnore]
        public Identifications Identification { get; set; }
    }
}