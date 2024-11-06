namespace MedExchange.BAL.Domains.OrderResultFiles.Helpers.Pdf.Contracts
{
    internal interface IPdfService
    {
        public IFormFile GenereateRemitsPdf(RemittanceAdvicePdfDocumentDto content);
    }
}