namespace MedExchange.BAL.Domains.Team.Dtos
{
    public record TeamsForUpdateDto:BaseDto
    {
        public string Name { get; set; }
        public List<Guid>? TeamEntityUsersIds { get; set; }

    }
}
