public record EntityUserForReadDto : BaseDto
{
    public Guid Id { get; set; }
    public bool IsOwner { get; set; }
    public bool IsApproved { get; set; }
    public bool IsCertified { get; set; }
    public bool IsEnabled { get; set; }
    [JsonIgnore]
    public bool IsDeleted { get; set; }
    public DateTime? LastCertifiedDate { get; set; }
    public Guid EntityId { get; set; }
    public string ApplicationUserId { get; set; }
    [JsonIgnore]
    public bool IsInvitedAsAProvider { get; set; }
}