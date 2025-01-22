namespace MedExchange.BAL.Domains.CardInfos.Contracts.Services
{
    public interface ICardInfosService
    {
        Task<OneOf<CardInfosForReadDto, Response>> CreateCardAsync(Guid entityId, CardInfosForCreateDto cardDto);

        Task<OneOf<List<CardInfosForReadDto>, Response>> GetCardsAsync(Guid entityId);
    }
}