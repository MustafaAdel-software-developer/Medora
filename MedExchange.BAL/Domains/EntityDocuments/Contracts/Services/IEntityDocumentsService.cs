namespace MedExchange.BAL.Domains.EntityDocument.Contracts.Services
{
    public interface IEntityDocumentsService
    {
        Task<OneOf<EntityDocumentsForReadDto, Response>> EditEntityDocuments(Guid id, EntityDocumentsForUpdateDto dto);
        Task<OneOf<List<EntityDocumentsForDetailedReadDto>, Response>> GetAllEntityDocuments(Guid entityId, SieveModel sieveModel);
        Task<OneOf<EntityDocumentsForReadDto, Response>> CreateEntityDocumentsAsync(Guid entityId, EntityDocumentsForCreateDto dto);
        Task<OneOf<List<ItemInServicesDto>, Response>> RetrieveEntityServiceWithDocument(Guid id);
        Task<OneOf<List<ItemInServicesDto>, Response>> DeleteEntityDocuments(Guid id);
        Task<OneOf<ZippedFileDownloadDto, Response>> DownloadOrderDocuments(Guid orderId);
        Task<OneOf<List<EntityDocumentsForReadDto>, Response>> GetDocumentsDetailsByIds(List<Guid> ids);
        Task<OneOf<List<EntityDocumentsForReadDto>, Response>> GetOrderDocumentsDetails(Guid orderId);
        Task<Response> SendOrderDocuments(Guid orderId, string email = null);
        Task<OneOf<ZippedFileDownloadDto, Response>> PatientDownloadOrderDocuments(Guid orderId);
        Task<OneOf<FileDownloadDto, Response>> DownloadDocumentById(Guid id);
        
    }
}
