namespace MedExchange.BAL.Domains.Invitation.SieveProcessors
{
    public class InvitationsSieveConfiguration : ISieveConfiguration
    {
        public void Configure(SievePropertyMapper mapper)
        {
            mapper.Property<Invitations>(i => i.EntityId)
                 .CanFilter();
            mapper.Property<Invitations>(i => i.InvitationDate)
                  .CanSort();
        }
    }
}