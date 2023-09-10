namespace MedExchange.DAL.EntityConfigurations
{
    public class SmsLinksConfigurations : BaseEntityConfiguration<SmsLinks>
    {
        public override void Configure(EntityTypeBuilder<SmsLinks> builder)
        {
            {
                base.Configure(builder);
                builder.Ignore(s => s.Name);
                builder.HasIndex(s => s.LinkShortId).IsUnique();
            }
        }
    }
}