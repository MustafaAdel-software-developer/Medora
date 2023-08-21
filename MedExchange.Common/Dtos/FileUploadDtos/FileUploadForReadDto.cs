namespace MedExchange.Common.Dtos.FileUploadDtos
{
    public record FileUploadForReadDto
    {
        public Guid Id { get; set; }
        public string FilePath { get; set; }
        public string Name { get; set; }
        public FileType FileType { get; set; }
        public string ImagePropertyName { get; set; }
    }
}