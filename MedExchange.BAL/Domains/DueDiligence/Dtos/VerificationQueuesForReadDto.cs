namespace MedExchange.BAL.Domains.DueDiligence.Dtos;
public record VerificationQueuesForReadDto
{
    public List<DueDiligenceInfoForAllReadDto> VerificationQueues { get; set; }
    public int Count { get; set; }
}
