namespace MedExchange.Common.Dtos.FileUploadDtos
{
    public record FileForReadDto : BaseDto
    {
        public Guid OrderResultId { get; set; }
        public string FileName { get; set; }
    }
}