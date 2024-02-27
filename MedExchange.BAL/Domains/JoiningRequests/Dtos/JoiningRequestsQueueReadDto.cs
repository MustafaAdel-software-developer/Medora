namespace MedExchange.BAL.Domains.JoiningRequest.Dtos
{
    public record JoiningRequestsQueueReadDto
    {
        public Guid Id { get; set; }
        public string ApplicationUserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public DateTime RequestDate { get; set; }
    }
}