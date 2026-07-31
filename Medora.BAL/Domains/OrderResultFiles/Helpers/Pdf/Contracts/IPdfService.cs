namespace Medora.BAL.Domains.OrderResultFiles.Helpers.Pdf.Contracts
{
    internal interface IPdfService
    {
        public IFormFile GenereateRemitsPdf(RemittanceAdvicePdfDocumentDto content);
    }
}