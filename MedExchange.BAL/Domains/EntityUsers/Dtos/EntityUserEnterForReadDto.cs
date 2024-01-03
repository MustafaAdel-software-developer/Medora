namespace MedExchange.BAL.Domains.EntityUser.Dtos
{
    public record EntityUserEnterForReadDto : BaseDto
    {
        public Guid EntityId { get; set; }
        public string EntityName { get; set; }
        [JsonIgnore]
        public Guid? EntityImage { get; set; }
        public string EntityImageUrl { get; set; }
        public EntityType EntityType { get; set; }
        public bool IsRenderingEnabled { get; set; }
        public bool IsDefaultPractice { get; set; }
        public DashboardView LastDashboardView { get; set; }
        public Guid IdentificationId { get; set; }
        public Roles? EntityUserRole { get; set; }
    }
}