namespace MedExchange.BAL.Domains.Orders.Dtos
{
    public record CheckPinCodeDto
    {
        public string PinCode { get; init; }
        public Guid? OrderId { get; init; }
    }
}