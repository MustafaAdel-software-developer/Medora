namespace MedExchange.Common.Dtos
{
    /// <summary>
    /// Represents a Data Transfer Object (DTO) for sending invitations to staff members.
    /// </summary>
    public record InvitationsDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the list of staff emails for the invitations.
        /// </summary>
        public string StaffEmail { get; set; }
        public Roles StaffRole { get; set; }
        public bool IsProvider { get; set; }
    }
}