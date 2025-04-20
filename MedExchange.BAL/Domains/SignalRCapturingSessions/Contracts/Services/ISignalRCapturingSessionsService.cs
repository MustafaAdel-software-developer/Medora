namespace MedExchange.BAL.Domains.SignalRCapturingSessions.Contracts.Services
{
    public interface ISignalRCapturingSessionsService
    {
        Task<OneOf<CaptureSessionViaMobileLinkForReadDto, Response>> GenerateCaptureSessionViaMobileLink(CaptureViaMobileDto dto);
        Task<Response> SendCaptureViaMobileLink(SendCaptureViaMobileLinkDto dto);
        Task<Response> SendCapturedImage(Guid sessionId, PushCaptureImageDto imageDto);
        Task<Response> ExpireCaptureViaMobileSession(Guid sessionId);
        Task<OneOf<CaptureViaMobileForReadDto, Response>> GetCaptureViaMobileSession(Guid sessionId);
    }
}
