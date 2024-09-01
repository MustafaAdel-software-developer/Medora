namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record OrderingOrderForUpdateDto : BaseDto
    {
        public OrderStatus Status { get; set; }
        public string? CancelationResone { get; set; }
        public string? PinCode { get; set; }
    }
}
