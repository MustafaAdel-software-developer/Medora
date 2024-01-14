namespace MedExchange.BAL.Domains.Identification.Dtos
{
    public record IdentificationFlowForReadDto
    {
        public EntityForReadDto Entity { get; set; }
        public EntityUserForReadDto EntityUser { get; set; }
        public IdentificationForReadDto Identification { get; set; }
    }
}