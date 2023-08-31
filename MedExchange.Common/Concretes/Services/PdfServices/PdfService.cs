namespace MedExchange.Common.Concretes.Services.PdfServices
{
    public class PdfService : IPdfService
    {
        public void PrepareFooter(Document document, string footerText, string supportEmail, string supportNumber)
        {
            var pdf = document.GetPdfDocument();
            int numberOfPages = pdf.GetNumberOfPages();
            float footerYPosition = 0.0F;
            for (int i = 1; i <= numberOfPages; i++)
            {
                var page = pdf.GetPage(i);
                var pageSize = page.GetPageSize();
                PdfCanvas pdfCanvas = new(page.GetLastContentStream(), page.GetResources(), pdf);

                float footerHeight = 15f;
                float lly = pageSize.GetBottom();
                var margin = -17F;
                footerYPosition = lly + margin + footerHeight;

                Table footerTable = new Table(1)
                    .SetFixedPosition(margin, footerYPosition, pageSize.GetWidth() - 2 * margin)
                    .SetBorder(Border.NO_BORDER);
                if (supportEmail != null && supportNumber != null)
                {
                    string formattedPhoneNumber = FormatPhoneNumber(supportNumber);
                    footerTable.AddCell(new Cell().Add(new Paragraph(
                    $"**If you have any questions, contact us at {supportEmail}, {formattedPhoneNumber}."))
                    .SetBorder(Border.NO_BORDER)
                    .SetPaddingLeft(50)
                    .SetFontSize(8)
                    .SetFontColor(ColorConstants.DARK_GRAY));
                }

                footerTable.AddCell(new Cell().Add(new Paragraph($"  {footerText}        \t" +
                    $"� {DateTime.Now.Year} MedExchange�. All Rights Reserved.        "))
                    .SetBorder(Border.NO_BORDER)
                    .SetPaddingLeft(35)
                    .SetFontSize(8)
                    .SetFontColor(ColorConstants.GRAY));

                new Canvas(pdfCanvas, pageSize)
                    .Add(footerTable)
                    .Close();
            }

            WritePageNumbers(pdf, document, footerYPosition);
        }
        private static string FormatPhoneNumber(string phoneNumber)
        {
            string digitsOnly = new(phoneNumber.Where(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(digitsOnly) || digitsOnly.Length != 10)
                return phoneNumber; 

            return string.Format("({0}) {1}-{2}",
                digitsOnly.Substring(0, 3),
                digitsOnly.Substring(3, 3),
                digitsOnly.Substring(6, 4));
        }

        private void WritePageNumbers(PdfDocument pdf, Document document, float footerYPosition)
        {
            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA, PdfEncodings.CP1252, PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED);
            int numberOfPages = pdf.GetNumberOfPages();
            pdf.GetFirstPage().GetPageSize().GetWidth();
            for (int i = 1; i <= numberOfPages; i++)
            {
                float pageNumberX = pdf.GetFirstPage().GetPageSize().GetWidth() - 65;
                float pageNumberY = footerYPosition;

                string pageNumberText = $"  Page {i} of {numberOfPages}";
                Paragraph paragraph = new Paragraph(pageNumberText)
                    .SetFont(font)
                    .SetFontSize(8)
                    .SetFontColor(ColorConstants.GRAY)
                    .SetPaddingBottom(5);

                document.ShowTextAligned(paragraph, pageNumberX, pageNumberY, i, null, VerticalAlignment.BOTTOM, 0);
            }
        }

    }
}
