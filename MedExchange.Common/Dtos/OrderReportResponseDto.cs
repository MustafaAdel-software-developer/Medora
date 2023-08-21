namespace MedExchange.Common.Dtos
{
    public record OrderReportResponseDto
    {
        public OrderSummaryDto Summary { get; set; }
        public List<OrderReportDto> Orders { get; set; }
    }
}