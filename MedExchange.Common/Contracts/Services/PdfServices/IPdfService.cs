namespace MedExchange.Common.Contracts.Services.PdfServices
{
    public interface IPdfService
    {
        void PrepareFooter(Document document, string footerText, string supportEmail, string supportNumber);
    }
}
