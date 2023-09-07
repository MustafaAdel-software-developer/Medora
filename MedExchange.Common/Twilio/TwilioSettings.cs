namespace MedExchange.Common.Twilio
{
    public class TwilioSettings
    {
        public string AccountSid { get; set; }
        public string AuthToken { get; set; }
        public string FromPhoneNumber { get; set; }
        public string StagingTwilioWebhook { get; set; }
        public string TestDevTwilioWebhook { get; set; }
        public string BaseUrl { get; set; }
    }
}