namespace MedExchange.DAL.EntityConfigurations
{
    public class JoiningRequestsConfigurations : BaseEntityConfiguration<JoiningRequests>
    {
        public override void Configure(EntityTypeBuilder<JoiningRequests> builder)
        {
            base.Configure(builder);
            builder.Ignore(j => j.Name);
            builder.HasOne(i => i.ApplicationUser)
            .WithOne(u => u.JoiningRequest)
            .HasForeignKey<JoiningRequests>(i => i.ApplicationUserId);
            builder.Property(i => i.Status).HasDefaultValue(Status.Pending);
            builder.Property(i => i.IsApproved).HasDefaultValue(false);
        }
    }
}