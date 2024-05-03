namespace MedExchange.BAL.Domains.Team.Dtos
{
    public record TeamsForReadDto:BaseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int EntityUsersCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsEnabled { get; set; }
    }
}
