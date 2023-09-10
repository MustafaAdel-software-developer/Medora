namespace MedExchange.DAL.EntityConfigurations
{
    public class CardInfoConfigurations : BaseEntityConfiguration<CardInfos>
    {
        public override void Configure(EntityTypeBuilder<CardInfos> builder)
        {
            base.Configure(builder);
            builder.Ignore(p => p.Name);
            builder.Property(e => e.IsEnabled).HasDefaultValue(true);
        }
    }
}