?namespace MedExchange.BAL.Domains.OrderResultFiles.Contracts.Services
{
    public interface IOrderFilesService
    {
        Task<OneOf<Guid, Response>> GenerateRemittanceAdviceDocument(Guid orderId);
        Task<List<Attachment>> GenerateRemittanceAdviceDocuments(List<Guid> orderIds);
        Task<OneOf<FileDownloadDto, Response>> DownloadRemittanceAdviceDocumentByOrderId(Guid orderId);
    }
}