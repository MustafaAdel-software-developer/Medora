namespace MedExchange.Common.Contracts.Services.FilseService
{
    public interface IFileService
    {
        Task<OneOf<FileUploadForReadDto, Response>> UploadFileAsync(FileUploadDto dto, bool IsPublic, string updatedFileName = null);

        Task<OneOf<string, Response>> GetFileAsync(Guid id);
        Task<OneOf<FileBase64ReadDto, Response>> GetFileBase64Async([Required] Guid id);
        Task<OneOf<FileForReadDto, Response>> GetFileDetails(Guid id);

        Task<OneOf<FileDownloadDto, Response>> DownloadFileById(Guid id);

        Task<Response> DeleteFileById(Guid id);

        Task<OneOf<ZippedFileDownloadDto, Response>> DownloadFilesByIds(List<Guid> ids);
        Task<string> GetFilePropertyNameById(Guid id);
    }
}