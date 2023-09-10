
namespace MedExchange.DAL.EntityConfigurations
{
    internal class LinksConfigurations : BaseEntityConfiguration<Links>
    {
        public override void Configure(EntityTypeBuilder<Links> builder)
        {
            base.Configure(builder);
            {
                base.Configure(builder);
                builder.Ignore(i => i.Name);
            }
        }
    }
}