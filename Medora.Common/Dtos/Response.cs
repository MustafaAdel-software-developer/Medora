namespace Medora.Common.Dtos
{
    public record Response
    {
        public string? Status { get; set; }
        public string? Message { get; set; }
    }
}