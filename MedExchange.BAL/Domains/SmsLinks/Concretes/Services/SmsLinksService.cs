namespace MedExchange.BAL.Domains.SmsLinks.Concretes.Services
{
    public class SmsLinksService : ISmsLinksService
    {
        private readonly ISmsLinksUnitOfWork _smsLinksUnitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IGenericService _genericService;

        public SmsLinksService(ISmsLinksUnitOfWork smsLinksUnitOfWork, IConfiguration configuration,
            IGenericService genericService)
        {
            _smsLinksUnitOfWork = smsLinksUnitOfWork;
            _configuration = configuration;
            _genericService = genericService;
        }

        public async Task<string> ShortenSmsUrl(string messageBody)
        {
            //var urlRegex =
            //    new Regex(@"(?:(?<=\n| )|^)https?:\/\/(www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}(:[0-9]{1,5})?(\/[-a-zA-Z0-9()@:%_\+.~#?&//=]*)?(?<![^a-zA-Z0-9])");
            var urlRegex = new Regex(@"https?:\/\/[^\s""']+", RegexOptions.Compiled);
            var matches = urlRegex.Matches(messageBody);

            if (matches.Count == 0)
            {
                return messageBody;
            }

            var result = messageBody;
            //search if url exists in table
            foreach (Match match in matches)
            {
                string shortenedUrl;
                var originalUrl = match.Value;
                shortenedUrl = await IsUrlExistInTable(originalUrl) ?? await ShortenTheUrl(originalUrl);
                result = result.Replace(originalUrl, shortenedUrl);
            }

            return result;
        }

        public async Task<OneOf<string, Response>> GetBaseUrlFromShortId(string shortId)
        {
            var originalLink =
                await _smsLinksUnitOfWork.GetSelectedColumnsByCondition(s => s.LinkShortId == shortId,
                    s => s.OriginalLink);
            if (string.IsNullOrEmpty(originalLink))
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidLink);
            }

            return originalLink;
        }

        private async Task<string> ShortenTheUrl(string url)
        {
            var baseUrl = _configuration.GetSection("BaseUrl").Value;

            string shortId;
            do
            {
                shortId = ShortenUrlAlgorithm();
            } while ((await _smsLinksUnitOfWork.ReadRecordsByExpressionAsync(x => x.LinkShortId == shortId)).Count > 0);
            var newUrl = new SmsLinksForCreateDto()
            {
                OriginalLink = url,
                ShortLink = baseUrl + "/ls/" + shortId,
                LinkShortId = shortId
            };
            await _smsLinksUnitOfWork.CreateAsync(newUrl.Adapt<Common.Entities.SmsLinks>());
            return newUrl.ShortLink;
        }

        private static string ShortenUrlAlgorithm()
        {
            // Generate two GUIDs, remove ambiguous characters, and take first 8 chars
            var guidPart = string.Concat(
                    Guid.NewGuid().ToString(),
                    Guid.NewGuid().ToString()
                )
                .Where(c => c != 'O' && c != 'o' &&
                            c != 'i' && c != 'I' &&
                            c != 'l' && c != 'L' &&
                            c != '-' && c != '_')  // Added '_' as commonly excluded
                .Take(8);                          // Take 8 chars (adjustable)

            // Append current date in "dMy" format (e.g., "7122023" for July 12, 2023)
            var timestampPart = DateTime.Now.ToString("dMy");

            // Combine and return
            return string.Join("", guidPart) + timestampPart;
        }

        private Task<string> IsUrlExistInTable(string url) =>
        _smsLinksUnitOfWork.GetSelectedColumnsByCondition(x => x.OriginalLink == url, x => x.ShortLink);
    }
}