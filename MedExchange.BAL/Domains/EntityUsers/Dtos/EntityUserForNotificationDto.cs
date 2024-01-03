namespace MedExchange.BAL.Domains.EntityUser.Dtos
{
    public record EntityUserForNotificationDto : BaseDto
    {
        public Guid EntityId { get; set; }
        public Guid Id { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string ApplicationUserId { get; set; }
    }
}