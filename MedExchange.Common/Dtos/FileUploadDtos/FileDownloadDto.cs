namespace MedExchange.Common.Dtos.FileUploadDtos
{
    public record FileDownloadDto
    {
        public Stream FileStream { get; set; }
        public string ContentType { get; set; }
        public string? FileDownloadName { get; set; }
    }
}