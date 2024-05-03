namespace MedExchange.BAL.Domains.Team.Dtos
{
    public record TeamsForCreateDto:BaseDto
    {
        public string Name { get; set; }
        public List<Guid>? TeamEntityUsersIds { get; set; }
    }
}
