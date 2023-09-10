namespace MedExchange.DAL.EntityConfigurations
{
    public class GlobalInfoConfiguration : BaseEntityConfiguration<GlobalInfo>
    {
        public override void Configure(EntityTypeBuilder<GlobalInfo> builder)
        {
            base.Configure(builder);
            builder.Ignore(gi => gi.Name);
            builder.Property(gi=> gi.PracticeNoticeEmail).IsRequired();    
            builder.Property(gi=> gi.PatientNoticeEmail).IsRequired();    
        }
    }
}
