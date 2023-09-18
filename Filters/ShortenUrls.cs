namespace MedExchange.PL.Filters
{
    public class ShortenUrls : Attribute, IAsyncResultFilter
    {
        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            var smsLinksService = context.HttpContext.RequestServices.GetRequiredService<ISmsLinksService>();

            if (context.Result is ObjectResult { Value: not null } objectResult &&
                context.HttpContext.Response.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) != false)
            {
                var originalJson = JsonConvert.SerializeObject(objectResult.Value);

                var shortenedJson = await smsLinksService.ShortenSmsUrl(originalJson);

                // Preserve original type
                var type = objectResult.Value.GetType();
                objectResult.Value = JsonConvert.DeserializeObject(shortenedJson, type);
            }

            await next();
        }
    }

}