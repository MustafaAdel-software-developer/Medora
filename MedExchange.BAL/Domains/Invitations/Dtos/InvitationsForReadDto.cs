/// <summary>
/// Data transfer object (DTO) for Reading an Invitations record.
/// </summary>
public record InvitationsForReadDto : BaseDto
{
    //public Guid Id { get; set; }
    public string InvitedUserEmail { get; set; }
    //public string ApplicationUserId { get; set; }
    //public DateTime RequestDate { get; set; }
}