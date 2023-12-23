namespace MedExchange.BAL.Domains.Entities.Dtos
{
    public record EntityProvidersToOrderReadDto
    {
        public List <EntityUsersProvidersForReadDto> Providers {  get; set; }
        public bool UnCertifiedExists { get; set; }
    }
}
