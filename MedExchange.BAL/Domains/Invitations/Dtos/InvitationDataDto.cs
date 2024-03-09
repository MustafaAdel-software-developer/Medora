namespace MedExchange.BAL.Domains.Invitation
{
    /// <summary>
    /// Data transfer object for holding a list of invitations.
    /// </summary>
    public record InvitationDataDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the list of invitations.
        /// </summary>
        public List<InvitationsDto> Invitations { get; set; }
    }

}
