namespace MedExchange.BAL.Domains.Team.Dtos
{
    public record TeamDetailsForReadDto
    {
        public TeamsForReadDto Team { get; set; }
        public List<EntityUsersForReadDto>? EntityUsers { get; set; }

    }
}
