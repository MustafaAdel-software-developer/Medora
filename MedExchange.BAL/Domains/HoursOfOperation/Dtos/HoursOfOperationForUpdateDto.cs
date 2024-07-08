namespace MedExchange.BAL.Domains.HoursOfOperation.Dtos
{
    public record HoursOfOperationForUpdateDto : HoursOfOperationForCreateOrUpdateDto
    {
        public Guid Id { get; set; }  
    }
}
