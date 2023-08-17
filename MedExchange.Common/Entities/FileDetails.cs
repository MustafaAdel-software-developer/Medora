namespace MedExchange.Common.Entities
{
    public class FileDetails : BaseEntity
    {
        public string FilePath { get; set; }
        public FileType FileType { get; set; }
        public FilePropertyName FilePropertyName { get; set; }
    }
}