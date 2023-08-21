namespace MedExchange.Common.Dtos.FileUploadDtos
{
    public record UploadFileResultDataForReadDto
    {
       public List<FileForReadDto> Files { get; set; }

      public  string MedicalRecordNumber { get; set; }

       public string AccountEncounterIdentifierRecord { get; set; }
    }
}
