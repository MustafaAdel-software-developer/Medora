namespace MedExchange.Common.Identity.Settings
{
    public class JWT
    {
        public string Key { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public double ExpiryinMinutes { get; set; }
    }
}