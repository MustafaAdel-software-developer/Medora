namespace MedExchange.ADP.Models.OutputDtos
{
    public record ApiResponse<T>
    {
        public T Data { get; set; }
    }
}