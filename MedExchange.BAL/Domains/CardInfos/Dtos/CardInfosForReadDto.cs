namespace MedExchange.BAL.Domains.CardInfos.Dtos
{
    public record CardInfosForReadDto : BaseDto
    {
        public Guid Id { get; set; }
        [JsonIgnore]
        public string StripeCustomerId { get; set; }
        public string Brand { get; set; }
        public string CardNumber { get; set; }
        public string CardHolderName { get; set; }
        public int ExpiryMonth { get; set; }
        public int ExpiryYear { get; set; }
        public bool IsDefault { get; set; }
    }
}