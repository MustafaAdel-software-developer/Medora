namespace Medora.BAL.Domains.EntityUserPreferences.Dtos
{
    public record UpdateDefaultPracticeDto: BaseDto
    {
        public bool IsDefaultPractice { get; set; } 
    }
}
