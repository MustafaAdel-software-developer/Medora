namespace Medora.BAL.Domains.Identification.Dtos
{
    public record CaptureViaMobileDto :BaseDto
    {
        public FilePropertyName IdentityTypes { get; set; }
    }
}
