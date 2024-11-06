namespace MedExchange.BAL.Domains.OrderResultFiles.Helpers.Pdf.Extensions
{
    public static class PdfServicExtensions
    {
        public static IFormFile ToFormFile(this byte[] bytes, string fileName, string fieldName = "file")
        {
            var stream = new MemoryStream(bytes)
            {
                Position = 0
            };
            return new FormFile(stream, 0, stream.Length, fieldName, fileName)
            {
                Headers = new HeaderDictionary
                {
                    { "Content-Disposition", $"attachment; filename=\"{fileName}\"" }
                },
                ContentType = "application/pdf",
            };
        }
    }

}
