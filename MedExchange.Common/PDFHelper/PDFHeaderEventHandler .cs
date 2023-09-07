namespace MedExchange.Common.PDFHelper
{
    public class PDFHeaderEventHandler : IEventHandler
    {
        public void HandleEvent(Event currentEvent)
        {
            try
            {
                PdfDocumentEvent docEvent = (PdfDocumentEvent)currentEvent;
                string logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/MedExchange.png");
                var logo = ImageDataFactory.Create(logoPath);
                logo.SetWidth(60F);
                logo.SetHeight(30F);
                PdfPage page = docEvent.GetPage();
                PdfDocument pdf = docEvent.GetDocument();
                var pageSize = page.GetPageSize();
                PdfCanvas pdfCanvas = new(page.GetLastContentStream(), page.GetResources(), pdf);
                // Resize the logo
                // Calculate the center position
                float xPosition = (pageSize.GetWidth() - logo.GetWidth()) / 2;
                float yPosition = (pageSize.GetHeight() - 60 - logo.GetHeight());
                float llx = page.GetPageSize().GetLeft();
                float lly = page.GetPageSize().GetBottom();
                float urx = page.GetPageSize().GetRight();
                float ury = page.GetPageSize().GetTop();
                pdfCanvas.SetLineWidth(0.1f);
                pdfCanvas.SetStrokeColor(ColorConstants.LIGHT_GRAY);

                // Draw the logo on every page
                if (pdf.GetPageNumber(page) == 1)
                    pdfCanvas.AddImageAt(logo, xPosition, yPosition, false);

                // Draw the border (rectangle)
                float cornerRadius = 5f; // Adjust this value for corner roundness
                float margin = 15f;
                pdfCanvas.RoundRectangle(llx + margin, lly + margin, urx - llx - 2 * margin, ury - lly - 2 * margin, cornerRadius);

                // Stroke the border
                pdfCanvas.Stroke();
                new Canvas(pdfCanvas, pageSize);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
