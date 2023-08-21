namespace MedExchange.Common.Dtos.FileUploadDtos
{
    public class FileBase64ReadDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string FileContent { get; set; }
        public string FileExtension { get; set; }
        public string ContentType { get; set; }
    }
}
