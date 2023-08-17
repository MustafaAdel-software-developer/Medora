namespace MedExchange.Common.Entities
{
    public class PhoneNumbersConfirmation : BaseEntity
    {
        public string PhoneNumber { get; set; }
        public string PhoneNumberConfirmationCode { get; set; }
        public DateTime ResendConfirmationCodeDate { get; set; }
        public string? UserId { get; set; }
        public bool IsVerified { get; set; }
    }
}
