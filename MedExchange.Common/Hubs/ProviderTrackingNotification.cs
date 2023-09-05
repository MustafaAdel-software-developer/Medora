namespace MedExchange.Common.Hubs
{
    public class ProviderTrackingNotification
    {
        public string NotifyTo { get; set; }
        public string Action { get; set; }
        public FilePropertyName PropertyName { get; set; }
        public string Source { get; set; }
        public string? Side { get; set; }
        public Guid? SessionId { get; set; }
    }
}
