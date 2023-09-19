namespace MedExchange.PL.Middlewares
{
    public class RedirectWwwToNonWwwMiddleware
    {
        private readonly RequestDelegate _next;

        public RedirectWwwToNonWwwMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            if (context.Request.Host.Host.StartsWith("www."))
            {
                var newHost = context.Request.Host.Host.Substring(4); // Remove "www."
                var newUrl = $"{context.Request.Scheme}://{newHost}{context.Request.Path}{context.Request.QueryString}";
                context.Response.Redirect(newUrl, permanent: true);
                return;
            }
            else
            {
                await _next(context);
            }
        }
    }
}