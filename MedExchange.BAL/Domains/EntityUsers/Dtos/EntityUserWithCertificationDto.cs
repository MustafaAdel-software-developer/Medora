namespace MedExchange.BAL.Domains.EntityUser.Dtos
{
    public record EntityUserWithCertificationDto
    {
        public List<EntityUserEnterForReadDto> Entities { get; set; }
        public bool UnCertifiedExists { get; set; }
    }
}
