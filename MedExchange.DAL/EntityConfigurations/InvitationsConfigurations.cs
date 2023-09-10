namespace MedExchange.DAL.EntityConfigurations
{
    public class InvitationsConfigurations : BaseEntityConfiguration<Invitations>
    {
        public override void Configure(EntityTypeBuilder<Invitations> builder)
        {
            base.Configure(builder);
            builder.Ignore(i => i.Name);
            builder.Ignore(i => i.CreatedAt);
            builder.Property(i => i.Status).HasDefaultValue(Status.Pending);
        }
    }
}