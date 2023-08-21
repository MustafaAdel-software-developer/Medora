namespace MedExchange.Common.Dtos.UsersDtos
{
    public record UserRolesForReadDto
    {
        public Guid EntityId { get; set; }
        public string UserId { get; set; }
        public string Role { get; set; }
        [JsonIgnore]
        public string RoleId { get; set; }
        public bool IsEnabled { get; set; }
    }
}