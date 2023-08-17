namespace MedExchange.Common.Entities;

public class AuditLog
{
    public Guid Id { get; set; }
    public string? UserId { get; set; }
    public string? Username { get; set; }
    public string EntityName { get; set; }
    public string Action { get; set; }
    public DateTime Timestamp { get; set; }
    public string Values { get; set; }
    public string Changes { get; set; }
}