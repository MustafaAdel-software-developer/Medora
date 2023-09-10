namespace MedExchange.DAL.EntityConfigurations
{
    public class DueDiligenceVerificationQueuesConfiguartion : BaseEntityConfiguration<DueDiligenceVerificationQueues>
    {
        public override void Configure(EntityTypeBuilder<DueDiligenceVerificationQueues> builder)
        {
            base.Configure(builder);
            builder.HasOne(i => i.Identification)
                .WithOne(u => u.DueDiligenceVerificationQueues)
                .HasForeignKey<DueDiligenceVerificationQueues>(i => i.IdentificationId);

            builder.Ignore(e => e.Name);
        }
    }
}